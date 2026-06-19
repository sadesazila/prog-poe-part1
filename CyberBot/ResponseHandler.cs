// ============================================================
// ResponseHandler.cs
// Author: Sade Sazila
// Date: June 2026
// Purpose: Handles keyword recognition, random responses,
//          memory recall, sentiment detection, conversation flow,
//          and NLP-style intent detection for tasks/quiz/log.
// Reference: IIE (2024). PROG6221 Course Notes. The Independent
//            Institute of Education.
// ============================================================

using System;
using System.Collections.Generic;

namespace CyberBot
{
    public class ResponseHandler
    {
        // Memory storage - stores user name, favourite topic and last topic discussed
        private string _userName = string.Empty;
        private string _favouriteTopic = string.Empty;
        private string _lastTopic = string.Empty;

        // Random number generator for selecting varied responses
        private readonly Random _random = new Random();

        // Managers for Part 3 features
        private readonly TaskManager _taskManager;
        private readonly QuizManager _quizManager;
        private readonly ActivityLog _activityLog;

        // Dictionary mapping keywords to a list of possible responses
        private readonly Dictionary<string, List<string>> _keywordResponses =
            new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["password"] = new List<string>
                {
                    "Make sure to use strong, unique passwords for each account. Avoid using personal details in your passwords.",
                    "A good password has at least 12 characters with a mix of letters, numbers and symbols.",
                    "Never reuse the same password across multiple sites - use a password manager instead.",
                    "Enable two-factor authentication (2FA) wherever possible for an extra layer of security."
                },
                ["phishing"] = new List<string>
                {
                    "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                    "Always check the sender's actual email address - scammers use addresses that look almost correct.",
                    "Hover over links before clicking to reveal the real destination URL.",
                    "Legitimate banks or companies will NEVER ask for your password via email."
                },
                ["privacy"] = new List<string>
                {
                    "Review the privacy settings on your social media accounts regularly.",
                    "Be mindful of what personal information you share online - once it is out, it is hard to take back.",
                    "Use a VPN when connecting to public Wi-Fi to protect your privacy.",
                    "Check app permissions on your phone - many apps request more access than they need."
                },
                ["scam"] = new List<string>
                {
                    "If something feels too good to be true online, it probably is. Trust your instincts.",
                    "Never send money or personal details to someone you have only met online.",
                    "Scammers often create urgency - slow down and verify before acting.",
                    "Report scams to the South African Police Service (SAPS) or the SAFPS."
                },
                ["malware"] = new List<string>
                {
                    "Install a reputable antivirus and keep it updated at all times.",
                    "Never download software from untrusted or unknown sources.",
                    "Regularly back up your important files to an external drive or cloud storage.",
                    "Enable automatic OS updates to get the latest security patches."
                },
                ["browsing"] = new List<string>
                {
                    "Always check for HTTPS and the padlock icon before entering personal details.",
                    "Avoid banking or shopping on public Wi-Fi networks.",
                    "Keep your browser and all plugins up to date.",
                    "Be careful about which browser extensions you install - some can spy on you."
                },
                ["social engineering"] = new List<string>
                {
                    "Attackers often pose as IT support, banks, or authority figures - always verify identity.",
                    "Be wary of requests that create urgency, fear, or pressure.",
                    "Never share your OTP (one-time pin) with anyone - ever!",
                    "When something feels off, trust your instincts."
                }
            };

        private readonly List<string> _worriedKeywords =
            new List<string> { "worried", "scared", "afraid", "nervous", "anxious", "stressed", "fear" };

        private readonly List<string> _frustratedKeywords =
            new List<string> { "frustrated", "angry", "annoyed", "confused", "lost", "dont understand", "don't understand" };

        private readonly List<string> _curiousKeywords =
            new List<string> { "curious", "interested", "want to know", "tell me more", "explain", "how does", "what is" };

        private readonly List<string> _followUpTriggers =
            new List<string> { "tell me more", "explain more", "give me another", "more tips", "another tip", "go on", "continue" };

        // NLP-style intent phrase lists - Part 3 Requirement: NLP simulation
        // These allow flexible wording for the same underlying command
        private readonly List<string> _addTaskPhrases =
            new List<string> { "add task", "add a task", "create task", "new task", "remind me to", "can you remind me to" };

        private readonly List<string> _viewTaskPhrases =
            new List<string> { "view tasks", "show tasks", "my tasks", "list tasks", "see tasks" };

        private readonly List<string> _quizPhrases =
            new List<string> { "start quiz", "take quiz", "play quiz", "quiz me", "begin quiz" };

        private readonly List<string> _activityLogPhrases =
            new List<string> { "show activity log", "what have you done", "activity log", "show log", "recent actions" };

        // Tracks whether we are mid-task-creation waiting on a reminder reply
        private bool _awaitingReminder = false;

        // --------------------------------------------------------
        // Constructor: wires up the Part 3 managers
        // --------------------------------------------------------
        public ResponseHandler()
        {
            var db = new DatabaseHelper();
            _taskManager = new TaskManager(db);
            _quizManager = new QuizManager();
            _activityLog = new ActivityLog();
        }

        public void SetUserName(string name)
        {
            _userName = name;
            _activityLog.AddEntry($"User name set to {name}");
        }

        // --------------------------------------------------------
        // GetResponse: main method called by MainWindow.
        // Routes input through quiz, task and NLP checks before
        // falling back to the original Part 1/2 keyword logic.
        // --------------------------------------------------------
        public string GetResponse(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "It looks like you did not type anything. Please ask me a cybersecurity question!";

            string lower = userInput.ToLower().Trim();

            // Exit check
            if (lower == "exit" || lower == "quit" || lower == "bye" || lower == "goodbye")
                return "GOODBYE_SIGNAL";

            // ---- Quiz routing: if a quiz is active, treat input as an answer ----
            if (_quizManager.IsQuizActive())
            {
                string quizResult = _quizManager.SubmitAnswer(lower);
                return quizResult;
            }

            // ---- Reminder routing: if we just added a task, this input is the reminder answer ----
            if (_awaitingReminder)
            {
                _awaitingReminder = false;
                string reminderResult = _taskManager.SetReminder(lower);
                _activityLog.AddEntry("Reminder response processed: " + lower);
                return reminderResult;
            }

            // ---- NLP intent detection (Requirement: NLP simulation, Task 3) ----
            string nlpResponse = DetectIntentAndRespond(lower);
            if (nlpResponse != null)
                return nlpResponse;

            // Help / menu
            if (lower.Contains("help") || lower.Contains("topics") || lower.Contains("menu"))
                return GetHelpMenu();

            // Follow-up conversation flow
            if (IsFollowUp(lower))
            {
                if (!string.IsNullOrEmpty(_lastTopic) && _keywordResponses.ContainsKey(_lastTopic))
                    return "Sure! Here is another tip on " + _lastTopic + ":\n\n" + GetRandomResponse(_lastTopic);

                return "I am not sure which topic to continue. Could you mention a topic like password, phishing or privacy?";
            }

            // Sentiment detection
            string sentimentPrefix = DetectSentiment(lower);

            // Keyword recognition
            foreach (var keyword in _keywordResponses.Keys)
            {
                if (lower.Contains(keyword))
                {
                    _lastTopic = keyword;

                    if (string.IsNullOrEmpty(_favouriteTopic))
                    {
                        _favouriteTopic = keyword;
                        string memoryNote = "\n\nI will remember that you are interested in " + keyword + "!";
                        return sentimentPrefix + GetRandomResponse(keyword) + memoryNote;
                    }

                    string recall = (_favouriteTopic == keyword)
                        ? "\n\nAs someone interested in " + _favouriteTopic + ", this tip is especially relevant for you, " + _userName + "!"
                        : string.Empty;

                    return sentimentPrefix + GetRandomResponse(keyword) + recall;
                }
            }

            // Default response for unrecognised input
            return "I am not sure I understand. Can you try rephrasing? Try keywords like: password, phishing, privacy, scam, malware, browsing, add task, view tasks, start quiz, or show activity log.";
        }

        // --------------------------------------------------------
        // DetectIntentAndRespond: simulates NLP by checking for
        // flexible phrasings of the same command using
        // string.Contains() based pattern matching.
        // Requirement: NLP simulation using basic string manipulation
        // --------------------------------------------------------
        private string DetectIntentAndRespond(string lower)
        {
            // ---- Activity log intent ----
            foreach (var phrase in _activityLogPhrases)
            {
                if (lower.Contains(phrase))
                {
                    if (lower.Contains("full"))
                        return _activityLog.GetFullLog();
                    return _activityLog.GetRecentEntries();
                }
            }

            // ---- Quiz start intent ----
            foreach (var phrase in _quizPhrases)
            {
                if (lower.Contains(phrase))
                {
                    _activityLog.AddEntry("Quiz started");
                    return _quizManager.StartQuiz();
                }
            }

            // ---- View tasks intent ----
            foreach (var phrase in _viewTaskPhrases)
            {
                if (lower.Contains(phrase))
                {
                    _activityLog.AddEntry("Viewed task list");
                    return _taskManager.ViewTasks();
                }
            }

            // ---- Complete task intent: "complete task 3" ----
            if (lower.Contains("complete task"))
            {
                int id = ExtractTaskId(lower);
                if (id != -1)
                {
                    _activityLog.AddEntry($"Task {id} marked complete");
                    return _taskManager.CompleteTask(id);
                }
                return "Please tell me which task ID to complete, e.g. 'complete task 1'.";
            }

            // ---- Delete task intent: "delete task 3" ----
            if (lower.Contains("delete task"))
            {
                int id = ExtractTaskId(lower);
                if (id != -1)
                {
                    _activityLog.AddEntry($"Task {id} deleted");
                    return _taskManager.RemoveTask(id);
                }
                return "Please tell me which task ID to delete, e.g. 'delete task 1'.";
            }

            // ---- Add task intent: flexible phrasing ----
            foreach (var phrase in _addTaskPhrases)
            {
                if (lower.Contains(phrase))
                {
                    string taskDescription = lower.Replace(phrase, "").Trim();
                    _activityLog.AddEntry("Task added: " + taskDescription);
                    _awaitingReminder = true;
                    return _taskManager.AddTask(taskDescription);
                }
            }

            // No NLP intent matched - return null so normal flow continues
            return null;
        }

        // --------------------------------------------------------
        // ExtractTaskId: pulls the numeric task ID out of a command
        // like "complete task 3" using simple string manipulation
        // --------------------------------------------------------
        private int ExtractTaskId(string input)
        {
            string[] parts = input.Split(' ');
            foreach (string part in parts)
            {
                if (int.TryParse(part, out int id))
                    return id;
            }
            return -1;
        }

        private string GetRandomResponse(string keyword)
        {
            var list = _keywordResponses[keyword];
            return list[_random.Next(list.Count)];
        }

        private string DetectSentiment(string input)
        {
            foreach (string word in _worriedKeywords)
                if (input.Contains(word))
                    return "It is completely understandable to feel that way, " + _userName + ". Let me help ease your concerns.\n\n";

            foreach (string word in _frustratedKeywords)
                if (input.Contains(word))
                    return "I hear you, " + _userName + ". Let me try to make this clearer for you.\n\n";

            foreach (string word in _curiousKeywords)
                if (input.Contains(word))
                    return "Great question, " + _userName + "! Curiosity is the first step to staying safe online.\n\n";

            return string.Empty;
        }

        private bool IsFollowUp(string input)
        {
            foreach (string trigger in _followUpTriggers)
                if (input.Contains(trigger))
                    return true;
            return false;
        }

        private string GetHelpMenu()
        {
            return "Here are the topics and commands I can help you with:\n\n" +
                   "CYBERSECURITY TOPICS:\n" +
                   "[1] password   [2] phishing   [3] privacy   [4] scam\n" +
                   "[5] malware    [6] browsing   [7] social engineering\n\n" +
                   "TASK ASSISTANT:\n" +
                   "  'add task [description]' - create a new task\n" +
                   "  'view tasks' - see all your tasks\n" +
                   "  'complete task [ID]' - mark a task done\n" +
                   "  'delete task [ID]' - remove a task\n\n" +
                   "QUIZ:\n" +
                   "  'start quiz' - test your cybersecurity knowledge\n\n" +
                   "ACTIVITY LOG:\n" +
                   "  'show activity log' - see recent bot actions\n\n" +
                   "You can also type 'tell me more' to get another tip on the last topic!";
        }
    }
}