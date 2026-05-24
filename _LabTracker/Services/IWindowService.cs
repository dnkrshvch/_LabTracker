using System.Windows;

namespace _LabTracker.Services
{
    /// <summary>
    /// Интерфейс сервиса управления окнами приложения. 
    /// Определяет методы для открытия диалоговых окон, отображения сообщений, перехода к лекциям и коду, а также управления жизненным циклом приложения.
    /// </summary>
    public interface IWindowService
    {
        /// <summary>
        /// Открывает окно как модальный диалог, центрируя его относительно главного окна приложения.
        /// </summary>
        /// <param name="window">Окно, которое необходимо показать.</param>
        void OpenCenteredDialog(Window window);

        /// <summary>
        ///  Открывает окно с кодом для указанного задания.
        /// </summary>
        /// <param name="taskNumber">Номер задания.</param>
        void ShowCode(string taskNumber);

        /// <summary>
        /// Открывает окно лекции по указанному номеру.
        /// </summary>
        /// <param name="lectureNumber">Номер лекции.</param>
        void ShowLecture(string lectureNumber);

        /// <summary>
        /// Показывает окно сообщения с переданным текстом.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);

        /// <summary>
        /// Завершает работу приложения.
        /// </summary>
        void ExitApplication();

        /// <summary>
        /// Закрывает текущее активное окно приложения.
        /// </summary>
        void CloseWindow();
    }
}
