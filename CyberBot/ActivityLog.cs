// ============================================================
// ActivityLog.cs
// Author: Sade Sazila
// Date: June 2026
// Purpose: Records and displays all chatbot actions with
//          timestamps for the activity log feature.
// Reference: IIE (2024). PROG6221 Course Notes. The Independent
//            Institute of Education.
// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberBot
{
    public class ActivityLog
    {
        // List stores all activity entries - satisfies Requirement: Use collections
        private readonly List<string> _logEntries = new List<string>();

        // Maximum entries to display at once
        private const int MaxDisplayEntries = 10;

        // --------------------------------------------------------
        // AddEntry: adds a timestamped action to the activity log
        // Parameter: action - description of what the bot did
        // --------------------------------------------------------
        public void AddEntry(string action)
        {
            string timestamp = DateTime.Now.ToString("dd MMM yyyy HH:mm");
            _logEntries.Add($"[{timestamp}] {action}");
        }

        // --------------------------------------------------------
        // GetRecentEntries: returns the last 10 log entries
        // formatted as a readable string for display
        // --------------------------------------------------------
        public string GetRecentEntries()
        {
            if (_logEntries.Count == 0)
                return "No activity recorded yet. Start chatting to build your log!";

            var recent = _logEntries
                .TakeLast(MaxDisplayEntries)
                .ToList();

            string log = "Here is a summary of recent actions:\n\n";
            for (int i = 0; i < recent.Count; i++)
                log += $"{i + 1}. {recent[i]}\n";

            if (_logEntries.Count > MaxDisplayEntries)
                log += $"\n...and {_logEntries.Count - MaxDisplayEntries} earlier actions. Type 'show full log' to see all.";

            return log;
        }

        // --------------------------------------------------------
        // GetFullLog: returns the complete activity log history
        // --------------------------------------------------------
        public string GetFullLog()
        {
            if (_logEntries.Count == 0)
                return "No activity recorded yet.";

            string log = "Full activity history:\n\n";
            for (int i = 0; i < _logEntries.Count; i++)
                log += $"{i + 1}. {_logEntries[i]}\n";

            return log;
        }

        // --------------------------------------------------------
        // GetCount: returns total number of logged actions
        // --------------------------------------------------------
        public int GetCount() => _logEntries.Count;
    }
}