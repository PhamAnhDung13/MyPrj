using System;
using System.IO;
using System.Text.Json;

namespace QuizzApp.Services
{
    /// <summary>
    /// Helper class để đọc cấu hình từ appsettings.json
    /// </summary>
    public static class ConfigurationHelper
    {
        private static AppSettings? _settings;
        private const string CONFIG_FILE = "appsettings.json";

        /// <summary>
        /// Load cấu hình từ file appsettings.json
        /// </summary>
        public static AppSettings LoadSettings()
        {
            if (_settings != null)
                return _settings;

            try
            {
                if (File.Exists(CONFIG_FILE))
                {
                    string json = File.ReadAllText(CONFIG_FILE);
                    _settings = JsonSerializer.Deserialize<AppSettings>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đọc cấu hình: {ex.Message}");
            }

            // Trả về cấu hình mặc định nếu không đọc được
            _settings ??= new AppSettings();
            return _settings;
        }

        /// <summary>
        /// Lấy Gemini API Key
        /// </summary>
        public static string GetGeminiApiKey()
        {
            var settings = LoadSettings();
            return settings.Gemini?.ApiKey ?? string.Empty;
        }

        /// <summary>
        /// Lấy Gemini Model name
        /// </summary>
        public static string GetGeminiModel()
        {
            var settings = LoadSettings();
            return settings.Gemini?.Model ?? "gemini-pro";
        }

        /// <summary>
        /// Lấy OpenAI API Key (deprecated - use GetGeminiApiKey)
        /// </summary>
        [Obsolete("Use GetGeminiApiKey() instead")]
        public static string GetOpenAiApiKey()
        {
            return GetGeminiApiKey();
        }

        /// <summary>
        /// Lấy OpenAI Model name (deprecated - use GetGeminiModel)
        /// </summary>
        [Obsolete("Use GetGeminiModel() instead")]
        public static string GetOpenAiModel()
        {
            return GetGeminiModel();
        }

        /// <summary>
        /// Kiểm tra xem AI Explanations có được bật không
        /// </summary>
        public static bool IsAiExplanationsEnabled()
        {
            var settings = LoadSettings();
            return settings.AI?.EnableExplanations ?? true;
        }
    }

    /// <summary>
    /// Model cho cấu hình ứng dụng
    /// </summary>
    public class AppSettings
    {
        public GeminiSettings? Gemini { get; set; }
        public OpenAISettings? OpenAI { get; set; } // Backward compatibility
        public AISettings? AI { get; set; }
    }

    public class GeminiSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gemini-pro";
    }

    public class OpenAISettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gpt-4o-mini";
    }

    public class AISettings
    {
        public bool EnableExplanations { get; set; } = true;
        public int MaxRetries { get; set; } = 3;
        public int TimeoutSeconds { get; set; } = 30;
    }
}
