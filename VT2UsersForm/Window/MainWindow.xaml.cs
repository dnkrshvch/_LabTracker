using System.Windows;

namespace VT2UsersForm
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void OpenSimpleCalculator(object sender, RoutedEventArgs e)
        {
            var window = new DriverLicense();
            window.Show();
        }

        private void OpenConverter(object sender, RoutedEventArgs e)
        {
            var window = new ConferenceCard();
            window.Show();
        }
    }
}
