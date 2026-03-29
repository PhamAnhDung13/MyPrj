using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using QuizzApp;

namespace WpfApp1
{
    public partial class StudentDetailWindow : Window
    {
        private readonly User _currentUser;
        private readonly User _student;

        public StudentDetailWindow(User currentUser, User student)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _student = student;
            LoadStudentInfo();
            LoadScores();
        }

        private void LoadStudentInfo()
        {
            LblUsername.Text = _student.Username;
            LblEmail.Text = string.IsNullOrWhiteSpace(_student.Email) ? "(Chưa có)" : _student.Email;
            LblGender.Text = string.IsNullOrWhiteSpace(_student.Gender) ? "(Chưa có)" : _student.Gender;
            LblRole.Text = string.IsNullOrWhiteSpace(_student.Role) ? "User" : _student.Role;
        }

        private class ScoreEntry
        {
            public int Index { get; set; }
            public int Score { get; set; }
        }

        private void LoadScores()
        {
            try
            {
                var list = new List<ScoreEntry>();
                if (File.Exists("leaderboard.json"))
                {
                    var json = File.ReadAllText("leaderboard.json");
                    var scores = JsonSerializer.Deserialize<List<QuizzApp.UserScore>>(json) ?? new List<QuizzApp.UserScore>();
                    var userScores = scores.Where(s => string.Equals(s.Username, _student.Username, StringComparison.OrdinalIgnoreCase))
                                           .Select((s, i) => new ScoreEntry { Index = i + 1, Score = s.Score })
                                           .ToList();
                    list = userScores;
                }
                ScoreList.ItemsSource = list;
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Lỗi đọc lịch sử điểm: {ex.Message}", owner: this);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
