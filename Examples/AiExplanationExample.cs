using System;
using System.Collections.Generic;
using System.Windows;
using QuizzApp.Services;
using QuizzApp.ViewModels;
using QuizzApp.Views;

namespace QuizzApp.Examples
{
    /// <summary>
    /// Ví dụ cách sử dụng tính năng AI Explanation
    /// </summary>
    public static class AiExplanationExample
    {
        /// <summary>
        /// Ví dụ 1: Mở màn hình kết quả với AI Explanation
        /// </summary>
        public static void Example1_ShowResultWithAI()
        {
            // 1. Tạo dữ liệu kết quả thi mẫu
            var examResult = CreateSampleExamResult();

            // 2. Lấy API key từ config
            string apiKey = ConfigurationHelper.GetGeminiApiKey();
            
            // Kiểm tra API key
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_GEMINI_API_KEY_HERE")
            {
                MessageBox.Show(
                    "⚠️ Chưa cấu hình Gemini API Key!\n\n" +
                    "Vui lòng mở file appsettings.json và thêm API key của bạn.",
                    "Cần cấu hình",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // 3. Tạo AI Service
            string model = ConfigurationHelper.GetGeminiModel();
            var aiService = new GeminiExplanationService(apiKey, model);

            // 4. Tạo ViewModel
            var viewModel = new ExamResultViewModel(
                examResult, 
                showAnswers: true,  // Hiển thị chi tiết đáp án
                aiService
            );

            // 5. Mở View
            var view = new ExamResultView(viewModel);
            view.Show();
        }

        /// <summary>
        /// Ví dụ 2: Test AI Service trực tiếp
        /// </summary>
        public static async void Example2_TestAiServiceDirectly()
        {
            try
            {
                // Lấy API key
                string apiKey = ConfigurationHelper.GetGeminiApiKey();
                if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_GEMINI_API_KEY_HERE")
                {
                    MessageBox.Show("Chưa cấu hình API key!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Tạo service
                var aiService = new GeminiExplanationService(apiKey);

                // Test với 1 câu hỏi
                string question = "Số nào lớn hơn 7?";
                string correctAnswer = "9";
                string userAnswer = "5";

                MessageBox.Show("Đang gọi Gemini API...", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                // Gọi API
                string explanation = await aiService.GetExplanationAsync(question, correctAnswer, userAnswer);

                // Hiển thị kết quả
                MessageBox.Show(
                    $"Câu hỏi: {question}\n\n" +
                    $"Đáp án đúng: {correctAnswer}\n" +
                    $"Đáp án của bạn: {userAnswer}\n\n" +
                    $"Giải thích AI:\n{explanation}",
                    "Kết quả",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Ví dụ 3: Tích hợp vào flow hiện tại
        /// </summary>
        public static void Example3_IntegrateWithExistingFlow(ExamResult examResult)
        {
            // Kiểm tra xem có bật AI Explanations không
            if (!ConfigurationHelper.IsAiExplanationsEnabled())
            {
                // Fallback: Dùng window cũ
                var oldWindow = new ExamResultWindow(examResult, showAnswerDetails: true);
                oldWindow.Show();
                return;
            }

            // Dùng window mới với AI
            try
            {
                string apiKey = ConfigurationHelper.GetGeminiApiKey();
                var aiService = new GeminiExplanationService(apiKey);
                var viewModel = new ExamResultViewModel(examResult, true, aiService);
                var view = new ExamResultView(viewModel);
                view.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể khởi tạo AI Service: {ex.Message}\n\nSử dụng màn hình thông thường.",
                    "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Fallback
                var oldWindow = new ExamResultWindow(examResult, showAnswerDetails: true);
                oldWindow.Show();
            }
        }

        /// <summary>
        /// Tạo dữ liệu ExamResult mẫu để test
        /// </summary>
        private static ExamResult CreateSampleExamResult()
        {
            var answers = new List<AnswerResult>
            {
                new AnswerResult
                {
                    QuestionText = "Số nào lớn hơn 7?",
                    SelectedAnswer = "5",
                    CorrectAnswer = "9",
                    IsCorrect = false
                },
                new AnswerResult
                {
                    QuestionText = "3 + 2 = ?",
                    SelectedAnswer = "5",
                    CorrectAnswer = "5",
                    IsCorrect = true
                },
                new AnswerResult
                {
                    QuestionText = "Hình nào có 4 cạnh bằng nhau?",
                    SelectedAnswer = "Hình vuông",
                    CorrectAnswer = "Hình vuông",
                    IsCorrect = true
                },
                new AnswerResult
                {
                    QuestionText = "Một ngày có bao nhiêu giờ?",
                    SelectedAnswer = "12",
                    CorrectAnswer = "24",
                    IsCorrect = false
                },
                new AnswerResult
                {
                    QuestionText = "1 m = ? cm",
                    SelectedAnswer = "100",
                    CorrectAnswer = "100",
                    IsCorrect = true
                }
            };

            return new ExamResult
            {
                ExamName = "Đề thi Toán lớp 1 - Demo AI",
                Score = 6.0,
                Grade_Result = "Khá",
                CorrectAnswers = 3,
                TotalQuestions = 5,
                TimeSpent = 300, // 5 phút
                Answers = answers,
                SubmitTime = DateTime.Now
            };
        }
    }
}
