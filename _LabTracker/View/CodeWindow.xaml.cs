using _LabTracker.Services;
using _LabTracker.ViewModel;
using System.Windows;

namespace _LabTracker.View
{
    /// <summary>
    /// Создаёт соответствующую ViewModel и передаёт ей номер задания.
    /// </summary>
    public partial class CodeWindow : Window
    {
        /// <summary>
        /// Инициализирует окно просмотра кода.
        /// </summary>
        /// <param name="taskNumber">Номер задания, код которого необходимо отобразить.</param>
        public CodeWindow(string taskNumber)
        {
            InitializeComponent();
            IWindowService windowService = new WindowService();
            DataContext = new CodeViewModel(taskNumber, windowService);
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
