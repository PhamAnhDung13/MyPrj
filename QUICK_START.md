# 🚀 QUICK START GUIDE - Quiz App Extended

## 📥 Cài đặt

### 1. Clone/Download Project
```bash
cd "z:\WpfApp1 (1)"
```

### 2. Restore Packages
```bash
dotnet restore
```

### 3. Build Project
```bash
dotnet build
```

### 4. Run Application
```bash
dotnet run
```

---

## 👤 Tài khoản Mặc định

### Admin
- **Username**: `admin`
- **Password**: `admin123`
- **Chức năng**: Quản lý toàn hệ thống, import giáo viên

### Teacher (Giáo viên)
- **Username**: `teacher1`
- **Password**: `123456`
- **Môn dạy**: Toán, Lý, Hóa
- **Lớp**: 6-9
- **Chức năng**: Tạo và quản lý đề thi

### Student (Học sinh)
- **Username**: `student1`
- **Password**: `123456`
- **Lớp**: 6
- **Chức năng**: Làm bài thi, xem kết quả

---

## 🎯 Workflow Cơ bản

### Cho Admin:

1. **Đăng nhập**
   ```
   Username: admin
   Password: admin123
   ```

2. **Import Giáo viên**
   - Click "Import giáo viên"
   - Click "Tải mẫu" để tải file Excel mẫu
   - Điền thông tin vào file Excel:
     ```
     TeacherCode | FullName | Username | Password | AllowedSubjects | GradeRange
     GV001       | Nguyễn A | teacher2 | 123456   | toan,ly         | 6-9
     ```
   - Chọn file và click "Import"

3. **Xem Thống kê**
   - Click "Thống kê"
   - Xem biểu đồ theo môn học, học sinh, phân bố điểm

---

### Cho Teacher:

1. **Đăng nhập**
   ```
   Username: teacher1
   Password: 123456
   ```

2. **Tạo Đề thi**
   - Click "Quản lý đề thi"
   - Click "+ Tạo đề thi mới"
   - Điền thông tin:
     - Tên đề thi: "Kiểm tra Toán lớp 6"
     - Môn học: Toán (chỉ hiện môn được phép)
     - Chủ đề: Chọn chủ đề
     - Lớp: 6-9 (trong GradeRange)
     - Thời gian: 30 phút
     - Chế độ: OneTime hoặc Practice
   - Chọn câu hỏi từ danh sách
   - Click "Lưu đề thi"

3. **Quản lý Đề thi**
   - Xem danh sách đề thi đã tạo
   - Xem số lượt thi
   - Tạm dừng/Kích hoạt đề thi
   - Xóa đề thi

---

### Cho Student:

1. **Đăng nhập**
   ```
   Username: student1
   Password: 123456
   ```

2. **Chọn Đề thi**
   - Click "Danh sách đề thi"
   - Lọc theo môn học/lớp (nếu cần)
   - Xem thông tin đề thi:
     - Tên, môn, số câu, thời gian
     - Chế độ (OneTime/Practice)
     - Trạng thái (Đã thi/Chưa thi)

3. **Làm Bài thi**
   - Click "Bắt đầu thi"
   - Đọc kỹ câu hỏi
   - Chọn/Điền đáp án
   - Theo dõi timer ở góc phải
   - Click "Nộp bài" hoặc đợi hết giờ

4. **Xem Kết quả**
   - Xem điểm số và xếp loại
   - Xem thống kê (đúng/sai/thời gian)
   - Nếu Practice mode: Xem chi tiết đáp án

5. **Xem Lịch sử**
   - Click "Lịch sử thi"
   - Xem tất cả bài thi đã làm
   - Xem lại kết quả chi tiết

---

## 📊 Các Loại Câu hỏi

### 1. Multiple Choice (Trắc nghiệm 1 đáp án)
```
Câu hỏi: Số nào lớn hơn 7?
○ 5
● 9  ← Đáp án đúng
○ 3
○ 1
```

### 2. Multiple Select (Chọn nhiều đáp án)
```
Câu hỏi: Chọn tất cả số chẵn
☑ 2  ← Đúng
☐ 3
☑ 4  ← Đúng
☐ 5
☑ 6  ← Đúng
```

### 3. Fill Blank (Điền vào chỗ trống)
```
Câu hỏi: Điền số còn thiếu: 2, 3, 4, __, 6
[5]  ← Nhập đáp án
```

### 4. True/False (Đúng/Sai)
```
Câu hỏi: Số 10 nhỏ hơn số 9. Đúng hay sai?
○ Đúng
● Sai  ← Đáp án đúng
```

---

## 🎨 Màu sắc và Ý nghĩa

### Badge Chế độ thi
- 🔴 **Đỏ**: OneTime (Thi 1 lần)
- 🟢 **Xanh lá**: Practice (Luyện tập)

### Badge Trạng thái
- 🔵 **Xanh dương**: Chưa thi
- ⚫ **Xám**: Đã thi

### Xếp loại
- 🟢 **Xanh lá**: Xuất sắc (9-10)
- 🔵 **Xanh dương**: Giỏi (8-8.9)
- 🟠 **Cam**: Khá (6.5-7.9)
- 🟡 **Vàng**: Trung bình (5-6.4)
- 🔴 **Đỏ**: Yếu (<5)

---

## ⚡ Tips và Tricks

### Cho Teacher:
1. **Tạo đề cân bằng**: Mix các loại câu hỏi khác nhau
2. **Thời gian hợp lý**: ~2-3 phút/câu
3. **Practice mode**: Dùng cho ôn tập, học sinh xem được đáp án
4. **OneTime mode**: Dùng cho kiểm tra chính thức

### Cho Student:
1. **Đọc kỹ đề**: Đặc biệt là câu Multiple Select
2. **Quản lý thời gian**: Theo dõi timer
3. **Làm câu dễ trước**: Đảm bảo có điểm
4. **Kiểm tra lại**: Trước khi nộp bài
5. **Practice nhiều**: Dùng Practice mode để luyện tập

### Cho Admin:
1. **Backup thường xuyên**: Copy các file .json
2. **Import từng batch**: Không import quá nhiều cùng lúc
3. **Kiểm tra dữ liệu**: Trước khi import Excel

---

## 🔧 Troubleshooting

### Lỗi: "Không tìm thấy file"
```bash
# Kiểm tra đường dẫn
cd "z:\WpfApp1 (1)"
dir
```

### Lỗi: "Package not found"
```bash
# Restore lại packages
dotnet restore
dotnet build
```

### Lỗi: "Không hiển thị biểu đồ"
```bash
# Rebuild solution
dotnet clean
dotnet build
```

### Lỗi: "Import Excel thất bại"
- Kiểm tra định dạng file (.xlsx)
- Đảm bảo có header row
- Kiểm tra không có ký tự đặc biệt

---

## 📞 Support

Nếu gặp vấn đề:
1. Đọc lại hướng dẫn
2. Kiểm tra file log
3. Liên hệ admin

---

## 🎓 Học thêm

Đọc thêm tài liệu chi tiết:
- `README_EXTENDED_FEATURES.md` - Tài liệu đầy đủ
- `CHANGELOG.md` - Lịch sử thay đổi

---

**Happy Learning! 🎉**
