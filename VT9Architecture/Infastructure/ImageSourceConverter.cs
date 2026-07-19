using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace VT9Architecture.Infastructure
{
    public class ImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            string root = Directory.GetCurrentDirectory();
            string ImageDirectory = Path.Combine(root, "Images");
            return Path.Combine(ImageDirectory, (string)value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
