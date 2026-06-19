// ============================================================
// DatabaseHelper.cs
// Author: Sade Sazila
// Date: June 2026
// Purpose: Handles all SQLite database operations including
//          creating the database, adding, retrieving, updating
//          and deleting cybersecurity tasks and reminders.
// Reference: IIE (2024). PROG6221 Course Notes. The Independent
//            Institute of Education.
// Reference: Microsoft (2024). Microsoft.Data.Sqlite documentation.
//            Retrieved from https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite
// ============================================================

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace CyberBot
{
    // Represents a single cybersecurity task stored in the database
    public class CyberTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DatabaseHelper
    {
        // Path to the SQLite database file - stored in the app folder
        private readonly string _connectionString;

        // --------------------------------------------------------
        // Constructor: sets up the database connection string
        // and ensures the tasks table exists
        // --------------------------------------------------------
        public DatabaseHelper()
        {
            string dbPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "cyberbot.db");
            _connectionString = $"Data Source={dbPath}";
            InitialiseDatabase();
        }

        // --------------------------------------------------------
        // InitialiseDatabase: creates the Tasks table if it does
        // not already exist in the database
        // --------------------------------------------------------
        private void InitialiseDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string createTable = @"
                CREATE TABLE IF NOT EXISTS Tasks (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    ReminderDate TEXT,
                    IsCompleted INTEGER DEFAULT 0,
                    CreatedAt TEXT NOT NULL
                );";

            using var command = new SqliteCommand(createTable, connection);
            command.ExecuteNonQuery();
        }

        // --------------------------------------------------------
        // AddTask: inserts a new cybersecurity task into the DB
        // Parameters: title, description, optional reminder date
        // Returns: the ID of the newly created task
        // --------------------------------------------------------
        public int AddTask(string title, string description, DateTime? reminderDate = null)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string insert = @"
                INSERT INTO Tasks (Title, Description, ReminderDate, IsCompleted, CreatedAt)
                VALUES (@title, @description, @reminder, 0, @created);
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(insert, connection);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@description", description);
            command.Parameters.AddWithValue("@reminder",
                reminderDate.HasValue ? reminderDate.Value.ToString("yyyy-MM-dd") : DBNull.Value);
            command.Parameters.AddWithValue("@created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        // --------------------------------------------------------
        // GetAllTasks: retrieves all tasks from the database
        // Returns: a List of CyberTask objects
        // --------------------------------------------------------
        public List<CyberTask> GetAllTasks()
        {
            var tasks = new List<CyberTask>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string select = "SELECT Id, Title, Description, ReminderDate, IsCompleted, CreatedAt FROM Tasks ORDER BY CreatedAt DESC;";
            using var command = new SqliteCommand(select, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var task = new CyberTask
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Description = reader.GetString(2),
                    IsCompleted = reader.GetInt32(4) == 1,
                    CreatedAt = DateTime.Parse(reader.GetString(5))
                };

                // ReminderDate is optional so check for null
                if (!reader.IsDBNull(3))
                    task.ReminderDate = DateTime.Parse(reader.GetString(3));

                tasks.Add(task);
            }

            return tasks;
        }

        // --------------------------------------------------------
        // MarkTaskCompleted: updates a task to completed status
        // Parameter: taskId - the ID of the task to complete
        // --------------------------------------------------------
        public void MarkTaskCompleted(int taskId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string update = "UPDATE Tasks SET IsCompleted = 1 WHERE Id = @id;";
            using var command = new SqliteCommand(update, connection);
            command.Parameters.AddWithValue("@id", taskId);
            command.ExecuteNonQuery();
        }

        // --------------------------------------------------------
        // DeleteTask: removes a task from the database permanently
        // Parameter: taskId - the ID of the task to delete
        // --------------------------------------------------------
        public void DeleteTask(int taskId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string delete = "DELETE FROM Tasks WHERE Id = @id;";
            using var command = new SqliteCommand(delete, connection);
            command.Parameters.AddWithValue("@id", taskId);
            command.ExecuteNonQuery();
        }
    }
}