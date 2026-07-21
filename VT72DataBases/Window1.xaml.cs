using System.Windows;

namespace VT72DataBases
{
    public partial class Window1 : Window
    {
        public Window1(Person person)
        {
            InitializeComponent();
            grid.DataContext = person;
        }

        private void buttonCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult=false;
        }

        private void buttonOk_Click(object sender, RoutedEventArgs e)
        {
            DialogResult=true;
        }
    }
}
