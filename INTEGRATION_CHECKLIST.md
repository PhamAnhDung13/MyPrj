# ✅ Checklist Tích hợp AI Explanation vào Project

## 📋 Bước 1: Cấu hình (5 phút)

### 1.1 Lấy OpenAI API Key
- [ ] Truy cập https://platform.openai.com/api-keys
- [ ] Đăng nhập/Đăng ký tài khoản
- [ ] Click "Create new secret key"
- [ ] Copy API key (bắt đầu bằng `sk-`)

### 1.2 Cấu hình appsettings.json
- [ ] Mở file `appsettings.json`
- [ ] Paste API key vào `OpenAI.ApiKey`
- [ ] Lưu file

```json
{
  "OpenAI": {
    "ApiKey": "sk-proj-YOUR_KEY_HERE",  ← Paste key vào đây
    "Model": "gpt-4o-mini"
  }
}
```

### 1.3 Nạp tiền OpenAI (nếu chưa có)
- [ ] Truy cập https://platform.openai.com/account/billing
- [ ] Thêm phương thức thanh toán
- [ ] Nạp tối thiểu $5

---

## 📋 Bước 2: Tích hợp vào Code (10-15 phút)

### 2.1 Tìm các file gọi ExamResultWindow

Tìm trong project các file có dòng:
```csharp
new ExamResultWindow(examResult, ...)
```

**Các file thường gặp:**
- [ ] `TakeExamWindow.xaml.cs`
- [ ] `ExamListWindow.xaml.cs`
- [ ] `ManageExamsWindow.xaml.cs`
- [ ] Các file khác: _______________

### 2.2 Thêm using statements

Thêm vào đầu mỗi file cần sửa:
```csharp
using QuizzApp.Views;
using QuizzApp.ViewModels;
using QuizzApp.Services;
```

### 2.3 Thay thế code

**TÌM code cũ:**
```csharp
var resultWindow = new ExamResultWindow(examResult, showAnswerDetails);
resultWindow.Show();
```

**THAY BẰNG code mới:**
```csharp
// Sử dụng AI Explanation
try
{
    string apiKey = ConfigurationHelper.GetOpenAiApiKey();
    
    if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_OPENAI_API_KEY_HERE")
    {
        // Fallback nếu chưa config
        var oldWindow = new ExamResultWindow(examResult, showAnswerDetails);
        oldWindow.Show();
    }
    else
    {
        // Dùng AI
        var aiService = new OpenAiExplanationService(apiKey);
        var viewModel = new ExamResultViewModel(examResult, showAnswerDetails, aiService);
        var view = new ExamResultView(viewModel);
        view.Show();
    }
}
catch (Exception ex)
{
    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
    // Fallback
    var oldWindow = new ExamResultWindow(examResult, showAnswerDetails);
    oldWindow.Show();
}
```

### 2.4 Checklist từng file

#### File: TakeExamWindow.xaml.cs
- [ ] Thêm using statements
- [ ] Tìm method hiển thị kết quả (thường là `SubmitExam` hoặc `ShowResult`)
- [ ] Thay thế code
- [ ] Test

#### File: ExamListWindow.xaml.cs
- [ ] Thêm using statements
- [ ] Tìm method hiển thị kết quả
- [ ] Thay thế code
- [ ] Test

#### File: ManageExamsWindow.xaml.cs
- [ ] Thêm using statements
- [ ] Tìm method hiển thị kết quả
- [ ] Thay thế code
- [ ] Test

#### File khác: _______________
- [ ] Thêm using statements
- [ ] Tìm method hiển thị kết quả
- [ ] Thay thế code
- [ ] Test

---

## 📋 Bước 3: Build & Test (5 phút)

### 3.1 Build Project
- [ ] Clean solution: `dotnet clean`
- [ ] Build solution: `dotnet build`
- [ ] Kiểm tra không có error (warnings OK)

### 3.2 Test cơ bản
- [ ] Chạy ứng dụng
- [ ] Đăng nhập
- [ ] Làm một bài thi ngắn (5 câu)
- [ ] Nộp bài
- [ ] Kiểm tra màn hình kết quả hiển thị đúng

### 3.3 Test AI Explanation
- [ ] Click nút "🤖 Xem giải thích AI cho tất cả câu hỏi"
- [ ] Kiểm tra loading indicator hiển thị
- [ ] Đợi AI sinh giải thích (~10-20 giây cho 5 câu)
- [ ] Kiểm tra giải thích hiển thị đúng
- [ ] Đọc giải thích có hợp lý không

### 3.4 Test Error Cases
- [ ] Test với API key sai → Hiển thị lỗi + fallback
- [ ] Test không có internet → Hiển thị lỗi + fallback
- [ ] Test với API key trống → Fallback về window cũ

---

## 📋 Bước 4: Optional Enhancements

### 4.1 Chỉ bật AI cho Practice Mode
```csharp
bool showAnswers = (examMode == "Practice");
// Chỉ hiển thị AI khi Practice mode
```

- [ ] Implement logic này
- [ ] Test với OneTime mode → Không có nút AI
- [ ] Test với Practice mode → Có nút AI

### 4.2 Thêm button test vào menu
```csharp
private void TestAI_Click(object sender, RoutedEventArgs e)
{
    QuizzApp.Examples.AiExplanationExample.Example1_ShowResultWithAI();
}
```

- [ ] Thêm button vào MainWindow/Menu
- [ ] Test button

### 4.3 Thêm setting bật/tắt AI
- [ ] Thêm checkbox trong Settings
- [ ] Lưu vào config
- [ ] Kiểm tra trước khi dùng AI

---

## 📋 Bước 5: Monitoring & Maintenance

### 5.1 Theo dõi Usage
- [ ] Bookmark: https://platform.openai.com/usage
- [ ] Kiểm tra usage hàng ngày
- [ ] Set budget alert trong OpenAI dashboard

### 5.2 Cost Tracking
- [ ] Ghi lại số lượng request/ngày
- [ ] Tính chi phí trung bình/user
- [ ] Điều chỉnh nếu cần

### 5.3 User Feedback
- [ ] Thu thập feedback từ học sinh
- [ ] Cải thiện prompt nếu cần
- [ ] Điều chỉnh UI/UX

---

## 🎯 Quick Reference

### Các file quan trọng
```
Models/AiExplanation.cs
Services/IAiService.cs
Services/OpenAiExplanationService.cs
Services/ConfigurationHelper.cs
ViewModels/ExamResultViewModel.cs
Views/ExamResultView.xaml
appsettings.json
```

### Commands hữu ích
```bash
# Build
dotnet build WpfApp1.csproj

# Clean
dotnet clean WpfApp1.csproj

# Run
dotnet run --project WpfApp1.csproj

# Find usage of ExamResultWindow
grep -r "new ExamResultWindow" --include="*.cs"
```

### Troubleshooting nhanh
| Vấn đề | Giải pháp |
|--------|-----------|
| Build error | Check using statements |
| API key invalid | Kiểm tra appsettings.json |
| Timeout | Tăng TimeoutSeconds trong config |
| Rate limit | Đợi 1 phút hoặc nâng cấp plan |

---

## ✅ Final Checklist

Trước khi deploy production:
- [ ] API key đã được cấu hình
- [ ] Đã test với dữ liệu thật
- [ ] Error handling hoạt động tốt
- [ ] Fallback mechanism hoạt động
- [ ] Documentation đã được đọc
- [ ] Team đã được training
- [ ] Monitoring đã được setup
- [ ] Budget alert đã được set

---

## 📞 Support

Nếu gặp vấn đề:
1. Đọc `README_AI_EXPLANATION.md`
2. Đọc `AI_EXPLANATION_GUIDE.md`
3. Check `Examples/AiExplanationExample.cs`
4. Xem OpenAI docs: https://platform.openai.com/docs

---

**Estimated Time**: 20-30 phút cho toàn bộ quá trình
**Difficulty**: ⭐⭐☆☆☆ (Easy to Medium)
**Status**: Ready to integrate
