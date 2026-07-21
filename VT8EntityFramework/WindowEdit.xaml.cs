using VT8EnitityFramework.Models;
using System.Windows;

namespace VT8EnitityFramework
{
    public partial class WindowEdit : Window
    {
        public Student EditedStudent { get; private set; }
        public WindowEdit(Student student)
        {
            InitializeComponent();
            EditedStudent = (Student)student.Clone();
            grid.DataContext=student;
        }

        private void ButtonOK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
