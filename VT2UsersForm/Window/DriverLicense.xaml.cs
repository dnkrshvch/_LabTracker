using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using VT2UsersForm.Object;

namespace VT2UsersForm
{
    public partial class DriverLicense : Window
    {
        Driver driver = new Driver();

        public DriverLicense()
        {
            InitializeComponent();
            newDriver();
            grid.DataContext = driver;
            Eyes.SelectedIndex = 0;
        }

        private void Button_SaveClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(driver.ToString());
        }
        private void newDriver()
        {
            driver.Name = "Cat Barsik";
            driver.Class1 = 'A';
            driver.Address = "America";
            driver.Number = 1234567;
            driver.Hgt = 53;
            driver.Gender = GENDER.variant;
            driver.Eyes = COLOREYES.blue;
            driver.Dob = new DateTime(1995, 5, 1);
            driver.Iss = new DateTime(2018, 10, 22);
            driver.Exp = new DateTime(2038, 10, 22);
            driver.Donor = true;
            driver.UriImage = "Images/cat.png";
        }

        private void Button_LoadClick(object sender, RoutedEventArgs e)
        {
            driver.Name = "Cat Pushok";
            driver.Class1 = 'D';
            driver.Address = "Georgy";
            driver.Number = 7654321;
            driver.Hgt = 50;
            driver.Gender = GENDER.variant;
            driver.Eyes = COLOREYES.brown;
            driver.Dob = new DateTime(1998, 10, 7);
            driver.Iss = new DateTime(2019, 10, 22);
            driver.Exp = new DateTime(2039, 10, 22);
            driver.Donor = false;
            driver.UriImage = "Images/catDev.png";
        }

        private void Button_ClearClick(object sender, RoutedEventArgs e)
        {
            driver.Name = "";
            driver.Address = "";
            driver.Number = 0;
            driver.Class1 = '\0';
            driver.Dob = default;
            driver.Iss = default;
            driver.Exp = default;
            driver.Gender = GENDER.male;
            driver.Hgt = 0;
            driver.Eyes = COLOREYES.brown;
            driver.Donor = false;
            driver.UriImage = "Images/fon.png";
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Файлы (png)|*.png|Все файлы|*.*";
            if (dialog.ShowDialog() == false) return;
            driver.UriImage = dialog.FileName;
        }

        private void Name_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
