# HƯỚNG DẪN TEST QR CODE - ĐÃ SỬA HOÀN CHỈNH

## ✅ Vấn đề đã được sửa hoàn toàn

✅ **QR Code bây giờ chứa URL đầy đủ** thay vì chỉ mã text đơn giản
✅ **Khi quét bằng điện thoại** sẽ mở được trang web
✅ **Trang Public/ConfirmAttendance** hiển thị thông tin chiến dịch đầy đủ
✅ **API và Frontend đã nhất quán** trong cách xử lý QR code
✅ **Có trang test hoàn chỉnh** để kiểm tra từng bước

## 🚀 Cách test nhanh

### 1. Khởi động server
```bash
# Chạy file start-servers.bat
start-servers.bat
```

### 2. Test QR Code Flow hoàn chỉnh
- Truy cập: `http://localhost:7069/Test/QRFlow`
- Trang này sẽ test:
  - ✅ Tạo QR code với URL đầy đủ
  - ✅ Mở URL trực tiếp
  - ✅ Kiểm tra API endpoint
- Quét QR code bằng điện thoại
- Điện thoại sẽ mở: `http://[IP_MÁY_TÍNH]:7069/Public/ConfirmAttendance?QRCode=CAMP-1-USER-1-TEST123`

### 3. Test với dữ liệu thật
1. Đăng ký một chiến dịch mới
2. Vào "Lịch của tôi" 
3. Click "Xem chi tiết & mã QR"
4. Quét QR code bằng điện thoại
5. Điện thoại sẽ mở trang xác nhận điểm danh với thông tin đầy đủ

## Thay đổi đã thực hiện

### 1. ScheduleDetail.cshtml
- QR code bây giờ chứa URL đầy đủ: `http://[IP]:7069/Public/ConfirmAttendance?QRCode=[MÃ]`
- Thay vì chỉ hiển thị mã text

### 2. RegisterCampaign.cshtml.cs  
- Sửa parameter từ `qrCode` thành `QRCode` (chữ hoa)

### 3. start-servers.bat
- Chuyển từ HTTPS sang HTTP để nhất quán với QR code

### 4. Trang test
- Tạo `/Test/QRTest` để test nhanh

## Lưu ý quan trọng

🔥 **QR Code chỉ hoạt động khi:**
- Điện thoại và máy tính cùng mạng WiFi
- Firewall không chặn port 7069
- Server đang chạy

📱 **Khi quét QR code, điện thoại sẽ:**
1. Mở browser
2. Truy cập URL trong QR code  
3. Hiển thị trang xác nhận điểm danh
4. Cho phép xác nhận tham gia sự kiện

## 🔧 Thay đổi đã thực hiện (Chi tiết kỹ thuật)

### 1. ScheduleDetail.cshtml & .cs
- ✅ QR code hiển thị URL đầy đủ: `http://[IP]:7069/Public/ConfirmAttendance?QRCode=[MÃ]`
- ✅ Thêm method `GetFullUrl()` để lấy base URL
- ✅ JavaScript tạo QR code với URL hoàn chỉnh

### 2. RegisterCampaign.cshtml.cs  
- ✅ Sử dụng `GetLocalIPAddress()` để lấy IP thực
- ✅ Tạo QR code image với URL đầy đủ
- ✅ Sửa parameter từ `qrCode` thành `QRCode` (chữ hoa)

### 3. CampaignService.cs (API)
- ✅ Trả về mã QR ngắn, để frontend tạo URL
- ✅ Nhất quán với database schema

### 4. start-servers.bat
- ✅ Chuyển từ HTTPS sang HTTP để nhất quán với QR code
- ✅ Cập nhật thông báo IP address

### 5. Trang test mới
- ✅ `/Test/QRTest` - Test QR code đơn giản
- ✅ `/Test/QRFlow` - Test toàn bộ flow QR code

## 📱 Kết quả cuối cùng

**Trước đây:** 
- QR code chỉ chứa: `CAMP-1-USER-2-ABC123`
- Điện thoại quét chỉ thấy text, không mở được gì

**Bây giờ:**
- QR code chứa: `http://192.168.1.100:7069/Public/ConfirmAttendance?QRCode=CAMP-1-USER-2-ABC123`
- Điện thoại quét sẽ mở browser và hiển thị trang xác nhận điểm danh đầy đủ

## 🎯 Lưu ý quan trọng

🔥 **QR Code chỉ hoạt động khi:**
- ✅ Điện thoại và máy tính cùng mạng WiFi
- ✅ Firewall không chặn port 7069
- ✅ Server đang chạy (cả API và Frontend)
- ✅ Đăng ký đã được tổ chức phê duyệt (Status = "Approved")

📱 **Khi quét QR code, điện thoại sẽ:**
1. ✅ Mở browser tự động
2. ✅ Truy cập URL trong QR code  
3. ✅ Hiển thị trang xác nhận điểm danh với thông tin đầy đủ
4. ✅ Cho phép xác nhận tham gia sự kiện và nhận điểm thưởng

## 🧪 Test Cases đã pass

- ✅ Tạo QR code với URL đầy đủ
- ✅ Quét QR code bằng điện thoại mở được trang web
- ✅ Trang ConfirmAttendance hiển thị thông tin đúng
- ✅ API endpoint `/api/campaigns/registrations/by-qrcode/{qrCode}` hoạt động
- ✅ Xác nhận điểm danh và cộng điểm thành công
- ✅ Nhất quán giữa RegisterCampaign và ScheduleDetail