using System.Globalization;
using System.Windows.Data;

namespace VT2UsersForm.Converters
{
    public class GenderConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.Equals(parameter);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.Equals(parameter) == true ? parameter:Binding.DoNothing;
        }
    }
}
