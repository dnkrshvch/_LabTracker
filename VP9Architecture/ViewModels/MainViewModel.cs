using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using VT9Architecture.Command;
using VT9ArchitectureBusiness.Infastructure;
using VT9ArchitectureBusiness.Managers;
using VT9ArchitectureDomain.Entities;

namespace VT9Architecture.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        ManagerFactory factory;
        GroupManager groupManager;
        StudentManager studentManager;

        public ObservableCollection<Group> Groups { get; set; }

        public ObservableCollection<Student> Students { get; set; }

        private string title = "Groups Window";

        public string Title { get => title; set => title = value; }

        private Group _selectedGroup;

        public MainViewModel()
        {
            factory = new ManagerFactory("DefaultConnection");
            groupManager = factory.GetGroupManager();
            //Инициализация базы данных
            if (groupManager.Groups.Count() == 0)
                DbTestData.SetupData(groupManager);
            studentManager = factory.GetStudentManager();
            Groups = new ObservableCollection<Group>(groupManager.Groups);
            Students = new ObservableCollection<Student>();
            //Получение списка студентов для первой группы
            if (Groups.Count() > 0)
                OnGetStudentExecuted(Groups[0].GroupId);
        }

        public Group SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                Set(ref _selectedGroup, value);
            }
        }
        #region Commands

        private ICommand _getStudentsCommand;

        public ICommand GetStudentsCommand
            => _getStudentsCommand
            ??= new RelayCommand(OnGetStudentExecuted);

        private void OnGetStudentExecuted(object id)
        {
            Students.Clear();
            var students = groupManager.GetStudentsOfGroup((int)id);
            foreach (var student in students)
                Students.Add(student);
        }

        private ICommand _newStudentCommand;
        public ICommand NewStudentCommand =>
            _newStudentCommand ??= new RelayCommand(OnNewStudentExecuted);

        private void OnNewStudentExecuted(object id)
        {
            var dialog = new EditStudentWindow
            {
                DateOfBirth = DateTime.Now
            };
            if (dialog.ShowDialog() != true) return;
            var student = new Student
            {
                StudentName = dialog.StudentName,
                DateOfBirth = dialog.DateOfBirth
            };
            var fileName = Path.GetFileName(dialog.ImagePass);
            student.ImageFileName = fileName;
            groupManager.AddStudentToGroup(student,
                _selectedGroup.GroupId, dialog.HasDiscount);
            var target = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);
            File.Copy(dialog.ImagePass, target);
            Students.Add(student);
        }
        private Student _selectedStudent;
        public Student SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                Set(ref _selectedStudent, value);
            }
        }

        private ICommand _editStudentCommand;
        public ICommand EditStudentCommand =>
            _editStudentCommand ??
            new RelayCommand(EditSudentCanExecute, OnEditStudentExecuted);
        //проверка возможности редактирования
        private bool EditSudentCanExecute(object p) =>
            _selectedStudent != null;
        private void OnEditStudentExecuted(object id)
        {
            var dialog = new EditStudentWindow
            {
                StudentName = _selectedStudent.StudentName,
                DateOfBirth = _selectedStudent.DateOfBirth,
                ImagePass = _selectedStudent.ImageFileName,
                HasDiscount = _selectedGroup.BasePrice > _selectedStudent.IndividualPrice
            };
            if (dialog.ShowDialog() != true) return;
            //Путь к папке Images
            var imageFolderPass = Path.Combine(Directory.GetCurrentDirectory(), "Images");
            //если выбрано новое изображение
            if (!_selectedStudent.ImageFileName.Equals(dialog.ImagePass))
            {
                //удалить старое фото
                File.Delete(Path.Combine(imageFolderPass, _selectedStudent.ImageFileName));
                //получить имя нового файла изображения
                var newImage = Path.GetFileName(dialog.ImagePass);
                //скопировать новый файл в папку Images
                File.Copy(dialog.ImagePass, Path.Combine(imageFolderPass, newImage));
                _selectedStudent.ImageFileName = newImage;
            }
            //вычисление индивидуальной стоимости обучения
            _selectedStudent.IndividualPrice = dialog.HasDiscount
                ? _selectedGroup.BasePrice * 0.8m
                : _selectedGroup.BasePrice;
            _selectedStudent.StudentName= dialog.StudentName;
            _selectedStudent.DateOfBirth = dialog.DateOfBirth;
            studentManager.UpdateStudent(_selectedStudent);
            //обновить список студентов
            OnGetStudentExecuted(_selectedGroup.GroupId);
        }

        #endregion
    }
}
