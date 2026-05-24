using _LabTracker.Services;
using _LabTracker.ViewModel;
using System.Windows;

namespace _LabTracker
{
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Создаёт и настраивает главное окно приложения.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            IWindowService windowService = new WindowService(); // создаем сервис
            DataContext = new MainViewModel(windowService);
        }
    }

}