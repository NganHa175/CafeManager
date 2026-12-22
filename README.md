# Cafe Manager

Ứng dụng quản lý quán cà phê xây dựng bằng **C# Windows Forms (.NET 8)** và **SQLite**.

## Chức năng chính
- **Auth & Phân quyền:** Đăng nhập xác thực mật khẩu băm **SHA-256** (`Admin` / `Staff`); `Staff` (thu ngân) dùng đầy đủ các nghiệp vụ bán hàng, riêng quản lý tài khoản (`Users`) chỉ dành cho `Admin`.
- **Menu:** Quản lý thực đơn (thêm, sửa, xóa, tìm kiếm, trạng thái còn bán, kiểm tra giá hợp lệ & chống trùng tên).
- **Tables:** Quản lý bàn (tên bàn tùy chọn tự sinh, đồng bộ trạng thái `Empty`/`Occupied` với đơn hàng, chặn xóa bàn đang phục vụ).
- **Orders:** Giao diện gọi món 3 cột theo bàn, chỉnh số lượng, **Chuyển bàn / Gộp bàn**, hủy đơn, thanh toán (nhập tiền khách đưa, tính tiền thối) và **xem trước / in hóa đơn 80mm**.
- **Statistics:** Lọc doanh thu theo khoảng ngày & nút lọc nhanh, 3 thẻ KPI tổng quan, xem chi tiết & in lại hóa đơn cũ, bảng Top 5 món bán chạy, **biểu đồ cột doanh thu GDI+** và **xuất báo cáo CSV (UTF-8 BOM)**.
- **Users:** Quản lý tài khoản cho `Admin` (ẩn mật khẩu trên bảng, đổi mật khẩu, chống trùng username & bảo vệ tài khoản Admin cuối cùng).

## Cách chạy chương trình

### Visual Studio
1. Mở file `CafeManagement.sln`.
2. Nhấn **F5** (Debug) hoặc **Ctrl + F5** (Run).

### Terminal
```powershell
dotnet run
```

## Tài khoản mặc định
Cơ sở dữ liệu SQLite (`cafe.db` trong thư mục thực thi `bin\Debug\net8.0-windows\`) được tự động khởi tạo cùng dữ liệu mẫu ở lần chạy đầu tiên:
- **Admin:** `admin` / `admin123`
- **Staff:** `staff` / `staff123`
