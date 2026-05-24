using _LabTracker.View;
using _LabTracker.ViewModel;
using System.Windows;

namespace _LabTracker.Services
{
    /// Сервис для управления окнами приложения.
    /// Отвечает за открытие диалоговых окон, показ сообщений,
    /// навигацию к лекциям и коду, а также завершение работы приложения.
    public class WindowService : IWindowService
    {
        /// Открывает окно как модальный диалог, центрируя его относительно главного окна приложения.
        /// Экземпляр окна, которое нужно показать.
        public void OpenCenteredDialog(Window window)
        {
            window.Owner = Application.Current.MainWindow; // привязываемся к гл. окну
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            window.ShowDialog(); // показываем окно
        }
        /// <summary>
        /// Открывает окно с кодом для указанного номера задания.
        /// </summary>
        /// <param name="taskNumber">Номер задания, код которого нужно показать.</param>
        public void ShowCode(string taskNumber)
        {
            var codewindow = new CodeWindow(taskNumber);
            OpenCenteredDialog(codewindow);
        }
        /// <summary>
        /// Показывает окно сообщения с указанным текстом.
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        public void ShowMessage(string message)
        {
            var window = new MessageView(message);
            OpenCenteredDialog(window);
        }
        /// <summary>
        /// Открывает окно лекции по указанному номеру.
        /// </summary>
        /// <param name="lectureNumber">Номер лекции.</param>
        public void ShowLecture(string lectureNumber)
        {
            if (LectureViewModel.FindPdf(lectureNumber) == null)
            {
                ShowMessage($"PDF для лекции {lectureNumber} не найден");
                return;
            }
            var lectureWindow = new LectureWindow(lectureNumber, this);
            OpenCenteredDialog(lectureWindow);
        }

        /// <summary>
        /// Завершает работу приложения.
        /// </summary>
        public void ExitApplication()
        {
            Application.Current?.Shutdown();
        }
        /// <summary>
        /// Закрывает текущее активное окно приложения.
        /// </summary>
        public void CloseWindow()
        {
            var activeWindow = Application.Current.Windows
                .OfType<Window>()
                .SingleOrDefault(w => w.IsActive);
            if (activeWindow != null)
            {
                activeWindow.Close();
            }
        }
    }
}