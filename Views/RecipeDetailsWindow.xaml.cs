using System.Windows;
using CahierDeRecettes.Models;
using CahierDeRecettes.ViewModels;

namespace CahierDeRecettes.Views
{
    /// <summary>
    /// Window for displaying recipe details in read-only mode
    /// </summary>
    public partial class RecipeDetailsWindow : Window
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="recipe">Recipe to display</param>
        public RecipeDetailsWindow(Recipe recipe)
        {
            InitializeComponent();

            // Create ViewModel with the recipe
            RecipeDetailsViewModel viewModel = new RecipeDetailsViewModel(recipe);

            // Set window reference so ViewModel can close the window
            viewModel.Window = this;

            // Set DataContext for data binding
            DataContext = viewModel;
        }
    }
}
