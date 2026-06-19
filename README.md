# Cybersecurity Awareness Chatbot - Part 3 (Final POE)

**Author:** Sade Sazila
**Module:** PROG6221 - Programming 2A
**Institution:** The Independent Institute of Education (IIE)
**Date:** June 2026

---

## Project Overview

This is the final part of the Cybersecurity Awareness Chatbot POE. It builds on Part 1 and Part 2 by adding a task assistant with database storage, a cybersecurity knowledge quiz, NLP-style keyword detection, and an activity log - all within a tabbed WPF GUI.

---

## Features Implemented

### Carried over from Part 1 & 2
- Keyword recognition for cybersecurity topics
- Random response selection for varied tips
- Memory and recall of user name and favourite topic
- Sentiment detection (worried, frustrated, curious)
- Conversation flow with follow-up support
- Dark themed WPF GUI with chat bubbles

### New in Part 3
- **Task Assistant** - Add, view, complete and delete cybersecurity tasks, stored in a local SQLite database
- **Natural Date Parsing** - Understands phrases like "remind me in 3 days" or "remind me tomorrow" and converts them to real calendar dates using Regex
- **Cybersecurity Quiz** - 15 multiple choice and true/false questions covering phishing, passwords, malware, social engineering and more, with immediate feedback and a final score
- **NLP-Style Intent Detection** - Recognises differently worded requests (e.g. "add task", "remind me to", "can you remind me to") using string matching, so the chatbot is flexible with phrasing
- **Activity Log** - Tracks every significant action (tasks added, reminders set, quiz attempts) with timestamps, viewable on request
- **Tabbed GUI** - Separate tabs for Chat, Tasks, Quiz and Activity Log, each with dedicated controls

---

## How to Run

1. Open the solution in Visual Studio 2022
2. Set CyberBot as the startup project
3. Press F5 or Ctrl+F5 to run
4. Enter your name in the Chat tab
5. Explore the Tasks, Quiz and Activity Log tabs

---

## Technologies Used

- C# (.NET 8.0)
- WPF (Windows Presentation Foundation)
- Microsoft.Data.Sqlite for database storage
- Regex for natural language date parsing
- Visual Studio 2022

---

## Database

This project uses **SQLite** as a simple, file-based local database (cyberbot.db), created automatically on first run. It stores task title, description, reminder date and completion status.

---

## Assets Included

- greeting.wav - Voice greeting played on startup

---

## References

IIE. (2024). *PROG6221 Course Notes*. The Independent Institute of Education.

Microsoft. (2024). *WPF documentation*. Retrieved from https://learn.microsoft.com/en-us/dotnet/desktop/wpf

Microsoft. (2024). *Microsoft.Data.Sqlite documentation*. Retrieved from https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite