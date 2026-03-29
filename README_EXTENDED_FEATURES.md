# 📚 Quiz App - Tài liệu Tính năng Mở rộng

## 🎯 Tổng quan

Ứng dụng Quiz đã được mở rộng với các tính năng quản lý thi cử chuyên nghiệp, bao gồm:
- Phân quyền người dùng chi tiết (Admin, Teacher, Student)
- Hệ thống tạo và quản lý đề thi
- Hai chế độ thi: OneTime và Practice
- Timer tự động nộp bài
- Import giáo viên từ Excel
- Thống kê kết quả với biểu đồ

---

## 👥 Phân quyền Người dùng

### 1. **Admin**
**Quyền hạn:**
- Quản lý tất cả tài khoản (Student, Teacher)
- Import giáo viên từ file Excel
- Xem thống kê toàn hệ thống
- Quản lý ngân hàng câu hỏi

**Tài khoản mặc định:**
- Username: `admin`
- Password: `admin123`

### 2. **Teacher (Giáo viên)**
**Quyền hạn:**
- Tạo đề thi trong phạm vi môn học được phép (`AllowedSubjects`)
- Chỉ tạo đề cho lớp trong khoảng `GradeRange` (vd: "6-9")
- Quản lý đề thi của mình (xem, sửa, xóa, tạm dừng/kích hoạt)
- Xem kết quả thi của học sinh
- Quản lý ngân hàng câu hỏi

**Thuộc tính đặc biệt:**
- `TeacherCode`: Mã giáo viên (unique)
- `FullName`: Họ tên đầy đủ
- `AllowedSubjects`: Danh sách môn được phép dạy (vd: ["toan", "ly", "hoa"])
- `GradeRange`: Khoảng lớp được phép (vd: "1-3", "6-9")

**Tài khoản mẫu:**
- Username: `teacher1`
- Password: `123456`
- Môn dạy: Toán, Lý, Hóa
- Lớp: 6-9

### 3. **Student (Học sinh)**
**Quyền hạn:**
- Xem danh sách đề thi có sẵn
- Làm bài thi (OneTime hoặc Practice)
- Xem kết quả và lịch sử thi của mình
- Xem bảng xếp hạng

**Thuộc tính đặc biệt:**
- `StudentCode`: Mã học sinh
- `Grade`: Lớp đang học

**Tài khoản mẫu:**
- Username: `student1`
- Password: `123456`
- Lớp: 6

---

## 📝 Hệ thống Đề thi

### Cấu trúc Exam
```csharp
{
    "ExamId": "unique-id",
    "ExamName": "Tên đề thi",
    "Subject": "toan",
    "Topic": "Đại số",
    "Grade": "6",
    "CreatedBy": "teacher1",
    "TimeLimit": 30,  // phút
    "ExamMode": "OneTime",  // hoặc "Practice"
    "Questions": [...],
    "IsActive": true
}
```

### Hai chế độ thi

#### 1. **OneTime Mode (Thi 1 lần)**
- Học sinh chỉ được thi **1 lần duy nhất**
- **Không hiển thị đáp án** sau khi nộp bài
- Chỉ hiển thị điểm số và xếp loại
- Phù hợp cho: Kiểm tra, thi giữa kỳ, thi cuối kỳ

#### 2. **Practice Mode (Luyện tập)**
- Học sinh có thể thi **nhiều lần**
- **Hiển thị đáp án chi tiết** sau khi nộp bài
- Xem được câu trả lời đúng/sai
- Phù hợp cho: Ôn tập, luyện thi

### Timer tự động
- Đếm ngược thời gian làm bài
- Cảnh báo khi còn 1 phút (đổi màu vàng)
- **Tự động nộp bài** khi hết giờ
- Ghi nhận thời gian làm bài thực tế

---

## 📥 Import Giáo viên từ Excel

### Định dạng file Excel

| TeacherCode | FullName      | Username  | Password | AllowedSubjects | GradeRange |
|-------------|---------------|-----------|----------|-----------------|------------|
| GV001       | Nguyễn Văn A  | teacher1  | 123456   | toan,ly,hoa     | 6-9        |
| GV002       | Trần Thị B    | teacher2  | 123456   | van,su,dia      | 1-5        |

### Quy tắc Import
1. **TeacherCode** phải unique (không trùng lặp)
2. **Username** phải unique
3. **AllowedSubjects**: Các môn phân cách bởi dấu phẩy hoặc chấm phẩy
4. **GradeRange**: Định dạng "start-end" (vd: "1-3", "6-9")
5. Bản ghi trùng mã sẽ bị **bỏ qua**

### Cách sử dụng
1. Đăng nhập với tài khoản Admin
2. Vào menu "Import giáo viên"
3. Click "Tải mẫu" để tải file Excel mẫu
4. Điền thông tin giáo viên vào file
5. Click "Chọn file..." và chọn file Excel
6. Click "Import"
7. Xem kết quả import (thành công/lỗi)

---

## 📊 Thống kê Kết quả

### 1. Thống kê theo Môn học
- **Biểu đồ cột**: Điểm trung bình mỗi môn
- **Bảng chi tiết**: Môn học, điểm TB, số lượt thi, số học sinh

### 2. Thống kê theo Học sinh
- **Biểu đồ cột**: Top 10 học sinh có điểm cao nhất
- **Bảng chi tiết**: Username, mã HS, điểm TB, số bài thi

### 3. Phân bố Điểm số
- **Biểu đồ tròn**: Tỷ lệ % theo xếp loại
  - Xuất sắc (9-10)
  - Giỏi (8-8.9)
  - Khá (6.5-7.9)
  - Trung bình (5-6.4)
  - Yếu (<5)

### 4. Top Học sinh
- **Bảng xếp hạng**: Top 20 học sinh xuất sắc
- Hiển thị: Hạng, username, mã HS, điểm TB, số bài thi

---

## 🗂️ Cấu trúc Dữ liệu

### Files JSON được tạo ra:

1. **accounts.json**: Lưu thông tin tài khoản (Account)
2. **exams.json**: Lưu danh sách đề thi
3. **exam_results.json**: Lưu kết quả thi của học sinh
4. **users.json**: Hệ thống user cũ (backward compatible)

### Cấu trúc ExamResult
```json
{
  "ResultId": "unique-id",
  "ExamId": "exam-id",
  "Username": "student1",
  "Score": 8.5,
  "Grade_Result": "Giỏi",
  "TotalQuestions": 10,
  "CorrectAnswers": 8,
  "TimeSpent": 900,
  "IsAutoSubmit": false,
  "Answers": [...]
}
```

---

## 🚀 Hướng dẫn Sử dụng

### Cho Admin:
1. Đăng nhập với tài khoản admin
2. Import giáo viên từ Excel (nếu cần)
3. Quản lý tài khoản học sinh/giáo viên
4. Xem thống kê toàn hệ thống

### Cho Teacher:
1. Đăng nhập với tài khoản giáo viên
2. Vào "Quản lý đề thi"
3. Click "Tạo đề thi mới"
4. Chọn môn học (trong phạm vi được phép)
5. Chọn chủ đề và lớp (trong GradeRange)
6. Chọn câu hỏi từ ngân hàng
7. Cài đặt thời gian và chế độ thi
8. Lưu đề thi

### Cho Student:
1. Đăng nhập với tài khoản học sinh
2. Vào "Danh sách đề thi"
3. Lọc theo môn học/lớp (nếu cần)
4. Click "Bắt đầu thi"
5. Làm bài trong thời gian quy định
6. Click "Nộp bài" hoặc đợi hết giờ
7. Xem kết quả

---

## 🔧 Cài đặt và Chạy

### Yêu cầu:
- .NET 8.0 SDK
- Visual Studio 2022 hoặc VS Code

### Packages đã cài:
- `ClosedXML` (0.102.2) - Đọc/ghi Excel
- `DocumentFormat.OpenXml` (3.0.2) - Hỗ trợ Excel
- `LiveChartsCore.SkiaSharpView.WPF` (2.0.0-rc2) - Vẽ biểu đồ

### Chạy ứng dụng:
```bash
cd "z:\WpfApp1 (1)"
dotnet restore
dotnet build
dotnet run
```

---

## 📌 Lưu ý Quan trọng

### Bảo mật:
- Mật khẩu được lưu dạng plain text (nên mã hóa trong production)
- Nên thêm validation input để tránh SQL injection

### Performance:
- File JSON có thể lớn khi có nhiều dữ liệu
- Nên chuyển sang database (SQL Server, SQLite) cho production

### Backup:
- Thường xuyên backup các file JSON
- Lưu ở nhiều nơi để tránh mất dữ liệu

---

## 🐛 Xử lý Lỗi Thường gặp

### 1. Không import được Excel
- Kiểm tra định dạng file (.xlsx)
- Đảm bảo có header row
- Kiểm tra dữ liệu không có ký tự đặc biệt

### 2. Không hiển thị biểu đồ
- Đảm bảo đã cài package LiveCharts
- Rebuild solution
- Kiểm tra có dữ liệu trong exam_results.json

### 3. Timer không hoạt động
- Kiểm tra TimeLimit > 0
- Đảm bảo không đóng window trong khi thi

---

## 📞 Hỗ trợ

Nếu gặp vấn đề, vui lòng:
1. Kiểm tra file log (nếu có)
2. Xem lại hướng dẫn
3. Liên hệ admin hệ thống

---

**Phiên bản**: 2.0 Extended
**Ngày cập nhật**: 2025-01-24
