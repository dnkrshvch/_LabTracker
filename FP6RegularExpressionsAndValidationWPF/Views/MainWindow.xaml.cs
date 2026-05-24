using FP6RegularExpressionsAndValidationWPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace FP6RegularExpressionsAndValidationWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();

            PasswordBox.PasswordChanged += (s, e) =>
                ((MainViewModel)DataContext).Password = PasswordBox.Password;

            ConfirmPasswordBox.PasswordChanged += (s, e) =>
                ((MainViewModel)DataContext).ConfirmPassword = ConfirmPasswordBox.Password;
        }
    }
}