using System.Windows;
using QuizzApp;

namespace WpfApp1
{
    public partial class TeacherDashboardWindow : Window
    {
        private readonly User _teacher;

        public TeacherDashboardWindow(User teacher)
        {
            InitializeComponent();
            _teacher = teacher;
            WelcomeText.Text = $"Xin chào, Giáo viên {_teacher.Username}!";
            // Hiển thị thời lượng hiện tại
            DurationTextBox.Text = QuizzApp.QuizSettings.ExamDurationMinutes.ToString();
        }

        private void ManageQuestionBank_Click(object sender, RoutedEventArgs e)
        {
            // Khởi tạo cửa sổ quản lý ngân hàng câu hỏi
            var questionBankWindow = new QuestionBankWindow(_teacher);
            questionBankWindow.Owner = this;   // đặt TeacherDashboard là Owner
            questionBankWindow.ShowDialog();   // ShowDialog để modal
        }

        private void ViewStudentResults_Click(object sender, RoutedEventArgs e)
        {
            // Mở cửa sổ bảng xếp hạng để giáo viên xem
            var leaderboardWindow = new Leaderboard(_teacher);
            leaderboardWindow.Owner = this;
            leaderboardWindow.ShowDialog();
        }

        private void ViewStudents_Click(object sender, RoutedEventArgs e)
        {
            var win = new StudentListWindow(_teacher);
            win.Owner = this;
            win.ShowDialog();
        }

        private void SaveDuration_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(DurationTextBox.Text, out var minutes))
            {
                QuizzApp.ModernMessageBox.ShowDialog("Không hợp lệ", "Vui lòng nhập số phút hợp lệ.", "OK", owner: this);
                return;
            }
            if (minutes < 1 || minutes > 180)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Khoảng thời gian", "Thời lượng phải từ 1 đến 180 phút.", "OK", owner: this);
                return;
            }
            QuizzApp.QuizSettings.ExamDurationMinutes = minutes;
            QuizzApp.ModernMessageBox.ShowDialog("Đã lưu", $"Đã lưu thời lượng: {minutes} phút.", "OK", owner: this);
        }

        // Ví dụ: thêm câu hỏi vào môn Toán, lớp 1, chủ đề "Các số trong phạm vi 10, 20, 100"
        private void AddSampleQuestion()
        {
            string subject = "toan";
            string topic = "Các số trong phạm vi 10, 20, 100";
            string level = "1";

            var qs = QuestionBank.GetQuestions(subject, topic, level);
            if (qs != null)
            {
                // TODO: Implement logic to add a new question, as StudentListWindow does not provide NewQuestion.
                // MessageBox.Show("Đã thêm câu hỏi mới!");
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Đăng xuất: quay về màn hình đăng nhập
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

    }
}
