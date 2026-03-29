using System.Threading.Tasks;

namespace QuizzApp.Services
{
    /// <summary>
    /// Interface cho dịch vụ AI giải thích đáp án
    /// </summary>
    public interface IAiService
    {
        /// <summary>
        /// Lấy lời giải thích từ AI cho một câu hỏi
        /// </summary>
        /// <param name="question">Nội dung câu hỏi</param>
        /// <param name="correctAnswer">Đáp án đúng</param>
        /// <param name="userAnswer">Đáp án người dùng chọn</param>
        /// <returns>Chuỗi giải thích từ AI</returns>
        Task<string> GetExplanationAsync(string question, string correctAnswer, string userAnswer);
    }
}
