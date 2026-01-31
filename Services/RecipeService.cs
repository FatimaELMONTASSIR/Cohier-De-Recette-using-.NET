using System;
using System.Collections.Generic;
using CahierDeRecettes.Models;
using CahierDeRecettes.Repository;

namespace CahierDeRecettes.Services
{
    /// <summary>
    /// Service layer for Recipe business logic
    /// Provides validation and orchestrates repository operations
    /// </summary>
    public class RecipeService
    {
        private readonly IRecipeRepository _recipeRepository;

        /// <summary>
        /// Constructor - initializes repository
        /// </summary>
        public RecipeService()
        {
            _recipeRepository = new RecipeRepository();
        }

        /// <summary>
        /// Gets all recipes from the database
        /// </summary>
        public List<Recipe> GetAllRecipes()
        {
            return _recipeRepository.GetAllRecipes();
        }

        /// <summary>
        /// Gets a specific recipe by ID
        /// </summary>
        public Recipe GetRecipeById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Recipe ID must be greater than 0");
            }

            return _recipeRepository.GetRecipeById(id);
        }

        /// <summary>
        /// Adds a new recipe with validation
        /// </summary>
        public bool AddRecipe(Recipe recipe)
        {
            // Validate recipe data
            if (recipe == null)
            {
                throw new ArgumentNullException("Recipe cannot be null");
            }

            if (string.IsNullOrWhiteSpace(recipe.Title))
            {
                throw new ArgumentException("Recipe title is required");
            }

            if (string.IsNullOrWhiteSpace(recipe.Ingredients))
            {
                throw new ArgumentException("Recipe ingredients are required");
            }

            // Set creation timestamp
            recipe.CreatedAt = DateTime.Now;

            // Add to database
            return _recipeRepository.AddRecipe(recipe);
        }

        /// <summary>
        /// Updates an existing recipe with validation
        /// </summary>
        public bool UpdateRecipe(Recipe recipe)
        {
            // Validate recipe data
            if (recipe == null)
            {
                throw new ArgumentNullException("Recipe cannot be null");
            }

            if (recipe.Id <= 0)
            {
                throw new ArgumentException("Recipe ID must be greater than 0");
            }

            if (string.IsNullOrWhiteSpace(recipe.Title))
            {
                throw new ArgumentException("Recipe title is required");
            }

            if (string.IsNullOrWhiteSpace(recipe.Ingredients))
            {
                throw new ArgumentException("Recipe ingredients are required");
            }

            // Update in database
            return _recipeRepository.UpdateRecipe(recipe);
        }

        /// <summary>
        /// Deletes a recipe by ID
        /// </summary>
        public bool DeleteRecipe(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Recipe ID must be greater than 0");
            }

            return _recipeRepository.DeleteRecipe(id);
        }
    }
}
