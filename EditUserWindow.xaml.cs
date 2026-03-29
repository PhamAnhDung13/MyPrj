using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuizzApp;

namespace WpfApp1
{
    public partial class EditUserWindow : Window
    {
        private readonly User _originalUser;
        private User _editedUser;

        public EditUserWindow(User user)
        {
            InitializeComponent();
            _originalUser = user;
            _editedUser = new User
            {
                Username = user.Username,
                Password = user.Password,
                Email = user.Email,
                Gender = user.Gender,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedDate = user.CreatedDate,
                LastLoginDate = user.LastLoginDate
            };

            LoadUserData();
        }

        private void LoadUserData()
        {
            // Load data into controls
            txtUsername.Text = _editedUser.Username;
            txtEmail.Text = _editedUser.Email;
            chkIsActive.IsChecked = _editedUser.IsActive;

            // Set Gender ComboBox
            foreach (ComboBoxItem item in cmbGender.Items)
            {
                if (item.Tag?.ToString() == _editedUser.Gender)
                {
                    cmbGender.SelectedItem = item;
                    break;
                }
            }

            // Set Role ComboBox
            foreach (ComboBoxItem item in cmbRole.Items)
            {
                if (item.Tag?.ToString() == _editedUser.Role)
                {
                    cmbRole.SelectedItem = item;
                    break;
                }
            }

            // Set default selections if nothing was selected
            if (cmbGender.SelectedItem == null)
            {
                cmbGender.SelectedIndex = 3; // "Không xác định"
            }

            if (cmbRole.SelectedItem == null)
            {
                cmbRole.SelectedIndex = 5; // "User"
            }
        }

        private bool ValidateInput()
        {
            // Validate Username
            string username = txtUsername.Text?.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Tên đăng nhập không được để trống!", owner: this);
                txtUsername.Focus();
                return false;
            }

            if (username.Length < 3)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Tên đăng nhập phải có ít nhất 3 ký tự!", owner: this);
                txtUsername.Focus();
                return false;
            }

            // Validate Email (if provided)
            string email = txtEmail.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(email))
            {
                if (!IsValidEmail(email))
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Định dạng email không hợp lệ!", owner: this);
                    txtEmail.Focus();
                    return false;
                }
            }

            // Validate Role
            if (cmbRole.SelectedItem == null)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Vui lòng chọn vai trò!", owner: this);
                cmbRole.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void UpdateEditedUser()
        {
            _editedUser.Username = txtUsername.Text?.Trim() ?? "";
            _editedUser.Email = txtEmail.Text?.Trim() ?? "";
            _editedUser.Gender = (cmbGender.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
            _editedUser.Role = (cmbRole.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "User";
            _editedUser.IsActive = chkIsActive.IsChecked ?? true;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            UpdateEditedUser();

            try
            {
                if (UserService.UpdateUser(_originalUser.Username, _editedUser))
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Thành công", "Cập nhật thông tin người dùng thành công!", owner: this);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Không thể cập nhật thông tin!\n\nCó thể tên đăng nhập hoặc email đã tồn tại.", owner: this);
                }
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Lỗi khi cập nhật thông tin: {ex.Message}", owner: this);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
