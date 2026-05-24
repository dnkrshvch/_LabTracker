using _LabTracker.Services;
using _LabTracker.ViewModel;
using System.Windows;

namespace _LabTracker.View
{
    public partial class LectureWindow : Window
    {
        /// <summary>
        /// Инициализирует окно лекции и создаёт соответствующую ViewModel
        /// </summary>
        /// <param name="lectureNumber">Номер лекции, для которой необходимо загрузить PDF-файл.</param>
        /// <param name="windowService">Сервис управления окнами приложения.</param>
        public LectureWindow(string lectureNumber, IWindowService windowService)
        {
            InitializeComponent();
            DataContext = new LectureViewModel(lectureNumber, windowService);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}