// ============================================================
// QuizManager.cs
// Author: Sade Sazila
// Date: June 2026
// Purpose: Manages the cybersecurity quiz mini-game including
//          questions, answer validation, scoring and feedback.
// Reference: IIE (2024). PROG6221 Course Notes. The Independent
//            Institute of Education.
// ============================================================

using System;
using System.Collections.Generic;

namespace CyberBot
{
    // Represents a single quiz question
    public class QuizQuestion
    {
        public string Question { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>();
        public int CorrectAnswerIndex { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public bool IsMultipleChoice { get; set; } = true;
    }

    public class QuizManager
    {
        // All 15 cybersecurity questions stored in a List
        // Satisfies Requirement: Use lists or dictionaries for quiz
        private readonly List<QuizQuestion> _questions;
        private int _currentQuestionIndex = 0;
        private int _score = 0;
        private bool _quizActive = false;

        // --------------------------------------------------------
        // Constructor: initialises all 15 quiz questions
        // --------------------------------------------------------
        public QuizManager()
        {
            _questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "A. Reply with your password", "B. Delete the email", "C. Report it as phishing", "D. Ignore it" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! Reporting phishing emails helps prevent scams and protects others.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "True or False: Using the same password for multiple accounts is safe.",
                    Options = new List<string> { "A. True", "B. False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! Reusing passwords means if one account is hacked, all your accounts are at risk.",
                    IsMultipleChoice = false
                },
                new QuizQuestion
                {
                    Question = "What does HTTPS in a website URL indicate?",
                    Options = new List<string> { "A. The site is popular", "B. The site has a secure encrypted connection", "C. The site is government owned", "D. The site loads faster" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! HTTPS means the connection is encrypted and more secure than HTTP.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "True or False: Public Wi-Fi is safe for online banking.",
                    Options = new List<string> { "A. True", "B. False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! Public Wi-Fi is unencrypted and hackers can intercept your data easily.",
                    IsMultipleChoice = false
                },
                new QuizQuestion
                {
                    Question = "What is two-factor authentication (2FA)?",
                    Options = new List<string> { "A. Using two passwords", "B. A second verification step after your password", "C. Logging in twice", "D. Having two email accounts" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! 2FA adds an extra layer of security by requiring a second verification step.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "Which of these is the strongest password?",
                    Options = new List<string> { "A. password123", "B. John1990", "C. Tr#9kL!mP2@w", "D. 12345678" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! A strong password uses a mix of uppercase, lowercase, numbers and symbols.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "True or False: Antivirus software alone is enough to keep your device safe.",
                    Options = new List<string> { "A. True", "B. False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! You also need to update software, use strong passwords and be cautious online.",
                    IsMultipleChoice = false
                },
                new QuizQuestion
                {
                    Question = "What is social engineering in cybersecurity?",
                    Options = new List<string> { "A. Building social media apps", "B. Manipulating people to reveal confidential information", "C. Engineering social networks", "D. Creating fake profiles" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! Social engineering tricks people psychologically rather than hacking systems directly.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "True or False: You should share your OTP (one-time pin) with your bank if they call you.",
                    Options = new List<string> { "A. True", "B. False" },
                    CorrectAnswerIndex = 1,
                    Explanation = "False! Legitimate banks will NEVER ask for your OTP. This is a common scam tactic.",
                    IsMultipleChoice = false
                },
                new QuizQuestion
                {
                    Question = "What should you do before clicking a link in an email?",
                    Options = new List<string> { "A. Click it immediately", "B. Hover over it to check the real URL", "C. Forward it to friends", "D. Reply to the sender" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! Hovering reveals the real destination URL which helps spot fake links.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "What is malware?",
                    Options = new List<string> { "A. A type of hardware", "B. Malicious software designed to harm your device", "C. A slow internet connection", "D. An outdated browser" },
                    CorrectAnswerIndex = 1,
                    Explanation = "Correct! Malware includes viruses, ransomware and spyware designed to damage or steal data.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "True or False: Regularly updating your software helps protect against security vulnerabilities.",
                    Options = new List<string> { "A. True", "B. False" },
                    CorrectAnswerIndex = 0,
                    Explanation = "True! Software updates often include patches for known security vulnerabilities.",
                    IsMultipleChoice = false
                },
                new QuizQuestion
                {
                    Question = "Which of these is a sign of a phishing email?",
                    Options = new List<string> { "A. Comes from a known contact", "B. Has your full name and account details", "C. Creates urgency and asks for personal info", "D. Has no attachments" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! Phishing emails create urgency and pressure you to act quickly without thinking.",
                    IsMultipleChoice = true
                },
                new QuizQuestion
                {
                    Question = "True or False: A VPN helps protect your privacy on public networks.",
                    Options = new List<string> { "A. True", "B. False" },
                    CorrectAnswerIndex = 0,
                    Explanation = "True! A VPN encrypts your internet traffic making it much harder for hackers to intercept.",
                    IsMultipleChoice = false
                },
                new QuizQuestion
                {
                    Question = "What is the safest way to store your passwords?",
                    Options = new List<string> { "A. Write them in a notebook", "B. Save them in a text file on your desktop", "C. Use a reputable password manager", "D. Use the same password everywhere" },
                    CorrectAnswerIndex = 2,
                    Explanation = "Correct! A password manager securely stores and encrypts all your passwords in one place.",
                    IsMultipleChoice = true
                }
            };
        }

        // --------------------------------------------------------
        // StartQuiz: resets and starts a fresh quiz session
        // --------------------------------------------------------
        public string StartQuiz()
        {
            _currentQuestionIndex = 0;
            _score = 0;
            _quizActive = true;
            return "Welcome to the Cybersecurity Quiz!\n\nYou will be asked 15 questions. Answer with the letter of your choice (A, B, C or D).\n\nLet's begin!\n\n" + GetCurrentQuestion();
        }

        // --------------------------------------------------------
        // GetCurrentQuestion: formats and returns current question
        // --------------------------------------------------------
        public string GetCurrentQuestion()
        {
            if (_currentQuestionIndex >= _questions.Count)
                return GetFinalScore();

            var q = _questions[_currentQuestionIndex];
            string questionText = $"Question {_currentQuestionIndex + 1} of {_questions.Count}:\n\n{q.Question}\n\n";
            foreach (var option in q.Options)
                questionText += option + "\n";

            return questionText;
        }

        // --------------------------------------------------------
        // SubmitAnswer: validates the user answer and returns
        // feedback then moves to the next question
        // Parameter: userInput - the letter answer from the user
        // --------------------------------------------------------
        public string SubmitAnswer(string userInput)
        {
            if (!_quizActive)
                return "No quiz is active. Type 'start quiz' to begin!";

            var q = _questions[_currentQuestionIndex];
            string upper = userInput.Trim().ToUpper();

            // Convert letter answer to index
            int answerIndex = upper switch
            {
                "A" => 0,
                "B" => 1,
                "C" => 2,
                "D" => 3,
                _ => -1
            };

            if (answerIndex == -1)
                return "Please answer with A, B, C or D.";

            string feedback;
            if (answerIndex == q.CorrectAnswerIndex)
            {
                _score++;
                feedback = "CORRECT! " + q.Explanation;
            }
            else
            {
                string correctLetter = q.CorrectAnswerIndex switch { 0 => "A", 1 => "B", 2 => "C", _ => "D" };
                feedback = $"Incorrect. The correct answer was {correctLetter}. {q.Explanation}";
            }

            _currentQuestionIndex++;

            if (_currentQuestionIndex >= _questions.Count)
                return feedback + "\n\n" + GetFinalScore();

            return feedback + "\n\n" + GetCurrentQuestion();
        }

        // --------------------------------------------------------
        // GetFinalScore: calculates and returns the final result
        // with motivational feedback based on performance
        // --------------------------------------------------------
        private string GetFinalScore()
        {
            _quizActive = false;
            int percentage = (_score * 100) / _questions.Count;

            string grade;
            if (percentage >= 80)
                grade = "Excellent! You are a cybersecurity pro! Keep up the great work!";
            else if (percentage >= 60)
                grade = "Good job! You know your cybersecurity basics. Keep learning to stay safe!";
            else if (percentage >= 40)
                grade = "Not bad, but there is room to improve. Review the topics and try again!";
            else
                grade = "Keep learning to stay safe online. Practice makes perfect!";

            return $"Quiz Complete!\n\nYour score: {_score} out of {_questions.Count} ({percentage}%)\n\n{grade}";
        }

        // --------------------------------------------------------
        // IsQuizActive: returns whether a quiz is currently running
        // --------------------------------------------------------
        public bool IsQuizActive() => _quizActive;
    }
}