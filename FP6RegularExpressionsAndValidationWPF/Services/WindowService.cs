using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FP6RegularExpressionsAndValidationWPF.Services
{
    public class WindowService : IWindowService
    {
        public void CloseWindow(Window window)
        {
            window.Close();
        }

        public void ExitApplication()
        {
            Environment.Exit(0);
        }
    }
    public class PasswordsConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
            => (values[0]?.ToString(), values[1]?.ToString());

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
