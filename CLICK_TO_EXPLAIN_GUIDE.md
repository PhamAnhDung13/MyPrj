# 🖱️ Hướng dẫn: Click để xem giải thích AI

## 🎯 Tính năng mới

Bây giờ bạn có thể xem giải thích AI cho **từng câu hỏi riêng lẻ** thay vì phải load tất cả cùng lúc!

## 📖 Cách sử dụng

### Bước 1: Xem kết quả thi
Sau khi làm bài thi xong, màn hình kết quả sẽ hiển thị danh sách các câu hỏi.

### Bước 2: Click vào câu hỏi muốn xem giải thích
- **Click chuột trái** vào bất kỳ câu hỏi nào
- Nút **"🤖 Xem giải thích AI cho câu này"** sẽ xuất hiện

### Bước 3: Click nút AI
- Click vào nút **"🤖 Xem giải thích AI cho câu này"**
- Loading indicator sẽ hiện ra (~2-3 giây)
- Giải thích AI sẽ hiển thị ngay dưới câu hỏi

### Bước 4: Xem thêm câu khác
- Click vào câu hỏi khác
- Lặp lại bước 2-3

## ✨ Ưu điểm

### 1. **Tiết kiệm thời gian**
- Chỉ load giải thích cho câu bạn muốn xem
- Không phải đợi load tất cả câu

### 2. **Tiết kiệm quota**
- Chỉ gọi API khi cần
- Không lãng phí request cho câu không quan tâm

### 3. **Trải nghiệm tốt hơn**
- Click vào đâu, xem ngay đó
- Không bị overwhelm với quá nhiều thông tin

## 🎨 Giao diện

```
┌─────────────────────────────────────────┐
│ Câu hỏi: 8 + 5 = 12. Đúng hay sai?     │
│                                         │
│ 📝 Câu trả lời của bạn: Sai            │
│ ✅ Đáp án đúng: Sai                    │
│ 🎯 Kết quả: ✓ Đúng                     │
│                                         │
│ [🤖 Xem giải thích AI cho câu này]     │ ← Click vào đây
└─────────────────────────────────────────┘

↓ Sau khi click

┌─────────────────────────────────────────┐
│ Câu hỏi: 8 + 5 = 12. Đúng hay sai?     │
│                                         │
│ 📝 Câu trả lời của bạn: Sai            │
│ ✅ Đáp án đúng: Sai                    │
│ 🎯 Kết quả: ✓ Đúng                     │
│                                         │
│ ⏳ Đang tải giải thích...               │ ← Loading
└─────────────────────────────────────────┘

↓ Sau 2-3 giây

┌─────────────────────────────────────────┐
│ Câu hỏi: 8 + 5 = 12. Đúng hay sai?     │
│                                         │
│ 📝 Câu trả lời của bạn: Sai            │
│ ✅ Đáp án đúng: Sai                    │
│ 🎯 Kết quả: ✓ Đúng                     │
│                                         │
│ ┌───────────────────────────────────┐  │
│ │ 🤖 Giải thích từ AI:              │  │
│ │                                   │  │
│ │ Chính xác! 8 + 5 = 13, không     │  │
│ │ phải 12. Bạn đã trả lời đúng     │  │
│ │ rằng phát biểu này là sai.       │  │
│ └───────────────────────────────────┘  │
└─────────────────────────────────────────┘
```

## 🔄 So sánh với cách cũ

### Cách cũ (Load tất cả)
```
1. Click "Xem giải thích AI cho tất cả câu hỏi"
2. Đợi 20-30 giây (cho 10 câu)
3. Scroll xuống xem từng câu
```

**Nhược điểm:**
- ❌ Mất thời gian đợi
- ❌ Tốn quota cho câu không cần
- ❌ Quá nhiều thông tin cùng lúc

### Cách mới (Click từng câu)
```
1. Click vào câu muốn xem
2. Click nút AI
3. Đợi 2-3 giây
4. Xem giải thích ngay
```

**Ưu điểm:**
- ✅ Nhanh chóng
- ✅ Tiết kiệm quota
- ✅ Tập trung vào từng câu

## 💡 Tips

### Tip 1: Ưu tiên câu sai
Chỉ xem giải thích cho các câu trả lời **sai** để học từ lỗi sai.

### Tip 2: Click nhiều lần
Nếu không hiểu, có thể click lại để xem giải thích khác (mỗi lần AI có thể giải thích hơi khác).

### Tip 3: Kết hợp cả hai
- Dùng nút "Load tất cả" nếu muốn xem hết
- Dùng click từng câu nếu chỉ quan tâm một vài câu

## 🎯 Use Cases

### Use Case 1: Học sinh chỉ sai 2-3 câu
```
✅ Chỉ click vào 2-3 câu sai
✅ Tiết kiệm thời gian
✅ Tập trung học phần yếu
```

### Use Case 2: Học sinh muốn hiểu sâu
```
✅ Click vào câu khó
✅ Đọc giải thích kỹ
✅ Click câu khác nếu cần
```

### Use Case 3: Giáo viên review
```
✅ Click vào câu học sinh hay sai
✅ Xem AI giải thích như thế nào
✅ Bổ sung thêm nếu cần
```

## 🔧 Technical Details

### Event Flow
```
User clicks question
    ↓
MouseLeftButtonDown event
    ↓
Toggle ShowAiButton = true
    ↓
Button appears
    ↓
User clicks AI button
    ↓
LoadAiForQuestion_Click event
    ↓
Call ViewModel.LoadSingleQuestionExplanationAsync()
    ↓
IsLoadingSingle = true
    ↓
Call Gemini API
    ↓
Parse response
    ↓
Update AiExplanation
    ↓
IsExplanationLoaded = true
    ↓
Show explanation
```

### State Management
- `ShowAiButton`: Hiện/ẩn nút AI
- `IsLoadingSingle`: Hiện loading indicator
- `IsExplanationLoaded`: Đã load xong chưa
- `AiExplanation`: Nội dung giải thích

## 📊 Performance

### Thời gian
- Click → Show button: **Instant**
- Click button → Show explanation: **2-3 giây**
- Total: **< 5 giây** (vs 20-30 giây load tất cả)

### API Calls
- Cách cũ: 10 câu = 10 API calls (bắt buộc)
- Cách mới: Chỉ gọi khi cần (1-3 calls thường)
- **Tiết kiệm: 70-90% quota**

## ✅ Checklist

Khi sử dụng tính năng này:
- [ ] Đã cấu hình Gemini API key
- [ ] Build project thành công
- [ ] Làm một bài thi test
- [ ] Click vào câu hỏi → Thấy nút AI
- [ ] Click nút AI → Thấy loading
- [ ] Đợi 2-3 giây → Thấy giải thích
- [ ] Click câu khác → Vẫn hoạt động

## 🎉 Kết luận

Tính năng **Click to Explain** giúp:
- ✅ Trải nghiệm người dùng tốt hơn
- ✅ Tiết kiệm thời gian và quota
- ✅ Tập trung vào câu quan trọng
- ✅ Linh hoạt hơn cách cũ

**Enjoy learning with AI!** 🚀
