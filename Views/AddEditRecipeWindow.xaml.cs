using System.Windows;
using CahierDeRecettes.Models;
using CahierDeRecettes.ViewModels;

namespace CahierDeRecettes.Views
{
    /// <summary>
    /// Window for adding or editing a recipe
    /// Supports both Add mode (null recipe) and Edit mode (existing recipe)
    /// </summary>
    public partial class AddEditRecipeWindow : Window
    {
        /// <summary>
        /// Constructor for Add mode (new recipe)
        /// </summary>
        public AddEditRecipeWindow() : this(null)
        {
        }

        /// <summary>
        /// Constructor for Edit mode (existing recipe) or Add mode (null recipe)
        /// </summary>
        /// <param name="recipe">Recipe to edit, or null for new recipe</param>
        public AddEditRecipeWindow(Recipe recipe)
        {
            InitializeComponent();

            // Create ViewModel based on mode
            AddEditRecipeViewModel viewModel;
            
            if (recipe == null)
            {
                // Add mode - create new recipe
                viewModel = new AddEditRecipeViewModel();
            }
            else
            {
                // Edit mode - edit existing recipe
                viewModel = new AddEditRecipeViewModel(recipe);
            }

            // Set the window reference in ViewModel so it can close the window
            viewModel.Window = this;

            // Set DataContext for data binding
            DataContext = viewModel;
        }
    }
}
