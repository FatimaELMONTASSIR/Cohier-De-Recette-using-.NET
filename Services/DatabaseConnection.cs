using System;
using MySql.Data.MySqlClient;

namespace CahierDeRecettes.Services
{
    /// <summary>
    /// Database connection service for MySQL
    /// Manages connection string and provides connection instances
    /// </summary>
    public class DatabaseConnection
    {
        // Connection string for MySQL database via XAMPP
        // Default XAMPP configuration: localhost, port 3306, root user, no password
        private readonly string _connectionString;

        /// <summary>
        /// Constructor initializes the connection string
        /// </summary>
        public DatabaseConnection()
        {
            // Build connection string for XAMPP MySQL
            // Server: localhost (XAMPP default)
            // Database: recettes (created by our SQL script)
            // User: root (XAMPP default)
            // Password: empty (XAMPP default)
            // Port: 3306 (MySQL default)
            _connectionString = "Server=localhost;Database=recettes;User=root;Password=;Port=3306;";
        }

        /// <summary>
        /// Creates and returns a new MySQL connection
        /// The caller is responsible for opening and closing the connection
        /// </summary>
        /// <returns>A new MySqlConnection instance</returns>
        public MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(_connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                // Log the error (in a real application, use a logging framework)
                Console.WriteLine("Error creating database connection: " + ex.Message);
                throw; // Re-throw to let caller handle the error
            }
        }

        /// <summary>
        /// Tests if the database connection is working
        /// Useful for verifying XAMPP MySQL is running
        /// </summary>
        /// <returns>True if connection successful, false otherwise</returns>
        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    // If we reach here, connection is successful
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database connection test failed: " + ex.Message);
                Console.WriteLine("Please ensure XAMPP MySQL service is running.");
                return false;
            }
        }
    }
}
