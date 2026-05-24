using System;
using System.Windows.Input;

namespace _LabTracker.ViewModel
{
    /// <summary>
    /// Реализация команды для паттерна MVVM. 
    /// Позволяет связать действие интерфейса (например, нажатие кнопки) с методом во ViewModel.
    /// </summary>
    public class RelayCommand : ICommand 
    {
        /// <summary>
        /// Делегат, содержащий метод, который будет выполняться при вызове команды.
        /// </summary>
        private readonly Action<object> _execute;
        /// <summary>
        /// Делегат, определяющий, можно ли выполнить команду в текущий момент.
        /// Если не задан, команда считается всегда доступной.
        /// </summary>
        private readonly Func<object, bool> _canExecute;

        /// <summary>
        /// Создаёт новую команду.
        /// </summary>
        /// <param name="execute">Метод, который будет вызван при выполнении команды.</param>
        /// <param name="canExecute">Метод, определяющий, можно ли выполнить команду. Если параметр не передан, команда всегда доступна.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если не передан метод выполнения команды.</exception>
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Определяет, может ли команда быть выполнена.
        /// Используется системой привязки WPF для автоматического включения или отключения элементов интерфейса (например, кнопок).
        /// </summary>
        /// <param name="parameter">Параметр команды.</param>
        /// <returns>True, если команда может быть выполнена.</returns>
        public bool CanExecute(object parameter) 
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        /// <summary>
        /// Выполняет команду.
        /// </summary>
        /// <param name="parameter">Параметр команды.</param>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        /// <summary>
        /// Событие, уведомляющее систему WPF о том, что необходимо заново проверить возможность выполнения команды.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}