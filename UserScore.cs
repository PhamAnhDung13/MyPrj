using System;

namespace QuizzApp
{
    public class UserScore
    {
        public string Username { get; set; }
        public int Score { get; set; }
        public string Subject { get; set; } = string.Empty; // Môn học, ví dụ: "toan"
        public string Topic { get; set; } = string.Empty;   // Chủ đề
        public string Level { get; set; } = string.Empty;   // Lớp: "1", "2", ...
        public DateTime Timestamp { get; set; } = DateTime.Now; // Thời điểm nộp bài

        public UserScore(string username, int score)
        {
            Username = username;
            Score = score;
        }
    }
}
