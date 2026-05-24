using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using VT2UsersForm.Object;

namespace VT2UsersForm
{
    public partial class ConferenceCard : Window
    {
        Participant participant = new Participant();

        public ConferenceCard()
        {
            InitializeComponent();
            foreach (COUNTRIES country in Enum.GetValues(typeof(COUNTRIES)))
            {
                Country.Items.Add(country);
            }
            Country.SelectedValue = null;
        }

        private void Button_SaveClick(object sender, RoutedEventArgs e)
        {
            participant.FirstName = FirstName.Text;
            participant.LastName = LastName.Text;
            participant.Email = Email.Text;
            participant.Company = Company.Text;
            participant.Position = Position.Text;
            participant.OnlineParticipation = OnlineParticipation.IsChecked == true;

            MessageBox.Show(participant.ToString());
        }

        private void newParticipant()
        {
            participant.FirstName = "John";
            participant.LastName = "Doe";
            participant.Email = "johnDev@example.com";
            participant.Company = "Tech Corp";
            participant.Position = "Software Developer";
            participant.Country = COUNTRIES.Georgy;
            participant.OnlineParticipation = false;
            participant.UriImage = "Images/catDev.png";

            try
            {
                Photo.Source = new BitmapImage(new Uri(participant.UriImage, UriKind.RelativeOrAbsolute));
            }
            catch
            {
                Photo.Source = null;
            }
        }

        private void Button_LoadClick(object sender, RoutedEventArgs e)
        {
            newParticipant();

            FirstName.Text = participant.FirstName;
            LastName.Text = participant.LastName;
            Email.Text = participant.Email;
            Company.Text = participant.Company;
            Position.Text = participant.Position;
            Country.SelectedValue = participant.Country;
            OnlineParticipation.IsChecked = participant.OnlineParticipation;
        }

        private void Button_ClearClick(object sender, RoutedEventArgs e)
        {
            FirstName.Text = "";
            LastName.Text = "";
            Email.Text = "";
            Company.Text = "";
            Position.Text = "";
            Country.SelectedValue = null;
            OnlineParticipation.IsChecked = false;
            participant.UriImage = "Images/fon.png";
            try
            {
                Photo.Source = new BitmapImage(new Uri("Images/fon.png", UriKind.RelativeOrAbsolute));
            }
            catch (Exception ex)
            {
                // Если файл не найден, оставляем пустым или показываем заглушку
                Photo.Source = null;
                MessageBox.Show($"Не удалось загрузить изображение: {ex.Message}");
            }
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (png,jpg,jpeg)|*.png;*.jpg;*.jpeg|All files|*.*";

            if (dialog.ShowDialog() == false) return;

            participant.UriImage = dialog.FileName;

            try
            {
                Photo.Source = new BitmapImage(new Uri(dialog.FileName, UriKind.RelativeOrAbsolute));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
            }
        }
    }
}