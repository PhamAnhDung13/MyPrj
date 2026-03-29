using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace QuizzApp
{
    public static class QuizSettings
    {
        public static string SelectedLevel { get; set; } = string.Empty;
        public static string SelectedTopic { get; set; } = string.Empty;
        public static string SelectedSubject { get; set; } = string.Empty;
        public static int ExamDurationMinutes { get; set; } = 15; // mặc định 15 phút
    }

    public partial class SelectLevelWindow : Window
    {
        private User? currentUser;

        // 📌 Danh sách chủ đề theo từng lớp
        private readonly Dictionary<string, List<string>> topicsByLevel = new()
        {
            { "1", new List<string> {
                "Các số trong phạm vi 10, 20, 100",
                "Phép cộng, trừ (không nhớ, có nhớ)",
                "Đo độ dài, đo khối lượng đơn giản",
                "Hình học: hình vuông, hình tròn, hình tam giác, hình chữ nhật",
                "Làm quen với thời gian (ngày, giờ)",
                "Giải toán có lời văn đơn giản"
            }},
            { "2", new List<string> {
                "Phạm vi số đến 1000",
                "Cộng trừ có nhớ",
                "Bảng cửu chương",
                "Đo độ dài, khối lượng, dung tích",
                "Hình học cơ bản",
                "Giải toán có lời văn"
            }},
            // 👉 bổ sung thêm cho các lớp khác nếu cần
        };

        // ✅ Constructor mặc định
        public SelectLevelWindow()
        {
            InitializeComponent();
            currentUser = null; // No user logged in
            // Hide duration panel by default for non-logged in users
            if (DurationPanel != null) DurationPanel.Visibility = Visibility.Collapsed;
            UpdateUIBasedOnRole();
        }

        // Thứ tự chủ đề Toán theo lớp (phù hợp bộ sinh dữ liệu)
        private IEnumerable<string> GetMathTopicsOrder(string level)
        {
            switch (level)
            {
                case "1": return new[] { "Số đến 100", "Cộng – Trừ phạm vi 100", "So sánh số", "Phép tính đơn giản" };
                case "2": return new[] { "Số đến 1000", "Nhân – Chia phạm vi 100", "Bảng cửu chương", "Số chẵn – lẻ" };
                case "3": return new[] { "Số có nhiều chữ số", "Chia hết – chia có dư", "Phân số đơn giản", "Biểu thức số học" };
                case "4": return new[] { "Phân số mở rộng", "Hỗn số", "Tính với phân số", "Số thập phân cơ bản" };
                case "5": return new[] { "Số thập phân", "Tỉ số – Phần trăm", "Biểu thức số học", "Làm quen với biến (x)" };
                case "6": return new[] { "Số nguyên – hữu tỉ", "Lũy thừa", "Thứ tự phép tính", "Biểu thức số học" };
                case "7": return new[] { "Biểu thức đại số", "Đa thức", "Hằng đẳng thức đáng nhớ", "Phân thức đại số" };
                case "8": return new[] { "PT bậc nhất 1 ẩn", "Hệ PT bậc nhất 2 ẩn", "Hằng đẳng thức mở rộng", "Bất phương trình đơn giản" };
                case "9": return new[] { "Căn bậc hai", "PT bậc hai 1 ẩn", "Hệ phương trình", "BPT bậc nhất 2 ẩn" };
                case "10": return new[] { "Mệnh đề – Tập hợp", "Hàm số bậc nhất/bậc hai", "PT/BPT bậc nhất – bậc hai", "Giá trị tuyệt đối – Dấu tam thức" };
                case "11": return new[] { "Hàm số lượng giác", "PT lượng giác", "Dãy số – CSC/CSN", "Nhị thức Newton – Tổ hợp – Xác suất" };
                case "12": return new[] { "Hàm mũ – Logarit", "PT/BPT mũ – logarit", "Giới hạn – Đạo hàm – Cực trị", "Tích phân – Số phức" };
                default: return Array.Empty<string>();
            }
        }

        // Thứ tự chủ đề Tiếng Anh theo lớp (phù hợp bộ sinh dữ liệu)
        private IEnumerable<string> GetEnglishTopicsOrder(string level)
        {
            switch (level)
            {
                case "1": return new[] { "Alphabet & Numbers", "Colors & Objects", "Greetings", "Classroom Vocabulary" };
                case "2": return new[] { "Family & School", "Animals", "Food", "Present Simple" };
                case "3": return new[] { "Present Continuous", "Describing People/Things", "Daily Activities", "Simple Questions" };
                case "4": return new[] { "Past Simple", "Past Events", "Adjective Comparison", "Story Sequences" };
                case "5": return new[] { "Future Simple", "Present Perfect (Intro)", "Short Paragraph Writing", "Mixed Tenses (A1-A2)" };
                case "6": return new[] { "Present Simple/Continuous Review", "Hobbies & Habits", "School Topics", "Vocabulary Expansion" };
                case "7": return new[] { "Past Simple", "Near Future", "Travel/Entertainment/Health", "Writing 60–80 words" };
                case "8": return new[] { "Present Perfect", "Conditionals Type 1-2", "Environment/Science/Society", "Emails/Letters" };
                case "9": return new[] { "Tense Review", "Passive Voice", "Advanced Conditionals", "Writing 100–120 words" };
                case "10": return new[] { "Perfect Continuous", "Conditionals Type 3", "Advanced Comparisons", "Short Essays" };
                case "11": return new[] { "Reported Speech", "Relative Clauses", "Advanced Passive", "Essay 150–200 words" };
                case "12": return new[] { "Core Grammar (tenses/clauses)", "Modals & Conditionals & Reported", "Reading/Grammar/Writing/Listening", "Long Essays & Exam Prep" };
                default: return Array.Empty<string>();
            }
        }

        // ✅ Constructor khi login
        public SelectLevelWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            UpdateUIBasedOnRole();
            UpdateClassOptionsBasedOnStudentLevel();
        }

        private void UpdateUIBasedOnRole()
        {
            // Update user authentication UI
            UpdateAuthenticationUI();
            
            // Update role-based features
            if (currentUser != null && (currentUser.Role == "Admin" || currentUser.Role == "Teacher" || currentUser.Role.Contains("Giáo Viên")))
            {
                // Teacher/Admin can see all features
                if (QuestionBankButton != null) QuestionBankButton.Visibility = Visibility.Visible;
                if (DurationComboBox != null) DurationComboBox.IsEnabled = true;
                if (DurationPanel != null) DurationPanel.Visibility = Visibility.Visible;
            }
            else
            {
                // Students have limited features
                if (QuestionBankButton != null) QuestionBankButton.Visibility = Visibility.Collapsed;
                if (DurationComboBox != null) DurationComboBox.IsEnabled = false;
                if (DurationPanel != null) DurationPanel.Visibility = Visibility.Collapsed;
            }
        }
        
        private void UpdateAuthenticationUI()
        {
            try
            {
                if (currentUser != null)
                {
                    // User is logged in - show welcome message and logout button
                    if (WelcomePanel != null) WelcomePanel.Visibility = Visibility.Visible;
                    if (LoginButton != null) LoginButton.Visibility = Visibility.Collapsed;
                    if (LogoutButton != null) LogoutButton.Visibility = Visibility.Visible;
                    
                    // Update welcome text with username
                    if (WelcomeText != null) WelcomeText.Text = $"Xin chào, {currentUser.Username}!";
                }
                else
                {
                    // User is not logged in - show login button
                    if (WelcomePanel != null) WelcomePanel.Visibility = Visibility.Collapsed;
                    if (LoginButton != null) LoginButton.Visibility = Visibility.Visible;
                    if (LogoutButton != null) LogoutButton.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                // Log error but don't crash
                System.Diagnostics.Debug.WriteLine($"Error in UpdateAuthenticationUI: {ex.Message}");
            }
        }
        
        private void UpdateClassOptionsBasedOnStudentLevel()
        {
            if (currentUser == null || ClassComboBox == null) return;
            
            // Check if user is a student with a specific level
            if (currentUser.Role.Contains("Học Sinh"))
            {
                ClassComboBox.Items.Clear();
                
                if (currentUser.Role.Contains("Cap1"))
                {
                    // Cấp 1: Lớp 1-5
                    for (int i = 1; i <= 5; i++)
                    {
                        ClassComboBox.Items.Add(new ComboBoxItem { Content = $"Lớp {i}", Tag = i.ToString() });
                    }
                }
                else if (currentUser.Role.Contains("Cap2"))
                {
                    // Cấp 2: Lớp 6-9
                    for (int i = 6; i <= 9; i++)
                    {
                        ClassComboBox.Items.Add(new ComboBoxItem { Content = $"Lớp {i}", Tag = i.ToString() });
                    }
                }
                else if (currentUser.Role.Contains("Cap3"))
                {
                    // Cấp 3: Lớp 10-12
                    for (int i = 10; i <= 12; i++)
                    {
                        ClassComboBox.Items.Add(new ComboBoxItem { Content = $"Lớp {i}", Tag = i.ToString() });
                    }
                }
                else
                {
                    // Default: Show all classes if no specific level is set
                    for (int i = 1; i <= 12; i++)
                    {
                        ClassComboBox.Items.Add(new ComboBoxItem { Content = $"Lớp {i}", Tag = i.ToString() });
                    }
                }
                
                // Auto-select first item if available
                if (ClassComboBox.Items.Count > 0)
                {
                    ClassComboBox.SelectedIndex = 0;
                }
            }
            // For teachers and admins, show all classes (keep existing items)
        }

        // ===== Chọn lớp =====
        private void ClassComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClassComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                QuizSettings.SelectedLevel = selectedItem.Tag?.ToString() ?? string.Empty;

                // Nếu đã chọn môn, làm mới danh sách chủ đề theo môn (không phụ thuộc lớp)
                if (!string.IsNullOrWhiteSpace(QuizSettings.SelectedSubject))
                {
                    LoadTopicsForSelectedSubject();
                }
            }
        }


        // ===== Chọn chủ đề =====
        private void TopicComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TopicComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                QuizSettings.SelectedTopic = selectedItem.Content?.ToString() ?? string.Empty;
            }
            else if (TopicComboBox.SelectedItem != null)
            {
                // Trường hợp Items là string hoặc kiểu khác
                QuizSettings.SelectedTopic = TopicComboBox.SelectedItem?.ToString() ?? TopicComboBox.Text ?? string.Empty;
            }
        }

        // ===== Chọn môn học =====
        private void SubjectComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubjectComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Map Tag -> key trong QuestionBank
                var tag = selectedItem.Tag?.ToString() ?? string.Empty;
                string subjectKey = tag.ToLower() switch
                {
                    "math" => "toan",
                    "english" => "tienganh",
                    "physics" => "vatly",
                    "chemistry" => "hoahoc",
                    "history" => "lichsu",
                    "geography" => "dialy",
                    "vietnamese" => "tiengviet",
                    _ => tag.ToLower()
                };

                QuizSettings.SelectedSubject = subjectKey;
                LoadTopicsForSelectedSubject();
            }
        }

        // ===== Nạp Chủ đề theo Môn (+lọc theo Lớp nếu có) =====
        private void LoadTopicsForSelectedSubject()
        {
            TopicComboBox.Items.Clear();
            if (string.IsNullOrWhiteSpace(QuizSettings.SelectedSubject)) return;

            string subjKey = QuizSettings.SelectedSubject;
            string lvlFilter = QuizSettings.SelectedLevel ?? string.Empty;

            var topics = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            const string QuestionsFilePath = "questions.json";
            if (File.Exists(QuestionsFilePath))
            {
                try
                {
                    var json = File.ReadAllText(QuestionsFilePath);
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var stored = JsonSerializer.Deserialize<List<StoredQuestion>>(json, options) ?? new List<StoredQuestion>();

                    var extraTopics = stored
                        .Where(sq => sq != null
                                     && string.Equals(sq.Subject, subjKey, System.StringComparison.OrdinalIgnoreCase)
                                     && (string.IsNullOrWhiteSpace(lvlFilter) || string.Equals(sq.Level, lvlFilter, System.StringComparison.OrdinalIgnoreCase)))
                        .Select(sq => sq.Topic)
                        .Where(t => !string.IsNullOrWhiteSpace(t));

                    foreach (var t in extraTopics)
                        topics.Add(t);
                }
                catch { /* ignore */ }
            }

            // Sắp xếp theo thứ tự định nghĩa của từng môn học
            var ordered = new List<string>();
            if (!string.IsNullOrWhiteSpace(lvlFilter))
            {
                if (string.Equals(subjKey, "toan", System.StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var t in GetMathTopicsOrder(lvlFilter))
                        if (topics.Contains(t)) ordered.Add(t);
                }
                else if (string.Equals(subjKey, "tienganh", System.StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var t in GetEnglishTopicsOrder(lvlFilter))
                        if (topics.Contains(t)) ordered.Add(t);
                }
            }

            // Thêm các chủ đề còn lại (nếu có) mà không trùng
            foreach (var t in topics)
                if (!ordered.Contains(t)) ordered.Add(t);

            foreach (var t in ordered)
                TopicComboBox.Items.Add(new ComboBoxItem { Content = t });
            if (TopicComboBox.Items.Count > 0)
            {
                TopicComboBox.SelectedIndex = 0;
            }
        }

        // ===== Bắt đầu học =====
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser == null)
            {
                ModernMessageBox.ShowDialog("Thông báo", "Bạn cần đăng nhập trước khi làm bài!");
                return;
            }

            // Lấy giá trị từ UI
            string subject = QuizSettings.SelectedSubject;
            string level = QuizSettings.SelectedLevel;
            string topic = QuizSettings.SelectedTopic;

            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(level) || string.IsNullOrWhiteSpace(topic))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng chọn đầy đủ Môn, Lớp và Chủ đề!");
                return;
            }

            var questions = new List<Question>();
            const string QuestionsFilePath = "questions.json";
            if (File.Exists(QuestionsFilePath))
            {
                try
                {
                    var json = File.ReadAllText(QuestionsFilePath);
                    var stored = JsonSerializer.Deserialize<List<StoredQuestion>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<StoredQuestion>();
                    questions = stored
                        .Where(sq => sq != null && sq.Question != null
                                     && string.Equals(sq.Subject, subject, System.StringComparison.OrdinalIgnoreCase)
                                     && string.Equals(sq.Level, level, System.StringComparison.OrdinalIgnoreCase)
                                     && string.Equals(sq.Topic, topic, System.StringComparison.OrdinalIgnoreCase))
                        .Select(sq => sq.Question)
                        .ToList();
                }
                catch { /* ignore */ }
            }

            // Fallback chỉ cho môn khác ngoài toan/tienganh
            if ((questions == null || questions.Count == 0)
                && !string.Equals(subject, "toan", System.StringComparison.OrdinalIgnoreCase)
                && !string.Equals(subject, "tienganh", System.StringComparison.OrdinalIgnoreCase))
            {
                questions = QuestionBank.GetQuestions(subject, topic, level) ?? new List<Question>();
            }

            if (questions == null || questions.Count == 0)
            {
                ModernMessageBox.ShowDialog("Không có dữ liệu", "Chưa có dữ liệu cho lựa chọn này!");
                return;
            }

            // 🔀 Đảo thứ tự câu hỏi cho mỗi lần làm bài (Fisher–Yates)
            Shuffle(questions);

            var main = new MainWindow(currentUser!.Username, questions, topic, level);
            main.Owner = this; // để Result có thể quay về SelectLevelWindow mà không mở mới
            this.Hide();
            main.ShowDialog();
            this.Show();
        }

        // Fisher–Yates shuffle để đảo danh sách ngẫu nhiên, đảm bảo hiệu năng và tính ngẫu nhiên tốt
        private static void Shuffle<T>(IList<T> list)
        {
            if (list == null || list.Count <= 1) return;

            // Tạo seed ngẫu nhiên dựa trên Guid để hạn chế trùng lặp khi mở nhiều lần liên tiếp
            int seed = Guid.NewGuid().GetHashCode();
            var rng = new Random(seed);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        // ===== Bảng xếp hạng =====
        private void LeaderboardButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser == null)
            {
                ModernMessageBox.ShowDialog("Yêu cầu đăng nhập", "Bạn cần đăng nhập để xem bảng xếp hạng!");
                return;
            }

            var leaderboardWindow = new WpfApp1.Leaderboard(currentUser!);
            leaderboardWindow.Owner = this;
            leaderboardWindow.ShowDialog();
        }

        // ===== Đăng xuất =====
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            currentUser = null;
            QuizSettings.SelectedLevel = string.Empty;
            QuizSettings.SelectedTopic = string.Empty;

            // Reset UI to default state
            ClassComboBox.Items.Clear();
            // Re-add all classes for non-logged in users
            for (int i = 1; i <= 12; i++)
            {
                ClassComboBox.Items.Add(new ComboBoxItem { Content = $"Lớp {i}", Tag = i.ToString() });
            }
            ClassComboBox.SelectedItem = null;
            TopicComboBox.Items.Clear();

            UpdateUIBasedOnRole();
            ModernMessageBox.ShowDialog("Đăng xuất", "Bạn đã đăng xuất thành công!");
        }

        // ===== Đăng ký ===== (Removed - no longer needed)

        // ===== Đăng nhập =====
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            if (loginWindow.ShowDialog() == true)
            {
                currentUser = loginWindow.LoggedInUser;
                UpdateUIBasedOnRole();
                UpdateClassOptionsBasedOnStudentLevel();
            }
        }

        // ===== Ngân hàng đề =====
        private void QuestionBankButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser != null && (currentUser.Role == "Admin" || currentUser.Role == "Teacher"))
            {
                var questionBankWindow = new QuestionBankWindow(currentUser); // Pass currentUser as the teacher
                questionBankWindow.ShowDialog();
            }
        }

        // ===== Xem lại bài đã làm =====
        private void ReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser == null)
            {
                ModernMessageBox.ShowDialog("Yêu cầu đăng nhập", "Bạn cần đăng nhập để xem lại bài đã làm!");
                return;
            }

            var reviewWindow = new ReviewHistoryWindow(currentUser);
            reviewWindow.Owner = this;
            reviewWindow.ShowDialog();
        }

        // ===== Chọn thời lượng (chỉ GV/Admin được đổi) =====
        private void DurationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Nếu không phải GV/Admin: khôi phục UI về cấu hình hiện tại và thoát
            bool canEdit = currentUser != null && (currentUser.Role == "Admin" || currentUser.Role == "Teacher");
            if (!canEdit)
            {
                int targetSec = QuizSettings.ExamDurationMinutes * 60;
                foreach (var obj in DurationComboBox.Items)
                {
                    if (obj is ComboBoxItem it && string.Equals(it.Tag?.ToString(), targetSec.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        DurationComboBox.SelectedItem = it;
                        break;
                    }
                }
                return;
            }

            if (DurationComboBox.SelectedItem is ComboBoxItem selected && int.TryParse(selected.Tag?.ToString(), out var secs))
            {
                QuizSettings.ExamDurationMinutes = Math.Max(1, secs / 60);
            }
        }

    }

    // Add this class definition at the end of the file or in a separate file if you prefer.
    public class CreatedQuestion
    {
        public string Subject { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public Question? Question { get; set; }
    }
}
