using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace QuizzApp
{
    public class AnswerResultDisplay
    {
        public string QuestionText { get; set; }
        public string SelectedAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public string ResultText => IsCorrect ? "✓ Đúng" : "✗ Sai";
        public Brush ResultColor => IsCorrect ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(244, 67, 54));
        public bool IsCorrect { get; set; }
    }

    public partial class ExamResultWindow : Window
    {
        private ExamResult result;
        private bool showAnswers;

        public ExamResultWindow(ExamResult examResult, bool showAnswerDetails)
        {
            InitializeComponent();
            result = examResult;
            showAnswers = showAnswerDetails;
            
            DisplayResult();
        }

        private void DisplayResult()
        {
            // Thông tin đề thi
            txtExamName.Text = result.ExamName;

            // Điểm số
            txtScore.Text = result.Score.ToString("F1");
            txtGrade.Text = result.Grade_Result;

            // Đổi màu theo xếp loại
            switch (result.Grade_Result)
            {
                case "Xuất sắc":
                    txtGrade.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                    break;
                case "Giỏi":
                    txtGrade.Foreground = new SolidColorBrush(Color.FromRgb(33, 150, 243));
                    break;
                case "Khá":
                    txtGrade.Foreground = new SolidColorBrush(Color.FromRgb(255, 152, 0));
                    break;
                case "Trung bình":
                    txtGrade.Foreground = new SolidColorBrush(Color.FromRgb(255, 193, 7));
                    break;
                case "Yếu":
                    txtGrade.Foreground = new SolidColorBrush(Color.FromRgb(244, 67, 54));
                    break;
            }

            // Thống kê
            txtCorrect.Text = result.CorrectAnswers.ToString();
            txtWrong.Text = (result.TotalQuestions - result.CorrectAnswers).ToString();
            
            int minutes = result.TimeSpent / 60;
            int seconds = result.TimeSpent % 60;
            txtTimeSpent.Text = $"{minutes:D2}:{seconds:D2}";

            // Chi tiết đáp án (chỉ hiện với Practice mode)
            if (showAnswers)
            {
                borderAnswerDetails.Visibility = Visibility.Visible;
                var displayAnswers = result.Answers.Select(a => new AnswerResultDisplay
                {
                    QuestionText = a.QuestionText,
                    SelectedAnswer = string.IsNullOrEmpty(a.SelectedAnswer) ? "(Không trả lời)" : a.SelectedAnswer,
                    CorrectAnswer = a.CorrectAnswer,
                    IsCorrect = a.IsCorrect
                }).ToList();

                lvAnswers.ItemsSource = displayAnswers;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
