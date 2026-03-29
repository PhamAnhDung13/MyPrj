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
    public partial class TakeExamWindow : Window
    {
        private Exam currentExam;
        private Account currentStudent;
        private DateTime startTime;
        private DispatcherTimer timer;
        private int remainingSeconds;
        private Dictionary<int, object> studentAnswers = new Dictionary<int, object>();
        private bool isSubmitted = false;

        public TakeExamWindow(Exam exam, Account student)
        {
            InitializeComponent();
            currentExam = exam;
            currentStudent = student;
            startTime = DateTime.Now;
            
            InitializeExam();
            StartTimer();
        }

        private void InitializeExam()
        {
            txtExamTitle.Text = currentExam.ExamName.ToUpper();
            txtExamInfo.Text = $"Môn: {currentExam.Subject} | Chủ đề: {currentExam.Topic} | Lớp: {currentExam.Grade}";
            txtTotalCount.Text = currentExam.Questions.Count.ToString();

            // Tạo UI cho từng câu hỏi
            for (int i = 0; i < currentExam.Questions.Count; i++)
            {
                var question = currentExam.Questions[i];
                var questionControl = CreateQuestionControl(question, i);
                questionsPanel.Children.Add(questionControl);
            }

            UpdateAnsweredCount();
        }

        private Border CreateQuestionControl(Question question, int index)
        {
            var border = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(20),
                Margin = new Thickness(0, 0, 0, 15)
            };

            var stackPanel = new StackPanel();

            // Số thứ tự và câu hỏi
            var questionText = new TextBlock
            {
                Text = $"Câu {index + 1}: {question.Text}",
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 15),
                TextWrapping = TextWrapping.Wrap
            };
            stackPanel.Children.Add(questionText);

            // Tạo control tùy theo loại câu hỏi
            switch (question.QuestionType)
            {
                case "multiple_choice":
                    AddMultipleChoiceOptions(stackPanel, question, index);
                    break;
                case "multiple_select":
                    AddMultipleSelectOptions(stackPanel, question, index);
                    break;
                case "fill_blank":
                    AddFillBlankOption(stackPanel, question, index);
                    break;
                case "true_false":
                    AddTrueFalseOptions(stackPanel, question, index);
                    break;
            }

            border.Child = stackPanel;
            return border;
        }

        private void AddMultipleChoiceOptions(StackPanel parent, Question question, int questionIndex)
        {
            var radioGroup = $"Question_{questionIndex}";
            
            for (int i = 0; i < question.Options.Count; i++)
            {
                var radio = new RadioButton
                {
                    Content = question.Options[i],
                    GroupName = radioGroup,
                    FontSize = 14,
                    Margin = new Thickness(0, 5, 0, 5),
                    Tag = new { QuestionIndex = questionIndex, OptionIndex = i }
                };
                radio.Checked += RadioButton_Checked;
                parent.Children.Add(radio);
            }
        }

        private void AddMultipleSelectOptions(StackPanel parent, Question question, int questionIndex)
        {
            var textBlock = new TextBlock
            {
                Text = "(Chọn tất cả đáp án đúng)",
                FontSize = 12,
                Foreground = Brushes.Gray,
                FontStyle = FontStyles.Italic,
                Margin = new Thickness(0, 0, 0, 10)
            };
            parent.Children.Add(textBlock);

            for (int i = 0; i < question.Options.Count; i++)
            {
                var checkBox = new CheckBox
                {
                    Content = question.Options[i],
                    FontSize = 14,
                    Margin = new Thickness(0, 5, 0, 5),
                    Tag = new { QuestionIndex = questionIndex, OptionIndex = i }
                };
                checkBox.Checked += CheckBox_Changed;
                checkBox.Unchecked += CheckBox_Changed;
                parent.Children.Add(checkBox);
            }
        }

        private void AddFillBlankOption(StackPanel parent, Question question, int questionIndex)
        {
            var textBox = new TextBox
            {
                Height = 35,
                Padding = new Thickness(10, 8, 10, 8),
                FontSize = 14,
                BorderBrush = new SolidColorBrush(Color.FromRgb(204, 204, 204)),
                BorderThickness = new Thickness(1),
                Tag = questionIndex
            };
            textBox.TextChanged += TextBox_TextChanged;
            parent.Children.Add(textBox);
        }

        private void AddTrueFalseOptions(StackPanel parent, Question question, int questionIndex)
        {
            var radioGroup = $"Question_{questionIndex}";
            
            for (int i = 0; i < question.Options.Count; i++)
            {
                var radio = new RadioButton
                {
                    Content = question.Options[i],
                    GroupName = radioGroup,
                    FontSize = 14,
                    Margin = new Thickness(0, 5, 0, 5),
                    Tag = new { QuestionIndex = questionIndex, OptionIndex = i }
                };
                radio.Checked += RadioButton_Checked;
                parent.Children.Add(radio);
            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            var radio = sender as RadioButton;
            dynamic tag = radio.Tag;
            studentAnswers[tag.QuestionIndex] = tag.OptionIndex;
            UpdateAnsweredCount();
        }

        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            dynamic tag = checkBox.Tag;
            int questionIndex = tag.QuestionIndex;
            int optionIndex = tag.OptionIndex;

            if (!studentAnswers.ContainsKey(questionIndex))
            {
                studentAnswers[questionIndex] = new List<int>();
            }

            var selectedOptions = studentAnswers[questionIndex] as List<int>;
            
            if (checkBox.IsChecked == true)
            {
                if (!selectedOptions.Contains(optionIndex))
                {
                    selectedOptions.Add(optionIndex);
                }
            }
            else
            {
                selectedOptions.Remove(optionIndex);
            }

            UpdateAnsweredCount();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            int questionIndex = (int)textBox.Tag;
            studentAnswers[questionIndex] = textBox.Text.Trim();
            UpdateAnsweredCount();
        }

        private void UpdateAnsweredCount()
        {
            int answered = studentAnswers.Count(a => {
                if (a.Value is List<int> list)
                    return list.Count > 0;
                if (a.Value is string str)
                    return !string.IsNullOrWhiteSpace(str);
                return true;
            });
            txtAnsweredCount.Text = answered.ToString();
        }

        private void StartTimer()
        {
            remainingSeconds = currentExam.TimeLimit * 60;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateTimerDisplay();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;
            UpdateTimerDisplay();

            if (remainingSeconds <= 0)
            {
                timer.Stop();
                AutoSubmitExam();
            }
            else if (remainingSeconds <= 60)
            {
                // Đổi màu đỏ khi còn 1 phút
                txtTimer.Foreground = Brushes.Yellow;
            }
        }

        private void UpdateTimerDisplay()
        {
            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;
            txtTimer.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private async void AutoSubmitExam()
        {
            if (isSubmitted) return;

            MessageBox.Show("Hết thời gian! Bài thi sẽ được tự động nộp.", "Thông báo", 
                MessageBoxButton.OK, MessageBoxImage.Information);
            
            await SubmitExam(true);
        }

        private async void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (isSubmitted) return;

            var result = MessageBox.Show("Bạn có chắc chắn muốn nộp bài?", "Xác nhận", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                timer?.Stop();
                await SubmitExam(false);
            }
        }

        private async System.Threading.Tasks.Task SubmitExam(bool isAutoSubmit)
        {
            isSubmitted = true;

            // Tính điểm
            int correctCount = 0;
            var answerResults = new List<AnswerResult>();

            for (int i = 0; i < currentExam.Questions.Count; i++)
            {
                var question = currentExam.Questions[i];
                bool isCorrect = false;
                string selectedAnswer = "";
                string correctAnswer = string.Join(", ", question.CorrectAnswers.Select(idx => question.Options[idx]));

                if (studentAnswers.ContainsKey(i))
                {
                    var answer = studentAnswers[i];
                    
                    if (answer is int selectedIndex)
                    {
                        selectedAnswer = question.Options[selectedIndex];
                        isCorrect = question.CorrectAnswers.Contains(selectedIndex);
                    }
                    else if (answer is List<int> selectedIndices)
                    {
                        selectedAnswer = string.Join(", ", selectedIndices.Select(idx => question.Options[idx]));
                        isCorrect = selectedIndices.OrderBy(x => x).SequenceEqual(question.CorrectAnswers.OrderBy(x => x));
                    }
                    else if (answer is string text)
                    {
                        selectedAnswer = text;
                        isCorrect = question.Options.Any(opt => opt.Equals(text, StringComparison.OrdinalIgnoreCase));
                    }
                }

                if (isCorrect) correctCount++;

                answerResults.Add(new AnswerResult
                {
                    QuestionText = question.Text,
                    SelectedAnswer = selectedAnswer,
                    CorrectAnswer = correctAnswer,
                    IsCorrect = isCorrect
                });
            }

            double score = ExamService.CalculateScore(correctCount, currentExam.Questions.Count);
            string gradeClassification = ExamService.GetGradeClassification(score);

            // Lưu kết quả
            var examResult = new ExamResult
            {
                ExamId = currentExam.ExamId,
                ExamName = currentExam.ExamName,
                Username = currentStudent.Username,
                StudentCode = currentStudent.StudentCode,
                Subject = currentExam.Subject,
                Topic = currentExam.Topic,
                Grade = currentExam.Grade,
                StartTime = startTime,
                SubmitTime = DateTime.Now,
                TimeSpent = (int)(DateTime.Now - startTime).TotalSeconds,
                IsAutoSubmit = isAutoSubmit,
                TotalQuestions = currentExam.Questions.Count,
                CorrectAnswers = correctCount,
                Score = score,
                Grade_Result = gradeClassification,
                Answers = answerResults,
                ExamMode = currentExam.ExamMode
            };

            await ExamService.SaveExamResultAsync(examResult);

            // Hiển thị kết quả với AI Explanation
            try
            {
                string apiKey = ConfigurationHelper.GetGeminiApiKey();
                
                if (!string.IsNullOrWhiteSpace(apiKey) && apiKey != "YOUR_GEMINI_API_KEY_HERE")
                {
                    // Dùng View mới với AI
                    var aiService = new GeminiExplanationService(apiKey);
                    var viewModel = new ExamResultViewModel(examResult, currentExam.ShowAnswersAfterSubmit, aiService);
                    var resultView = new ExamResultView(viewModel);
                    resultView.ShowDialog();
                }
                else
                {
                    // Fallback: Dùng window cũ nếu chưa config AI
                    var resultWindow = new ExamResultWindow(examResult, currentExam.ShowAnswersAfterSubmit);
                    resultWindow.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở kết quả: {ex.Message}\n\nSử dụng màn hình thông thường.", 
                    "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Fallback
                var resultWindow = new ExamResultWindow(examResult, currentExam.ShowAnswersAfterSubmit);
                resultWindow.ShowDialog();
            }

            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!isSubmitted)
            {
                var result = MessageBox.Show("Bạn chưa nộp bài! Bạn có chắc chắn muốn thoát?", "Cảnh báo", 
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    timer?.Stop();
                }
            }
        }
    }
}
