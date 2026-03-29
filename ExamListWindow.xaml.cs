using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QuizzApp
{
    public class ExamDisplay
    {
        public Exam Exam { get; set; }
        public string ExamName => Exam.ExamName;
        public string Subject => Exam.Subject;
        public string Topic => Exam.Topic;
        public string Grade => Exam.Grade;
        public int TimeLimit => Exam.TimeLimit;
        public int QuestionCount => Exam.Questions.Count;
        public string ModeText => Exam.ExamMode == "OneTime" ? "Thi 1 lần" : "Luyện tập";
        public Brush ModeBadgeColor => Exam.ExamMode == "OneTime" 
            ? new SolidColorBrush(Color.FromRgb(244, 67, 54)) 
            : new SolidColorBrush(Color.FromRgb(76, 175, 80));
        public bool HasTaken { get; set; }
        public string StatusText => HasTaken ? "Đã thi" : "Chưa thi";
        public Brush StatusBadgeColor => HasTaken 
            ? new SolidColorBrush(Color.FromRgb(158, 158, 158)) 
            : new SolidColorBrush(Color.FromRgb(33, 150, 243));
        public bool CanTakeExam => !HasTaken || Exam.AllowMultipleAttempts;
        public string ButtonText => HasTaken && Exam.AllowMultipleAttempts ? "Thi lại" : "Bắt đầu thi";
        public Brush ButtonColor => CanTakeExam 
            ? new SolidColorBrush(Color.FromRgb(0, 188, 212)) 
            : new SolidColorBrush(Color.FromRgb(189, 189, 189));
    }

    public partial class ExamListWindow : Window
    {
        private Account currentStudent;
        private List<ExamDisplay> allExams = new List<ExamDisplay>();

        public ExamListWindow(Account student)
        {
            InitializeComponent();
            currentStudent = student;
            InitializeFilters();
            LoadExams();
        }

        private void InitializeFilters()
        {
            // Môn học
            cmbFilterSubject.Items.Add("Tất cả");
            foreach (var subject in QuestionBank.AllQuestions.Keys)
            {
                cmbFilterSubject.Items.Add(subject);
            }
            cmbFilterSubject.SelectedIndex = 0;

            // Lớp
            cmbFilterGrade.Items.Add("Tất cả");
            for (int i = 1; i <= 12; i++)
            {
                cmbFilterGrade.Items.Add(i.ToString());
            }
            cmbFilterGrade.SelectedIndex = 0;
        }

        private async void LoadExams()
        {
            try
            {
                var exams = await ExamService.LoadAvailableExamsAsync();
                allExams.Clear();

                foreach (var exam in exams)
                {
                    bool hasTaken = await ExamService.HasStudentTakenExamAsync(currentStudent.Username, exam.ExamId);
                    allExams.Add(new ExamDisplay
                    {
                        Exam = exam,
                        HasTaken = hasTaken
                    });
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách đề thi: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            var filtered = allExams.AsEnumerable();

            // Filter by subject
            if (cmbFilterSubject.SelectedIndex > 0)
            {
                string subject = cmbFilterSubject.SelectedItem.ToString();
                filtered = filtered.Where(e => e.Subject == subject);
            }

            // Filter by grade
            if (cmbFilterGrade.SelectedIndex > 0)
            {
                string grade = cmbFilterGrade.SelectedItem.ToString();
                filtered = filtered.Where(e => e.Grade == grade);
            }

            icExams.ItemsSource = filtered.ToList();
        }

        private void CmbFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadExams();
        }

        private async void BtnTakeExam_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var examDisplay = button.Tag as ExamDisplay;

            if (examDisplay == null) return;

            // Kiểm tra nếu đã thi và không cho phép thi lại
            if (examDisplay.HasTaken && !examDisplay.Exam.AllowMultipleAttempts)
            {
                MessageBox.Show("Bạn đã hoàn thành đề thi này. Đề thi chỉ cho phép thi 1 lần!", 
                    "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn sắp bắt đầu làm bài thi:\n\n" +
                $"Tên: {examDisplay.ExamName}\n" +
                $"Số câu hỏi: {examDisplay.QuestionCount}\n" +
                $"Thời gian: {examDisplay.TimeLimit} phút\n" +
                $"Chế độ: {examDisplay.ModeText}\n\n" +
                $"Bạn có muốn tiếp tục?",
                "Xác nhận",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var takeExamWindow = new TakeExamWindow(examDisplay.Exam, currentStudent);
                takeExamWindow.ShowDialog();

                // Refresh lại danh sách sau khi thi xong
                await Task.Run(() => LoadExams());
            }
        }
    }
}
