using System;
using System.Windows;

namespace Sudoku_2026
{
    public partial class VictoryWindow : Window
    {
        public bool PlayAgain { get; private set; }

        public VictoryWindow()
        {
            InitializeComponent();
            PlayAgain = false;
        }

        public void SetTimeSpan(TimeSpan ts)
        {
            SubText.Text = $"Time: {ts:hh\\:mm\\:ss}";
        }

        private void OnPlayAgain(object sender, RoutedEventArgs e)
        {
            PlayAgain = true;
            this.DialogResult = true;
            this.Close();
        }

        private void OnClose(object sender, RoutedEventArgs e)
        {
            PlayAgain = false;
            this.DialogResult = false;
            this.Close();
        }
    }
}
