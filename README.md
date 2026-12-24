# Cafe Manager

Ứng dụng quản lý quán cà phê xây dựng bằng **C# Windows Forms (.NET 8)** và **SQLite** (bật ràng buộc khóa ngoại `PRAGMA foreign_keys = ON`).

## Chức năng chính
- **Đăng nhập & Phân quyền (`Auth` / `Dashboard`):**
  - Xác thực phân biệt hoa/thường theo tên đăng nhập, băm mật khẩu bằng **PBKDF2-HMAC-SHA256 + random salt** (tự động nâng cấp hash cũ khi đăng nhập).
  - **Quản trị viên (`Admin`):** Toàn quyền quản lý Thực đơn, Bàn, Đơn hàng, Thống kê và Tài khoản; giảm giá tối đa 100%.
  - **Nhân viên thu ngân (`Staff`):** Mở thẳng màn hình Đơn hàng, xem/tìm kiếm Thực đơn ở chế độ chỉ đọc, giảm giá tối đa 20%, ẩn các mục quản trị (Bàn, Thống kê, Tài khoản).
- **Thực đơn (`Menu`):** Thêm/sửa/xóa/tìm kiếm món, **ComboBox danh mục**, **ảnh minh họa món ăn** (tự dọn ảnh rác khi đổi/gỡ/xóa món), trạng thái đang bán và kiểm tra trùng tên/khoảng giá.
- **Quản lý bàn (`Tables`):** Tên bàn tùy chọn tự sinh không trùng, đồng bộ trạng thái `Trống`/`Đang dùng` với đơn mở, double-click bàn đang dùng xem nhanh món đang gọi kèm ghi chú, phím tắt `Enter`/`Esc`.
- **Đơn hàng (`Orders`):** Giao diện 3 cột theo bàn, xem trước ảnh món, **ghi chú món** (tự gộp nếu trùng món + ghi chú, tách dòng nếu khác ghi chú), **Chuyển bàn / Gộp bàn** trong SQLite Transaction, hủy mềm (`Status = 'Cancelled'`) kể cả khi xóa/giảm món cuối, **giảm giá (%)**, chọn phương thức thanh toán (`Tiền mặt`/`Chuyển khoản`), tính tiền thối và **xem trước / in hóa đơn 80mm**.
- **Thống kê (`Statistics`):** Lọc doanh thu theo khoảng ngày & bộ lọc nhanh, 3 thẻ KPI, hiển thị **Tên bàn (snapshot kể cả khi bàn đã xóa), Thu ngân, Phương thức, Giảm giá**, xem chi tiết & in lại đầy đủ hóa đơn cũ, Top 5 món bán chạy, **biểu đồ cột doanh thu GDI+** chống đè nhãn và **hộp thoại xem trước báo cáo + bản in A4 / Lưu PDF / Xuất CSV (UTF-8 BOM)**.
- **Tài khoản (`Users`):** Quản lý tài khoản cho `Admin`, đổi mật khẩu theo `Id`, ẩn mật khẩu trên bảng, kiểm tra định dạng tài khoản/mật khẩu, chặn tự xóa tài khoản đang đăng nhập và bảo vệ Admin cuối cùng.

## Cách chạy chương trình

### Visual Studio
1. Mở file `CafeManagement.sln`.
2. Nhấn **F5** (Debug) hoặc **Ctrl + F5** (Run).

### Terminal
```powershell
dotnet run
```

## Tài khoản mặc định
Cơ sở dữ liệu SQLite (`cafe.db` trong thư mục thực thi `bin\Debug\net8.0-windows\`) được tự động khởi tạo cùng dữ liệu mẫu ở lần chạy đầu tiên (khi bảng `Users` rỗng):
- **Admin:** `admin` / `admin123`
- **Staff:** `staff` / `staff123`
