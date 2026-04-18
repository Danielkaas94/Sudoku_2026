using System;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sudoku_2026
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static RoutedUICommand HintCommand { get; } = new RoutedUICommand("Hint", "Hint", typeof(MainWindow));
        public static RoutedUICommand PrintCommand { get; } = new RoutedUICommand("Print", "Print", typeof(MainWindow));
        public static RoutedUICommand ExitCommand { get; } = new RoutedUICommand("Exit", "Exit", typeof(MainWindow));
        public static RoutedUICommand NewCommand { get; } = new RoutedUICommand("New", "New", typeof(MainWindow));
        public static RoutedUICommand SaveCommand { get; } = new RoutedUICommand("Save", "Save", typeof(MainWindow));
        public static RoutedUICommand LoadCommand { get; } = new RoutedUICommand("Load", "Load", typeof(MainWindow));

        private int[,] _puzzle;
        private int[,] _solution;
        private DateTime _createdAt;
        private bool[,] _isClue;
        private StatsService _statsService;
        private SettingsService _settingsService;
        private double _cellFontSize = 20;
        private string _cellFontFamily = "Segoe UI";
        private double _sudokuMargin = 10;

        public MainWindow()
        {
            InitializeComponent();
            // Generate a sudoku puzzle on startup (example: 30 clues)
            var generator = new Sudoku_2026.SudokuGenerator();
            _puzzle = generator.GeneratePuzzleWithSolution(30, out _solution);
            // record which cells are original clues (non-zero in the generated puzzle)
            _isClue = new bool[9, 9];
            if (_isClue == null) _isClue = new bool[9, 9];
            for (int rr = 0; rr < 9; rr++) for (int cc = 0; cc < 9; cc++) _isClue[rr, cc] = _puzzle[rr, cc] != 0;
            _createdAt = DateTime.Now;
            BuildGrid();
            // prepare stats and settings storage
            try
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var dir = System.IO.Path.Combine(appData, "Sudoku_2026");
                Directory.CreateDirectory(dir);

                // stats service
                _statsService = new StatsService();
                _statsService.Load();
                if (CompletedCountText != null) CompletedCountText.Text = _statsService.CompletedCount.ToString();

                // settings service handles its own path
                _settingsService = new SettingsService();
                _settingsService.Load();
                // apply loaded settings
                _cellFontSize = _settingsService.FontSize;
                _cellFontFamily = _settingsService.FontFamily;
                _sudokuMargin = _settingsService.Margin;
            }
            catch
            {
                // ignore storage initialization failures
            }
        }

        private void OnOptionsClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var sw = new SettingsWindow();
                sw.Owner = this;
                sw.SetValues(_cellFontFamily, _cellFontSize, _sudokuMargin);
                var res = sw.ShowDialog();
                if (res == true)
                {
                    _cellFontFamily = sw.SelectedFontFamily ?? _cellFontFamily;
                    _cellFontSize = sw.SelectedFontSize > 0 ? sw.SelectedFontSize : _cellFontSize;
                    _sudokuMargin = sw.SelectedMargin >= 0 ? sw.SelectedMargin : _sudokuMargin;

                    if (_settingsService == null) _settingsService = new SettingsService();
                    _settingsService.FontFamily = _cellFontFamily;
                    _settingsService.FontSize = _cellFontSize;
                    _settingsService.Margin = _sudokuMargin;
                    _settingsService.Save();

                    BuildGrid();
                }
            }
            catch
            {
            }
        }

        private void ShowVictory()
        {
            try
            {
                _victoryShown = true;

                // increment stats and persist
                try
                {
                    _statsService?.Increment();
                    if (CompletedCountText != null) CompletedCountText.Text = _statsService?.CompletedCount.ToString();
                }
                catch { }

                var vw = new VictoryWindow();
                // compute elapsed time
                var elapsed = DateTime.Now - _createdAt;
                vw.SetTimeSpan(elapsed);
                vw.Owner = this;
                var dlg = vw.ShowDialog();
                if (vw.PlayAgain)
                {
                    // start a new puzzle
                    New_Executed(this, null);
                }
                // update stats UI in case stats tab is visible
                if (CompletedCountText != null) CompletedCountText.Text = _statsService?.CompletedCount.ToString();
            }
            catch (Exception)
            {
                // ignore failures showing victory window
            }
        }

        private void BuildGrid()
        {
            SudokuGrid.Children.Clear();
            // apply layout settings
            try
            {
                SudokuGrid.Margin = new Thickness(_sudokuMargin);
                SudokuGrid.HorizontalAlignment = HorizontalAlignment.Center;
                SudokuGrid.VerticalAlignment = VerticalAlignment.Center;
            }
            catch { }
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var tb = new TextBox
                    {
                        Text = _puzzle[r, c] == 0 ? string.Empty : _puzzle[r, c].ToString(),
                        FontSize = _cellFontSize,
                        FontFamily = new FontFamily(_cellFontFamily),
                        Padding = new Thickness(0),
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        TextAlignment = TextAlignment.Center,
                        // treat as read-only only when it's an original clue and matches the solution
                        Background = ((_isClue != null && _isClue[r, c]) && _solution != null && _puzzle[r, c] == _solution[r, c]) ? Brushes.LightGray : Brushes.White,
                        IsReadOnly = (_isClue != null && _isClue[r, c]) && _solution != null && _puzzle[r, c] == _solution[r, c],
                        BorderThickness = new Thickness(0),
                        MaxLength = 1,
                    };

                    // store cell coordinates to validate against other cells
                    tb.Tag = Tuple.Create(r, c);

                    // only allow digits 1-9 to be entered
                    tb.PreviewTextInput += OnCellPreviewTextInput;
                    tb.TextChanged += OnCellTextChanged;
                    DataObject.AddPastingHandler(tb, OnCellPasting);

                    // Thicker borders between 3x3 blocks
                    double left = (c % 3 == 0) ? 2 : 1;
                    double top = (r % 3 == 0) ? 2 : 1;
                    double right = (c == 8) ? 2 : (((c + 1) % 3 == 0) ? 2 : 1);
                    double bottom = (r == 8) ? 2 : (((r + 1) % 3 == 0) ? 2 : 1);

                    var border = new Border
                    {
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(left, top, right, bottom),
                        Child = tb
                    };

                    SudokuGrid.Children.Add(border);
                }
            }

            // initial highlight pass
            UpdateAllCellHighlights();
            UpdateCreatedDisplay();
        }

        private void UpdateCreatedDisplay()
        {
            if (CreatedText != null)
            {
                CreatedText.Text = $"Created: {_createdAt:yyyy-MM-dd HH:mm:ss}";
            }
            this.Title = $"Sudoku - Created: {_createdAt:yyyy-MM-dd HH:mm:ss}";
        }

        private void OnPrintButtonClick(object sender, RoutedEventArgs e)
        {
            var pd = new PrintDialog();
            if (pd.ShowDialog() == true)
            {
                // measure and arrange the grid for printing
                SudokuGrid.Measure(new Size(pd.PrintableAreaWidth, pd.PrintableAreaHeight));
                SudokuGrid.Arrange(new Rect(new Point(0, 0), SudokuGrid.DesiredSize));
                pd.PrintVisual(SudokuGrid, "Sudoku Puzzle");
            }
        }

        private void OnExitMenuClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Command handlers
        private void Hint_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            OnHintButtonClick(sender, new RoutedEventArgs());
        }

        private void Hint_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void Print_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            OnPrintButtonClick(sender, new RoutedEventArgs());
        }

        private void Print_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void Exit_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            Close();
        }

        private void Exit_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void New_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            // create a new puzzle
            var gen = new SudokuGenerator();
            _puzzle = gen.GeneratePuzzleWithSolution(30, out _solution);
            _createdAt = DateTime.Now;
            // record which cells are original clues
            _isClue = new bool[9, 9];
            for (int rr = 0; rr < 9; rr++) for (int cc = 0; cc < 9; cc++) _isClue[rr, cc] = _puzzle[rr, cc] != 0;
            _victoryShown = false;
            BuildGrid();
        }

        private void New_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void Save_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "sudoku_puzzle.json"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    // capture current UI values so player progress is saved
                    int[,] current = new int[9, 9];
                    foreach (var child in SudokuGrid.Children)
                    {
                        if (child is Border bd && bd.Child is TextBox tb && tb.Tag is System.Tuple<int, int> coord)
                        {
                            int r = coord.Item1, c = coord.Item2;
                            if (int.TryParse(tb.Text, out int v)) current[r, c] = v;
                            else current[r, c] = 0;
                        }
                    }

                    var dto = new SaveFormat { Puzzle = ToJagged(current), Solution = ToJagged(_solution), CreatedAt = _createdAt, Clues = ToJaggedBool(_isClue) };
                    var opt = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                    string json = System.Text.Json.JsonSerializer.Serialize(dto, opt);
                    System.IO.File.WriteAllText(dlg.FileName, json, System.Text.Encoding.UTF8);
                    // update model to reflect saved player progress
                    _puzzle = current;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Failed to save file: " + ex.Message, "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Save_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void Load_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Multiselect = false
            };
            if (dlg.ShowDialog() == true)
            {
                // confirm if current board has unsaved changes
                if (IsDirty())
                {
                    var res = MessageBox.Show(this, "Current puzzle has unsaved changes. Do you want to continue and discard current progress?", "Confirm Load", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (res != MessageBoxResult.Yes) return;
                }
                try
                {
                    string json = System.IO.File.ReadAllText(dlg.FileName, System.Text.Encoding.UTF8);
                    var dto = System.Text.Json.JsonSerializer.Deserialize<SaveFormat>(json);
                    if (dto?.Puzzle == null || dto.Puzzle.Length != 9)
                        throw new Exception("Invalid puzzle data");

                    // convert jagged arrays back to 2D
                    _puzzle = FromJagged(dto.Puzzle);
                    _solution = dto.Solution != null ? FromJagged(dto.Solution) : new int[9, 9];
                    _createdAt = dto.CreatedAt != default ? dto.CreatedAt : DateTime.Now;
                    _isClue = dto.Clues != null ? FromJaggedBool(dto.Clues) : new bool[9, 9];
                    BuildGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Failed to load file: " + ex.Message, "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Load_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private class SaveFormat
        {
            public int[][] Puzzle { get; set; }
            public int[][] Solution { get; set; }
            public DateTime CreatedAt { get; set; }
            public bool[][] Clues { get; set; }
        }

        private static int[][] ToJagged(int[,] arr)
        {
            if (arr == null) return null;
            int r = arr.GetLength(0), c = arr.GetLength(1);
            var j = new int[r][];
            for (int i = 0; i < r; i++)
            {
                j[i] = new int[c];
                for (int k = 0; k < c; k++) j[i][k] = arr[i, k];
            }
            return j;
        }

        private static bool[][] ToJaggedBool(bool[,] arr)
        {
            if (arr == null) return null;
            int r = arr.GetLength(0), c = arr.GetLength(1);
            var j = new bool[r][];
            for (int i = 0; i < r; i++)
            {
                j[i] = new bool[c];
                for (int k = 0; k < c; k++) j[i][k] = arr[i, k];
            }
            return j;
        }

        private static bool[,] FromJaggedBool(bool[][] jagged)
        {
            if (jagged == null) return null;
            int r = jagged.Length;
            if (r == 0) return new bool[0, 0];
            int c = jagged[0].Length;
            var arr = new bool[r, c];
            for (int i = 0; i < r; i++)
            {
                if (jagged[i].Length != c) throw new Exception("Jagged array rows have inconsistent length");
                for (int k = 0; k < c; k++) arr[i, k] = jagged[i][k];
            }
            return arr;
        }

        private bool IsDirty()
        {
            // compare current UI values with _puzzle; if any differ, consider dirty
            foreach (var child in SudokuGrid.Children)
            {
                if (child is Border bd && bd.Child is TextBox tb && tb.Tag is System.Tuple<int, int> coord)
                {
                    int r = coord.Item1, c = coord.Item2;
                    int uiVal = 0;
                    if (int.TryParse(tb.Text, out int v)) uiVal = v;
                    int modelVal = _puzzle[r, c];
                    if (uiVal != modelVal) return true;
                }
            }
            return false;
        }

        private static int[,] FromJagged(int[][] jagged)
        {
            if (jagged == null) return null;
            int r = jagged.Length;
            if (r == 0) return new int[0, 0];
            int c = jagged[0].Length;
            var arr = new int[r, c];
            for (int i = 0; i < r; i++)
            {
                if (jagged[i].Length != c) throw new Exception("Jagged array rows have inconsistent length");
                for (int k = 0; k < c; k++) arr[i, k] = jagged[i][k];
            }
            return arr;
        }

        private void OnHintButtonClick(object sender, RoutedEventArgs e)
        {
            // Build current board state
            int[,] current = new int[9, 9];
            foreach (var child in SudokuGrid.Children)
            {
                if (child is Border bd && bd.Child is TextBox tb && tb.Tag is System.Tuple<int, int> coord)
                {
                    int r = coord.Item1, c = coord.Item2;
                    if (int.TryParse(tb.Text, out int v)) current[r, c] = v;
                    else current[r, c] = 0;
                }
            }

            // helper to compute candidates for a cell
            List<int> GetCandidates(int rr, int cc)
            {
                var list = new List<int>();
                if (current[rr, cc] != 0) return list;
                for (int n = 1; n <= 9; n++)
                {
                    bool ok = true;
                    // row
                    for (int c = 0; c < 9; c++) if (current[rr, c] == n) { ok = false; break; }
                    if (!ok) continue;
                    // column
                    for (int r = 0; r < 9; r++) if (current[r, cc] == n) { ok = false; break; }
                    if (!ok) continue;
                    // block
                    int startR = (rr / 3) * 3;
                    int startC = (cc / 3) * 3;
                    for (int br = 0; br < 3 && ok; br++)
                        for (int bc = 0; bc < 3; bc++)
                            if (current[startR + br, startC + bc] == n) { ok = false; break; }
                    if (ok) list.Add(n);
                }
                return list;
            }

            int bestR = -1, bestC = -1;
            List<int> bestCandidates = null;
            int bestCount = int.MaxValue;

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    // find the TextBox for this cell
                    int index = r * 9 + c;
                    if (index < 0 || index >= SudokuGrid.Children.Count) continue;
                    if (!(SudokuGrid.Children[index] is Border bd && bd.Child is TextBox tb)) continue;
                    if (tb.IsReadOnly) continue;
                    if (!string.IsNullOrWhiteSpace(tb.Text)) continue; // skip filled

                    var candidates = GetCandidates(r, c);
                    int cnt = candidates.Count;
                    if (cnt == 0) continue; // shouldn't happen for a valid puzzle, skip

                    if (cnt < bestCount)
                    {
                        bestCount = cnt;
                        bestR = r; bestC = c; bestCandidates = candidates;
                        if (bestCount == 1) break; // optimal
                    }
                }
                if (bestCount == 1) break;
            }

            if (bestR >= 0 && bestC >= 0)
            {
                // fill with solution value (guaranteed correct)
                int index = bestR * 9 + bestC;
                if (SudokuGrid.Children[index] is Border b && b.Child is TextBox t)
                {
                    t.Text = _solution[bestR, bestC].ToString();
                    _puzzle[bestR, bestC] = _solution[bestR, bestC];
                    UpdateAllCellHighlights();
                    return;
                }
            }

            // fallback: fill first empty editable cell
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int index = r * 9 + c;
                    if (index < 0 || index >= SudokuGrid.Children.Count) continue;
                    if (SudokuGrid.Children[index] is Border bd && bd.Child is TextBox tb)
                    {
                        if (tb.IsReadOnly) continue;
                        if (string.IsNullOrWhiteSpace(tb.Text))
                        {
                            tb.Text = _solution[r, c].ToString();
                            _puzzle[r, c] = _solution[r, c];
                            UpdateAllCellHighlights();
                            return;
                        }
                    }
                }
            }
        }

        private void OnCellPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // allow only single digit 1-9
            if (string.IsNullOrEmpty(e.Text) || e.Text.Length != 1)
            {
                e.Handled = true;
                return;
            }

            char ch = e.Text[0];
            if (!char.IsDigit(ch) || ch == '0')
            {
                e.Handled = true;
            }
        }

        private void OnCellPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (!e.SourceDataObject.GetDataPresent(DataFormats.Text))
            {
                e.CancelCommand();
                return;
            }

            var text = e.SourceDataObject.GetData(DataFormats.Text) as string ?? string.Empty;
            if (text.Length != 1 || !char.IsDigit(text[0]) || text[0] == '0')
            {
                e.CancelCommand();
            }
        }

        private void OnCellTextChanged(object sender, TextChangedEventArgs e)
        {
            // Re-evaluate all cells and mark duplicates in same row or column
            UpdateAllCellHighlights();
        }

        private bool _victoryShown = false;

        private void UpdateAllCellHighlights()
        {
            // Build a 9x9 array of current values (0 = empty)
            int[,] current = new int[9, 9];
            foreach (var child in SudokuGrid.Children)
            {
                if (child is Border bd && bd.Child is TextBox tb && tb.Tag is System.Tuple<int, int> coord)
                {
                    int r = coord.Item1, c = coord.Item2;
                    if (int.TryParse(tb.Text, out int v)) current[r, c] = v;
                    else current[r, c] = 0;
                }
            }

            bool anyEmpty = false;
            bool anyError = false;

            // For each cell, determine if there's a duplicate in its row or column
            foreach (var child in SudokuGrid.Children)
            {
                if (child is Border bd && bd.Child is TextBox tb && tb.Tag is System.Tuple<int, int> coord)
                {
                    int r = coord.Item1, c = coord.Item2;
                    int val = current[r, c];
                    bool isError = false;
                    if (val == 0) anyEmpty = true;
                    if (val != 0)
                    {
                        // check row
                        for (int cc = 0; cc < 9; cc++)
                        {
                            if (cc == c) continue;
                            if (current[r, cc] == val) { isError = true; break; }
                        }

                        // check column
                        if (!isError)
                        {
                            for (int rr = 0; rr < 9; rr++)
                            {
                                if (rr == r) continue;
                                if (current[rr, c] == val) { isError = true; break; }
                            }
                        }

                        // check 3x3 block
                        if (!isError)
                        {
                            int startR = (r / 3) * 3;
                            int startC = (c / 3) * 3;
                            for (int br = 0; br < 3 && !isError; br++)
                            {
                                for (int bc = 0; bc < 3; bc++)
                                {
                                    int rr = startR + br;
                                    int cc = startC + bc;
                                    if (rr == r && cc == c) continue;
                                    if (current[rr, cc] == val) { isError = true; break; }
                                }
                            }
                        }
                    }

                    if (isError)
                    {
                        tb.Background = Brushes.LightCoral;
                        anyError = true;
                    }
                    else
                    {
                        // reset background: keep fixed cells light gray
                        tb.Background = tb.IsReadOnly ? Brushes.LightGray : Brushes.White;
                    }
                }
            }

            // If board is full and without errors and matches solution, show victory once
            if (!anyEmpty && !anyError && _solution != null && !_victoryShown)
            {
                bool matches = true;
                for (int r = 0; r < 9 && matches; r++)
                {
                    for (int c = 0; c < 9; c++)
                    {
                        if (current[r, c] != _solution[r, c]) { matches = false; break; }
                    }
                }

                if (matches)
                {
                    ShowVictory();
                }
            }
        }

        private void OnResetStats(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_statsService != null)
                {
                    _statsService.Reset();
                    if (CompletedCountText != null) CompletedCountText.Text = _statsService.CompletedCount.ToString();
                }
            }
            catch
            {
            }
        }
    }
}
