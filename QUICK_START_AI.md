# 🚀 Quick Start - AI Explanation Feature

## ⚡ Bắt đầu trong 3 bước

### 1️⃣ Cấu hình API Key (1 phút)

Mở file `appsettings.json` và thay thế API key:

```json
{
  "OpenAI": {
    "ApiKey": "sk-proj-YOUR_ACTUAL_KEY_HERE",
    "Model": "gpt-4o-mini"
  }
}
```

**Lấy API key tại**: https://platform.openai.com/api-keys

### 2️⃣ Sử dụng trong code (Copy & Paste)

Thay thế code hiển thị kết quả thi cũ:

```csharp
// THÊM using statements
using QuizzApp.Views;
using QuizzApp.ViewModels;
using QuizzApp.Services;

// THAY THẾ code cũ:
// var resultWindow = new ExamResultWindow(examResult, true);
// resultWindow.Show();

// BẰNG code mới:
string apiKey = ConfigurationHelper.GetOpenAiApiKey();
var aiService = new OpenAiExplanationService(apiKey);
var viewModel = new ExamResultViewModel(examResult, true, aiService);
var view = new ExamResultView(viewModel);
view.Show();
```

### 3️⃣ Chạy thử

Build và chạy ứng dụng. Sau khi làm bài thi:
1. Xem kết quả
2. Click nút **"🤖 Xem giải thích AI cho tất cả câu hỏi"**
3. Đợi AI sinh giải thích (5-10 giây cho 10 câu)

## 📍 Tìm các file cần sửa

### Các file thường gọi ExamResultWindow:

```bash
# Tìm trong project:
- TakeExamWindow.xaml.cs
- ExamListWindow.xaml.cs
- ManageExamsWindow.xaml.cs
```

### Ví dụ cụ thể trong TakeExamWindow.xaml.cs:

**TÌM đoạn code này:**
```csharp
var resultWindow = new ExamResultWindow(examResult, showAnswerDetails);
resultWindow.Show();
this.Close();
```

**THAY BẰNG:**
```csharp
// Sử dụng AI Explanation
string apiKey = ConfigurationHelper.GetOpenAiApiKey();
var aiService = new OpenAiExplanationService(apiKey);
var viewModel = new ExamResultViewModel(examResult, showAnswerDetails, aiService);
var view = new ExamResultView(viewModel);
view.Show();
this.Close();
```

## 🎯 Code mẫu hoàn chỉnh

```csharp
private void ShowExamResultWithAI(ExamResult examResult, bool showAnswers)
{
    try
    {
        // Lấy API key từ config
        string apiKey = ConfigurationHelper.GetOpenAiApiKey();
        
        // Kiểm tra API key
        if (string.IsNullOrWhiteSpace(apiKey) || 
            apiKey == "YOUR_OPENAI_API_KEY_HERE")
        {
            MessageBox.Show(
                "⚠️ Chưa cấu hình OpenAI API Key!\n\n" +
                "Vui lòng mở file appsettings.json và thêm API key.",
                "Cần cấu hình",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
            
            // Fallback: Dùng window cũ
            var oldWindow = new ExamResultWindow(examResult, showAnswers);
            oldWindow.Show();
            return;
        }
        
        // Tạo AI Service và ViewModel
        var aiService = new OpenAiExplanationService(apiKey);
        var viewModel = new ExamResultViewModel(examResult, showAnswers, aiService);
        
        // Mở View mới
        var view = new ExamResultView(viewModel);
        view.Show();
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"Lỗi khởi tạo AI: {ex.Message}\n\n" +
            "Sử dụng màn hình thông thường.",
            "Cảnh báo",
            MessageBoxButton.OK,
            MessageBoxImage.Warning
        );
        
        // Fallback
        var oldWindow = new ExamResultWindow(examResult, showAnswers);
        oldWindow.Show();
    }
}
```

## 🧪 Test nhanh

Thêm button test vào MainWindow hoặc menu:

```csharp
private void TestAI_Click(object sender, RoutedEventArgs e)
{
    // Sử dụng example có sẵn
    QuizzApp.Examples.AiExplanationExample.Example1_ShowResultWithAI();
}
```

## 💡 Tips

### Chỉ bật AI cho Practice Mode
```csharp
bool showAnswers = (examMode == "Practice");
```

### Tắt AI tạm thời
Trong `appsettings.json`:
```json
{
  "AI": {
    "EnableExplanations": false
  }
}
```

### Kiểm tra trước khi gọi AI
```csharp
if (ConfigurationHelper.IsAiExplanationsEnabled())
{
    // Dùng AI
}
else
{
    // Dùng window cũ
}
```

## 💰 Chi phí ước tính

- **10 câu hỏi**: ~$0.001 (≈ 25 VNĐ)
- **100 lượt thi**: ~$0.10 (≈ 2,500 VNĐ)
- **1000 lượt thi**: ~$1.00 (≈ 25,000 VNĐ)

## ❓ Troubleshooting nhanh

| Lỗi | Giải pháp |
|-----|-----------|
| "API Key không hợp lệ" | Kiểm tra key trong appsettings.json |
| "Rate limit exceeded" | Đợi 1 phút hoặc nâng cấp plan |
| "Insufficient quota" | Nạp tiền vào OpenAI |
| "Request timeout" | Kiểm tra internet, tăng timeout |

## 📚 Tài liệu đầy đủ

- `README_AI_EXPLANATION.md` - Hướng dẫn chi tiết
- `AI_EXPLANATION_GUIDE.md` - Guide đầy đủ
- `Examples/AiExplanationExample.cs` - Code mẫu

## 🎉 Hoàn tất!

Bây giờ ứng dụng của bạn đã có AI giải thích đáp án tự động!

**Lưu ý**: Nhớ theo dõi usage tại https://platform.openai.com/usage
