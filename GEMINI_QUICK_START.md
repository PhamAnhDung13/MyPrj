# 🚀 Quick Start - Google Gemini API

## ⚡ Bắt đầu trong 3 bước

### 1️⃣ Lấy Gemini API Key MIỄN PHÍ (2 phút)

1. Truy cập: https://aistudio.google.com/app/apikey
2. Đăng nhập bằng Google Account
3. Click **"Create API Key"**
4. Chọn project hoặc tạo mới
5. Copy API key (bắt đầu bằng `AIza...`)

**🎉 MIỄN PHÍ**: Gemini có free tier rất hào phóng!
- 15 requests/phút
- 1 triệu tokens/tháng
- Không cần thẻ tín dụng

### 2️⃣ Cấu hình API Key (30 giây)

Mở file `appsettings.json` và paste API key:

```json
{
  "Gemini": {
    "ApiKey": "AIzaSy...YOUR_KEY_HERE",
    "Model": "gemini-1.5-flash"
  }
}
```

### 3️⃣ Sử dụng trong code (Copy & Paste)

```csharp
// THÊM using statements
using QuizzApp.Views;
using QuizzApp.ViewModels;
using QuizzApp.Services;

// SỬ DỤNG Gemini
string apiKey = ConfigurationHelper.GetGeminiApiKey();
var aiService = new GeminiExplanationService(apiKey);
var viewModel = new ExamResultViewModel(examResult, true, aiService);
var view = new ExamResultView(viewModel);
view.Show();
```

## 🎯 Code mẫu hoàn chỉnh

```csharp
private void ShowExamResultWithGemini(ExamResult examResult, bool showAnswers)
{
    try
    {
        // Lấy API key
        string apiKey = ConfigurationHelper.GetGeminiApiKey();
        
        // Kiểm tra API key
        if (string.IsNullOrWhiteSpace(apiKey) || 
            apiKey == "YOUR_GEMINI_API_KEY_HERE")
        {
            MessageBox.Show(
                "⚠️ Chưa cấu hình Gemini API Key!\n\n" +
                "Vui lòng mở file appsettings.json và thêm API key.",
                "Cần cấu hình"
            );
            
            // Fallback
            var oldWindow = new ExamResultWindow(examResult, showAnswers);
            oldWindow.Show();
            return;
        }
        
        // Tạo AI Service
        var aiService = new GeminiExplanationService(apiKey);
        var viewModel = new ExamResultViewModel(examResult, showAnswers, aiService);
        
        // Mở View
        var view = new ExamResultView(viewModel);
        view.Show();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
        
        // Fallback
        var oldWindow = new ExamResultWindow(examResult, showAnswers);
        oldWindow.Show();
    }
}
```

## 🧪 Test nhanh

```csharp
private void TestGemini_Click(object sender, RoutedEventArgs e)
{
    QuizzApp.Examples.AiExplanationExample.Example1_ShowResultWithAI();
}
```

## 💰 So sánh với OpenAI

| Feature | Gemini | OpenAI |
|---------|--------|--------|
| **Free Tier** | ✅ 15 req/min | ❌ Không có |
| **Chi phí** | 🆓 Miễn phí | 💵 $0.001/10 câu |
| **Cần thẻ** | ❌ Không | ✅ Có |
| **Tốc độ** | ⚡ Nhanh | ⚡ Nhanh |
| **Chất lượng** | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

## 🎁 Ưu điểm Gemini

1. **Miễn phí hoàn toàn** - Không cần thẻ tín dụng
2. **Quota cao** - 1 triệu tokens/tháng
3. **Nhanh** - Response time tốt
4. **Dễ setup** - Chỉ cần Google Account
5. **Tiếng Việt tốt** - Hiểu và sinh text tiếng Việt rất tốt

## 📊 Models có sẵn

| Model | Tốc độ | Chất lượng | Khuyến nghị |
|-------|--------|------------|-------------|
| `gemini-1.5-flash` | ⚡⚡⚡ | ⭐⭐⭐⭐ | ✅ Mặc định |
| `gemini-1.5-pro` | ⚡⚡ | ⭐⭐⭐⭐⭐ | Nếu cần chất lượng cao |
| `gemini-1.0-pro` | ⚡⚡⚡ | ⭐⭐⭐ | Legacy |

## ❓ Troubleshooting

### Lỗi: "API key not valid"
- Kiểm tra key trong appsettings.json
- Key phải bắt đầu bằng `AIza`

### Lỗi: "Quota exceeded"
- Free tier: 15 requests/phút
- Đợi 1 phút rồi thử lại

### Lỗi: "Model not found"
- Kiểm tra tên model trong config
- Dùng `gemini-1.5-flash` (khuyến nghị)

## 🔗 Links hữu ích

- **Get API Key**: https://aistudio.google.com/app/apikey
- **Documentation**: https://ai.google.dev/docs
- **Pricing**: https://ai.google.dev/pricing
- **Models**: https://ai.google.dev/models/gemini

## 🎉 Hoàn tất!

Bây giờ bạn có AI giải thích đáp án **MIỄN PHÍ** với Gemini!

**Lưu ý**: Gemini free tier đủ cho hầu hết các trường hợp sử dụng trong giáo dục.
