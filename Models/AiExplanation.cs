using System;

namespace QuizzApp.Models
{
    /// <summary>
    /// Model chứa thông tin giải thích của AI cho một câu hỏi
    /// </summary>
    public class AiExplanation
    {
        /// <summary>
        /// Nội dung câu hỏi
        /// </summary>
        public string QuestionText { get; set; } = string.Empty;

        /// <summary>
        /// Đáp án đúng
        /// </summary>
        public string CorrectAnswer { get; set; } = string.Empty;

        /// <summary>
        /// Đáp án người dùng chọn
        /// </summary>
        public string UserAnswer { get; set; } = string.Empty;

        /// <summary>
        /// Lời giải thích từ AI
        /// </summary>
        public string Explanation { get; set; } = string.Empty;

        /// <summary>
        /// Trạng thái đang tải giải thích
        /// </summary>
        public bool IsLoading { get; set; }

        /// <summary>
        /// Có lỗi khi tải giải thích không
        /// </summary>
        public bool HasError { get; set; }

        /// <summary>
        /// Thông báo lỗi (nếu có)
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// Câu trả lời có đúng không
        /// </summary>
        public bool IsCorrect { get; set; }
    }
}
