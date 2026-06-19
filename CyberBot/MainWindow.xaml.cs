// ============================================================
// MainWindow.xaml.cs
// Author: Sade Sazila
// Date: June 2026
// Purpose: Code-behind for the tabbed WPF GUI. Wires the Chat,
//          Tasks, Quiz and Activity Log tabs to the underlying
//          ResponseHandler, TaskManager, QuizManager and
//          ActivityLog logic. Uses a delegate for bot responses.
// Reference: IIE (2024). PROG6221 Course Notes. The Independent
//            Institute of Education.
// ============================================================

using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CyberBot
{
    // Delegate definition - used to process and display bot responses
    public delegate void BotResponseDelegate(string response);

    public partial class MainWindow : Window
    {
        private readonly ResponseHandler _responseHandler;
        private string _userName = string.Empty;
        private bool _nameEntered = false;

        // Delegate instance used to handle bot responses in the Chat tab
        private BotResponseDelegate _botResponseHandler;

        public MainWindow()
        {
            InitializeComponent();

            _responseHandler = new ResponseHandler();
            _botResponseHandler = new BotResponseDelegate(DisplayBotMessage);

            PlayVoiceGreeting();

            DisplayBotMessage("Welcome to the Cybersecurity Awareness Chatbot - Part 3!");
            DisplayBotMessage("I now have Tasks, a Quiz and an Activity Log - check the tabs above!");
            DisplayBotMessage("Please tell me your name to get started.");
        }

        // --------------------------------------------------------
        // PlayVoiceGreeting: plays the WAV greeting on startup
        // --------------------------------------------------------
        private void PlayVoiceGreeting()
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string audioPath = Path.Combine(basePath, "greeting.wav");

                if (File.Exists(audioPath))
                {
                    using (SoundPlayer player = new SoundPlayer(audioPath))
                    {
                        player.Load();
                        player.Play();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Audio error: " + ex.Message);
            }
        }

        // ════════════════════════════════════════════════════════
        // CHAT TAB
        // ════════════════════════════════════════════════════════

        private void SendButton_Click(object sender, RoutedEventArgs e) => ProcessInput();

        private void UserInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ProcessInput();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ChatPanel.Children.Clear();
            DisplayBotMessage("Chat cleared. How can I help you, " + _userName + "?");
        }

        private void ProcessInput()
        {
            string input = UserInputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
                return;

            DisplayUserMessage(input);
            UserInputBox.Clear();

            if (!_nameEntered)
            {
                _userName = input;
                _responseHandler.SetUserName(_userName);
                _nameEntered = true;

                UpdateMemoryStatus("Name stored: " + _userName);

                _botResponseHandler.Invoke("Nice to meet you, " + _userName + "! I am your Cybersecurity Awareness Assistant.");
                _botResponseHandler.Invoke("Type 'help' to see all commands, including tasks, quiz and activity log!");
                return;
            }

            string response = _responseHandler.GetResponse(input);

            if (response == "GOODBYE_SIGNAL")
            {
                _botResponseHandler.Invoke("Goodbye, " + _userName + "! Stay safe and vigilant online.");
                SendButton.IsEnabled = false;
                UserInputBox.IsEnabled = false;
                return;
            }

            _botResponseHandler.Invoke(response);
            UpdateMemoryStatus("Name: " + _userName + " | Last topic: " + input);

            // Keep the Tasks and Activity Log tabs in sync if chat triggered them
            RefreshTasksDisplay();
            RefreshActivityLogDisplay();
        }

        private void DisplayBotMessage(string message)
        {
            var container = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 4, 60, 4)
            };

            var label = new TextBlock
            {
                Text = "CyberBot",
                Foreground = new SolidColorBrush(Color.FromRgb(233, 69, 96)),
                FontSize = 10,
                FontFamily = new FontFamily("Consolas"),
                Margin = new Thickness(4, 0, 0, 2)
            };

            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                CornerRadius = new CornerRadius(0, 8, 8, 8),
                Padding = new Thickness(12, 8, 12, 8)
            };

            var text = new TextBlock
            {
                Text = message,
                Foreground = Brushes.White,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap
            };

            bubble.Child = text;
            container.Children.Add(label);
            container.Children.Add(bubble);
            ChatPanel.Children.Add(container);
            ChatScrollViewer.ScrollToBottom();
        }

        private void DisplayUserMessage(string message)
        {
            var container = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(60, 4, 0, 4)
            };

            var label = new TextBlock
            {
                Text = string.IsNullOrEmpty(_userName) ? "You" : _userName,
                Foreground = new SolidColorBrush(Color.FromRgb(168, 168, 179)),
                FontSize = 10,
                FontFamily = new FontFamily("Consolas"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 0, 4, 2)
            };

            var bubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(233, 69, 96)),
                CornerRadius = new CornerRadius(8, 0, 8, 8),
                Padding = new Thickness(12, 8, 12, 8)
            };

            var text = new TextBlock
            {
                Text = message,
                Foreground = Brushes.White,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap
            };

            bubble.Child = text;
            container.Children.Add(label);
            container.Children.Add(bubble);
            ChatPanel.Children.Add(container);
            ChatScrollViewer.ScrollToBottom();
        }

        private void UpdateMemoryStatus(string status)
        {
            MemoryStatusText.Text = "Memory: " + status;
        }

        // ════════════════════════════════════════════════════════
        // TASKS TAB
        // ════════════════════════════════════════════════════════

        private void AddTaskButton_Click(object sender, RoutedEventArgs e) => ProcessTaskInput();

        private void TaskInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ProcessTaskInput();
        }

        private void ProcessTaskInput()
        {
            string input = TaskInputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
                return;

            // Route through the same NLP-aware ResponseHandler so
            // "add task X" and reminder replies both work from this tab
            string response = _responseHandler.GetResponse(input);
            TaskInputBox.Clear();

            RefreshTasksDisplay();
            RefreshActivityLogDisplay();

            MessageBox.Show(response, "CyberBot", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshTasksButton_Click(object sender, RoutedEventArgs e) => RefreshTasksDisplay();

        private void RefreshTasksDisplay()
        {
            string tasksText = _responseHandler.GetResponse("view tasks");
            TasksDisplayText.Text = tasksText;
        }

        // ════════════════════════════════════════════════════════
        // QUIZ TAB
        // ════════════════════════════════════════════════════════

        private void StartQuizButton_Click(object sender, RoutedEventArgs e)
        {
            string result = _responseHandler.GetResponse("start quiz");
            QuizDisplayText.Text = result;
        }

        private void SubmitAnswerButton_Click(object sender, RoutedEventArgs e) => ProcessQuizAnswer();

        private void QuizAnswerBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ProcessQuizAnswer();
        }

        private void ProcessQuizAnswer()
        {
            string answer = QuizAnswerBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(answer))
                return;

            string result = _responseHandler.GetResponse(answer);
            QuizDisplayText.Text = result;
            QuizAnswerBox.Clear();
        }

        // ════════════════════════════════════════════════════════
        // ACTIVITY LOG TAB
        // ════════════════════════════════════════════════════════

        private void RefreshLogButton_Click(object sender, RoutedEventArgs e) => RefreshActivityLogDisplay();

        private void RefreshActivityLogDisplay()
        {
            string logText = _responseHandler.GetResponse("show activity log");
            ActivityLogText.Text = logText;
        }
    }
}