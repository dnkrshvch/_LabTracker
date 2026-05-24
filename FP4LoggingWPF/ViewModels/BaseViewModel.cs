using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace FP4LoggingWPF.ViewModels
{
    // базовый класс для всех ViewModel, реализует INotifyPropertyChanged (основа MVVM)
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // метод уведомления UI о том, что свойство изменилось
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // позволяет привязывать кнопки к методам
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute; // что выполнять
        private readonly Func<object, bool> _canExecute; // можно ли выполнять

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // проверка доступности команды
        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        // выполнение команды
        public void Execute(object parameter) => _execute(parameter);

        // событие для обновления состояния кнопок
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}