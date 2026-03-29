using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace QuizzApp
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // mặc định User, có thể gán "Admin"
        public string Email { get; set; } = string.Empty; // thêm email
        public string Gender { get; set; } = string.Empty; // thêm giới tính (Male/Female/Other)
        public bool IsActive { get; set; } = true; // trạng thái tài khoản (true: hoạt động, false: bị khóa)
        public DateTime CreatedDate { get; set; } = DateTime.Now; // ngày tạo tài khoản
        public DateTime? LastLoginDate { get; set; } // lần đăng nhập cuối
    }
 
    
      
    
    public static class UserService
    {
        private static readonly string FilePath = "users.json";

        // Đọc danh sách user từ file JSON
        public static List<User> LoadUsers()
        {
            if (!File.Exists(FilePath))
            {
                // Tạo tài khoản admin mặc định nếu chưa có file users.json
                CreateDefaultAdmin();
            }

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        // Tạo tài khoản admin mặc định
        private static void CreateDefaultAdmin()
        {
            var defaultUsers = new List<User>
            {
                new User
                {
                    Username = "admin",
                    Password = "admin123",
                    Role = "Admin",
                    Email = "admin@quizapp.com",
                    Gender = "Male",
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    LastLoginDate = null
                }
            };

            SaveUsers(defaultUsers);
        }

        // Ghi danh sách user vào file JSON
        public static void SaveUsers(List<User> users)
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        // Đăng ký user mới
        public static bool Register(string username, string password, string email, string gender, string role = "User")
        {
            var users = LoadUsers();

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                return false; // user đã tồn tại

            if (!string.IsNullOrWhiteSpace(email) && users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return false; // email đã tồn tại

            users.Add(new User { Username = username, Password = password, Role = role, Email = email ?? string.Empty, Gender = gender ?? string.Empty });
            SaveUsers(users);
            return true;
        }

        // Đăng nhập → trả về User (null nếu sai)
        public static User? Login(string usernameOrEmail, string password)
        {
            var users = LoadUsers();
            var user = users.FirstOrDefault(u =>
                (
                    u.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(u.Email) && u.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase))
                ) &&
                u.Password == password);

            // Kiểm tra tài khoản có bị khóa không
            if (user != null && !user.IsActive)
            {
                return null; // Tài khoản bị khóa
            }

            // Cập nhật thời gian đăng nhập cuối
            if (user != null)
            {
                user.LastLoginDate = DateTime.Now;
                SaveUsers(users);
            }

            return user;
        }

        // Cập nhật Role cho user và lưu xuống file
        public static bool SetUserRole(string username, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(role)) return false;
            var users = LoadUsers();
            var u = users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (u == null) return false;
            u.Role = role;
            SaveUsers(users);
            return true;
        }

        // Cập nhật thông tin user
        public static bool UpdateUser(string originalUsername, User updatedUser)
        {
            if (string.IsNullOrWhiteSpace(originalUsername) || updatedUser == null) return false;
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username.Equals(originalUsername, StringComparison.OrdinalIgnoreCase));
            if (user == null) return false;

            // Kiểm tra username mới có trùng với user khác không (nếu thay đổi username)
            if (!user.Username.Equals(updatedUser.Username, StringComparison.OrdinalIgnoreCase))
            {
                if (users.Any(u => u.Username.Equals(updatedUser.Username, StringComparison.OrdinalIgnoreCase)))
                    return false; // Username đã tồn tại
            }

            // Kiểm tra email mới có trùng với user khác không (nếu thay đổi email)
            if (!string.IsNullOrWhiteSpace(updatedUser.Email) && !user.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (users.Any(u => u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
                    return false; // Email đã tồn tại
            }

            // Cập nhật thông tin
            user.Username = updatedUser.Username;
            user.Email = updatedUser.Email;
            user.Gender = updatedUser.Gender;
            user.Role = updatedUser.Role;
            user.IsActive = updatedUser.IsActive;
            // Không cập nhật Password, CreatedDate, LastLoginDate ở đây

            SaveUsers(users);
            return true;
        }

        // Khóa/Mở khóa tài khoản
        public static bool ToggleUserStatus(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null) return false;

            user.IsActive = !user.IsActive;
            SaveUsers(users);
            return true;
        }

        // Reset mật khẩu
        public static bool ResetPassword(string username, string newPassword = "")
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null) return false;

            // Nếu không cung cấp mật khẩu mới, tạo mật khẩu ngẫu nhiên
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                newPassword = GenerateRandomPassword();
            }

            user.Password = newPassword;
            SaveUsers(users);
            return true;
        }

        // Tạo mật khẩu ngẫu nhiên
        private static string GenerateRandomPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // Xóa user
        public static bool DeleteUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null) return false;

            users.Remove(user);
            SaveUsers(users);
            return true;
        }

        // Lấy thông tin user theo username
        public static User? GetUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;
            var users = LoadUsers();
            return users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        // ==================== METHODS FOR ACCOUNT MODEL ====================
        private static readonly string AccountsFilePath = "accounts.json";

        // Load tất cả accounts
        public static async System.Threading.Tasks.Task<List<Account>> LoadAccountsAsync()
        {
            if (!File.Exists(AccountsFilePath))
            {
                await CreateDefaultAccountsAsync();
            }

            try
            {
                string json = await File.ReadAllTextAsync(AccountsFilePath);
                return JsonSerializer.Deserialize<List<Account>>(json) ?? new List<Account>();
            }
            catch
            {
                return new List<Account>();
            }
        }

        // Tạo accounts mặc định
        private static async System.Threading.Tasks.Task CreateDefaultAccountsAsync()
        {
            var defaultAccounts = new List<Account>
            {
                new Account
                {
                    Username = "admin",
                    Password = "admin123",
                    Role = "Admin",
                    FullName = "Administrator"
                },
                new Account
                {
                    Username = "teacher1",
                    Password = "123456",
                    Role = "Teacher",
                    FullName = "Giáo viên mẫu",
                    TeacherCode = "GV001",
                    AllowedSubjects = new List<string> { "toan", "ly", "hoa" },
                    GradeRange = "6-9"
                },
                new Account
                {
                    Username = "student1",
                    Password = "123456",
                    Role = "Student",
                    FullName = "Học sinh mẫu",
                    StudentCode = "HS001",
                    Grade = "6"
                }
            };

            await SaveAccountsAsync(defaultAccounts);
        }

        // Lưu danh sách accounts
        private static async System.Threading.Tasks.Task SaveAccountsAsync(List<Account> accounts)
        {
            string json = JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(AccountsFilePath, json);
        }

        // Lưu một account (thêm mới hoặc cập nhật)
        public static async System.Threading.Tasks.Task SaveAccountAsync(Account account)
        {
            var accounts = await LoadAccountsAsync();
            var existing = accounts.FirstOrDefault(a => a.Username.Equals(account.Username, StringComparison.OrdinalIgnoreCase));
            
            if (existing != null)
            {
                accounts.Remove(existing);
            }
            
            accounts.Add(account);
            await SaveAccountsAsync(accounts);
        }

        // Đăng nhập với Account
        public static async System.Threading.Tasks.Task<Account?> LoginAccountAsync(string username, string password)
        {
            var accounts = await LoadAccountsAsync();
            return accounts.FirstOrDefault(a => 
                a.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && 
                a.Password == password);
        }

        // Đăng ký Account mới
        public static async System.Threading.Tasks.Task<bool> RegisterAccountAsync(Account account)
        {
            var accounts = await LoadAccountsAsync();
            
            if (accounts.Any(a => a.Username.Equals(account.Username, StringComparison.OrdinalIgnoreCase)))
                return false;
            
            accounts.Add(account);
            await SaveAccountsAsync(accounts);
            return true;
        }

        // Xóa Account
        public static async System.Threading.Tasks.Task<bool> DeleteAccountAsync(string username)
        {
            var accounts = await LoadAccountsAsync();
            var account = accounts.FirstOrDefault(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            
            if (account == null) return false;
            
            accounts.Remove(account);
            await SaveAccountsAsync(accounts);
            return true;
        }
		
		
    }
}