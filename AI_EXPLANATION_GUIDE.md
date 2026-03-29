# 🤖 Hướng dẫn sử dụng tính năng AI Giải thích đáp án

## 📋 Tổng quan
Tính năng này sử dụng OpenAI API (GPT-4o-mini) để tự động sinh lời giải thích cho từng câu hỏi trắc nghiệm sau khi học sinh hoàn thành bài thi.

## 🚀 Cài đặt

### 1. Cấu hình API Key

Mở file `appsettings.json` và thay thế `YOUR_OPENAI_API_KEY_HERE` bằng API key thật của bạn:

```json
{
  "OpenAI": {
    "ApiKey": "sk-proj-xxxxxxxxxxxxxxxxxxxxx",
    "Model": "gpt-4o-mini"
  }
}
```

### 2. Lấy OpenAI API Key

1. Truy cập: https://platform.openai.com/api-keys
2. Đăng nhập hoặc tạo tài khoản
3. Click "Create new secret key"
4. Copy API key và paste vào `appsettings.json`

### 3. Nạp tiền vào tài khoản OpenAI

- Truy cập: https://platform.openai.com/account/billing
- Thêm phương thức thanh toán
- Nạp ít nhất $5 để bắt đầu sử dụng

## 💻 Cách sử dụng trong code

### Cách 1: Sử dụng View mới (MVVM)

```csharp
using QuizzApp.Views;
using QuizzApp.ViewModels;
using QuizzApp.Services;

// Tạo AI Service với API key từ config
string apiKey = ConfigurationHelper.GetOpenAiApiKey();
string model = ConfigurationHelper.GetOpenAiModel();
var aiService = new OpenAiExplanationService(apiKey, model);

// Tạo ViewModel
var viewModel = new ExamResultViewModel(examResult, showAnswers: true, aiService);

// Mở View
var view = new ExamResultView(viewModel);
view.Show();
```

### Cách 2: Thay thế ExamResultWindow cũ

Tìm các chỗ gọi `ExamResultWindow` trong code và thay bằng:

```csharp
// CŨ:
// var resultWindow = new ExamResultWindow(examResult, true);
// resultWindow.Show();

// MỚI:
string apiKey = ConfigurationHelper.GetOpenAiApiKey();
var aiService = new OpenAiExplanationService(apiKey);
var viewModel = new ExamResultViewModel(examResult, true, aiService);
var view = new ExamResultView(viewModel);
view.Show();
```

## 📁 Cấu trúc thư mục

```
WpfApp1/
├── Models/
│   └── AiExplanation.cs          # Model cho giải thích AI
├── Services/
│   ├── IAiService.cs             # Interface cho AI service
│   ├── OpenAiExplanationService.cs  # Implementation OpenAI
│   └── ConfigurationHelper.cs    # Helper đọc config
├── ViewModels/
│   ├── ViewModelBase.cs          # Base class cho ViewModel
│   ├── RelayCommand.cs           # Command implementation
│   └── ExamResultViewModel.cs    # ViewModel cho màn hình kết quả
├── Views/
│   ├── ExamResultView.xaml       # View XAML
│   └── ExamResultView.xaml.cs    # Code-behind
└── appsettings.json              # File cấu hình
```

## 🎯 Tính năng chính

### 1. Hiển thị kết quả thi
- Điểm số và xếp loại
- Số câu đúng/sai
- Thời gian làm bài

### 2. Chi tiết từng câu hỏi
- Câu hỏi
- Đáp án của học sinh
- Đáp án đúng
- Kết quả (đúng/sai)

### 3. Giải thích AI
- Click nút "🤖 Xem giải thích AI cho tất cả câu hỏi"
- AI sẽ tự động sinh giải thích cho từng câu
- Hiển thị tiến độ tải (1/10, 2/10, ...)
- Giải thích ngắn gọn, dễ hiểu bằng tiếng Việt

## ⚙️ Tùy chỉnh

### Thay đổi Model AI

Trong `appsettings.json`:
```json
{
  "OpenAI": {
    "Model": "gpt-4"  // Hoặc "gpt-3.5-turbo", "gpt-4-turbo"
  }
}
```

### Tắt tính năng AI

```json
{
  "AI": {
    "EnableExplanations": false
  }
}
```

### Điều chỉnh timeout

```json
{
  "AI": {
    "TimeoutSeconds": 60  // Tăng thời gian chờ
  }
}
```

## 💰 Chi phí ước tính

- Model: **gpt-4o-mini**
- Input: $0.15 / 1M tokens
- Output: $0.60 / 1M tokens

**Ví dụ:**
- 1 câu hỏi ≈ 100 tokens input + 150 tokens output
- Chi phí: ~$0.0001 / câu
- 10 câu hỏi: ~$0.001 (≈ 25 VNĐ)
- 1000 lượt thi (10 câu): ~$1 (≈ 25,000 VNĐ)

## 🔧 Xử lý lỗi

### Lỗi: "API Key không hợp lệ"
- Kiểm tra API key trong `appsettings.json`
- Đảm bảo key bắt đầu bằng `sk-`

### Lỗi: "Rate limit exceeded"
- Đợi 1 phút rồi thử lại
- Hoặc nâng cấp plan OpenAI

### Lỗi: "Insufficient quota"
- Nạp thêm tiền vào tài khoản OpenAI

## 📝 Ví dụ giải thích AI

**Câu hỏi:** Số nào lớn hơn 7?
- A. 5
- B. 9 ✓
- C. 3
- D. 1

**Học sinh chọn:** A (Sai)

**AI giải thích:**
> Đáp án đúng là 9 vì 9 > 7. Trong các số đã cho (5, 9, 3, 1), chỉ có số 9 là lớn hơn 7. Đáp án 5 không đúng vì 5 < 7, nghĩa là 5 nhỏ hơn 7 chứ không phải lớn hơn.

## 🎓 Best Practices

1. **Chỉ bật AI cho Practice Mode**: Tiết kiệm chi phí
2. **Cache kết quả**: Lưu giải thích để tái sử dụng
3. **Batch processing**: Gửi nhiều câu cùng lúc (nếu API hỗ trợ)
4. **Error handling**: Luôn có fallback khi API lỗi
5. **User feedback**: Cho phép học sinh đánh giá giải thích

## 🔗 Tài liệu tham khảo

- OpenAI API Docs: https://platform.openai.com/docs
- Pricing: https://openai.com/pricing
- Rate Limits: https://platform.openai.com/docs/guides/rate-limits

## 📞 Hỗ trợ

Nếu gặp vấn đề, kiểm tra:
1. API key có đúng không
2. Tài khoản OpenAI có đủ tiền không
3. Internet connection
4. File `appsettings.json` có đúng format không

---

**Lưu ý:** Đây là tính năng tốn phí. Hãy theo dõi usage tại https://platform.openai.com/usage
