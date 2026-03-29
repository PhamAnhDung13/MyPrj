using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Windows.Navigation;

namespace QuizzApp
{
    public partial class Result : Window
    {
        private readonly List<AnswerResult> results;
        private User _currentUser;
        private readonly string _subject;
        private readonly string _topic;
        private readonly string _level;

        public Result(User user, int correct, int wrong, int total, List<AnswerResult> results, string subject, string topic, string level)
        {
            InitializeComponent();

            _currentUser = user; // Lưu cả User
            txtCorrect.Text = correct.ToString();
            txtWrong.Text = wrong.ToString();
            txtTotal.Text = total.ToString();

            this.results = results ?? new List<AnswerResult>();

            _subject = subject ?? string.Empty;
            _topic = topic ?? string.Empty;
            _level = level ?? string.Empty;

            var score = new UserScore(_currentUser.Username, correct)
            {
                Subject = _subject,
                Topic = _topic,
                Level = _level,
                Timestamp = System.DateTime.Now
            };
            SaveScore(score); // Lưu điểm số của User kèm metadata

            // Lưu lịch sử làm bài chi tiết
            var attempt = new AttemptRecord
            {
                Username = _currentUser.Username,
                Subject = _subject,
                Topic = _topic,
                Level = _level,
                Timestamp = System.DateTime.Now,
                Correct = correct,
                Total = total,
                Results = new List<AnswerResult>(this.results)
            };
            SaveAttempt(attempt);
        }

        private void ShowDetail_Click(object sender, RoutedEventArgs e)
        {
            var detailWin = new ResultDetail(
                this.results.Count(r => r.IsCorrect),
                this.results.Count,
                this.results
            );
            detailWin.Owner = this;
            detailWin.ShowDialog();
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            // Quay về SelectLevelWindow sẵn có, không mở thêm
            // Result is owned by MainWindow (quiz). MainWindow.Owner is SelectLevelWindow
            if (this.Owner is Window quizWin)
            {
                var selectWin = quizWin.Owner as SelectLevelWindow;
                if (selectWin != null)
                {
                    // đóng quiz và result, show lại select
                    selectWin.Show();
                    quizWin.Close();
                    this.Close();
                    return;
                }
            }

            // Fallback: vẫn mở mới nếu không tìm thấy owner chain
            var menu = new SelectLevelWindow(_currentUser);
            menu.Show();
            this.Close();
        }




        private void SaveScore(UserScore newScore)
        {
            List<UserScore> scores = LoadScores();
            // Thay vì ghi đè theo Username, ta thêm bản ghi để giữ lịch sử
            scores.Add(newScore);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(scores, options);
            File.WriteAllText("leaderboard.json", jsonString);
        }

        private List<UserScore> LoadScores()
        {
            if (File.Exists("leaderboard.json"))
            {
                string jsonString = File.ReadAllText("leaderboard.json");
                return JsonSerializer.Deserialize<List<UserScore>>(jsonString) ?? new List<UserScore>();
            }
            return new List<UserScore>();
        }

        // ====== Attempts persistence ======
        private const string AttemptsFile = "attempts.json";

        private void SaveAttempt(AttemptRecord newAttempt)
        {
            var attempts = LoadAttempts();
            attempts.Add(newAttempt);
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(attempts, options);
            File.WriteAllText(AttemptsFile, json);
        }

        public static List<AttemptRecord> LoadAttempts()
        {
            if (File.Exists(AttemptsFile))
            {
                string json = File.ReadAllText(AttemptsFile);
                return JsonSerializer.Deserialize<List<AttemptRecord>>(json) ?? new List<AttemptRecord>();
            }
            return new List<AttemptRecord>();
        }
    }
}
