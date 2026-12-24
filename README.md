# Cafe Manager — Phần mềm Quản lý Quán Cà Phê

> Đồ án môn học **Lập trình trực quan (IT008.R12)** - Trường Đại học Công nghệ Thông tin, ĐHQG-HCM (UIT).

## 📌 Giới thiệu (Introduction)
**Cafe Manager** là ứng dụng desktop hỗ trợ quản lý vận hành toàn diện cho quán cà phê, từ khâu quản lý thực đơn, bàn phục vụ, tiếp nhận gọi món – chuyển/gộp bàn – thanh toán – in hóa đơn cho đến theo dõi doanh thu và phân quyền nhân sự.
- **Mục tiêu:** Xây dựng phần mềm quản lý quán cà phê trực quan, dễ thao tác, đồng bộ dữ liệu thời gian thực giữa trạng thái bàn, đơn hàng và thống kê doanh thu, đảm bảo toàn vẹn dữ liệu với ràng buộc khóa ngoại SQLite và bảo mật tài khoản.
- **Đối tượng sử dụng:**
  - **Quản trị viên (`Admin`):** Quản lý toàn bộ thực đơn, bàn, đơn hàng, tài khoản nhân sự và báo cáo thống kê doanh thu.
  - **Nhân viên thu ngân (`Staff`):** Thao tác bán hàng tại quầy (gọi món, ghi chú món, chuyển/gộp bàn, thanh toán giảm giá tối đa 20%, in hóa đơn) và tra cứu thực đơn.

## 👨‍🏫 Giảng viên hướng dẫn (Supervisor)
- **ThS. Nguyễn Tấn Toàn** - Khoa Công nghệ Phần mềm, Trường Đại học Công nghệ Thông tin (UIT)

## 👥 Thành viên thực hiện (Team Members)

| STT | MSSV | Họ và Tên | Vai trò / Công việc | Github |
| :---: | :---: | :--- | :--- | :---: |
| 1 | 23520998 | Trần Hà Ngân | Nhóm trưởng, Kiến trúc hệ thống (`Database`, `Auth`, `MainForm`, `Helpers`), Module Thực đơn (`Menu`), Module Đơn hàng (`Orders`), tích hợp & kiểm thử | [@NganHa175](https://github.com/NganHa175) |
| 2 | 25521336 | Võ Nguyệt Nhi | Module Quản lý bàn (`Tables`), giao diện xem nhanh món đang gọi | [@Melisalive](https://github.com/Melisalive) |
| 3 | 25521473 | Nguyễn Ngọc Diễm Phương | Module Quản lý tài khoản (`Users`), kiểm tra bảo mật & giao diện người dùng | [@NguyenNgocDiemPhuong](https://github.com/NguyenNgocDiemPhuong) |
| 4 | *25520499* | *Đàng Ngọc Huyền Hảo* | Module Thống kê doanh thu (`Statistics`) | [@haohuyen123nt-alt](https://github.com/haohuyen123nt-alt) |

## 🛠️ Công nghệ sử dụng (Tech Stack)
- **Ngôn ngữ lập trình:** C# (.NET 8.0)
- **Framework giao diện:** Windows Forms (WinForms — `net8.0-windows`)
- **Cơ sở dữ liệu:** SQLite (`Microsoft.Data.Sqlite`, bật `PRAGMA foreign_keys = ON`, tự khởi tạo & nâng cấp schema)
- **Thư viện & Kỹ thuật hỗ trợ:** GDI+ (vẽ biểu đồ cột doanh thu, hóa đơn 80mm và báo cáo A4 phân trang qua `PrintDocument` / `PrintPreviewDialog`), `System.Security.Cryptography` (băm mật khẩu **PBKDF2-HMAC-SHA256 + random salt**)
- **Công cụ quản lý:** Visual Studio 2022, Git & GitHub

## ✨ Chức năng chính (Key Features)
- **Hệ thống tài khoản & Phân quyền (`Auth` / `Users`):**
  - Đăng nhập phân biệt hoa/thường theo tên đăng nhập, băm mật khẩu PBKDF2 + salt (tự động nâng cấp hash cũ).
  - Phân quyền rõ ràng `Admin` (toàn quyền, giảm giá tối đa 100%) và `Staff` (mở thẳng màn hình Đơn hàng, xem/tìm Thực đơn chỉ đọc, giảm giá tối đa 20%, ẩn các mục quản trị).
  - Quản lý tài khoản (chỉ `Admin`): thêm, sửa, xóa, đổi mật khẩu theo `Id`, ẩn mật khẩu trên bảng, chặn tự xóa tài khoản đang đăng nhập và bảo vệ Admin cuối cùng.
- **Quản lý Thực đơn (`Menu`):**
  - Thêm, xóa, sửa, tìm kiếm theo tên/danh mục, chọn **ComboBox danh mục**, bật/tắt trạng thái đang bán, kiểm tra trùng tên và khoảng giá hợp lệ.
  - Hỗ trợ **ảnh minh họa món ăn** (cột ảnh thu nhỏ + khung xem trước, tự động dọn ảnh rác an toàn khi đổi/gỡ/xóa món).
- **Quản lý Bàn (`Tables`):**
  - Thêm, sửa, xóa, tìm kiếm bàn, hỗ trợ tự sinh tên bàn duy nhất khi để trống, đồng bộ trạng thái `Trống` / `Đang dùng` theo đơn mở và chặn xóa bàn đang có khách.
  - Double-click vào bàn đang dùng để xem nhanh danh sách món đang gọi (kèm ghi chú) và tổng tạm tính; hỗ trợ phím tắt `Enter` / `Esc`.
- **Quản lý Đơn hàng & Thanh toán (`Orders`):**
  - Giao diện bán hàng 3 cột (Danh sách bàn – Thực đơn kèm ảnh xem trước & ô ghi chú – Hóa đơn chi tiết).
  - Hỗ trợ **ghi chú món** (`ít đá`, `ít đường`...): tự gộp số lượng nếu trùng cả món và ghi chú, tách dòng nếu khác ghi chú.
  - **Chuyển bàn / Gộp bàn** trong SQLite Transaction đảm bảo tính toàn vẹn dữ liệu.
  - **Hủy mềm đơn hàng** (`Status = 'Cancelled'`, lưu vết kiểm toán) cho cả nút Hủy đơn và thao tác xóa/giảm dòng món cuối; lưu snapshot `TableName` vào bảng `Orders`.
  - **Thanh toán:** áp dụng **giảm giá (%)** theo quyền, chọn phương thức (`Tiền mặt` / `Chuyển khoản`), tính tiền thối tự động và **xem trước / in hóa đơn 80mm**.
- **Thống kê & Báo cáo (`Statistics`):**
  - Lọc theo khoảng ngày và nút lọc nhanh (`Hôm nay`, `7 ngày qua`, `Tháng này`), 3 thẻ KPI tổng quan.
  - Bảng hóa đơn hiển thị **Mã Đơn, Tên Bàn (giữ snapshot kể cả khi bàn đã xóa), Thu Ngân, Phương Thức, Giảm Giá, Tổng Tiền, Ngày Thanh Toán**; double-click để xem chi tiết món (kèm ghi chú) và **in lại đầy đủ hóa đơn cũ**.
  - Bảng **Top 5 món bán chạy**, **biểu đồ cột doanh thu theo ngày (GDI+)** chống đè nhãn.
  - **Xem trước báo cáo doanh thu** hỗ trợ **Xem bản in A4 / Lưu PDF** phân trang và **Xuất file CSV (UTF-8 BOM)**.

## 📸 Hình ảnh minh họa (Screenshots)

| Màn hình Đăng nhập | Màn hình Chính & Thực đơn |
| :---: | :---: |
|<img width="571" height="351" alt="image" src="https://github.com/user-attachments/assets/8f9e754f-5905-4118-8bb7-dc027dd93d94" />
 | <img width="758" height="452" alt="image" src="https://github.com/user-attachments/assets/33942914-10f7-4505-a5e4-dbf55c425b19" />
 |

| Quản lý Đơn hàng & Thanh toán | Thống kê Báo cáo |
| :---: | :---: |
| <img width="761" height="458" alt="image" src="https://github.com/user-attachments/assets/14f7d45f-9175-46ca-bb2d-75c827a0970c" />
 | <img width="828" height="459" alt="image" src="https://github.com/user-attachments/assets/bd360a33-3f3a-468c-8e24-b7b87fb50c5d" />
 |

## 🚀 Hướng dẫn cài đặt và chạy dự án (Installation)
1. **Clone repository về máy (hoặc giải nén file `.zip` nộp kèm):**
   ```bash
   git clone https://github.com/NganHa175/CafeManager.git
   cd CafeManager
   ```
2. **Cơ sở dữ liệu (SQLite — Tự động khởi tạo):**
   - Không cần cài đặt SQL Server hay chạy script thủ công.
   - Ở lần chạy đầu tiên, ứng dụng tự động tạo file `cafe.db` trong thư mục thực thi (`bin\Debug\net8.0-windows\`), bật khóa ngoại (`PRAGMA foreign_keys = ON`) và khởi tạo sẵn dữ liệu mẫu (8 bàn, 10 món và 2 tài khoản mặc định):
     - **Quản trị viên (`Admin`):** `admin` / `admin123`
     - **Thu ngân (`Staff`):** `staff` / `staff123`
3. **Chạy chương trình:**
   - **Cách 1 (Visual Studio 2022):**
     - Mở file giải pháp `CafeManagement.sln` bằng **Visual Studio 2022** (đã cài workload *.NET desktop development* / `.NET 8.0 SDK`).
     - Nhấn `Ctrl + Shift + B` để khôi phục gói NuGet (`Microsoft.Data.Sqlite`) và Build dự án.
     - Nhấn `F5` (hoặc nút **Start**) để chạy ứng dụng.
   - **Cách 2 (Terminal):**
     ```powershell
     dotnet restore
     dotnet run --project CafeManagement.csproj
     ```

## 📄 Tài liệu tham khảo & Báo cáo
- **Repository GitHub:** [https://github.com/NganHa175/CafeManager](https://github.com/NganHa175/CafeManager)
- [Link file Báo cáo đồ án (.pdf/.docx)](https://docs.google.com/document/d/13ZKhOmsUR09ooPu9lPNuTQ3gwo1c7q3d/edit)
- [Link Slide thuyết trình](link-den-slide)
- [Video Demo sản phẩm (YouTube/Drive)](link-den-video-demo)
