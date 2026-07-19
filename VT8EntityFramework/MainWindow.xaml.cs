using VT8EnitityFramework.Models;
using System.Data.Entity;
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

namespace VT8EnitityFramework
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        EntityContext context;
        public MainWindow()
        {
            InitializeComponent();
            context=new EntityContext();
            context.Students.Load();
            dGrid.ItemsSource = context.Students.Local.ToBindingList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            Student student = new Student();
            WindowEdit windowEdit = new WindowEdit(student);
            if(windowEdit.ShowDialog()==false)return;
            context.Students.Add(student);
            context.SaveChanges();
            windowEdit.Close();
                
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены?", "Удаление записей", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (dGrid.SelectedItems.Count == 0) return;

                for (int i = dGrid.SelectedItems.Count - 1; i >= 0; i--)
                {
                    Student student = dGrid.SelectedItems[i] as Student;
                    if (student != null)
                    {
                        context.Students.Remove(student);
                    }
                }
                context.SaveChanges();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dGrid.SelectedItems.Count != 1)
            {
                MessageBox.Show("Выберите одного студента");
                return;
            }
            Student student = dGrid.SelectedItems as Student;
            WindowEdit windowEdit = new WindowEdit(student);
            if (windowEdit.ShowDialog() == false) return;
            var updatedStudent = windowEdit.EditedStudent;
            updatedStudent.Clone(ref student);
            context.Entry(student).State= EntityState.Modified;

            context.SaveChanges();

            dGrid.Items.Refresh();
            windowEdit.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            context.Dispose();
        }

        private void dGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = e.Row.GetIndex() + 1;
        }
    }
}