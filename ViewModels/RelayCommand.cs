using System;
using System.Windows.Input;

namespace CahierDeRecettes.ViewModels
{
    /// <summary>
    /// Implementation of ICommand for button bindings in MVVM
    /// Allows binding button clicks to ViewModel methods
    /// C# 7.3 compatible implementation
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        /// <summary>
        /// Event raised when CanExecute status changes
        /// Required by ICommand interface
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Constructor for command with execute action only
        /// </summary>
        /// <param name="execute">Action to execute when command is invoked</param>
        public RelayCommand(Action<object> execute) : this(execute, null)
        {
        }

        /// <summary>
        /// Constructor for command with execute and canExecute
        /// </summary>
        /// <param name="execute">Action to execute when command is invoked</param>
        /// <param name="canExecute">Function to determine if command can execute</param>
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute)
        {
            if (execute == null)
            {
                throw new ArgumentNullException("execute");
            }

            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// Determines whether the command can execute
        /// </summary>
        /// <param name="parameter">Command parameter</param>
        /// <returns>True if command can execute, false otherwise</returns>
        public bool CanExecute(object parameter)
        {
            // If no canExecute function provided, always return true
            if (_canExecute == null)
            {
                return true;
            }

            return _canExecute(parameter);
        }

        /// <summary>
        /// Executes the command
        /// </summary>
        /// <param name="parameter">Command parameter</param>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }
}
