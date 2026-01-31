using System;
using System.Windows;
using System.Windows.Input;
using CahierDeRecettes.Models;

namespace CahierDeRecettes.ViewModels
{
    /// <summary>
    /// ViewModel for Recipe Details window
    /// Displays read-only recipe information
    /// </summary>
    public class RecipeDetailsViewModel : ViewModelBase
    {
        private Recipe _recipe;

        /// <summary>
        /// The recipe to display
        /// </summary>
        public Recipe Recipe
        {
            get { return _recipe; }
            set { SetProperty(ref _recipe, value); }
        }

        /// <summary>
        /// Command to close the window
        /// </summary>
        public ICommand CloseCommand { get; private set; }

        /// <summary>
        /// Reference to the window (set by code-behind)
        /// </summary>
        public Window Window { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public RecipeDetailsViewModel(Recipe recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException("recipe");
            }

            Recipe = recipe;
            CloseCommand = new RelayCommand(ExecuteClose);
        }

        /// <summary>
        /// Executes the Close command
        /// </summary>
        private void ExecuteClose(object parameter)
        {
            if (Window != null)
            {
                Window.Close();
            }
        }
    }
}
