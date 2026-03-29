using System;
using System.Collections.Generic;

namespace QuizzApp
{
    // Đề thi được tạo bởi Teacher
    public class Exam
    {
        public string ExamId { get; set; } = Guid.NewGuid().ToString(); // ID duy nhất
        public string ExamName { get; set; } = string.Empty; // Tên đề thi
        public string Subject { get; set; } = string.Empty; // Môn học
        public string Topic { get; set; } = string.Empty; // Chủ đề
        public string Grade { get; set; } = string.Empty; // Lớp
        public string CreatedBy { get; set; } = string.Empty; // Username của Teacher
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Cấu hình đề thi
        public int TimeLimit { get; set; } = 30; // Thời gian làm bài (phút)
        public string ExamMode { get; set; } = "OneTime"; // OneTime hoặc Practice
        public bool ShowAnswersAfterSubmit { get; set; } = false; // Hiện đáp án sau khi nộp (chỉ Practice)
        public bool AllowMultipleAttempts { get; set; } = false; // Cho phép thi lại (chỉ Practice)
        
        // Danh sách câu hỏi
        public List<Question> Questions { get; set; } = new List<Question>();
        
        // Trạng thái
        public bool IsActive { get; set; } = true; // Đề thi có đang mở không
        public DateTime? StartDate { get; set; } // Ngày bắt đầu (optional)
        public DateTime? EndDate { get; set; } // Ngày kết thúc (optional)
    }
}
