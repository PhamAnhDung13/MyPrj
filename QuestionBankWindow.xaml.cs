using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Linq;

namespace QuizzApp
{
    public partial class QuestionBankWindow : Window
    {
        private const string QuestionsFilePath = "questions.json";
        private List<StoredQuestion> _questions = new List<StoredQuestion>();
        private readonly User _teacher;  // giữ thông tin giáo viên / admin
        private List<StoredQuestion> _view = new List<StoredQuestion>();

        // Constructor có tham số User
        public QuestionBankWindow(User teacher)
        {
            InitializeComponent();
            _teacher = teacher;
            if (!IsAuthorized(_teacher))
            {
                ModernMessageBox.ShowDialog("Truy cập bị từ chối", "Chỉ Giáo viên hoặc Admin mới được quyền quản lý ngân hàng đề.", owner: this);
                Close();
                return;
            }

            LoadQuestions();
            InitFilters();
            ApplyFilter();
        }

        private bool IsAuthorized(User u)
        {
            var role = (u?.Role ?? "User").Trim();
            return role.Equals("Teacher", System.StringComparison.OrdinalIgnoreCase)
                   || role.Equals("Admin", System.StringComparison.OrdinalIgnoreCase);
        }

        private void LoadQuestions()
        {
            if (File.Exists(QuestionsFilePath))
            {
                try
                {
                    string json = File.ReadAllText(QuestionsFilePath);

                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNameCaseInsensitive = true
                    };

                    _questions = JsonSerializer.Deserialize<List<StoredQuestion>>(json, options) ?? new List<StoredQuestion>();
                }
                catch (JsonException ex)
                {
                    ModernMessageBox.ShowDialog("Lỗi dữ liệu", $"Lỗi đọc file questions.json: {ex.Message}. Dữ liệu sẽ được tải lại.", owner: this);
                    _questions = new List<StoredQuestion>();
                }
            }
            else
            {
                _questions = new List<StoredQuestion>();
            }

            questionsDataGrid.ItemsSource = null;
            questionsDataGrid.ItemsSource = _questions;
        }

        private void InitFilters()
        {
            // Chủ đề/Level lấy từ dữ liệu hiện có
            FilterSubject.Items.Clear();
            FilterTopic.Items.Clear();
            FilterLevel.Items.Clear();

            var subjects = _questions.Select(q => q.Subject).Where(s => !string.IsNullOrWhiteSpace(s))
                                      .Distinct(System.StringComparer.OrdinalIgnoreCase)
                                      .OrderBy(s => s)
                                      .ToList();
            foreach (var s in subjects) FilterSubject.Items.Add(s);

            var topics = _questions.Select(q => q.Topic).Where(s => !string.IsNullOrWhiteSpace(s))
                                    .Distinct(System.StringComparer.OrdinalIgnoreCase)
                                    .OrderBy(s => s)
                                    .ToList();
            foreach (var t in topics) FilterTopic.Items.Add(t);

            var levels = _questions.Select(q => q.Level).Where(s => !string.IsNullOrWhiteSpace(s))
                                    .Distinct()
                                    .OrderBy(s => s)
                                    .ToList();
            foreach (var l in levels) FilterLevel.Items.Add(l);
        }

        private void Filter_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void RefreshFilters_Click(object sender, RoutedEventArgs e)
        {
            InitFilters();
            ApplyFilter();
        }

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            FilterSubject.SelectedIndex = -1;
            FilterTopic.SelectedIndex = -1;
            FilterLevel.SelectedIndex = -1;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string subj = FilterSubject.SelectedItem?.ToString() ?? string.Empty;
            string topic = FilterTopic.SelectedItem?.ToString() ?? string.Empty;
            string level = FilterLevel.SelectedItem?.ToString() ?? string.Empty;

            IEnumerable<StoredQuestion> query = _questions;
            if (!string.IsNullOrWhiteSpace(subj))
                query = query.Where(q => string.Equals(q.Subject, subj, System.StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(topic))
                query = query.Where(q => string.Equals(q.Topic, topic, System.StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(level))
                query = query.Where(q => string.Equals(q.Level, level, System.StringComparison.OrdinalIgnoreCase));

            _view = query.ToList();
            questionsDataGrid.ItemsSource = null;
            questionsDataGrid.ItemsSource = _view;
        }

        private void SaveQuestions()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
            File.WriteAllText(QuestionsFilePath, JsonSerializer.Serialize(_questions, options));
        }

        // ==================== THÊM CÂU HỎI ====================
        private void AddQuestion_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddQuestionWindow(null) { Owner = this };

            if (addWindow.ShowDialog() == true && addWindow.Result != null)
            {
                _questions.Add(addWindow.Result);
                SaveQuestions();
                LoadQuestions();
                MergeIntoRuntime(addWindow.Result);
                ModernMessageBox.ShowDialog("Thành công", "Thêm câu hỏi thành công!", owner: this);
            }
        }

        // ==================== SỬA CÂU HỎI ====================
        private void EditQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (questionsDataGrid.SelectedItem is StoredQuestion selectedQuestion)
            {
                var editWindow = new AddQuestionWindow(selectedQuestion) { Owner = this };

                if (editWindow.ShowDialog() == true && editWindow.Result != null)
                {
                    int idx = _questions.IndexOf(selectedQuestion);
                    if (idx >= 0)
                    {
                        _questions[idx] = editWindow.Result;
                    }

                    SaveQuestions();
                    LoadQuestions();
                    MergeIntoRuntime(editWindow.Result);
                    ModernMessageBox.ShowDialog("Thành công", "Cập nhật câu hỏi thành công!", owner: this);
                }
            }
            else
            {
                ModernMessageBox.ShowDialog("Thiếu lựa chọn", "Vui lòng chọn câu hỏi để sửa!", owner: this);
            }
        }

        // ==================== XÓA CÂU HỎI ====================
        private void DeleteQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (questionsDataGrid.SelectedItem is StoredQuestion selectedQuestion)
            {
                var confirm = ModernMessageBox.ShowDialog("Xác nhận", "Bạn có chắc muốn xóa câu hỏi này?", "Xóa", "Hủy", owner: this);
                if (confirm == true)
                {
                    _questions.Remove(selectedQuestion);
                    SaveQuestions();
                    LoadQuestions();
                }
            }
            else
            {
                ModernMessageBox.ShowDialog("Thiếu lựa chọn", "Vui lòng chọn câu hỏi để xóa!", owner: this);
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // Đăng xuất: đóng cửa sổ và quay về màn hình đăng nhập hoặc dashboard chủ nếu có
            try
            {
                if (this.Owner is WpfApp1.TeacherDashboardWindow td)
                {
                    // Có thể thêm logic clear session ở đây nếu có
                    td.Close();
                }
                // Mở màn hình đăng nhập
                var login = new LoginWindow();
                login.Show();
            }
            finally
            {
                this.Close();
            }
        }

        // Xử lý nút Quay lại ở góc trái (được tham chiếu trong XAML)
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Nếu Owner là AdminDashboard, quay về AdminDashboard
                if (this.Owner is QuizzApp.AdminDashboard adminDash)
                {
                    adminDash.Show();
                }
                // Nếu Owner là TeacherDashboard, quay về TeacherDashboard
                else if (this.Owner is WpfApp1.TeacherDashboardWindow td)
                {
                    td.Show();
                }
                // Nếu không có Owner, tạo mới TeacherDashboard
                else
                {
                    var dash = new WpfApp1.TeacherDashboardWindow(_teacher);
                    dash.Show();
                }
            }
            finally
            {
                this.Close();
            }
        }

        // Hợp nhất câu hỏi mới vào QuestionBank để có thể chơi ngay
        private void MergeIntoRuntime(StoredQuestion it)
        {
            if (it == null || it.Question == null) return;
            var subject = it.Subject ?? string.Empty;
            var topic = it.Topic ?? string.Empty;
            var level = it.Level ?? string.Empty;
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(topic) || string.IsNullOrWhiteSpace(level)) return;

            if (!QuestionBank.AllQuestions.TryGetValue(subject, out var topicsBySubject))
            {
                topicsBySubject = new Dictionary<string, Dictionary<string, List<Question>>>(System.StringComparer.OrdinalIgnoreCase);
                QuestionBank.AllQuestions[subject] = topicsBySubject;
            }
            if (!topicsBySubject.TryGetValue(topic, out var byLevel))
            {
                byLevel = new Dictionary<string, List<Question>>(System.StringComparer.OrdinalIgnoreCase);
                topicsBySubject[topic] = byLevel;
            }
            if (!byLevel.TryGetValue(level, out var list))
            {
                list = new List<Question>();
                byLevel[level] = list;
            }
            list.Add(it.Question);
        }
    }
}
