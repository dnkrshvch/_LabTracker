using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace VT2UsersForm.Converters
{
    public class ImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()))
                return null;
            try
            {
                string path = value.ToString();

                if (!System.IO.Path.IsPathRooted(path))
                    path = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, path);

                return new BitmapImage(new Uri(path, UriKind.Absolute));
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
