using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using QuizzApp.Views;
using QuizzApp.ViewModels;
using QuizzApp.Services;

namespace QuizzApp
{
    public partial class MainWindow : Window
    {
        private readonly List<Question> questions;
        private int currentIndex = 0;
        private int score = 0;

        private int totalExamSeconds; // thiết lập từ QuizSettings.ExamDurationMinutes
        private int timeLeft;
        private readonly DispatcherTimer timer = new();

        private readonly string topic;
        private readonly string level;
        private readonly string _username;

        // Lưu trữ kết quả và trạng thái của từng câu hỏi
        private readonly List<object?> userAnswers = new(); // string cho fill_blank, List<int> cho multiple, bool cho true_false
        private readonly List<bool> isMarked = new();

        public MainWindow(string username, List<Question> questions, string topic, string level)
        {
            InitializeComponent();

            _username = username;
            this.questions = questions;
            this.topic = topic;
            this.level = level;

            // Thiết lập thời gian làm bài theo cấu hình
            totalExamSeconds = Math.Max(1, QuizSettings.ExamDurationMinutes) * 60;
            timeLeft = totalExamSeconds;

            for (int i = 0; i < questions.Count; i++)
            {
                userAnswers.Add(null);
                isMarked.Add(false);
            }

            GenerateQuestionButtons();
            ShowQuestion(currentIndex);
            StartTimer();
        }

        private void GenerateQuestionButtons()
        {
            questionNumbersPanel.Children.Clear();
            for (int i = 0; i < questions.Count; i++)
            {
                var questionButton = new Button
                {
                    Content = (i + 1).ToString(),
                    Tag = i,
                    Style = (Style)FindResource("QuestionNumberButtonStyle")
                };
                questionButton.Click += QuestionNumberButton_Click;
                questionNumbersPanel.Children.Add(questionButton);
            }
        }

        private void QuestionNumberButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int index)
            {
                SaveCurrentAnswer();
                currentIndex = index;
                ShowQuestion(currentIndex);
            }
        }

        private void ShowQuestion(int index)
        {
            if (index < 0 || index >= questions.Count) return;

            var q = questions[index];
            questionText.Text = $"Câu {index + 1}: {q.Text}";

            answerPanel.Children.Clear();

            switch (q.QuestionType)
            {
                case "multiple_select":
                    for (int i = 0; i < q.Options.Count; i++)
                    {
                        string letter = ((char)('A' + i)).ToString();
                        var cb = new CheckBox
                        {
                            Content = $"{letter}. {q.Options[i]}",
                            Tag = i,
                            Margin = new Thickness(0, 6, 0, 6),
                            Style = (Style)FindResource("AnswerCheckBoxStyle")
                        };
                        answerPanel.Children.Add(cb);

                        if (userAnswers[index] is List<int> saved && saved.Contains(i))
                            cb.IsChecked = true;
                    }
                    break;

                case "multiple_choice":
                    for (int i = 0; i < q.Options.Count; i++)
                    {
                        string letter = ((char)('A' + i)).ToString();
                        var rb = new RadioButton
                        {
                            Content = $"{letter}. {q.Options[i]}",
                            Tag = i,
                            GroupName = $"mc{index}",
                            Margin = new Thickness(0, 6, 0, 6),
                            Style = (Style)FindResource("AnswerRadioButton")
                        };
                        answerPanel.Children.Add(rb);

                        if (userAnswers[index] is List<int> saved && saved.Count > 0 && saved[0] == i)
                            rb.IsChecked = true;
                    }
                    break;

                case "true_false":
                    var trueRb = new RadioButton { Content = "Đúng", GroupName = $"tf{index}", Tag = 1, Margin = new Thickness(0, 6, 0, 6), Style = (Style)FindResource("AnswerRadioButton") };
                    var falseRb = new RadioButton { Content = "Sai", GroupName = $"tf{index}", Tag = 0, Margin = new Thickness(0, 6, 0, 6), Style = (Style)FindResource("AnswerRadioButton") };
                    answerPanel.Children.Add(trueRb);
                    answerPanel.Children.Add(falseRb);

                    if (userAnswers[index] is bool savedBool)
                    {
                        if (savedBool) trueRb.IsChecked = true;
                        else falseRb.IsChecked = true;
                    }
                    break;

                case "fill_blank":
                    var txt = new TextBox { Width = 300, Height = 30, Margin = new Thickness(0, 5, 0, 5) };
                    if (userAnswers[index] is string savedText) txt.Text = savedText;
                    answerPanel.Children.Add(txt);
                    break;
            }

            UpdateNavigationButtons();
            UpdateMarkButtonState();
            UpdateQuestionButtonVisuals();
        }

        private void SaveCurrentAnswer()
        {
            var q = questions[currentIndex];
            object? savedAnswer = null;

            switch (q.QuestionType)
            {
                case "multiple_select":
                    var selectedMulti = answerPanel.Children.OfType<CheckBox>()
                                        .Where(cb => cb.IsChecked == true)
                                        .Select(cb => (int)cb.Tag).ToList();
                    savedAnswer = selectedMulti;
                    break;

                case "multiple_choice":
                    var selectedRb = answerPanel.Children.OfType<RadioButton>()
                                       .FirstOrDefault(r => r.IsChecked == true);
                    if (selectedRb != null)
                        savedAnswer = new List<int> { (int)selectedRb.Tag };
                    else
                        savedAnswer = null;
                    break;

                case "true_false":
                    var rb = answerPanel.Children.OfType<RadioButton>().FirstOrDefault(r => r.IsChecked == true);
                    if (rb != null) savedAnswer = (int)rb.Tag == 1; // true nếu chọn "Đúng"
                    break;

                case "fill_blank":
                    var txt = answerPanel.Children.OfType<TextBox>().FirstOrDefault();
                    if (txt != null) savedAnswer = txt.Text.Trim();
                    break;
            }

            userAnswers[currentIndex] = savedAnswer;
            UpdateQuestionButtonVisuals();
        }

        private void UpdateQuestionButtonVisuals()
        {
            for (int i = 0; i < questionNumbersPanel.Children.Count; i++)
            {
                if (questionNumbersPanel.Children[i] is Button button)
                {
                    var background = new SolidColorBrush(Color.FromRgb(30, 41, 59));
                    var foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139));

                    if (i == currentIndex)
                    {
                        background = new SolidColorBrush(Color.FromRgb(245, 158, 11));
                        foreground = Brushes.White;
                    }
                    else if (isMarked[i])
                    {
                        background = new SolidColorBrush(Color.FromRgb(251, 191, 36));
                        foreground = new SolidColorBrush(Color.FromRgb(30, 41, 59));
                    }
                    else if (userAnswers[i] != null)
                    {
                        background = new SolidColorBrush(Color.FromRgb(0, 123, 255));
                        foreground = Brushes.White;
                    }

                    button.Background = background;
                    button.Foreground = foreground;
                }
            }
        }

        private void UpdateNavigationButtons()
        {
            PreviousButton.Visibility = currentIndex > 0 ? Visibility.Visible : Visibility.Hidden;

            if (currentIndex == questions.Count - 1)
            {
                NextButton.Visibility = Visibility.Collapsed;
                FinishButton.Visibility = Visibility.Visible;
            }
            else
            {
                NextButton.Visibility = Visibility.Visible;
                FinishButton.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateMarkButtonState()
        {
            if (isMarked[currentIndex])
            {
                MarkButton.Content = "⭐️ Đã đánh dấu";
                MarkButton.Background = new SolidColorBrush(Color.FromRgb(251, 191, 36));
            }
            else
            {
                MarkButton.Content = "⭐️ Đánh dấu";
                MarkButton.Background = new SolidColorBrush(Color.FromRgb(245, 158, 11));
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            currentIndex++;
            ShowQuestion(currentIndex);
        }

        private void PreviousButton_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            currentIndex--;
            ShowQuestion(currentIndex);
        }

        private void MarkButton_Click(object sender, RoutedEventArgs e)
        {
            isMarked[currentIndex] = !isMarked[currentIndex];
            UpdateMarkButtonState();
            UpdateQuestionButtonVisuals();
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            EndQuiz();
        }

        private void StartTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            timeProgress.Maximum = totalExamSeconds;
            timeProgress.Value = timeLeft;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            timeLeft--;
            var ts = TimeSpan.FromSeconds(Math.Max(0, timeLeft));
            timeText.Text = $"Thời gian: {ts:mm\\:ss}";
            timeProgress.Value = timeLeft;

            if (timeLeft <= 0)
            {
                timer.Stop();
                QuizzApp.ModernMessageBox.ShowDialog("Hết thời gian", "Hết thời gian!");
                EndQuiz();
            }
        }

        private void EndQuiz()
        {
            timer.Stop();

            var finalResults = new List<AnswerResult>();
            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                bool isCorrect = false;
                string selectedAnswerText = "Chưa trả lời";
                string correctAnswerText = "";

                switch (q.QuestionType)
                {
                    case "multiple_choice":
                        var selected = userAnswers[i] as List<int>;
                        var correct = q.CorrectAnswers;
                        if (selected != null)
                        {
                            selectedAnswerText = string.Join(", ", selected.Select(idx => q.Options[idx]));
                            correctAnswerText = string.Join(", ", correct.Select(idx => q.Options[idx]));
                            isCorrect = selected.OrderBy(x => x).SequenceEqual(correct.OrderBy(x => x));
                        }
                        break;

                    case "true_false":
                        if (userAnswers[i] is bool b)
                        {
                            selectedAnswerText = b ? "Đúng" : "Sai";
                            correctAnswerText = q.CorrectAnswers.Contains(1) ? "Đúng" : "Sai";
                            isCorrect = (b && q.CorrectAnswers.Contains(1)) || (!b && q.CorrectAnswers.Contains(0));
                        }
                        break;

                    case "fill_blank":
                        if (userAnswers[i] is string s && !string.IsNullOrEmpty(s))
                        {
                            selectedAnswerText = s;
                            correctAnswerText = q.CorrectAnswers != null && q.CorrectAnswers.Count > 0 && q.Options != null && q.CorrectAnswers[0] < q.Options.Count
    ? q.Options[q.CorrectAnswers[0]]
    : "";
                            isCorrect = string.Equals(s.Trim(), correctAnswerText.Trim(), StringComparison.OrdinalIgnoreCase);
                        }
                        break;
                }

                if (isCorrect) score++;

                finalResults.Add(new AnswerResult
                {
                    QuestionText = q.Text,
                    SelectedAnswer = selectedAnswerText,
                    CorrectAnswer = correctAnswerText,
                    IsCorrect = isCorrect
                });
            }

            int correctCount = score;
            int total = questions.Count;
            int wrong = total - correctCount;

            var user = new User { Username = _username };

            // Tạo ExamResult object cho View mới
            var examResult = new ExamResult
            {
                ExamName = $"{QuizSettings.SelectedSubject} - {topic} (Lớp {level})",
                Username = _username,
                Subject = QuizSettings.SelectedSubject,
                Topic = topic,
                Grade = level,
                TotalQuestions = total,
                CorrectAnswers = correctCount,
                Score = (double)correctCount / total * 10,
                Grade_Result = GetGradeClassification((double)correctCount / total * 10),
                Answers = finalResults,
                TimeSpent = totalExamSeconds - timeLeft,
                SubmitTime = DateTime.Now
            };

            // Hiển thị kết quả với AI
            try
            {
                string apiKey = ConfigurationHelper.GetGeminiApiKey();
                
                if (!string.IsNullOrWhiteSpace(apiKey) && apiKey != "YOUR_GEMINI_API_KEY_HERE")
                {
                    // Dùng View mới với AI
                    var aiService = new GeminiExplanationService(apiKey);
                    var viewModel = new ExamResultViewModel(examResult, true, aiService);
                    var resultView = new ExamResultView(viewModel);
                    resultView.ShowDialog();
                }
                else
                {
                    // Fallback: Dùng window cũ
                    var resultWindow = new Result(user, correctCount, wrong, total, finalResults, QuizSettings.SelectedSubject, topic, level);
                    resultWindow.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở kết quả: {ex.Message}\n\nSử dụng màn hình thông thường.", 
                    "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Fallback
                var resultWindow = new Result(user, correctCount, wrong, total, finalResults, QuizSettings.SelectedSubject, topic, level);
                resultWindow.ShowDialog();
            }

            this.Close();
        }

        private string GetGradeClassification(double score)
        {
            if (score >= 9.0) return "Xuất sắc";
            if (score >= 8.0) return "Giỏi";
            if (score >= 6.5) return "Khá";
            if (score >= 5.0) return "Trung bình";
            return "Yếu";
        }
    }
}
