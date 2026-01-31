using System;
using System.Windows;
using System.Windows.Input;
using CahierDeRecettes.Models;
using CahierDeRecettes.Services;

namespace CahierDeRecettes.ViewModels
{
    /// <summary>
    /// ViewModel for Add/Edit Recipe window
    /// Handles both adding new recipes and editing existing ones
    /// </summary>
    public class AddEditRecipeViewModel : ViewModelBase
    {
        private readonly RecipeService _recipeService;
        private readonly Recipe _originalRecipe;
        private bool _isEditMode;

        // Backing fields for properties
        private string _title;
        private string _ingredients;
        private string _imagePath;

        /// <summary>
        /// Recipe title
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        /// <summary>
        /// Recipe ingredients (multi-line)
        /// </summary>
        public string Ingredients
        {
            get { return _ingredients; }
            set { SetProperty(ref _ingredients, value); }
        }



        /// <summary>
        /// Path to recipe image (optional)
        /// </summary>
        public string ImagePath
        {
            get { return _imagePath; }
            set { SetProperty(ref _imagePath, value); }
        }

        /// <summary>
        /// Indicates if we're in edit mode (true) or add mode (false)
        /// </summary>
        public bool IsEditMode
        {
            get { return _isEditMode; }
            set { SetProperty(ref _isEditMode, value); }
        }

        /// <summary>
        /// Window title based on mode
        /// </summary>
        public string WindowTitle
        {
            get { return IsEditMode ? "Modifier la Recette" : "Ajouter une Recette"; }
        }

        /// <summary>
        /// Command to save the recipe
        /// </summary>
        public ICommand SaveCommand { get; private set; }

        /// <summary>
        /// Command to cancel
        /// </summary>
        public ICommand CancelCommand { get; private set; }

        /// <summary>
        /// Reference to the window (set by code-behind)
        /// </summary>
        public Window Window { get; set; }

        /// <summary>
        /// Constructor for Add mode (new recipe)
        /// </summary>
        public AddEditRecipeViewModel()
        {
            _recipeService = new RecipeService();
            _originalRecipe = null;
            _isEditMode = false;

            InitializeCommands();
            InitializeEmptyFields();
        }

        /// <summary>
        /// Constructor for Edit mode (existing recipe)
        /// </summary>
        public AddEditRecipeViewModel(Recipe recipe)
        {
            _recipeService = new RecipeService();
            _originalRecipe = recipe;
            _isEditMode = true;

            InitializeCommands();
            LoadRecipeData();
        }

        /// <summary>
        /// Initialize commands
        /// </summary>
        private void InitializeCommands()
        {
            SaveCommand = new RelayCommand(ExecuteSave);
            CancelCommand = new RelayCommand(ExecuteCancel);
        }

        /// <summary>
        /// Initialize fields for new recipe
        /// </summary>
        private void InitializeEmptyFields()
        {
            Title = string.Empty;
            Ingredients = string.Empty;
            ImagePath = string.Empty;
        }

        /// <summary>
        /// Load data from existing recipe
        /// </summary>
        private void LoadRecipeData()
        {
            if (_originalRecipe != null)
            {
                Title = _originalRecipe.Title;
                Ingredients = _originalRecipe.Ingredients;
                ImagePath = _originalRecipe.ImagePath ?? string.Empty;
            }
        }

        /// <summary>
        /// Validates the recipe data
        /// </summary>
        private bool ValidateRecipe()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                MessageBox.Show(
                    "Le titre de la recette est obligatoire.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return false;
            }

            if (string.IsNullOrWhiteSpace(Ingredients))
            {
                MessageBox.Show(
                    "Les ingrédients sont obligatoires.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return false;
            }

            return true;
        }

        /// <summary>
        /// Executes the Save command
        /// </summary>
        private void ExecuteSave(object parameter)
        {
            try
            {
                // Validate input
                if (!ValidateRecipe())
                {
                    return;
                }

                bool success = false;

                if (IsEditMode)
                {
                    // Update existing recipe
                    Recipe updatedRecipe = new Recipe();
                    updatedRecipe.Id = _originalRecipe.Id;
                    updatedRecipe.Title = Title;
                    updatedRecipe.Ingredients = Ingredients;
                    updatedRecipe.ImagePath = ImagePath;
                    updatedRecipe.CreatedAt = _originalRecipe.CreatedAt;

                    success = _recipeService.UpdateRecipe(updatedRecipe);
                }
                else
                {
                    // Add new recipe
                    Recipe newRecipe = new Recipe(Title, Ingredients, ImagePath);
                    success = _recipeService.AddRecipe(newRecipe);
                }

                if (success)
                {
                    MessageBox.Show(
                        IsEditMode ? "Recette modifiée avec succès!" : "Recette ajoutée avec succès!",
                        "Succès",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    // Close window with success result
                    if (Window != null)
                    {
                        Window.DialogResult = true;
                        Window.Close();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Erreur lors de l'enregistrement de la recette.",
                        "Erreur",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur: " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Executes the Cancel command
        /// </summary>
        private void ExecuteCancel(object parameter)
        {
            // Close window without saving
            if (Window != null)
            {
                Window.DialogResult = false;
                Window.Close();
            }
        }
    }
}
