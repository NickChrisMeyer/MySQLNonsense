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
                    CREATE TABLE IF NOT EXISTS Reminders (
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

        public List<Reminder> GetAllReminders()
        {
            var reminders = new List<Reminder>();
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "SELECT * FROM Reminders";
                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    reminders.Add(new Reminder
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
                Console.WriteLine($"Error fetching reminders: {ex.Message}");
            }
            return reminders;
        }

        public void AddReminder(Reminder reminder)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "INSERT INTO Reminders (Title, Description, ReminderDate) " +
                                "VALUES (@title, @description, @date)";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@title", reminder.Title);
                command.Parameters.AddWithValue("@description", reminder.Description);
                command.Parameters.AddWithValue("@date", reminder.ReminderDate);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding reminder: {ex.Message}");
            }
        }

        public void DeleteReminder(int id)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = "DELETE FROM Reminders WHERE Id = @id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting reminder: {ex.Message}");
            }
        }
    }
}
