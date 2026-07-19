using System.Data;
using System.Windows;

namespace VT72DataBases
{
    public partial class MainWindow : Window
    {
        DataTable personTable=new DataTable();
        public MainWindow()
        {
            InitializeComponent();
            Fill();
        }

        private void Fill()
        {
            personTable.Rows.Clear();
            personTable = Person.ViewAll();
            personGrid.ItemsSource = personTable.DefaultView;
        }

        private void ButtonView_Click(object sender, RoutedEventArgs e)
        {
        Fill();
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e)
        {
            Person.Update();
        }

        private void ButtonFind_Click(object sender, RoutedEventArgs e)
        {
            Person person= new Person();
            Window1 windowPerson=new Window1(person);
            if(windowPerson.ShowDialog()==false) return;
            string result=person.Find();
            if (result == "")
                MessageBox.Show("Записей не найдено");
            else
                MessageBox.Show(result);
        }

    }
}