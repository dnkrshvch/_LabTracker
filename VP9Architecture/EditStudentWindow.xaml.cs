using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using VT9Architecture.Command;

namespace VT9Architecture
{
    public partial class EditStudentWindow : Window
    {
        public EditStudentWindow()
        {
            InitializeComponent();
        }
        #region Properties
        public string StudentName
        {
            get { return (string)GetValue(StudentNameProperty); }
            set { SetValue(StudentNameProperty, value); }
        }
        public static readonly DependencyProperty StudentNameProperty =
                DependencyProperty.Register("StudentName", typeof(string),
                    typeof(EditStudentWindow), new PropertyMetadata(default(string)));
        public DateTime DateOfBirth
        {
            get { return (DateTime)GetValue(DateOfBirthProperty); }
            set { SetValue(DateOfBirthProperty, value); }
        }
        public static readonly DependencyProperty DateOfBirthProperty =
                DependencyProperty.Register("DateOfBirth", typeof(DateTime),
                    typeof(EditStudentWindow), new PropertyMetadata(default(DateTime)));
        public bool HasDiscount
        {
            get { return (bool)GetValue(HasDiscountProperty); }
            set { SetValue(HasDiscountProperty, value); }
        }
        public static readonly DependencyProperty HasDiscountProperty =
                DependencyProperty.Register("HasDiscount", typeof(bool),
                    typeof(EditStudentWindow), new PropertyMetadata(default(bool)));
        public string ImagePass
        {
            get { return (string)GetValue(ImagePassProperty); }
            set { SetValue(ImagePassProperty, value); }
        }
        public static readonly DependencyProperty ImagePassProperty =
                DependencyProperty.Register("HasDiscount", typeof(string),
                    typeof(EditStudentWindow), new PropertyMetadata(default(string)));
        #endregion
        private ICommand _selectedImageCommand;
        public ICommand SelectedImageCommand =>
            _selectedImageCommand
            ?? new RelayCommand(OnSelectImageExecuted);
        public void OnSelectImageExecuted(object param)
        {
            var dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
                ImagePass = dialog.FileName;
        }
        private ICommand _okCommand;
        public ICommand OkCommand =>
            _okCommand
            ?? new RelayCommand(OnOkExecuted);
        public void OnOkExecuted(object param)
        {
            this.DialogResult = true; 
            this.Close();
        }
    }
}
