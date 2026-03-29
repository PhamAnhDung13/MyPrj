using System.Collections.Generic;

namespace QuizzApp
{
    public class Account
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Student"; // Student, Teacher, Admin
        
        // Thông tin bổ sung cho Teacher
        public string FullName { get; set; } = string.Empty;
        public string TeacherCode { get; set; } = string.Empty; // Mã giáo viên (unique)
        public List<string> AllowedSubjects { get; set; } = new List<string>(); // Môn được phép tạo đề
        public string GradeRange { get; set; } = string.Empty; // Ví dụ: "1-3", "4-5", "6-9"
        
        // Thông tin bổ sung cho Student
        public string StudentCode { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty; // Lớp của học sinh
    }
}
