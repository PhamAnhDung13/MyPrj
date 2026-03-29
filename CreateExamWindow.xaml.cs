using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using QuizzApp.Services;

namespace QuizzApp
{
    public class SelectableQuestion
    {
        public Question Question { get; set; }
        public bool IsSelected { get; set; }
        public string Text => Question.Text;
        public string QuestionType => Question.QuestionType;
        public List<string> Options => Question.Options;
    }

    public partial class CreateExamWindow : Window
    {
        private Account currentTeacher;
        private List<SelectableQuestion> allQuestions = new List<SelectableQuestion>();

        public CreateExamWindow(Account teacher)
        {
            InitializeComponent();
            currentTeacher = teacher;
            LoadSubjects();
            
            // Load grades ngay từ đầu
            LoadGrades();
        }

        private void LoadSubjects()
        {
            cmbSubject.Items.Clear();
            
            // Chỉ load môn học mà Teacher được phép
            foreach (var subject in currentTeacher.AllowedSubjects)
            {
                cmbSubject.Items.Add(subject);
            }

            if (cmbSubject.Items.Count > 0)
            {
                cmbSubject.SelectedIndex = 0;
            }
        }

        private void CmbSubject_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSubject.SelectedItem == null) return;

            string subject = cmbSubject.SelectedItem.ToString();
            LoadTopics(subject);
        }

        private void LoadTopics(string subject)
        {
            cmbTopic.Items.Clear();

            if (QuestionBank.AllQuestions.ContainsKey(subject))
            {
                foreach (var topic in QuestionBank.AllQuestions[subject].Keys)
                {
                    cmbTopic.Items.Add(topic);
                }
            }

            if (cmbTopic.Items.Count > 0)
            {
                cmbTopic.SelectedIndex = 0;
            }
        }

        private void CmbTopic_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTopic.SelectedItem == null) return;

            LoadGrades();
        }

        private void LoadGrades()
        {
            cmbGrade.Items.Clear();

            // Parse GradeRange của Teacher (ví dụ: "1-3", "4-5")
            var gradeRange = currentTeacher.GradeRange;
            if (string.IsNullOrEmpty(gradeRange))
            {
                // Nếu không có giới hạn, cho phép tất cả
                for (int i = 1; i <= 12; i++)
                {
                    cmbGrade.Items.Add(i.ToString());
                }
            }
            else
            {
                var parts = gradeRange.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out int start) && int.TryParse(parts[1], out int end))
                {
                    for (int i = start; i <= end; i++)
                    {
                        cmbGrade.Items.Add(i.ToString());
                    }
                }
            }

            if (cmbGrade.Items.Count > 0)
            {
                cmbGrade.SelectedIndex = 0;
            }
        }

        private void CmbGrade_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbGrade.SelectedItem == null) return;

            LoadQuestions();
        }

        private void LoadQuestions()
        {
            allQuestions.Clear();

            if (cmbSubject.SelectedItem == null || cmbTopic.SelectedItem == null || cmbGrade.SelectedItem == null)
            {
                txtQuestionInfo.Text = "Chọn môn học, chủ đề và lớp để xem câu hỏi";
                lvQuestions.ItemsSource = null;
                UpdateSelectedCount();
                return;
            }

            string subject = cmbSubject.SelectedItem.ToString();
            string topic = cmbTopic.SelectedItem.ToString();
            string grade = cmbGrade.SelectedItem.ToString();

            if (QuestionBank.AllQuestions.ContainsKey(subject) &&
                QuestionBank.AllQuestions[subject].ContainsKey(topic) &&
                QuestionBank.AllQuestions[subject][topic].ContainsKey(grade))
            {
                var questions = QuestionBank.AllQuestions[subject][topic][grade];
                foreach (var q in questions)
                {
                    allQuestions.Add(new SelectableQuestion { Question = q, IsSelected = false });
                }
                
                txtQuestionInfo.Text = $"Môn: {subject} | Chủ đề: {topic} | Lớp: {grade} | Tổng số câu hỏi: {allQuestions.Count}";
            }
            else
            {
                txtQuestionInfo.Text = $"Không có câu hỏi nào cho Môn: {subject}, Chủ đề: {topic}, Lớp: {grade}";
            }

            lvQuestions.ItemsSource = null;
            lvQuestions.ItemsSource = allQuestions;
            UpdateSelectedCount();
        }

        private void BtnSelectAll_Click(object sender, RoutedEventArgs e)
        {
            bool selectAll = allQuestions.Any(q => !q.IsSelected);
            
            foreach (var q in allQuestions)
            {
                q.IsSelected = selectAll;
            }

            lvQuestions.ItemsSource = null;
            lvQuestions.ItemsSource = allQuestions;
            UpdateSelectedCount();
        }

        private void QuestionCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            UpdateSelectedCount();
        }

        private void UpdateSelectedCount()
        {
            int selectedCount = allQuestions.Count(q => q.IsSelected);
            int totalCount = allQuestions.Count;
            
            txtSelectedCount.Text = selectedCount.ToString();
            txtTotalCount.Text = totalCount.ToString();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(txtExamName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đề thi!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtTimeLimit.Text, out int timeLimit) || timeLimit <= 0)
            {
                MessageBox.Show("Thời gian làm bài không hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedQuestions = allQuestions.Where(q => q.IsSelected).Select(q => q.Question).ToList();
            if (selectedQuestions.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 câu hỏi!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Tạo đề thi
            var exam = new Exam
            {
                ExamName = txtExamName.Text.Trim(),
                Subject = cmbSubject.SelectedItem.ToString(),
                Topic = cmbTopic.SelectedItem.ToString(),
                Grade = cmbGrade.SelectedItem.ToString(),
                CreatedBy = currentTeacher.Username,
                TimeLimit = timeLimit,
                Questions = selectedQuestions
            };

            // Xác định chế độ thi
            if (cmbExamMode.SelectedIndex == 0) // OneTime
            {
                exam.ExamMode = "OneTime";
                exam.ShowAnswersAfterSubmit = false;
                exam.AllowMultipleAttempts = false;
            }
            else // Practice
            {
                exam.ExamMode = "Practice";
                exam.ShowAnswersAfterSubmit = true;
                exam.AllowMultipleAttempts = true;
            }

            try
            {
                await ExamService.SaveExamAsync(exam);
                MessageBox.Show($"Đã tạo đề thi thành công!\n\nTên: {exam.ExamName}\nSố câu hỏi: {selectedQuestions.Count}\nThời gian: {timeLimit} phút", 
                    "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu đề thi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void BtnImportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Mở hộp thoại chọn file
                var openFileDialog = new OpenFileDialog
                {
                    Title = "Chọn file Excel để import câu hỏi",
                    Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                    FilterIndex = 1
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    // Disable nút để tránh click nhiều lần
                    btnImportExcel.IsEnabled = false;
                    btnImportExcel.Content = "⏳ Đang import...";

                    // Import câu hỏi
                    var importedQuestions = await ExcelService.ImportQuestionsFromExcelAsync(openFileDialog.FileName);

                    if (importedQuestions.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy câu hỏi hợp lệ trong file Excel!", 
                            "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Thêm vào danh sách hiện tại
                    foreach (var question in importedQuestions)
                    {
                        allQuestions.Add(new SelectableQuestion 
                        { 
                            Question = question, 
                            IsSelected = false 
                        });
                    }

                    // Refresh ListView
                    lvQuestions.ItemsSource = null;
                    lvQuestions.ItemsSource = allQuestions;
                    UpdateSelectedCount();

                    // Cập nhật thông tin
                    txtQuestionInfo.Text = $"Đã import {importedQuestions.Count} câu hỏi từ Excel. Tổng: {allQuestions.Count} câu hỏi";

                    MessageBox.Show($"Import thành công {importedQuestions.Count} câu hỏi!", 
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Không thể đọc file Excel!\n\n" +
                    $"Lỗi: {ex.Message}\n\n" +
                    "Giải pháp:\n" +
                    "1. Đóng file Excel nếu đang mở trong Excel\n" +
                    "2. Kiểm tra file không bị khóa bởi chương trình khác\n" +
                    "3. Thử copy file sang vị trí khác và import lại", 
                    "Lỗi đọc file", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi import: {ex.Message}", 
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnImportExcel.IsEnabled = true;
                btnImportExcel.Content = "📥 Import Excel";
            }
        }

        private async void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (allQuestions.Count == 0)
                {
                    MessageBox.Show("Không có câu hỏi nào để export!", 
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Mở hộp thoại lưu file
                var saveFileDialog = new SaveFileDialog
                {
                    Title = "Lưu danh sách câu hỏi",
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FilterIndex = 1,
                    FileName = $"CauHoi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    // Disable nút
                    btnExportExcel.IsEnabled = false;
                    btnExportExcel.Content = "⏳ Đang export...";

                    // Export câu hỏi
                    var questionsToExport = allQuestions.Select(sq => sq.Question).ToList();
                    await ExcelService.ExportQuestionsToExcelAsync(questionsToExport, saveFileDialog.FileName);

                    MessageBox.Show($"Export thành công {questionsToExport.Count} câu hỏi!\n\nFile: {saveFileDialog.FileName}", 
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi export: {ex.Message}", 
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnExportExcel.IsEnabled = true;
                btnExportExcel.Content = "📤 Export Excel";
            }
        }

        private async void BtnDownloadSample_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Mở hộp thoại lưu file
                var saveFileDialog = new SaveFileDialog
                {
                    Title = "Lưu file Excel mẫu",
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FilterIndex = 1,
                    FileName = "MauCauHoi.xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    // Disable nút
                    btnDownloadSample.IsEnabled = false;
                    btnDownloadSample.Content = "⏳ Đang tạo...";

                    // Tạo file mẫu
                    await ExcelService.CreateSampleExcelAsync(saveFileDialog.FileName);

                    MessageBox.Show($"Đã tạo file mẫu thành công!\n\nFile: {saveFileDialog.FileName}\n\n" +
                        "Bạn có thể mở file này để xem cấu trúc và điền câu hỏi của mình.", 
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo file mẫu: {ex.Message}", 
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnDownloadSample.IsEnabled = true;
                btnDownloadSample.Content = "📄 Tải file mẫu";
            }
        }
    }
}
