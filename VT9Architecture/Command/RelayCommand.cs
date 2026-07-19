using System.Windows.Input;

namespace VT9Architecture.Command
{
    public class RelayCommand : ICommand
    {
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        private Func<object, bool> canExecute;
        private Action<object> executeMethod;

        public RelayCommand(Func<object, bool> canExecute, Action<object> executeMethod)
        {
            this.canExecute = canExecute;
            this.executeMethod = executeMethod;
        }

        public RelayCommand(Action<object> executeMethod)
        {
            this.executeMethod = executeMethod;
        }

        public bool CanExecute(object parameter)
        {
            return canExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object parameter)
        {
            executeMethod(parameter);
        }
    }
}
