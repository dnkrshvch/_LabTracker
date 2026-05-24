using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _LabTracker.ViewModel
{
    /// <summary>
    /// Базовый класс для всех ViewModel в приложении.
    /// Реализует интерфейс INotifyPropertyChanged и обеспечивает уведомление интерфейса (UI) об изменении свойств.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, которое вызывается при изменении значения свойства.
        /// Используется механизмом привязки данных (Data Binding) WPF для автоматического обновления интерфейса.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged; // изменение данных

        /// <summary>
        /// Вызывает событие PropertyChanged для уведомления интерфейса о том, что значение свойства было изменено.
        /// </summary>
        /// <param name="propertyName">Имя свойства. Если параметр не указан, оно автоматически подставляется компилятором через атрибут CallerMemberName.</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) // CallerMemberName — подстановка имени свойства.
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName)); // при изменении, перерисовывает
        }
    }
}