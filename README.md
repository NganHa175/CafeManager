# Cafe Management

Ứng dụng quản lý quán cà phê xây dựng bằng **C# Windows Forms (.NET 8)** và **SQLite**.

## Chức năng chính
- **Auth:** Đăng nhập & phân quyền (`Admin` / `Staff`).
- **Menu:** Quản lý danh sách món, giá, loại và trạng thái bán.
- **Tables:** Quản lý bàn (tên bàn tùy chọn, tự sinh tên nếu để trống).
- **Orders:** Gọi món theo bàn, chỉnh số lượng, hủy đơn và thanh toán (tính tiền thối).
- **Statistics:** Thống kê đơn đã thanh toán & tổng doanh thu theo khoảng ngày.
- **Users:** Quản lý tài khoản (chỉ `Admin` mới truy cập được).

## Cách chạy chương trình

### Terminal
```powershell
dotnet run
```

### Visual Studio
1. Mở file `CafeManagement.sln`.
2. Nhấn **F5** (Debug) hoặc **Ctrl + F5** (Run).

## Tài khoản mặc định
Cơ sở dữ liệu `cafe.db` được tự động khởi tạo cùng dữ liệu mẫu ở lần chạy đầu tiên:
- **Admin:** `admin` / `admin123`
- **Staff:** `staff` / `staff123`
