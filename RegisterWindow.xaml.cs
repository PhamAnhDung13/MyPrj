using System.Windows;
using System.Windows.Controls;

namespace QuizzApp
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }
        
        // Handle role selection change
        private void cbRoleReg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbRoleReg.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedRole = selectedItem.Content.ToString();
                
                // Show student level panel only if "Học Sinh" is selected
                if (selectedRole.Contains("Học Sinh"))
                {
                    StudentLevelPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    StudentLevelPanel.Visibility = Visibility.Collapsed;
                    cbStudentLevel.SelectedIndex = -1; // Clear selection
                }
            }
        }
        
        // Handle student level selection change
        private void cbStudentLevel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // This can be used to update class options in the main window later
            // For now, we'll just store the selection
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = txtusername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string gender = (cbGender.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
            string role = (cbRoleReg.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;
            string studentLevel = string.Empty;
            
            // Get student level if user is a student
            if (role.Contains("Học Sinh") && cbStudentLevel.SelectedItem != null)
            {
                studentLevel = (cbStudentLevel.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? string.Empty;
            }
            string password = txtpassword.Password;
            string confirm = txtConfirmPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng nhập đầy đủ thông tin!", owner: this);
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng nhập Email!", owner: this);
                return;
            }

            // Kiểm tra email cơ bản
            if (!email.Contains("@") || !email.Contains("."))
            {
                ModernMessageBox.ShowDialog("Email không hợp lệ", "Email không hợp lệ!", owner: this);
                return;
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng chọn Giới tính!", owner: this);
                return;
            }

            if (string.IsNullOrWhiteSpace(role))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng chọn Thân phận (Giáo viên hoặc Học sinh)!", owner: this);
                return;
            }
            
            // Check if student level is selected when role is student
            if (role.Contains("Học Sinh") && string.IsNullOrWhiteSpace(studentLevel))
            {
                ModernMessageBox.ShowDialog("Thiếu thông tin", "Vui lòng chọn Cấp học (Cấp 1, Cấp 2, hoặc Cấp 3)!", owner: this);
                return;
            }

            if (password != confirm)
            {
                ModernMessageBox.ShowDialog("Không khớp", "Mật khẩu xác nhận không khớp!", owner: this);
                return;
            }

            // Combine role and student level for storage
            string fullRole = role;
            if (!string.IsNullOrWhiteSpace(studentLevel))
            {
                fullRole += $"_{studentLevel}";
            }
            
            if (UserService.Register(username, password, email, gender, fullRole))
            {
                ModernMessageBox.ShowDialog("Thành công", "Đăng ký thành công!", owner: this);
                new LoginWindow().Show();
                this.Close();
            }
            else
            {
                ModernMessageBox.ShowDialog("Không thể đăng ký", "Tên tài khoản hoặc Email đã tồn tại!", owner: this);
            }
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            NavigationHelper.OpenNext(this, login);
        }

    }
}

