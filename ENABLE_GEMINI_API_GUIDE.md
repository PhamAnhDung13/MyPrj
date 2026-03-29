# 🔧 Hướng dẫn Enable Gemini API - Chi tiết từng bước

## 📋 Tổng quan

Để sử dụng Gemini API, bạn cần:
1. Có tài khoản Google
2. Tạo API Key
3. Enable Generative Language API
4. (Tùy chọn) Thiết lập billing nếu cần quota cao hơn

---

## 🚀 Phương pháp 1: Sử dụng Google AI Studio (Đơn giản nhất)

### Bước 1: Truy cập Google AI Studio

1. Mở trình duyệt
2. Truy cập: **https://aistudio.google.com/**
3. Đăng nhập bằng tài khoản Google của bạn

### Bước 2: Tạo API Key

1. Click vào **"Get API key"** ở góc trên bên phải
   - Hoặc truy cập trực tiếp: https://aistudio.google.com/app/apikey

2. Click nút **"Create API key"**

3. Chọn một trong hai:
   - **"Create API key in new project"** (Tạo project mới - Khuyến nghị)
   - **"Create API key in existing project"** (Dùng project có sẵn)

4. Đợi vài giây, API key sẽ được tạo

5. **Copy API key** (bắt đầu bằng `AIza...`)

6. Click **"Done"**

### Bước 3: API tự động được enable

✅ Khi tạo API key qua Google AI Studio, **Generative Language API** sẽ tự động được enable!

Không cần làm gì thêm!

---

## 🔧 Phương pháp 2: Sử dụng Google Cloud Console (Nâng cao)

### Bước 1: Truy cập Google Cloud Console

1. Truy cập: **https://console.cloud.google.com/**
2. Đăng nhập bằng tài khoản Google

### Bước 2: Tạo hoặc chọn Project

#### Nếu chưa có project:

1. Click vào dropdown **"Select a project"** ở góc trên
2. Click **"NEW PROJECT"**
3. Nhập tên project (ví dụ: "QuizApp-AI")
4. Click **"CREATE"**
5. Đợi project được tạo (vài giây)

#### Nếu đã có project:

1. Click vào dropdown **"Select a project"**
2. Chọn project bạn muốn dùng

### Bước 3: Enable Generative Language API

1. Ở thanh tìm kiếm trên cùng, gõ: **"Generative Language API"**

2. Click vào kết quả **"Generative Language API"**

3. Click nút **"ENABLE"** (màu xanh)

4. Đợi API được enable (5-10 giây)

5. Sau khi enable xong, bạn sẽ thấy dashboard của API

### Bước 4: Tạo API Key

1. Ở menu bên trái, click **"Credentials"**

2. Click nút **"+ CREATE CREDENTIALS"** ở trên

3. Chọn **"API key"**

4. API key sẽ được tạo và hiển thị

5. **Copy API key**

6. (Tùy chọn) Click **"RESTRICT KEY"** để bảo mật:
   - Chọn **"API restrictions"**
   - Chọn **"Restrict key"**
   - Tích vào **"Generative Language API"**
   - Click **"SAVE"**

### Bước 5: Kiểm tra Quota

1. Ở menu bên trái, click **"Quotas & System Limits"**

2. Tìm **"Generative Language API"**

3. Kiểm tra quota:
   - **Free tier**: 15 requests/phút, 1 triệu tokens/tháng
   - Nếu cần nhiều hơn, cần enable billing

---

## 💳 Phương pháp 3: Enable Billing (Nếu cần quota cao)

### Khi nào cần billing?

- ❌ **KHÔNG CẦN** nếu dùng free tier (15 req/phút)
- ✅ **CẦN** nếu muốn:
  - Quota cao hơn
  - Không bị rate limit
  - Sử dụng cho production

### Cách enable billing:

1. Truy cập: **https://console.cloud.google.com/billing**

2. Click **"LINK A BILLING ACCOUNT"**

3. Chọn một trong hai:
   - **"Create billing account"** (Tạo mới)
   - **"Select existing billing account"** (Dùng có sẵn)

4. Nếu tạo mới:
   - Nhập thông tin thẻ tín dụng
   - Nhập địa chỉ
   - Click **"START MY FREE TRIAL"**
   - Google sẽ cho $300 credit miễn phí

5. Link billing account với project

6. Quay lại Generative Language API, quota sẽ tăng lên

---

## ✅ Kiểm tra API đã hoạt động chưa

### Cách 1: Test trên Google AI Studio

1. Truy cập: **https://aistudio.google.com/**
2. Click **"Try Gemini"**
3. Nhập câu hỏi bất kỳ
4. Nếu có response → API hoạt động ✅
5. Nếu lỗi → Cần enable hoặc đợi

### Cách 2: Test bằng curl

Mở Command Prompt/Terminal và chạy:

```bash
curl "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"contents":[{"parts":[{"text":"Hello"}]}]}'
```

Thay `YOUR_API_KEY` bằng API key của bạn.

**Kết quả:**
- ✅ Nếu có response với text → API hoạt động
- ❌ Nếu lỗi 404 → API chưa enable
- ❌ Nếu lỗi 403 → API key không hợp lệ

### Cách 3: Test trong ứng dụng

1. Chạy ứng dụng QuizApp
2. Làm bài thi
3. Click vào câu hỏi
4. Click nút AI
5. Nếu có giải thích → API hoạt động ✅

---

## 🔍 Troubleshooting

### Lỗi: "API key not valid"

**Nguyên nhân:**
- API key sai
- API key đã bị xóa
- API key bị restrict không đúng

**Giải pháp:**
1. Kiểm tra lại API key trong `appsettings.json`
2. Tạo API key mới
3. Kiểm tra API restrictions

### Lỗi: "models/gemini-xxx is not found"

**Nguyên nhân:**
- Generative Language API chưa được enable
- Model name sai
- API key chưa có quyền truy cập model

**Giải pháp:**
1. Enable Generative Language API
2. Đợi 5-10 phút cho API active
3. Thử model khác: `gemini-1.5-flash`, `gemini-1.5-pro`

### Lỗi: "Quota exceeded"

**Nguyên nhân:**
- Đã dùng hết 15 requests/phút (free tier)
- Đã dùng hết 1 triệu tokens/tháng

**Giải pháp:**
1. Đợi 1 phút rồi thử lại
2. Enable billing để tăng quota
3. Tối ưu số lượng request

### Lỗi: "Permission denied"

**Nguyên nhân:**
- API key không có quyền truy cập API
- Project không có quyền sử dụng API

**Giải pháp:**
1. Kiểm tra API restrictions
2. Enable Generative Language API
3. Tạo API key mới

---

## 📊 Quota và Giới hạn

### Free Tier (Không cần billing)

| Metric | Limit |
|--------|-------|
| **Requests per minute** | 15 |
| **Requests per day** | 1,500 |
| **Tokens per minute** | 32,000 |
| **Tokens per month** | 1,000,000 |

### Paid Tier (Có billing)

| Metric | Limit |
|--------|-------|
| **Requests per minute** | 360 |
| **Requests per day** | Unlimited |
| **Tokens per minute** | 4,000,000 |
| **Tokens per month** | Unlimited |

**Chi phí:**
- Input: $0.075 / 1M tokens
- Output: $0.30 / 1M tokens

---

## 🔐 Bảo mật API Key

### ✅ Nên làm:

1. **Restrict API key** theo API cụ thể
2. **Không commit** API key lên Git
3. **Thêm vào .gitignore**: `appsettings.json`
4. **Rotate key** định kỳ (3-6 tháng)
5. **Monitor usage** thường xuyên

### ❌ Không nên:

1. ❌ Hardcode API key trong code
2. ❌ Share API key công khai
3. ❌ Dùng cùng key cho nhiều app
4. ❌ Không restrict key
5. ❌ Commit key lên GitHub

---

## 📱 Các API liên quan

Ngoài Generative Language API, bạn có thể cần:

### 1. Vertex AI API
- Cho enterprise use cases
- Cần enable billing
- Tích hợp sâu hơn với Google Cloud

### 2. Cloud Translation API
- Dịch ngôn ngữ
- Có thể kết hợp với Gemini

### 3. Cloud Natural Language API
- Phân tích văn bản
- Sentiment analysis

---

## 🎯 Checklist Enable API

- [ ] Đã có tài khoản Google
- [ ] Đã truy cập Google AI Studio
- [ ] Đã tạo API key
- [ ] Đã copy API key
- [ ] Đã paste vào `appsettings.json`
- [ ] Generative Language API đã được enable
- [ ] Đã test API key (curl hoặc AI Studio)
- [ ] API key hoạt động trong ứng dụng
- [ ] (Tùy chọn) Đã restrict API key
- [ ] (Tùy chọn) Đã enable billing

---

## 🔗 Links hữu ích

- **Google AI Studio**: https://aistudio.google.com/
- **API Keys**: https://aistudio.google.com/app/apikey
- **Google Cloud Console**: https://console.cloud.google.com/
- **Generative Language API**: https://console.cloud.google.com/apis/library/generativelanguage.googleapis.com
- **Documentation**: https://ai.google.dev/docs
- **Pricing**: https://ai.google.dev/pricing
- **Quota**: https://console.cloud.google.com/iam-admin/quotas

---

## 📞 Hỗ trợ

Nếu gặp vấn đề:

1. Kiểm tra lại từng bước trong guide này
2. Xem phần Troubleshooting
3. Test API key bằng curl
4. Tạo API key mới
5. Đợi 5-10 phút cho API active

---

**Lưu ý**: API key mới tạo có thể cần 5-10 phút để active hoàn toàn. Nếu gặp lỗi ngay sau khi tạo, hãy đợi một chút rồi thử lại!

**Chúc bạn thành công!** 🎉
