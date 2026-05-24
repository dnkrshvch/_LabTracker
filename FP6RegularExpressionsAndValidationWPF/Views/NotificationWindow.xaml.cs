using FP6RegularExpressionsAndValidationWPF.ViewModels;
using System.Windows;

namespace FP6RegularExpressionsAndValidationWPF.Views
{
    public partial class NotificationWindow : Window
    {
        public NotificationWindow(string title, string message)
        {
            InitializeComponent();
            Title = title;
            MessageText.Text = message;

            var vm = new MainViewModel();
            DataContext = vm;

            vm.RequestClose += () => this.Close();
        }
    }
}
