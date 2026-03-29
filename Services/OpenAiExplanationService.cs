using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace QuizzApp.Services
{
    /// <summary>
    /// Service gọi OpenAI API để sinh giải thích cho câu hỏi trắc nghiệm
    /// </summary>
    public class OpenAiExplanationService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;
        private const string API_URL = "https://api.openai.com/v1/chat/completions";

        /// <summary>
        /// Constructor với API key tùy chỉnh
        /// </summary>
        /// <param name="apiKey">OpenAI API Key</param>
        /// <param name="model">Model name (mặc định: gpt-4o-mini)</param>
        public OpenAiExplanationService(string apiKey, string model = "gpt-4o-mini")
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API Key không được để trống", nameof(apiKey));
            }

            _apiKey = apiKey;
            _model = model;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        /// <summary>
        /// Lấy lời giải thích từ OpenAI cho một câu hỏi
        /// </summary>
        public async Task<string> GetExplanationAsync(string question, string correctAnswer, string userAnswer)
        {
            try
            {
                // Tạo prompt cho AI
                string prompt = BuildPrompt(question, correctAnswer, userAnswer);

                // Tạo request body
                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content = "Bạn là một giáo viên giỏi, nhiệt tình giải thích cho học sinh hiểu tại sao đáp án đúng và sai. Hãy trả lời ngắn gọn, dễ hiểu, bằng tiếng Việt."
                        },
                        new
                        {
                            role = "user",
                            content = prompt
                        }
                    },
                    temperature = 0.7,
                    max_tokens = 300
                };

                // Serialize request
                string jsonRequest = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                // Gửi request
                var response = await _httpClient.PostAsync(API_URL, content);

                // Kiểm tra response
                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"OpenAI API trả về lỗi: {response.StatusCode}. Chi tiết: {errorContent}");
                }

                // Parse response
                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);
                
                var choices = doc.RootElement.GetProperty("choices");
                if (choices.GetArrayLength() > 0)
                {
                    var firstChoice = choices[0];
                    var message = firstChoice.GetProperty("message");
                    var explanation = message.GetProperty("content").GetString();
                    
                    return explanation ?? "Không thể tạo giải thích.";
                }

                return "Không nhận được phản hồi từ AI.";
            }
            catch (HttpRequestException ex)
            {
                return $"❌ Lỗi kết nối: {ex.Message}";
            }
            catch (TaskCanceledException)
            {
                return "❌ Yêu cầu hết thời gian chờ. Vui lòng thử lại.";
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi không xác định: {ex.Message}";
            }
        }

        /// <summary>
        /// Tạo prompt cho AI dựa trên câu hỏi và đáp án
        /// </summary>
        private string BuildPrompt(string question, string correctAnswer, string userAnswer)
        {
            bool isCorrect = string.Equals(correctAnswer?.Trim(), userAnswer?.Trim(), StringComparison.OrdinalIgnoreCase);

            if (isCorrect)
            {
                return $@"Câu hỏi: {question}
Đáp án đúng: {correctAnswer}
Đáp án của học sinh: {userAnswer}

Học sinh đã trả lời đúng! Hãy giải thích ngắn gọn (2-3 câu) tại sao đáp án này đúng.";
            }
            else
            {
                return $@"Câu hỏi: {question}
Đáp án đúng: {correctAnswer}
Đáp án của học sinh: {userAnswer}

Học sinh đã trả lời sai. Hãy giải thích ngắn gọn (2-3 câu):
1. Tại sao đáp án đúng là '{correctAnswer}'
2. Tại sao đáp án '{userAnswer}' không đúng";
            }
        }

        /// <summary>
        /// Dispose HttpClient
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
