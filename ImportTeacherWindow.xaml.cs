using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;

namespace QuizzApp
{
    public class ImportedTeacherDisplay
    {
        public string TeacherCode { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public List<string> AllowedSubjects { get; set; }
        public string AllowedSubjectsStr => string.Join(", ", AllowedSubjects);
        public string GradeRange { get; set; }
    }

    public partial class ImportTeacherWindow : Window
    {
        private string selectedFilePath = string.Empty;
        private List<Account> importedTeachers = new List<Account>();

        public ImportTeacherWindow()
        {
            InitializeComponent();
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel chứa danh sách giáo viên"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                selectedFilePath = openFileDialog.FileName;
                txtFilePath.Text = selectedFilePath;
                btnImport.IsEnabled = true;
                borderResult.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnDownloadTemplate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Lưu file mẫu",
                    FileName = "Teacher_Import_Template.xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    ExcelImportService.CreateSampleExcelTemplate(saveFileDialog.FileName);
                    MessageBox.Show($"Đã tạo file mẫu thành công!\n\nĐường dẫn: {saveFileDialog.FileName}", 
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo file mẫu: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Vui lòng chọn file Excel!", "Cảnh báo", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Import từ Excel
                var (imported, errors) = ExcelImportService.ImportTeachersFromExcel(selectedFilePath);
                
                // Lọc bỏ các giáo viên đã tồn tại trong hệ thống
                var existingAccounts = await UserService.LoadAccountsAsync();
                var existingTeacherCodes = existingAccounts
                    .Where(a => a.Role == "Teacher")
                    .Select(a => a.TeacherCode)
                    .ToHashSet();

                var existingUsernames = existingAccounts
                    .Select(a => a.Username)
                    .ToHashSet();

                var newTeachers = new List<Account>();
                foreach (var teacher in imported)
                {
                    if (existingTeacherCodes.Contains(teacher.TeacherCode))
                    {
                        errors.Add($"Mã giáo viên '{teacher.TeacherCode}' đã tồn tại trong hệ thống, bỏ qua");
                        continue;
                    }

                    if (existingUsernames.Contains(teacher.Username))
                    {
                        errors.Add($"Username '{teacher.Username}' đã tồn tại trong hệ thống, bỏ qua");
                        continue;
                    }

                    newTeachers.Add(teacher);
                }

                // Lưu các giáo viên mới vào hệ thống
                foreach (var teacher in newTeachers)
                {
                    await UserService.SaveAccountAsync(teacher);
                }

                importedTeachers = newTeachers;

                // Hiển thị kết quả
                borderResult.Visibility = Visibility.Visible;
                txtSuccessCount.Text = newTeachers.Count.ToString();
                txtErrorCount.Text = errors.Count.ToString();

                if (errors.Count > 0)
                {
                    borderErrors.Visibility = Visibility.Visible;
                    txtErrors.Text = string.Join("\n", errors);
                }
                else
                {
                    borderErrors.Visibility = Visibility.Collapsed;
                }

                // Hiển thị danh sách giáo viên đã import
                var displayTeachers = newTeachers.Select(t => new ImportedTeacherDisplay
                {
                    TeacherCode = t.TeacherCode,
                    FullName = t.FullName,
                    Username = t.Username,
                    AllowedSubjects = t.AllowedSubjects,
                    GradeRange = t.GradeRange
                }).ToList();

                lvImportedTeachers.ItemsSource = displayTeachers;

                if (newTeachers.Count > 0)
                {
                    MessageBox.Show($"Import thành công {newTeachers.Count} giáo viên!", "Thành công", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Không có giáo viên mới nào được import!", "Thông báo", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi import: {ex.Message}", "Lỗi", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
