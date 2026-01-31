using System.Collections.Generic;
using CahierDeRecettes.Models;

namespace CahierDeRecettes.Repository
{
    /// <summary>
    /// Repository interface defining CRUD operations for Recipe entities
    /// This follows the Repository Pattern for data access abstraction
    /// </summary>
    public interface IRecipeRepository
    {
        /// <summary>
        /// Retrieves all recipes from the database
        /// </summary>
        /// <returns>List of all recipes</returns>
        List<Recipe> GetAllRecipes();

        /// <summary>
        /// Retrieves a single recipe by its ID
        /// </summary>
        /// <param name="id">Recipe ID</param>
        /// <returns>Recipe object if found, null otherwise</returns>
        Recipe GetRecipeById(int id);

        /// <summary>
        /// Adds a new recipe to the database
        /// </summary>
        /// <param name="recipe">Recipe object to add</param>
        /// <returns>True if successful, false otherwise</returns>
        bool AddRecipe(Recipe recipe);

        /// <summary>
        /// Updates an existing recipe in the database
        /// </summary>
        /// <param name="recipe">Recipe object with updated data</param>
        /// <returns>True if successful, false otherwise</returns>
        bool UpdateRecipe(Recipe recipe);

        /// <summary>
        /// Deletes a recipe from the database
        /// </summary>
        /// <param name="id">ID of recipe to delete</param>
        /// <returns>True if successful, false otherwise</returns>
        bool DeleteRecipe(int id);
    }
}
