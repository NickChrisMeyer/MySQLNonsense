using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace MySQLNonsense
{
    public class DatabaseService
    {
        // UPDATE THESE DETAILS TO MATCH YOUR MYSQL SETUP
        // Server=localhost; Database=task_db; Uid=root; Pwd=yourpassword;
        private readonly string _connectionString = "Server=localhost;Uid=root;Pwd=password;Database=task_db;";

        public DatabaseService()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Tasks (
                        Id INT AUTO_INCREMENT PRIMARY KEY,
                        Title VARCHAR(255) NOT NULL,
                        Description TEXT,
                        ReminderDate DATETIME
                    );";

                using var command = new MySqlCommand(createTableQuery, connection);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // In a real app, use logging. For students, Console or MessageBox is fine for debugging.
                Console.WriteLine($"Error initializing database: {ex.Message}");
            }
        }

        public List<TaskItem> GetAllTasks()
        {
            var tasks = new List<TaskItem>();
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "SELECT * FROM Tasks";
                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new TaskItem
                    {
                        Id = reader.GetInt32("Id"),
                        Title = reader.GetString("Title"),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString("Description"),
                        ReminderDate = reader.GetDateTime("ReminderDate")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching tasks: {ex.Message}");
            }
            return tasks;
        }

        public void AddTask(TaskItem task)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "INSERT INTO Tasks (Title, Description, ReminderDate) " +
                                "VALUES (@title, @description, @date)";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@title", task.Title);
                command.Parameters.AddWithValue("@description", task.Description);
                command.Parameters.AddWithValue("@date", task.ReminderDate);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding task: {ex.Message}");
            }
        }

        public void DeleteTask(int id)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "DELETE FROM Tasks WHERE Id = @id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting task: {ex.Message}");
            }
        }
    }
}
