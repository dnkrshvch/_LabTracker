using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VT7DataBases
{
    public partial class MainWindow : Window
    {
        Person person;
        ObservableCollection<Person> collection = new ObservableCollection<Person>();
        public MainWindow()
        {
            InitializeComponent();
            person = new Person();
            stackpanelPerson.DataContext = person;
            listBox.DataContext = collection;
        }
        void FillData()
        {
            collection.Clear();
            foreach (var p in Person.getALLPersons())
            {
                collection.Add(p);
            }
        }

        private void buttonView_Click(object sender, RoutedEventArgs e)
        {
            FillData();
        }

        private void buttonInsert_Click(object sender, RoutedEventArgs e)
        {

            person.Insert();
            FillData();
        }

        private void buttonFind_Click(object sender, RoutedEventArgs e)
        {
            Person person1 = Person.Find(textBoxName.Text);
            if (person1 == null)
                MessageBox.Show("Запись не найдена");
            else
                MessageBox.Show(person1.ToString());
        }

        private void buttonChange_Click(object sender, RoutedEventArgs e)
        {
            if (listBox.SelectedIndex == -1)
                return;
            person.Id = ((Person)listBox.SelectedItem).Id;
            if (textBoxName.Text.Length > 0)
                person.Name = textBoxName.Text;
            else
                person.Name =((Person)listBox.SelectedItem).Name;
            person.Update();
            FillData();
        }

        private void buttonDelete_Click(object sender, RoutedEventArgs e)
        {
            if (listBox.SelectedIndex == -1)
                return;

            
            Person.Delete(((Person)listBox.SelectedItem).Id);
            FillData();
            
        
        }
    }
}