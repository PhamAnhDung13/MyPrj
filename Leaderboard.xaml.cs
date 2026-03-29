using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;
using ClosedXML.Excel;
using QuizzApp;

namespace WpfApp1
{
    public partial class Leaderboard : Window
    {
        private User currentUser;

        public Leaderboard(User user)
        {
            InitializeComponent();
            currentUser = user;
            LoadLeaderboard();

            // Phân quyền: chỉ Admin mới nhìn thấy nút Reset
            if (currentUser.Role == "Admin")
            {
                ResetButton.Visibility = Visibility.Visible;
            }

            // Phân quyền: Admin và Giáo viên mới nhìn thấy nút Chi tiết và Export
            if (currentUser.Role == "Admin" || currentUser.Role == "Teacher")
            {
                DetailButton.Visibility = Visibility.Visible;
                ExportButton.Visibility = Visibility.Visible;
            }
        }

        private void LoadLeaderboard()
        {
            List<UserScore> scores = LoadScores();
            var leaderboardEntries = scores.OrderByDescending(s => s.Score)
                                           .Select((s, index) => new LeaderboardEntry
                                           {
                                               Place = index + 1,
                                               Username = s.Username,
                                               Score = s.Score
                                           }).ToList();
            LeaderboardListView.ItemsSource = leaderboardEntries;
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

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser.Role == "Admin")
            {
                if (MessageBox.Show("Bạn có chắc muốn reset bảng xếp hạng?", "Xác nhận",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    File.WriteAllText("leaderboard.json", "[]");
                    LoadLeaderboard();
                }
            }
            else
            {
                MessageBox.Show("Bạn không có quyền reset bảng xếp hạng.", "Lỗi quyền truy cập");
            }
        }

        private void DetailButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser.Role == "Admin" || currentUser.Role == "Teacher")
            {
                MessageBox.Show("Chức năng xem chi tiết User đang được phát triển.");
            }
            else
            {
                MessageBox.Show("Bạn không có quyền xem chi tiết.", "Lỗi quyền truy cập");
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            // Lấy dữ liệu từ bảng xếp hạng
            List<UserScore> scores = LoadScores();
            if (scores == null || scores.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }

            // Tạo hộp thoại lưu file
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                Title = "Lưu Bảng Xếp Hạng",
                FileName = "BảngXepHang.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Bảng Xếp Hạng");

                        // Thêm tiêu đề cột
                        worksheet.Cell(1, 1).Value = "Hạng";
                        worksheet.Cell(1, 2).Value = "Tên người dùng";
                        worksheet.Cell(1, 3).Value = "Điểm số";

                        // Ghi dữ liệu vào file
                        int row = 2;
                        foreach (var entry in scores.OrderByDescending(s => s.Score))
                        {
                            worksheet.Cell(row, 1).Value = row - 1; // Hạng
                            worksheet.Cell(row, 2).Value = entry.Username;
                            worksheet.Cell(row, 3).Value = entry.Score;
                            row++;
                        }

                        // Định dạng file Excel
                        worksheet.Columns().AdjustToContents();
                        worksheet.Range("A1:C1").Style.Font.Bold = true;

                        workbook.SaveAs(saveFileDialog.FileName);
                    }
                    MessageBox.Show("Xuất file Excel thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Đã xảy ra lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public class LeaderboardEntry
        {
            public int Place { get; set; }
            public string Username { get; set; } = string.Empty;
            public int Score { get; set; }
        }
    }

    public class UserScore
    {
        public string Username { get; set; } = string.Empty;
        public int Score { get; set; }
    }
}