# 🤖 Tính năng AI Giải thích đáp án - Hướng dẫn đầy đủ

## 📌 Tổng quan

Tính năng này tích hợp OpenAI GPT-4o-mini để tự động sinh lời giải thích cho từng câu hỏi trắc nghiệm sau khi học sinh hoàn thành bài thi. Được xây dựng theo mô hình **MVVM** chuẩn với WPF.

## 🏗️ Kiến trúc

### Cấu trúc thư mục
```
WpfApp1/
├── Models/
│   └── AiExplanation.cs              # Model cho giải thích AI
├── Services/
│   ├── IAiService.cs                 # Interface cho AI service
│   ├── OpenAiExplanationService.cs   # Implementation OpenAI API
│   └── ConfigurationHelper.cs        # Helper đọc config
├── ViewModels/
│   ├── ViewModelBase.cs              # Base ViewModel (INotifyPropertyChanged)
│   ├── RelayCommand.cs               # Command implementation
│   └── ExamResultViewModel.cs        # ViewModel cho màn hình kết quả
├── Views/
│   ├── ExamResultView.xaml           # View XAML mới
│   └── ExamResultView.xaml.cs        # Code-behind
├── Examples/
│   └── AiExplanationExample.cs       # Ví dụ sử dụng
├── appsettings.json                  # File cấu hình
└── AI_EXPLANATION_GUIDE.md           # Hướng dẫn chi tiết
```

### Các thành phần chính

#### 1. **Models**
- `AiExplanation`: Chứa thông tin giải thích AI cho một câu hỏi
  - QuestionText, CorrectAnswer, UserAnswer
  - Explanation, IsLoading, HasError

#### 2. **Services**
- `IAiService`: Interface định nghĩa contract
  ```csharp
  Task<string> GetExplanationAsync(string question, string correctAnswer, string userAnswer);
  ```
  
- `OpenAiExplanationService`: Implementation gọi OpenAI API
  - Sử dụng HttpClient
  - Model: gpt-4o-mini
  - Timeout: 30 giây
  - Xử lý lỗi đầy đủ

- `ConfigurationHelper`: Đọc cấu hình từ appsettings.json

#### 3. **ViewModels**
- `ViewModelBase`: Base class implement INotifyPropertyChanged
- `RelayCommand`: Command cho button binding
- `ExamResultViewModel`: ViewModel chính
  - Quản lý state của UI
  - Gọi AI service async
  - ObservableCollection cho data binding

#### 4. **Views**
- `ExamResultView.xaml`: XAML với data binding
- `ExamResultView.xaml.cs`: Code-behind tối giản

## 🚀 Cài đặt nhanh

### Bước 1: Cấu hình API Key

Mở `appsettings.json`:
```json
{
  "OpenAI": {
    "ApiKey": "sk-proj-YOUR_ACTUAL_API_KEY_HERE",
    "Model": "gpt-4o-mini"
  }
}
```

### Bước 2: Lấy OpenAI API Key

1. Truy cập: https://platform.openai.com/api-keys
2. Đăng nhập/Đăng ký
3. Click "Create new secret key"
4. Copy và paste vào appsettings.json

### Bước 3: Nạp tiền (nếu chưa có)

- Truy cập: https://platform.openai.com/account/billing
- Nạp tối thiểu $5

## 💻 Cách sử dụng

### Cách 1: Sử dụng trực tiếp (Đơn giản nhất)

```csharp
using QuizzApp.Views;
using QuizzApp.ViewModels;
using QuizzApp.Services;

// Trong code nơi bạn muốn hiển thị kết quả thi:
public void ShowExamResult(ExamResult examResult)
{
    try
    {
        // 1. Lấy API key từ config
        string apiKey = ConfigurationHelper.GetOpenAiApiKey();
        
        // 2. Kiểm tra API key
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_OPENAI_API_KEY_HERE")
        {
            MessageBox.Show("Chưa cấu hình OpenAI API Key!", "Cảnh báo");
            return;
        }
        
        // 3. Tạo AI Service
        var aiService = new OpenAiExplanationService(apiKey);
        
        // 4. Tạo ViewModel
        var viewModel = new ExamResultViewModel(
            examResult, 
            showAnswers: true,  // true = hiển thị chi tiết
            aiService
        );
        
        // 5. Mở View
        var view = new ExamResultView(viewModel);
        view.Show();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
    }
}
```

### Cách 2: Thay thế ExamResultWindow cũ

Tìm tất cả các chỗ gọi `ExamResultWindow` và thay thế:

**CŨ:**
```csharp
var resultWindow = new ExamResultWindow(examResult, true);
resultWindow.Show();
```

**MỚI:**
```csharp
string apiKey = ConfigurationHelper.GetOpenAiApiKey();
var aiService = new OpenAiExplanationService(apiKey);
var viewModel = new ExamResultViewModel(examResult, true, aiService);
var view = new ExamResultView(viewModel);
view.Show();
```

### Cách 3: Với fallback (An toàn nhất)

```csharp
public void ShowExamResultSafely(ExamResult examResult, bool showAnswers)
{
    // Kiểm tra xem có bật AI không
    if (!ConfigurationHelper.IsAiExplanationsEnabled())
    {
        // Dùng window cũ
        var oldWindow = new ExamResultWindow(examResult, showAnswers);
        oldWindow.Show();
        return;
    }
    
    try
    {
        // Thử dùng AI
        string apiKey = ConfigurationHelper.GetOpenAiApiKey();
        
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_OPENAI_API_KEY_HERE")
        {
            throw new Exception("API key chưa được cấu hình");
        }
        
        var aiService = new OpenAiExplanationService(apiKey);
        var viewModel = new ExamResultViewModel(examResult, showAnswers, aiService);
        var view = new ExamResultView(viewModel);
        view.Show();
    }
    catch (Exception ex)
    {
        // Fallback về window cũ nếu có lỗi
        MessageBox.Show(
            $"Không thể khởi tạo AI: {ex.Message}\n\nSử dụng màn hình thông thường.",
            "Cảnh báo"
        );
        
        var oldWindow = new ExamResultWindow(examResult, showAnswers);
        oldWindow.Show();
    }
}
```

## 🎯 Tính năng

### 1. Màn hình kết quả thi
- ✅ Hiển thị điểm số và xếp loại
- ✅ Thống kê: số câu đúng/sai, thời gian
- ✅ Màu sắc theo xếp loại (Xuất sắc, Giỏi, Khá, TB, Yếu)

### 2. Chi tiết từng câu hỏi
- ✅ Câu hỏi
- ✅ Đáp án của học sinh
- ✅ Đáp án đúng
- ✅ Kết quả (✓ Đúng / ✗ Sai)

### 3. Giải thích AI
- ✅ Nút "🤖 Xem giải thích AI cho tất cả câu hỏi"
- ✅ Loading indicator với tiến độ
- ✅ Giải thích ngắn gọn, dễ hiểu bằng tiếng Việt
- ✅ Xử lý lỗi gracefully

## 📊 Demo/Test

### Chạy ví dụ demo

```csharp
using QuizzApp.Examples;

// Trong button click hoặc menu:
private void TestAiExplanation_Click(object sender, RoutedEventArgs e)
{
    // Ví dụ 1: Mở màn hình với dữ liệu mẫu
    AiExplanationExample.Example1_ShowResultWithAI();
    
    // Hoặc ví dụ 2: Test AI service trực tiếp
    // AiExplanationExample.Example2_TestAiServiceDirectly();
}
```

## ⚙️ Cấu hình nâng cao

### Thay đổi Model AI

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
    "TimeoutSeconds": 60
  }
}
```

## 💰 Chi phí

### Model: gpt-4o-mini
- **Input**: $0.15 / 1M tokens
- **Output**: $0.60 / 1M tokens

### Ước tính:
| Số câu | Chi phí/lượt | Chi phí/1000 lượt |
|--------|--------------|-------------------|
| 5 câu  | ~$0.0005     | ~$0.50            |
| 10 câu | ~$0.001      | ~$1.00            |
| 20 câu | ~$0.002      | ~$2.00            |

**Lưu ý**: Chi phí thực tế phụ thuộc vào độ dài câu hỏi và giải thích.

## 🔧 Xử lý lỗi thường gặp

### Lỗi: "API Key không hợp lệ"
**Nguyên nhân**: API key sai hoặc chưa cấu hình
**Giải pháp**: 
- Kiểm tra API key trong appsettings.json
- Đảm bảo key bắt đầu bằng `sk-`

### Lỗi: "Rate limit exceeded"
**Nguyên nhân**: Gửi quá nhiều request
**Giải pháp**:
- Đợi 1 phút rồi thử lại
- Nâng cấp plan OpenAI

### Lỗi: "Insufficient quota"
**Nguyên nhân**: Hết tiền trong tài khoản
**Giải pháp**: Nạp thêm tiền vào OpenAI

### Lỗi: "Request timeout"
**Nguyên nhân**: Mạng chậm hoặc API quá tải
**Giải pháp**: 
- Kiểm tra kết nối internet
- Tăng timeout trong config
- Thử lại sau

## 📝 Ví dụ Output

### Câu hỏi: Số nào lớn hơn 7?
**Đáp án đúng**: 9  
**Học sinh chọn**: 5 (Sai)

**AI giải thích**:
> Đáp án đúng là 9 vì 9 > 7. Trong các số đã cho (5, 9, 3, 1), chỉ có số 9 là lớn hơn 7. Đáp án 5 không đúng vì 5 < 7, nghĩa là 5 nhỏ hơn 7 chứ không phải lớn hơn.

### Câu hỏi: 3 + 2 = ?
**Đáp án đúng**: 5  
**Học sinh chọn**: 5 (Đúng)

**AI giải thích**:
> Chính xác! 3 + 2 = 5. Khi cộng 3 và 2, ta đếm thêm 2 đơn vị từ số 3: 3 → 4 → 5. Bạn đã tính toán đúng phép cộng cơ bản này.

## 🎓 Best Practices

1. **Chỉ bật AI cho Practice Mode**: Tiết kiệm chi phí
2. **Cache kết quả**: Lưu giải thích để tái sử dụng (TODO)
3. **Batch processing**: Tối ưu số lượng request (TODO)
4. **Error handling**: Luôn có fallback
5. **User feedback**: Cho phép đánh giá giải thích (TODO)

## 🔗 Tài liệu tham khảo

- [OpenAI API Documentation](https://platform.openai.com/docs)
- [Pricing](https://openai.com/pricing)
- [Rate Limits](https://platform.openai.com/docs/guides/rate-limits)
- [MVVM Pattern](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/data-binding-overview)

## 📞 Troubleshooting

### Checklist khi gặp lỗi:
- [ ] API key có đúng không?
- [ ] Tài khoản OpenAI có đủ tiền không?
- [ ] Internet connection có ổn định không?
- [ ] File appsettings.json có đúng format JSON không?
- [ ] Có thông báo lỗi cụ thể nào không?

### Kiểm tra usage:
- Truy cập: https://platform.openai.com/usage
- Xem số request và chi phí

## 🚧 TODO / Tính năng tương lai

- [ ] Cache giải thích để tái sử dụng
- [ ] Batch processing nhiều câu cùng lúc
- [ ] Cho phép user đánh giá giải thích
- [ ] Hỗ trợ nhiều ngôn ngữ
- [ ] Tùy chỉnh prompt theo từng môn học
- [ ] Export giải thích ra PDF
- [ ] Offline mode với model local

## 📄 License

Tính năng này sử dụng OpenAI API. Vui lòng tuân thủ [OpenAI Terms of Use](https://openai.com/policies/terms-of-use).

---

**Phát triển bởi**: QuizzApp Team  
**Phiên bản**: 1.0.0  
**Ngày cập nhật**: 2025-10-25
