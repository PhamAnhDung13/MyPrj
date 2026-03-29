using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using QuizzApp;

namespace WpfApp1
{
    public partial class StudentListWindow : Window
    {
        private readonly User _currentUser;
        private List<User> _allStudents = new();
        private List<User> _filteredStudents = new();
        private List<QuizzApp.UserScore> _allScores = new();

        public StudentListWindow(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadStudents();
            LoadScores();
            PopulateFilters();
            ApplyFilters();
        }

        private void LoadStudents()
        {
            var users = UserService.LoadUsers();
            // Lọc chỉ học sinh/user
            _allStudents = users
                .Where(u => string.Equals((u.Role ?? "User"), "Student", StringComparison.OrdinalIgnoreCase)
                         || string.Equals((u.Role ?? "User"), "User", StringComparison.OrdinalIgnoreCase))
                .OrderBy(u => u.Username)
                .ToList();
            _filteredStudents = _allStudents.ToList();
            StudentListView.ItemsSource = _filteredStudents;
        }

        private void LoadScores()
        {
            try
            {
                if (File.Exists("leaderboard.json"))
                {
                    var json = File.ReadAllText("leaderboard.json");
                    _allScores = JsonSerializer.Deserialize<List<QuizzApp.UserScore>>(json) ?? new List<QuizzApp.UserScore>();
                }
                else
                {
                    _allScores = new List<QuizzApp.UserScore>();
                }
            }
            catch
            {
                _allScores = new List<QuizzApp.UserScore>();
            }
        }

        private void PopulateFilters()
        {
            // Lớp (Level)
            var levels = _allScores.Select(s => s.Level)
                                   .Where(l => !string.IsNullOrWhiteSpace(l))
                                   .Distinct()
                                   .OrderBy(l => l)
                                   .ToList();
            levels.Insert(0, "Tất cả");
            LevelFilter.ItemsSource = levels;
            LevelFilter.SelectedIndex = 0;

            // Chủ đề (Topic)
            var topics = _allScores.Select(s => s.Topic)
                                   .Where(t => !string.IsNullOrWhiteSpace(t))
                                   .Distinct()
                                   .OrderBy(t => t)
                                   .ToList();
            topics.Insert(0, "Tất cả");
            TopicFilter.ItemsSource = topics;
            TopicFilter.SelectedIndex = 0;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            LoadStudents();
            LoadScores();
            PopulateFilters();
            ApplyFilters();
        }

        private void ViewDetail_Click(object sender, RoutedEventArgs e)
        {
            var selected = StudentListView.SelectedItem as User;
            if (selected == null)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Thiếu lựa chọn", "Hãy chọn một học sinh trước.", owner: this);
                return;
            }
            OpenDetail(selected);
        }

        private void StudentListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (StudentListView.SelectedItem is User u)
            {
                OpenDetail(u);
            }
        }

        private void OpenDetail(User student)
        {
            var win = new StudentDetailWindow(_currentUser, student);
            win.Owner = this;
            win.ShowDialog();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ApplyFilters()
        {
            var q = (SearchBox.Text ?? string.Empty).Trim().ToLowerInvariant();
            string selectedLevel = LevelFilter.SelectedItem as string ?? "Tất cả";
            string selectedTopic = TopicFilter.SelectedItem as string ?? "Tất cả";

            bool FilterByScore(User u)
            {
                // Nếu không chọn gì cụ thể -> không lọc theo điểm
                bool needLevel = !string.Equals(selectedLevel, "Tất cả", StringComparison.OrdinalIgnoreCase);
                bool needTopic = !string.Equals(selectedTopic, "Tất cả", StringComparison.OrdinalIgnoreCase);

                if (!needLevel && !needTopic) return true;

                // Tồn tại một bản ghi điểm của user thỏa cả hai điều kiện (nếu được yêu cầu)
                return _allScores.Any(s =>
                    string.Equals(s.Username, u.Username, StringComparison.OrdinalIgnoreCase) &&
                    (!needLevel || string.Equals(s.Level ?? string.Empty, selectedLevel, StringComparison.OrdinalIgnoreCase)) &&
                    (!needTopic || string.Equals(s.Topic ?? string.Empty, selectedTopic, StringComparison.OrdinalIgnoreCase))
                );
            }

            _filteredStudents = _allStudents.Where(u =>
                    (string.IsNullOrWhiteSpace(q)
                        || (u.Username ?? string.Empty).ToLowerInvariant().Contains(q)
                        || (u.Email ?? string.Empty).ToLowerInvariant().Contains(q))
                    && FilterByScore(u)
                )
                .OrderBy(u => u.Username)
                .ToList();

            StudentListView.ItemsSource = _filteredStudents;
        }

        private void LevelFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void TopicFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
    }
}
