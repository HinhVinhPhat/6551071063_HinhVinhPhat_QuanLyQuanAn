# Cơ sở dữ liệu SQLite – Quản Lý Quán Ăn

Ứng dụng dùng **SQLite** thông qua **EF Core 8** (`Microsoft.EntityFrameworkCore.Sqlite`).
Không cần cài SQL Server, không cần chạy script tạo bảng.

## Cách hoạt động

- File dữ liệu: `QuanLyQuanAn.db`, nằm **cùng thư mục với file chạy** (`AppContext.BaseDirectory`).
  - Khi chạy bằng Visual Studio / `dotnet run`: `QuanLyQuanAn/bin/Debug/net8.0-windows/QuanLyQuanAn.db`.
  - Khi chạy bản phát hành: cạnh `QuanLyQuanAn.exe`.
- Lần chạy đầu tiên, `DataService.KhoiTaoDuLieu()` gọi `Database.EnsureCreated()` để tạo 9 bảng:
  `BanAn`, `MonAn`, `HoaDon`, `ChiTietHoaDon`, `TaiKhoan`, `KhuyenMai`, `KhuyenMaiMonAn`, `CauHinhThanhToan`, `TuyChonGhiChu`.
- Sau khi tạo bảng, ứng dụng tự chèn dữ liệu mẫu nếu bảng còn trống:
  - 2 tài khoản: `admin` / `123456` (Quản lý), `nhanvien` / `123456` (Nhân viên).
  - 12 bàn, 18 món ăn, 2 khuyến mãi, 10 tùy chọn ghi chú, 1 cấu hình thanh toán.
  - 14 hóa đơn đã thanh toán trong 7 ngày gần nhất để màn hình thống kê có số liệu.
- Những lần chạy sau, dữ liệu hiện có được giữ nguyên.

## Đặt lại dữ liệu

1. Đóng ứng dụng.
2. Xóa file `QuanLyQuanAn.db` (cùng thư mục với file chạy).
3. Mở lại ứng dụng để tạo database và dữ liệu mẫu mới.

> Nếu đang mở ứng dụng ở chế độ debug, hãy tắt Visual Studio hoặc dừng chạy trước khi xóa file.

## Sao lưu / chuyển máy

- Sao lưu: sao chép file `QuanLyQuanAn.db`.
- Khôi phục: chép file `.db` về cạnh file chạy.
- Có thể mở file bằng **DB Browser for SQLite** để xem dữ liệu.

## Ghi chú kỹ thuật

- SQLite lưu số thực dưới dạng `REAL`; trong `QuanLyQuanAnContext` các cột tiền tệ (`decimal`) được chuyển sang `double` để EF Core dịch được phép cộng/nhân trong câu SQL thống kê.
- Ngày giờ mặc định dùng `datetime('now', 'localtime')` (giờ địa phương).
- Mã người dùng và bàn được tự tăng; không dùng cột `IDENTITY` của SQL Server.

## Thư mục `sqlserver-cu/`

Chứa các script SQL Server của phiên bản cũ (trước khi chuyển sang SQLite). Ứng dụng hiện tại **không đọc** các file này; chúng chỉ được giữ lại để tham khảo lịch sử.
