using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QuizzApp
{
    public class ExamManageDisplay
    {
        public Exam Exam { get; set; }
        public string ExamName => Exam.ExamName;
        public string Subject => Exam.Subject;
        public string Grade => Exam.Grade;
        public int QuestionCount => Exam.Questions.Count;
        public string TimeLimitText => $"{Exam.TimeLimit} phút";
        public string ModeText => Exam.ExamMode == "OneTime" ? "Thi 1 lần" : "Luyện tập";
        public string StatusText => Exam.IsActive ? "Hoạt động" : "Tạm dừng";
        public Brush StatusColor => Exam.IsActive 
            ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) 
            : new SolidColorBrush(Color.FromRgb(244, 67, 54));
        public string ToggleText => Exam.IsActive ? "Tạm dừng" : "Kích hoạt";
        public Brush ToggleColor => Exam.IsActive 
            ? new SolidColorBrush(Color.FromRgb(255, 152, 0)) 
            : new SolidColorBrush(Color.FromRgb(76, 175, 80));
        public int AttemptCount { get; set; }
    }

    public partial class ManageExamsWindow : Window
    {
        private Account currentTeacher;
        private List<ExamManageDisplay> examDisplays = new List<ExamManageDisplay>();

        public ManageExamsWindow(Account teacher)
        {
            InitializeComponent();
            currentTeacher = teacher;
            LoadExams();
        }

        private async void LoadExams()
        {
            try
            {
                var exams = await ExamService.LoadExamsByTeacherAsync(currentTeacher.Username);
                var allResults = await ExamService.LoadExamResultsAsync();

                examDisplays.Clear();
                foreach (var exam in exams)
                {
                    int attemptCount = allResults.Count(r => r.ExamId == exam.ExamId);
                    examDisplays.Add(new ExamManageDisplay
                    {
                        Exam = exam,
                        AttemptCount = attemptCount
                    });
                }

                lvExams.ItemsSource = examDisplays;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách đề thi: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            txtTotalExams.Text = examDisplays.Count.ToString();
            txtActiveExams.Text = examDisplays.Count(e => e.Exam.IsActive).ToString();
            txtTotalAttempts.Text = examDisplays.Sum(e => e.AttemptCount).ToString();
        }

        private void BtnCreateExam_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new CreateExamWindow(currentTeacher);
            if (createWindow.ShowDialog() == true)
            {
                LoadExams();
            }
        }

        private void BtnViewExam_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var display = button.Tag as ExamManageDisplay;

            if (display == null) return;

            var message = $"Thông tin đề thi:\n\n" +
                         $"Tên: {display.Exam.ExamName}\n" +
                         $"Môn: {display.Exam.Subject}\n" +
                         $"Chủ đề: {display.Exam.Topic}\n" +
                         $"Lớp: {display.Exam.Grade}\n" +
                         $"Số câu hỏi: {display.QuestionCount}\n" +
                         $"Thời gian: {display.Exam.TimeLimit} phút\n" +
                         $"Chế độ: {display.ModeText}\n" +
                         $"Trạng thái: {display.StatusText}\n" +
                         $"Lượt thi: {display.AttemptCount}\n" +
                         $"Ngày tạo: {display.Exam.CreatedDate:dd/MM/yyyy HH:mm}";

            MessageBox.Show(message, "Chi tiết đề thi", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void BtnToggleExam_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var display = button.Tag as ExamManageDisplay;

            if (display == null) return;

            var action = display.Exam.IsActive ? "tạm dừng" : "kích hoạt";
            var result = MessageBox.Show($"Bạn có chắc chắn muốn {action} đề thi '{display.ExamName}'?", 
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    display.Exam.IsActive = !display.Exam.IsActive;
                    await ExamService.SaveExamAsync(display.Exam);
                    LoadExams();
                    MessageBox.Show($"Đã {action} đề thi thành công!", "Thành công", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi {action} đề thi: {ex.Message}", "Lỗi", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void BtnDeleteExam_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var display = button.Tag as ExamManageDisplay;

            if (display == null) return;

            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa đề thi '{display.ExamName}'?\n\n" +
                $"Lưu ý: Hành động này không thể hoàn tác!", 
                "Xác nhận xóa", 
                MessageBoxButton.YesNo, 
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await ExamService.DeleteExamAsync(display.Exam.ExamId);
                    LoadExams();
                    MessageBox.Show("Đã xóa đề thi thành công!", "Thành công", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa đề thi: {ex.Message}", "Lỗi", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                // Đóng cửa sổ hiện tại và mở lại màn hình đăng nhập
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                
                // Đóng tất cả các cửa sổ khác
                foreach (Window window in Application.Current.Windows)
                {
                    if (window != loginWindow)
                    {
                        window.Close();
                    }
                }
            }
        }
    }
}
