using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace QuizzApp.Services
{
    /// <summary>
    /// Service gọi Google Gemini API v1 để sinh giải thích cho câu hỏi trắc nghiệm
    /// </summary>
    public class GeminiExplanationService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;
        
        // API v1beta endpoint - hỗ trợ Gemini 2.0 models
        private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1beta/models";

        /// <summary>
        /// Constructor với API key tùy chỉnh
        /// </summary>
        /// <param name="apiKey">Google Gemini API Key</param>
        /// <param name="model">Model name (mặc định: gemini-2.0-flash-exp)</param>
        public GeminiExplanationService(string apiKey, string model = "gemini-2.0-flash-exp")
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
        }

        /// <summary>
        /// Lấy lời giải thích từ Gemini cho một câu hỏi
        /// </summary>
        public async Task<string> GetExplanationAsync(string question, string correctAnswer, string userAnswer)
        {
            try
            {
                // Tạo prompt cho AI
                string prompt = BuildPrompt(question, correctAnswer, userAnswer);

                // API v1beta URL format: /v1beta/models/{model}:generateContent?key={apiKey}
                // Loại bỏ "models/" prefix nếu có
                string modelName = _model.Replace("models/", "");
                string url = $"{API_BASE_URL}/{modelName}:generateContent?key={_apiKey}";
                
                // Debug: In ra URL để kiểm tra
                System.Diagnostics.Debug.WriteLine($"Gemini API URL: {url}");

                // Request body theo chuẩn Gemini API v1
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            role = "user",
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                // Serialize và tạo HTTP content
                string jsonRequest = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                // Gửi POST request
                var response = await _httpClient.PostAsync(url, content);
                string responseText = await response.Content.ReadAsStringAsync();

                // Kiểm tra HTTP status
                if (!response.IsSuccessStatusCode)
                {
                    return $"❌ Lỗi kết nối: Gemini API trả về lỗi {response.StatusCode}. Chi tiết: {{\n{responseText}\n}}";
                }

                // Parse JSON response
                using JsonDocument doc = JsonDocument.Parse(responseText);
                var root = doc.RootElement;
                
                // Đọc kết quả từ: candidates[0].content.parts[0].text
                if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
                {
                    var firstCandidate = candidates[0];
                    
                    if (firstCandidate.TryGetProperty("content", out var contentProp))
                    {
                        if (contentProp.TryGetProperty("parts", out var parts) && parts.GetArrayLength() > 0)
                        {
                            var firstPart = parts[0];
                            if (firstPart.TryGetProperty("text", out var textProp))
                            {
                                string? text = textProp.GetString();
                                return text ?? "Không thể tạo giải thích.";
                            }
                        }
                    }
                }

                return "❌ Không nhận được phản hồi từ Gemini AI.";
            }
            catch (HttpRequestException ex)
            {
                return $"❌ Lỗi kết nối: {ex.Message}";
            }
            catch (TaskCanceledException)
            {
                return "❌ Yêu cầu hết thời gian chờ. Vui lòng thử lại.";
            }
            catch (JsonException ex)
            {
                return $"❌ Lỗi phân tích dữ liệu: {ex.Message}";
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

            string systemPrompt = "Bạn là một giáo viên giỏi, nhiệt tình giải thích cho học sinh hiểu tại sao đáp án đúng và sai. Hãy trả lời ngắn gọn (2-3 câu), dễ hiểu, bằng tiếng Việt.";

            if (isCorrect)
            {
                return $@"{systemPrompt}

Câu hỏi: {question}
Đáp án đúng: {correctAnswer}
Đáp án của học sinh: {userAnswer}

Học sinh đã trả lời đúng! Hãy giải thích ngắn gọn (2-3 câu) tại sao đáp án này đúng.";
            }
            else
            {
                return $@"{systemPrompt}

Câu hỏi: {question}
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
