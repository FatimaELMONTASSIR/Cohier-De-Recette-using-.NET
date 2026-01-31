using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CahierDeRecettes.Models;
using CahierDeRecettes.Services;

namespace CahierDeRecettes.ViewModels
{
    /// <summary>
    /// ViewModel for the main window
    /// Manages the recipe list and user interactions
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly RecipeService _recipeService;
        private ObservableCollection<Recipe> _recipes;
        private Recipe _selectedRecipe;

        /// <summary>
        /// Collection of all recipes (bound to DataGrid)
        /// ObservableCollection automatically notifies UI of changes
        /// </summary>
        public ObservableCollection<Recipe> Recipes
        {
            get { return _recipes; }
            set { SetProperty(ref _recipes, value); }
        }

        /// <summary>
        /// Currently selected recipe in the DataGrid
        /// </summary>
        public Recipe SelectedRecipe
        {
            get { return _selectedRecipe; }
            set { SetProperty(ref _selectedRecipe, value); }
        }

        /// <summary>
        /// Command to add a new recipe
        /// </summary>
        public ICommand AddRecipeCommand { get; private set; }

        /// <summary>
        /// Command to edit the selected recipe
        /// </summary>
        public ICommand EditRecipeCommand { get; private set; }

        /// <summary>
        /// Command to delete the selected recipe
        /// </summary>
        public ICommand DeleteRecipeCommand { get; private set; }

        /// <summary>
        /// Command to view recipe details
        /// </summary>
        public ICommand ViewDetailsCommand { get; private set; }

        /// <summary>
        /// Command to refresh the recipe list
        /// </summary>
        public ICommand RefreshCommand { get; private set; }

        /// <summary>
        /// Constructor - initializes service and commands
        /// </summary>
        public MainViewModel()
        {
            _recipeService = new RecipeService();
            _recipes = new ObservableCollection<Recipe>();

            // Initialize commands
            AddRecipeCommand = new RelayCommand(ExecuteAddRecipe);
            EditRecipeCommand = new RelayCommand(ExecuteEditRecipe, CanExecuteEditRecipe);
            DeleteRecipeCommand = new RelayCommand(ExecuteDeleteRecipe, CanExecuteDeleteRecipe);
            ViewDetailsCommand = new RelayCommand(ExecuteViewDetails, CanExecuteViewDetails);
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            // Load recipes on startup
            LoadRecipes();
        }

        /// <summary>
        /// Loads all recipes from the database
        /// </summary>
        public void LoadRecipes()
        {
            try
            {
                Recipes.Clear();
                
                var recipes = _recipeService.GetAllRecipes();
                
                foreach (Recipe recipe in recipes)
                {
                    Recipes.Add(recipe);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des recettes: " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Executes the Add Recipe command
        /// </summary>
        private void ExecuteAddRecipe(object parameter)
        {
            try
            {
                // Create and show the Add/Edit window in Add mode
                Views.AddEditRecipeWindow window = new Views.AddEditRecipeWindow(null);
                
                bool? result = window.ShowDialog();
                
                // If user saved the recipe, refresh the list
                if (result == true)
                {
                    LoadRecipes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout de la recette: " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Executes the Edit Recipe command
        /// </summary>
        private void ExecuteEditRecipe(object parameter)
        {
            try
            {
                // Create and show the Add/Edit window in Edit mode
                Views.AddEditRecipeWindow window = new Views.AddEditRecipeWindow(SelectedRecipe);
                
                bool? result = window.ShowDialog();
                
                // If user saved changes, refresh the list
                if (result == true)
                {
                    LoadRecipes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la modification de la recette: " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Determines if Edit command can execute
        /// </summary>
        private bool CanExecuteEditRecipe(object parameter)
        {
            return SelectedRecipe != null;
        }

        /// <summary>
        /// Executes the Delete Recipe command
        /// </summary>
        private void ExecuteDeleteRecipe(object parameter)
        {
            try
            {
                // Confirm deletion
                MessageBoxResult result = MessageBox.Show(
                    "Êtes-vous sûr de vouloir supprimer la recette \"" + SelectedRecipe.Title + "\" ?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    bool success = _recipeService.DeleteRecipe(SelectedRecipe.Id);
                    
                    if (success)
                    {
                        MessageBox.Show(
                            "Recette supprimée avec succès!",
                            "Succès",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );
                        
                        LoadRecipes();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Erreur lors de la suppression de la recette.",
                            "Erreur",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression: " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Determines if Delete command can execute
        /// </summary>
        private bool CanExecuteDeleteRecipe(object parameter)
        {
            return SelectedRecipe != null;
        }

        /// <summary>
        /// Executes the View Details command
        /// </summary>
        private void ExecuteViewDetails(object parameter)
        {
            try
            {
                Views.RecipeDetailsWindow window = new Views.RecipeDetailsWindow(SelectedRecipe);
                window.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'affichage des détails: " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Determines if View Details command can execute
        /// </summary>
        private bool CanExecuteViewDetails(object parameter)
        {
            return SelectedRecipe != null;
        }

        /// <summary>
        /// Executes the Refresh command
        /// </summary>
        private void ExecuteRefresh(object parameter)
        {
            LoadRecipes();
        }
    }
}
