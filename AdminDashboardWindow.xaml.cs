using System.Windows;
using QuizzApp;

namespace WpfApp1
{
    public partial class AdminDashboardWindow : Window
    {
        private readonly User _admin;

        public AdminDashboardWindow(User admin)
        {
            InitializeComponent();
            _admin = admin;
            WelcomeText.Text = $"Xin chào, Admin {_admin.Username}!";
        }

        private void ManageQuestionBank_Click(object sender, RoutedEventArgs e)
        {
            var questionBankWindow = new QuizzApp.QuestionBankWindow(_admin);
            questionBankWindow.Owner = this;   // đặt AdminDashboard là Owner
            questionBankWindow.ShowDialog();   // ShowDialog để modal
        }

        private void ManageAccounts_Click(object sender, RoutedEventArgs e)
        {
            var userManagementWindow = new UserManagementWindow(_admin);
            userManagementWindow.Owner = this;
            userManagementWindow.ShowDialog();
        }

        private void ViewStudentResults_Click(object sender, RoutedEventArgs e)
        {
            // Mở cửa sổ bảng xếp hạng để giáo viên xem
            var leaderboardWindow = new Leaderboard(_admin);
            leaderboardWindow.Owner = this;
            leaderboardWindow.ShowDialog();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}