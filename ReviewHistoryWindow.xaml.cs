using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace QuizzApp
{
    public partial class ReviewHistoryWindow : Window
    {
        private readonly User _currentUser;

        public ReviewHistoryWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadData();
        }

        private void LoadData()
        {
            var attempts = Result.LoadAttempts();
            var filtered = attempts
                .Where(a => a.Username.Equals(_currentUser.Username, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Optional additional filters if user has already selected these
            if (!string.IsNullOrWhiteSpace(QuizSettings.SelectedSubject))
                filtered = filtered.Where(a => string.Equals(a.Subject, QuizSettings.SelectedSubject, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(QuizSettings.SelectedTopic))
                filtered = filtered.Where(a => string.Equals(a.Topic, QuizSettings.SelectedTopic, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(QuizSettings.SelectedLevel))
                filtered = filtered.Where(a => string.Equals(a.Level, QuizSettings.SelectedLevel, StringComparison.OrdinalIgnoreCase)).ToList();

            // Order by recent first
            filtered = filtered.OrderByDescending(a => a.Timestamp).ToList();

            dgAttempts.ItemsSource = filtered;
        }

        private void ViewDetail_Click(object sender, RoutedEventArgs e)
        {
            if (dgAttempts.SelectedItem is AttemptRecord attempt)
            {
                var detailWin = new ResultDetail(
                    attempt.Results.Count(r => r.IsCorrect),
                    attempt.Results.Count,
                    attempt.Results
                );
                detailWin.Owner = this;
                detailWin.ShowDialog();
            }
            else
            {
                MessageBox.Show("Hãy chọn một bài trong danh sách để xem chi tiết.");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
