using System;

namespace CahierDeRecettes.Models
{
    /// <summary>
    /// Recipe model class representing a recipe entity from the database
    /// This is a simple POCO (Plain Old CLR Object) with properties
    /// matching the database table columns
    /// </summary>
    public class Recipe
    {
        // Private backing fields (C# 7.3 compatible approach)
        private int _id;
        private string _title;
        private string _ingredients;
        private string _imagePath;
        private DateTime _createdAt;

        /// <summary>
        /// Unique identifier for the recipe (Primary Key)
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Recipe title/name
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        /// <summary>
        /// List of ingredients (stored as multi-line text)
        /// </summary>
        public string Ingredients
        {
            get { return _ingredients; }
            set { _ingredients = value; }
        }



        /// <summary>
        /// Optional path to recipe image file
        /// </summary>
        public string ImagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; }
        }

        /// <summary>
        /// Timestamp when the recipe was created
        /// </summary>
        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Recipe()
        {
            // Initialize with default values
            _id = 0;
            _title = string.Empty;
            _ingredients = string.Empty;
            _imagePath = string.Empty;
            _createdAt = DateTime.Now;
        }

        /// <summary>
        /// Parameterized constructor for creating a new recipe
        /// </summary>
        public Recipe(string title, string ingredients, string imagePath)
        {
            _id = 0; // Will be set by database auto-increment
            _title = title;
            _ingredients = ingredients;
            _imagePath = imagePath;
            _createdAt = DateTime.Now;
        }
    }
}
