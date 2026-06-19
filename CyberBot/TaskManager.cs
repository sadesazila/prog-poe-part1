// ============================================================
// TaskManager.cs
// Author: Sade Sazila
// Date: June 2026
// Purpose: Manages cybersecurity tasks and reminders, including
//          natural date parsing (e.g. "in 3 days") and integration
//          with the SQLite database via DatabaseHelper.
// Reference: IIE (2024). PROG6221 Course Notes. The Independent
//            Institute of Education.
// ============================================================

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CyberBot
{
    public class TaskManager
    {
        private readonly DatabaseHelper _db;

        // Tracks the last task added so a follow-up reminder can attach to it
        private int _lastTaskId = -1;
        private bool _awaitingReminderResponse = false;

        public TaskManager(DatabaseHelper db)
        {
            _db = db;
        }

        // --------------------------------------------------------
        // IsAwaitingReminder: lets MainWindow know if the next
        // message should be treated as a reminder answer
        // --------------------------------------------------------
        public bool IsAwaitingReminder() => _awaitingReminderResponse;

        // --------------------------------------------------------
        // AddTask: creates a new task from a title/description and
        // asks the user if they want a reminder
        // --------------------------------------------------------
        public string AddTask(string description)
        {
            description = description.Trim();
            if (string.IsNullOrWhiteSpace(description))
                return "Please tell me what the task should be, for example: add task review privacy settings.";

            // Use the description as both title and a friendly sentence
            string title = description;
            string fullDescription = BuildFriendlyDescription(description);

            _lastTaskId = _db.AddTask(title, fullDescription, null);
            _awaitingReminderResponse = true;

            return $"Task added: {fullDescription}\n\nWould you like a reminder? (e.g. \"yes, remind me in 3 days\" or \"no\")";
        }

        // --------------------------------------------------------
        // BuildFriendlyDescription: turns a short task title into
        // a more descriptive sentence for the user
        // --------------------------------------------------------
        private string BuildFriendlyDescription(string title)
        {
            string lower = title.ToLower();

            if (lower.Contains("privacy"))
                return "Review account privacy settings to ensure your data is protected.";
            if (lower.Contains("2fa") || lower.Contains("two-factor") || lower.Contains("two factor"))
                return "Enable two-factor authentication for an extra layer of account security.";
            if (lower.Contains("password"))
                return "Update your password to something strong and unique.";
            if (lower.Contains("phishing") || lower.Contains("scam"))
                return "Review recent emails for signs of phishing attempts.";

            // Generic fallback - capitalise first letter
            return char.ToUpper(title[0]) + title.Substring(1);
        }

        // --------------------------------------------------------
        // SetReminder: handles the user's response to the reminder
        // question, parsing natural language dates like "in 3 days"
        // --------------------------------------------------------
        public string SetReminder(string userInput)
        {
            _awaitingReminderResponse = false;
            string lower = userInput.ToLower().Trim();

            if (lower.StartsWith("no") || lower == "n")
                return "No problem, no reminder has been set for this task.";

            DateTime? reminderDate = ParseNaturalDate(lower);

            if (reminderDate == null)
                return "I could not understand that reminder time. Try something like 'remind me in 3 days' or 'remind me tomorrow'.";

            if (_lastTaskId != -1)
            {
                // Update by re-adding is avoided - we directly update via a small helper
                UpdateTaskReminder(_lastTaskId, reminderDate.Value);
            }

            return $"Got it! I'll remind you on {reminderDate.Value:dddd, dd MMMM yyyy}.";
        }

        // --------------------------------------------------------
        // UpdateTaskReminder: updates the reminder date for a task
        // --------------------------------------------------------
        private void UpdateTaskReminder(int taskId, DateTime reminderDate)
        {
            var tasks = _db.GetAllTasks();
            var task = tasks.Find(t => t.Id == taskId);
            if (task != null)
            {
                _db.DeleteTask(taskId);
                _lastTaskId = _db.AddTask(task.Title, task.Description, reminderDate);
            }
        }

        // --------------------------------------------------------
        // ParseNaturalDate: converts phrases like "in 3 days",
        // "tomorrow", "next week" into an actual DateTime
        // This satisfies the NLP-style date simulation requirement
        // --------------------------------------------------------
        public DateTime? ParseNaturalDate(string input)
        {
            string lower = input.ToLower();

            if (lower.Contains("tomorrow"))
                return DateTime.Now.AddDays(1);

            if (lower.Contains("today"))
                return DateTime.Now;

            if (lower.Contains("next week"))
                return DateTime.Now.AddDays(7);

            // Match patterns like "in 3 days" or "in 10 days" using Regex
            Match match = Regex.Match(lower, @"in\s+(\d+)\s+day");
            if (match.Success)
            {
                int days = int.Parse(match.Groups[1].Value);
                return DateTime.Now.AddDays(days);
            }

            // Match patterns like "in 2 weeks"
            match = Regex.Match(lower, @"in\s+(\d+)\s+week");
            if (match.Success)
            {
                int weeks = int.Parse(match.Groups[1].Value);
                return DateTime.Now.AddDays(weeks * 7);
            }

            return null;
        }

        // --------------------------------------------------------
        // ViewTasks: returns a formatted list of all tasks with
        // their status and reminder dates
        // --------------------------------------------------------
        public string ViewTasks()
        {
            var tasks = _db.GetAllTasks();

            if (tasks.Count == 0)
                return "You have no tasks yet. Try saying 'add task enable two-factor authentication' to get started!";

            string result = "Here are your cybersecurity tasks:\n\n";
            int num = 1;
            foreach (var task in tasks)
            {
                string status = task.IsCompleted ? "[DONE]" : "[PENDING]";
                string reminder = task.ReminderDate.HasValue
                    ? $" | Reminder: {task.ReminderDate.Value:dd MMM yyyy}"
                    : "";
                result += $"{num}. {status} {task.Description} (ID: {task.Id}){reminder}\n";
                num++;
            }

            result += "\nType 'complete task [ID]' or 'delete task [ID]' to manage a task.";
            return result;
        }

        // --------------------------------------------------------
        // CompleteTask: marks a task as completed by its ID
        // --------------------------------------------------------
        public string CompleteTask(int taskId)
        {
            _db.MarkTaskCompleted(taskId);
            return $"Task {taskId} has been marked as completed. Great job staying on top of your cybersecurity!";
        }

        // --------------------------------------------------------
        // RemoveTask: deletes a task permanently by its ID
        // --------------------------------------------------------
        public string RemoveTask(int taskId)
        {
            _db.DeleteTask(taskId);
            return $"Task {taskId} has been deleted.";
        }
    }
}