using System;
using System.Collections.Generic;

namespace QuizzApp
{
    // Kết quả bài thi của Student
    public class ExamResult
    {
        public string ResultId { get; set; } = Guid.NewGuid().ToString();
        public string ExamId { get; set; } = string.Empty; // ID của đề thi
        public string ExamName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty; // Student username
        public string StudentCode { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        
        // Thông tin thời gian
        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime? SubmitTime { get; set; } // Thời gian nộp bài
        public int TimeSpent { get; set; } = 0; // Thời gian làm bài (giây)
        public bool IsAutoSubmit { get; set; } = false; // Tự động nộp khi hết giờ
        
        // Kết quả
        public int TotalQuestions { get; set; } = 0;
        public int CorrectAnswers { get; set; } = 0;
        public double Score { get; set; } = 0; // Điểm số (0-10 hoặc 0-100)
        public string Grade_Result { get; set; } = string.Empty; // Xếp loại: Xuất sắc, Giỏi, Khá, Trung bình, Yếu
        
        // Chi tiết câu trả lời
        public List<AnswerResult> Answers { get; set; } = new List<AnswerResult>();
        
        // Metadata
        public string ExamMode { get; set; } = "OneTime"; // OneTime hoặc Practice
        public int AttemptNumber { get; set; } = 1; // Lần thi thứ mấy (cho Practice mode)
    }
}
