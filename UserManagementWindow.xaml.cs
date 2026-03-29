using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuizzApp;

namespace WpfApp1
{
    public partial class UserManagementWindow : Window
    {
        private readonly User _admin;
        private List<User> _allUsers;
        private List<User> _filteredUsers;

        public UserManagementWindow(User admin)
        {
            InitializeComponent();
            _admin = admin;
            _allUsers = new List<User>();
            _filteredUsers = new List<User>();
            
            InitializeFilters();
            LoadUsers();
        }

        private void InitializeFilters()
        {
            // Set default selections
            cmbRoleFilter.SelectedIndex = 0; // "Tất cả vai trò"
            cmbStatusFilter.SelectedIndex = 0; // "Tất cả trạng thái"
        }

        private void LoadUsers()
        {
            try
            {
                _allUsers = UserService.LoadUsers();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể tải danh sách người dùng: {ex.Message}", owner: this);
            }
        }

        private void ApplyFilters()
        {
            _filteredUsers = _allUsers.ToList();

            // Apply search filter
            string searchText = txtSearch.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                _filteredUsers = _filteredUsers.Where(u => 
                    u.Username.ToLower().Contains(searchText) ||
                    u.Email.ToLower().Contains(searchText) ||
                    u.Role.ToLower().Contains(searchText)
                ).ToList();
            }

            // Apply role filter
            if (cmbRoleFilter.SelectedItem is ComboBoxItem roleItem && roleItem.Tag?.ToString() != "All")
            {
                string selectedRole = roleItem.Tag.ToString();
                _filteredUsers = _filteredUsers.Where(u => u.Role == selectedRole).ToList();
            }

            // Apply status filter
            if (cmbStatusFilter.SelectedItem is ComboBoxItem statusItem && statusItem.Tag?.ToString() != "All")
            {
                bool isActive = statusItem.Tag.ToString() == "Active";
                _filteredUsers = _filteredUsers.Where(u => u.IsActive == isActive).ToList();
            }

            // Update UI
            dgUsers.ItemsSource = _filteredUsers;
            txtUserCount.Text = $"({_filteredUsers.Count} người dùng)";
            
            // Clear selection and disable buttons
            dgUsers.SelectedItem = null;
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = dgUsers.SelectedItem != null;
            User selectedUser = dgUsers.SelectedItem as User;
            
            btnEdit.IsEnabled = hasSelection;
            btnToggleStatus.IsEnabled = hasSelection && selectedUser?.Username != _admin.Username; // Không cho phép khóa chính mình
            btnResetPassword.IsEnabled = hasSelection;
            btnDelete.IsEnabled = hasSelection && selectedUser?.Username != _admin.Username; // Không cho phép xóa chính mình
            
            // Update toggle button text
            if (hasSelection && selectedUser != null)
            {
                btnToggleStatus.Content = selectedUser.IsActive ? "🔒 Khóa TK" : "🔓 Mở TK";
            }
            else
            {
                btnToggleStatus.Content = "🔒 Khóa/Mở";
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) // Chỉ apply filter khi window đã load xong
                ApplyFilters();
        }

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) // Chỉ apply filter khi window đã load xong
                ApplyFilters();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void dgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtonStates();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                var editWindow = new EditUserWindow(selectedUser);
                editWindow.Owner = this;
                if (editWindow.ShowDialog() == true)
                {
                    // Refresh data after edit
                    LoadUsers();
                }
            }
        }

        private void btnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                // Không cho phép khóa chính mình
                if (selectedUser.Username == _admin.Username)
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Không thể thực hiện", "Bạn không thể khóa tài khoản của chính mình!", owner: this);
                    return;
                }

                string action = selectedUser.IsActive ? "khóa" : "mở khóa";
                string message = $"Bạn có chắc chắn muốn {action} tài khoản '{selectedUser.Username}'?";
                
                if (QuizzApp.ModernMessageBox.ShowDialog("Xác nhận", message, "Có", "Không", owner: this) == true)
                {
                    try
                    {
                        if (UserService.ToggleUserStatus(selectedUser.Username))
                        {
                            QuizzApp.ModernMessageBox.ShowDialog("Thành công", $"Đã {action} tài khoản thành công!", owner: this);
                            LoadUsers();
                        }
                        else
                        {
                            QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể {action} tài khoản!", owner: this);
                        }
                    }
                    catch (Exception ex)
                    {
                        QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Lỗi khi {action} tài khoản: {ex.Message}", owner: this);
                    }
                }
            }
        }

        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                string message = $"Bạn có chắc chắn muốn reset mật khẩu cho tài khoản '{selectedUser.Username}'?\n\nMật khẩu mới sẽ được tạo tự động.";
                
                if (QuizzApp.ModernMessageBox.ShowDialog("Xác nhận Reset Mật Khẩu", message, "Có", "Không", owner: this) == true)
                {
                    try
                    {
                        if (UserService.ResetPassword(selectedUser.Username))
                        {
                            // Lấy user mới để hiển thị mật khẩu
                            var updatedUser = UserService.GetUser(selectedUser.Username);
                            if (updatedUser != null)
                            {
                                string successMessage = $"Reset mật khẩu thành công!\n\nMật khẩu mới: {updatedUser.Password}\n\nVui lòng thông báo cho người dùng.";
                                QuizzApp.ModernMessageBox.ShowDialog("Thành công", successMessage, owner: this);
                            }
                            else
                            {
                                QuizzApp.ModernMessageBox.ShowDialog("Thành công", "Reset mật khẩu thành công!", owner: this);
                            }
                            LoadUsers();
                        }
                        else
                        {
                            QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Không thể reset mật khẩu!", owner: this);
                        }
                    }
                    catch (Exception ex)
                    {
                        QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Lỗi khi reset mật khẩu: {ex.Message}", owner: this);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is User selectedUser)
            {
                // Không cho phép xóa chính mình
                if (selectedUser.Username == _admin.Username)
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Không thể thực hiện", "Bạn không thể xóa tài khoản của chính mình!", owner: this);
                    return;
                }

                string message = $"⚠️ CẢNH BÁO: Bạn có chắc chắn muốn XÓA VĨNH VIỄN tài khoản '{selectedUser.Username}'?\n\nHành động này KHÔNG THỂ HOÀN TÁC!";
                
                if (QuizzApp.ModernMessageBox.ShowDialog("Xác nhận Xóa", message, "Có", "Không", owner: this) == true)
                {
                    try
                    {
                        if (UserService.DeleteUser(selectedUser.Username))
                        {
                            QuizzApp.ModernMessageBox.ShowDialog("Thành công", "Đã xóa tài khoản thành công!", owner: this);
                            LoadUsers();
                        }
                        else
                        {
                            QuizzApp.ModernMessageBox.ShowDialog("Lỗi", "Không thể xóa tài khoản!", owner: this);
                        }
                    }
                    catch (Exception ex)
                    {
                        QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Lỗi khi xóa tài khoản: {ex.Message}", owner: this);
                    }
                }
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
