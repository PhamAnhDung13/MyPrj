using System.Collections.Generic;

namespace QuizzApp
{
    // Câu hỏi có kèm metadata để lưu và nạp từ file
    public class StoredQuestion
    {
        public string Subject { get; set; } = string.Empty; // ví dụ: "toan"
        public string Topic { get; set; } = string.Empty;   // Chủ đề
        public string Level { get; set; } = string.Empty;   // Lớp: "1", "2", ...
        public Question Question { get; set; } = new Question();
    }
}
