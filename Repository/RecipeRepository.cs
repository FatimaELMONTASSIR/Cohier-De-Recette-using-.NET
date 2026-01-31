using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CahierDeRecettes.Models;
using CahierDeRecettes.Services;

namespace CahierDeRecettes.Repository
{
    /// <summary>
    /// Repository implementation for Recipe CRUD operations
    /// Handles all database interactions using MySql.Data
    /// </summary>
    public class RecipeRepository : IRecipeRepository
    {
        private readonly DatabaseConnection _databaseConnection;

        /// <summary>
        /// Constructor - initializes database connection
        /// </summary>
        public RecipeRepository()
        {
            _databaseConnection = new DatabaseConnection();
        }

        /// <summary>
        /// Retrieves all recipes from the database
        /// </summary>
        public List<Recipe> GetAllRecipes()
        {
            List<Recipe> recipes = new List<Recipe>();

            try
            {
                using (MySqlConnection connection = _databaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT id, title, ingredients, imagePath, created_at FROM recipe ORDER BY created_at DESC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Recipe recipe = new Recipe();
                                recipe.Id = reader.GetInt32("id");
                                recipe.Title = reader.GetString("title");
                                recipe.Ingredients = reader.GetString("ingredients");
                                
                                recipe.ImagePath = reader.IsDBNull(reader.GetOrdinal("imagePath")) 
                                    ? string.Empty 
                                    : reader.GetString("imagePath");
                                
                                recipe.CreatedAt = reader.GetDateTime("created_at");

                                recipes.Add(recipe);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving recipes: " + ex.Message);
                // Return empty list on error
            }

            return recipes;
        }

        /// <summary>
        /// Retrieves a single recipe by ID
        /// </summary>
        public Recipe GetRecipeById(int id)
        {
            Recipe recipe = null;

            try
            {
                using (MySqlConnection connection = _databaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT id, title, ingredients, imagePath, created_at FROM recipe WHERE id = @id";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Use parameterized query to prevent SQL injection
                        command.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                recipe = new Recipe();
                                recipe.Id = reader.GetInt32("id");
                                recipe.Title = reader.GetString("title");
                                recipe.Ingredients = reader.GetString("ingredients");
                                
                                recipe.ImagePath = reader.IsDBNull(reader.GetOrdinal("imagePath")) 
                                    ? string.Empty 
                                    : reader.GetString("imagePath");
                                
                                recipe.CreatedAt = reader.GetDateTime("created_at");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving recipe by ID: " + ex.Message);
            }

            return recipe;
        }

        /// <summary>
        /// Adds a new recipe to the database
        /// </summary>
        public bool AddRecipe(Recipe recipe)
        {
            try
            {
                using (MySqlConnection connection = _databaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO recipe (title, ingredients, imagePath, created_at) 
                                   VALUES (@title, @ingredients, @imagePath, @createdAt)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@title", recipe.Title);
                        command.Parameters.AddWithValue("@ingredients", recipe.Ingredients);
                        
                        // Handle NULL for imagePath if empty
                        if (string.IsNullOrEmpty(recipe.ImagePath))
                        {
                            command.Parameters.AddWithValue("@imagePath", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@imagePath", recipe.ImagePath);
                        }
                        
                        command.Parameters.AddWithValue("@createdAt", recipe.CreatedAt);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding recipe: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Updates an existing recipe in the database
        /// </summary>
        public bool UpdateRecipe(Recipe recipe)
        {
            try
            {
                using (MySqlConnection connection = _databaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE recipe 
                                   SET title = @title, 
                                       ingredients = @ingredients, 
                                       imagePath = @imagePath 
                                   WHERE id = @id";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", recipe.Id);
                        command.Parameters.AddWithValue("@title", recipe.Title);
                        command.Parameters.AddWithValue("@ingredients", recipe.Ingredients);
                        
                        // Handle NULL for imagePath if empty
                        if (string.IsNullOrEmpty(recipe.ImagePath))
                        {
                            command.Parameters.AddWithValue("@imagePath", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@imagePath", recipe.ImagePath);
                        }

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating recipe: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Deletes a recipe from the database
        /// </summary>
        public bool DeleteRecipe(int id)
        {
            try
            {
                using (MySqlConnection connection = _databaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM recipe WHERE id = @id";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting recipe: " + ex.Message);
                return false;
            }
        }
    }
}
