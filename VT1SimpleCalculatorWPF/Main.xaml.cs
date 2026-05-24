using System.Windows;

namespace VT1SimpleCalculatorWPF
{
    public partial class Main : Window
    {
        public Main()
        {
            InitializeComponent();
        }

        private void OpenSimpleCalculator(object sender, RoutedEventArgs e)
        {
            var window = new Simple();
            window.Show();
        }

        private void OpenConverter(object sender, RoutedEventArgs e)
        {
            var window = new Converter();
            window.Show();
        }
    }
}
