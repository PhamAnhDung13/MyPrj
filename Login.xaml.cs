using System;
using System.Windows;
using System.Windows.Controls;

namespace QuizzApp
{
    public partial class LoginWindow : Window
    {
        public User? LoggedInUser { get; private set; }
        public Account? LoggedInAccount { get; private set; }

        private ComboBox? cbRole;
        private Panel? RolePickerPanel;

        public LoginWindow()
        {
            InitializeComponent();
            cbRole = this.FindName("cbRole") as ComboBox;
            RolePickerPanel = this.FindName("RolePickerPanel") as Panel;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            // Thử đăng nhập với hệ thống Account mới trước
            var account = await UserService.LoginAccountAsync(username, password);
            if (account != null)
            {
                LoggedInAccount = account;
                HandleAccountLogin(account);
                return;
            }

            // Fallback: Thử hệ thống User cũ
            var user = UserService.Login(username, password);
            if (user == null)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Đăng nhập thất bại", "Sai tài khoản hoặc mật khẩu!", owner: this);
                return;
            }

            LoggedInUser = user;

            // One-time role selection logic
            string currentRole = (user.Role ?? "").Trim();
            string selectedRole = (cbRole?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;

            // Show role picker only if user has not chosen a role before (legacy or empty)
            bool needsRoleSelection = string.IsNullOrWhiteSpace(currentRole) || currentRole.Equals("User", StringComparison.OrdinalIgnoreCase);
            if (needsRoleSelection)
            {
                if (RolePickerPanel != null) RolePickerPanel.Visibility = Visibility.Visible;
                if (string.IsNullOrWhiteSpace(selectedRole))
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Yêu cầu chọn thân phận", "Lần đầu đăng nhập: vui lòng chọn Thân phận (Giáo viên hoặc Học sinh).", owner: this);
                    return; // wait for user to select and click Đăng nhập lại
                }
                // Persist chosen role once
                if (UserService.SetUserRole(user.Username, selectedRole))
                {
                    user.Role = selectedRole;
                }
            }

            string role = (user.Role ?? "User").Trim();

            try
            {
                if (role.Equals("Student", StringComparison.OrdinalIgnoreCase) ||
                    role.Equals("User", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        var selectLevelWindow = new SelectLevelWindow(user);
                        selectLevelWindow.Show();
                        this.Close();
                        return;
                    }
                    catch (Exception ex)
                    {
                        QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể mở SelectLevelWindow: {ex.Message}\n\nStackTrace: {ex.StackTrace}", owner: this);
                        return;
                    }
                }

                if (role.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                {
                    if (TryOpenWindowByName("TeacherDashboardWindow", user)) return;
                    // fallback: thông báo và mở cửa sổ tạm
                    QuizzApp.ModernMessageBox.ShowDialog("Thông báo", "Không tìm thấy TeacherDashboardWindow. Mở cửa sổ thay thế.", owner: this);
                    CreateFallbackDashboard("Teacher Dashboard", user).Show();
                    this.Close();
                    return;
                }

                if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    if (TryOpenWindowByName("AdminDashboardWindow", user)) return;
                    QuizzApp.ModernMessageBox.ShowDialog("Thông báo", "Không tìm thấy AdminDashboardWindow. Mở cửa sổ thay thế.", owner: this);
                    CreateFallbackDashboard("Admin Dashboard", user).Show();
                    this.Close();
                    return;
                }

                // Nếu role lạ → cho vào SelectLevelWindow làm mặc định
                QuizzApp.ModernMessageBox.ShowDialog("Thông báo", $"Role '{role}' không được nhận diện — mở màn hình chọn cấp độ.", owner: this);
                new SelectLevelWindow(user).Show();
                this.Close();
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Lỗi khi chuyển cửa sổ: {ex.Message}\n{ex.StackTrace}", owner: this);
            }
        }

        // Thử tìm và khởi tạo Window theo tên class (tìm trong QuizzApp và WpfApp1)
        private bool TryOpenWindowByName(string windowClassName, User user)
        {
            // Các namespace khả dĩ nơi bạn đặt window
            string[] candidateNamespaces = new[] { "QuizzApp", "WpfApp1", "QuizzApp.Windows" };

            foreach (var ns in candidateNamespaces)
            {
                string fullName = $"{ns}.{windowClassName}";
                var t = Type.GetType(fullName);
                if (t == null) continue;

                try
                {
                    // Thử gọi constructor (User)
                    var ctorWithUser = t.GetConstructor(new[] { typeof(User) });
                    Window w = null!;
                    if (ctorWithUser != null)
                    {
                        w = (Window)ctorWithUser.Invoke(new object[] { user });
                    }
                    else
                    {
                        // thử constructor không tham số
                        var ctor0 = t.GetConstructor(Type.EmptyTypes);
                        if (ctor0 != null)
                        {
                            w = (Window)Activator.CreateInstance(t)!;
                            // nếu cần, thử gán property/User nếu có property LoggedInUser
                            var prop = t.GetProperty("LoggedInUser");
                            if (prop != null && prop.PropertyType == typeof(User))
                                prop.SetValue(w, user);
                        }
                        else
                        {
                            // không có constructor hợp lệ
                            QuizzApp.ModernMessageBox.ShowDialog("Lỗi cấu trúc", $"Class {fullName} tồn tại nhưng không có constructor phù hợp.", owner: this);
                            return false;
                        }
                    }

                    if (w != null)
                    {
                        w.Show();
                        this.Close();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    QuizzApp.ModernMessageBox.ShowDialog("Lỗi khởi tạo", $"Lỗi khi tạo {ns}.{windowClassName}: {ex.Message}", owner: this);
                    return false;
                }
            }

            // nếu không tìm được type
            return false;
        }

        // Tạo 1 dashboard đơn giản tạm thời khi class thật không tồn tại
        private Window CreateFallbackDashboard(string title, User user)
        {
            var win = new Window
            {
                Title = $"{title} - {user.Username}",
                Width = 1000,
                Height = 700,
                Content = new System.Windows.Controls.ScrollViewer
                {
                    Content = new StackPanel
                    {
                        Margin = new Thickness(20),
                        Children =
                        {
                            new TextBlock { Text = $"{title}", FontSize = 22, FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,10) },
                            new TextBlock { Text = $"Xin chào: {user.Username}", FontSize = 16 },
                            new TextBlock { Text = $"Role: {user.Role}", FontSize = 14, Margin=new Thickness(0,8,0,0) },
                            new TextBlock { Text = "Lưu ý: đây là màn hình thay thế tạm thời vì project chưa có Dashboard tương ứng.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,12,0,0) }
                        }
                    }
                }
            };

            return win;
        }

        // Xử lý đăng nhập với Account (hệ thống mới)
        private void HandleAccountLogin(Account account)
        {
            string role = account.Role.Trim();

            try
            {
                if (role.Equals("Student", StringComparison.OrdinalIgnoreCase))
                {
                    // Mở ExamListWindow cho Student
                    var examListWindow = new ExamListWindow(account);
                    examListWindow.Show();
                    this.Close();
                    return;
                }

                if (role.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                {
                    // Mở ManageExamsWindow cho Teacher
                    var manageExamsWindow = new ManageExamsWindow(account);
                    manageExamsWindow.Show();
                    this.Close();
                    return;
                }

                if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    // Mở AdminDashboard
                    if (TryOpenAdminDashboard(account)) return;
                    
                    // Tạo User tạm từ Account cho fallback dashboard
                    var tempUser = new User 
                    { 
                        Username = account.Username, 
                        Role = account.Role 
                    };
                    
                    QuizzApp.ModernMessageBox.ShowDialog("Thông báo", "Chức năng Admin Dashboard đang được phát triển. Mở cửa sổ thay thế.", owner: this);
                    CreateFallbackDashboard("Admin Dashboard", tempUser).Show();
                    this.Close();
                    return;
                }

                // Role không xác định
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Role '{role}' không được hỗ trợ!", owner: this);
            }
            catch (Exception ex)
            {
                QuizzApp.ModernMessageBox.ShowDialog("Lỗi", $"Không thể mở cửa sổ: {ex.Message}", owner: this);
            }
        }

        private bool TryOpenAdminDashboard(Account account)
        {
            try
            {
                var adminDashboard = new AdminDashboard(account);
                adminDashboard.Show();
                this.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void OpenRegisterWindow_Click(object sender, RoutedEventArgs e)
        {
            var register = new RegisterWindow();
            register.Owner = this;
            register.ShowDialog();
        }

        private void btnShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            txtPasswordVisible.Text = txtPassword.Password;
            txtPasswordVisible.Visibility = Visibility.Visible;
            txtPassword.Visibility = Visibility.Collapsed;
        }

        private void btnShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            txtPassword.Password = txtPasswordVisible.Text;
            txtPassword.Visibility = Visibility.Visible;
            txtPasswordVisible.Visibility = Visibility.Collapsed;
        }
    }
}
