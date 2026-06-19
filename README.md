# Cybersecurity Awareness Chatbot - Part 3 (Final POE)

**Author:** SadeSazila - Mzila
**Module:** PROG6221 - Programming 2A
**Institution:** The Independent Institute of Education (IIE)
**Date:** June 2026

---

## Project Overview

This is the final part of the Cybersecurity Awareness Chatbot POE. It builds on Part 1 and Part 2 by adding a task assistant with database storage, a cybersecurity knowledge quiz, NLP-style keyword detection, and an activity log - all within a tabbed WPF GUI.

---

## Features Implemented

### Carried over from Part 1 & 2
- Keyword recognition for cybersecurity topics (password, phishing, privacy, scam, malware, browsing, social engineering)
- Random response selection for varied tips
- Memory and recall of user name and favourite topic
- Sentiment detection (worried, frustrated, curious)
- Conversation flow with follow-up support
- Dark themed WPF GUI with chat bubbles
- Voice greeting on startup

### New in Part 3
- **Task Assistant** - Add, view, complete and delete cybersecurity tasks, stored in a local SQLite database. Supports both single-message ("add task review privacy settings") and multi-turn ("add task" then a follow-up description) conversation flows.
- **Natural Date Parsing** - Understands phrases like "remind me in 3 days", "remind me tomorrow" or "remind me in 0 days" and converts them to real calendar dates using Regex pattern matching.
- **Cybersecurity Quiz** - 15 multiple choice and true/false questions covering phishing, passwords, malware, social engineering and more, with immediate feedback, explanations and a final score with motivational feedback.
- **NLP-Style Intent Detection** - Recognises differently worded requests (e.g. "add task", "view tasks", "start quiz") using string matching, so the chatbot is flexible with phrasing rather than requiring exact commands.
- **Activity Log** - Tracks every significant action (tasks added, reminders set, quiz attempts, name changes) with timestamps, viewable on request via the Activity Log tab or by typing "show activity log".
- **Tabbed GUI** - Separate tabs for Chat, Tasks, Quiz and Activity Log, each with dedicated controls. Tab refresh operations query the data layer directly rather than routing through the conversational logic, to avoid state conflicts.

---

## How to Run

1. Open the solution in Visual Studio 2022
2. Set CyberBot as the startup project
3. Press F5 or Ctrl+F5 to run
4. Enter your name in the Chat tab
5. Explore the Tasks, Quiz and Activity Log tabs
6. Type 'help' in the Chat tab at any time to see all available commands

---

## Example Commands

| Command | What it does |
|---|---|
| `add task enable two-factor authentication` | Creates a new task |
| `add task` | Starts a multi-turn task creation (bot will ask for the description) |
| `yes remind me in 3 days` | Sets a reminder 3 days from today |
| `view tasks` | Lists all tasks with status and reminders |
| `complete task 1` | Marks task ID 1 as completed |
| `delete task 1` | Removes task ID 1 |
| `start quiz` | Begins the 15-question cybersecurity quiz |
| `show activity log` | Displays the last 10 bot actions |

---

## Technologies Used

- C# (.NET 8.0)
- WPF (Windows Presentation Foundation)
- Microsoft.Data.Sqlite for database storage
- Regex (System.Text.RegularExpressions) for natural language date parsing
- Visual Studio 2022

---

## Database

This project uses **SQLite** as a simple, file-based local database (`cyberbot.db`), created automatically in the application's output folder on first run. It stores task title, description, reminder date and completion status in a single `Tasks` table.

SQLite was chosen over a server-based database like MySQL because it requires no separate installation, no server process, and no connection credentials, while still satisfying the requirement for genuine database integration with full CRUD (Create, Read, Update, Delete) operations.

---

## Known Limitations

- The natural date parser currently recognises "tomorrow", "today", "next week", and "in X days/weeks". More complex phrases (e.g. specific calendar dates) are not yet supported but could be added in future iterations using more advanced NLP libraries.
- Reminders are stored but no push notification system is implemented - reminders are visible when viewing tasks.

---

## Assets Included

- `greeting.wav` - Voice greeting played on startup

---

## References

IIE. (2024). *PROG6221 Course Notes*. The Independent Institute of Education.

Microsoft. (2024). *WPF documentation*. Retrieved from https://learn.microsoft.com/en-us/dotnet/desktop/wpf

Microsoft. (2024). *Microsoft.Data.Sqlite documentation*. Retrieved from https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite

Microsoft. (2024). *.NET Regular Expressions documentation*. Retrieved from https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expressions
