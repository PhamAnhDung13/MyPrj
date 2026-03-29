using System;
using System.Linq;
using System.Windows;
using WpfApp1;

namespace QuizzApp
{
    public partial class AdminDashboard : Window
    {
        private Account currentAdmin;

        public AdminDashboard(Account admin)
        {
            InitializeComponent();
            currentAdmin = admin;
            txtWelcome.Text = $"Xin chào, {admin.FullName ?? admin.Username}";
            LoadStatistics();
        }

        private async void LoadStatistics()
        {
            try
            {
                // Load accounts
                var accounts = await UserService.LoadAccountsAsync();
                txtTotalAccounts.Text = accounts.Count.ToString();
                txtTotalTeachers.Text = accounts.Count(a => a.Role == "Teacher").ToString();
                txtTotalStudents.Text = accounts.Count(a => a.Role == "Student").ToString();

                // Load exams
                var exams = await ExamService.LoadExamsAsync();
                txtTotalExams.Text = exams.Count.ToString();
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể tải thống kê: {ex.Message}", owner: this);
            }
        }

        private void BtnImportTeachers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var importWindow = new ImportTeacherWindow();
                importWindow.Owner = this;
                importWindow.ShowDialog();
                LoadStatistics(); // Refresh stats after import
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể mở cửa sổ Import: {ex.Message}", owner: this);
            }
        }

        private void BtnUserManagement_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Convert Account to User for old UserManagementWindow
                var tempUser = new User 
                { 
                    Username = currentAdmin.Username, 
                    Role = currentAdmin.Role 
                };
                
                var userManagementWindow = new UserManagementWindow(tempUser);
                userManagementWindow.Owner = this;
                userManagementWindow.ShowDialog();
                LoadStatistics(); // Refresh stats
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể mở Quản lý tài khoản: {ex.Message}", owner: this);
            }
        }

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var statisticsWindow = new StatisticsWindow();
                statisticsWindow.Owner = this;
                statisticsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể mở Thống kê: {ex.Message}", owner: this);
            }
        }

        private void BtnQuestionBank_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Convert Account to User for QuestionBankWindow
                var tempUser = new User 
                { 
                    Username = currentAdmin.Username, 
                    Role = currentAdmin.Role 
                };
                
                var questionBankWindow = new QuestionBankWindow(tempUser);
                questionBankWindow.Owner = this;
                questionBankWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể mở Ngân hàng câu hỏi: {ex.Message}", owner: this);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = QuizzApp.ModernMessageBox.ShowDialog("Xác nhận", "Bạn có chắc chắn muốn đăng xuất?", "Có", "Không", owner: this);
            if (result == true)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}
