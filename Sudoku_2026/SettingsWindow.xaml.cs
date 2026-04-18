using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Sudoku_2026
{
    public partial class SettingsWindow : Window
    {
        public string SelectedFontFamily { get; private set; }
        public double SelectedFontSize { get; private set; }
        public double SelectedMargin { get; private set; }

        public SettingsWindow()
        {
            InitializeComponent();
            // populate font families
            var families = Fonts.SystemFontFamilies.OrderBy(f => f.Source).Select(f => f.Source).ToList();
            FontFamilyCombo.ItemsSource = families;
            FontFamilyCombo.SelectedIndex = 0;

            FontSizeSlider.ValueChanged += (s, e) => { FontSizeValue.Text = ((int)FontSizeSlider.Value).ToString(); };
        }

        public void SetValues(string fontFamily, double fontSize, double margin)
        {
            if (!string.IsNullOrEmpty(fontFamily))
            {
                FontFamilyCombo.SelectedItem = fontFamily;
            }
            FontSizeSlider.Value = fontSize > 0 ? fontSize : 20;
            FontSizeValue.Text = ((int)FontSizeSlider.Value).ToString();
            MarginBox.Text = margin.ToString();
        }

        private void OnOk(object sender, RoutedEventArgs e)
        {
            SelectedFontFamily = FontFamilyCombo.SelectedItem as string ?? "Segoe UI";
            SelectedFontSize = FontSizeSlider.Value;
            if (!double.TryParse(MarginBox.Text, out double m)) m = 10;
            SelectedMargin = Math.Max(0, m);
            this.DialogResult = true;
            this.Close();
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
