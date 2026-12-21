# Database SQL Server – Quản Lý Quán Ăn

Thư mục này chứa script tạo database cho phiên bản **SQL Server + EF Core Database First**.

## File

| File | Mục đích |
|---|---|
| `QuanLyQuanAn.sql` | Tạo database, 8 bảng, dữ liệu mẫu và kiểm tra |
| `TaiKhoan.sql` | Tạo bảng `TaiKhoan` + seed tài khoản `admin` / `nhanvien` |
| `NangCap.sql` | Nâng cấp database cũ: thêm bảng khuyến mãi / cấu hình thanh toán và cột hóa đơn (an toàn khi chạy lại) |
| `NangCap2.sql` | Nâng cấp tiếp: số người của hóa đơn, số người tối thiểu của khuyến mãi, trạng thái món và bảng tùy chọn ghi chú (an toàn khi chạy lại) |
| `NangCap3.sql` | Khuyến mãi theo món / theo combo: cột `KhuyenMai.LoaiApDung` và bảng `KhuyenMaiMonAn` (an toàn khi chạy lại) |
| `NangCap4.sql` | Lưu khuyến mãi / combo trên từng dòng hóa đơn: `ChiTietHoaDon.KhuyenMaiId` và `ChiTietHoaDon.ComboChiTiet` (an toàn khi chạy lại) |
| `NangCap5.sql` | Xóa mềm bàn ăn / khuyến mãi đã có hóa đơn: thêm cột `DaXoa` cho `BanAn` và `KhuyenMai` (an toàn khi chạy lại; ứng dụng cũng tự bổ sung khi khởi động nếu kết nối được SQL Server) |
| `SuaLoiUnicode.sql` | Sửa dữ liệu mẫu bị lỗi mã hoá tiếng Việt và đặt lại giá trị mặc định `HoaDon.PhuongThucThanhToan` |

> Thứ tự chạy: `QuanLyQuanAn.sql` trước, sau đó `TaiKhoan.sql`. Nếu đang có database cũ và muốn giữ dữ liệu, chạy `NangCap.sql`, `NangCap2.sql`, `NangCap3.sql`, `NangCap4.sql` rồi `NangCap5.sql` thay vì tạo lại. Nếu thấy chữ tiếng Việt bị lỗi font (dạng `Giáº£m`), chạy thêm `SuaLoiUnicode.sql`.

> Các file `.sql` đều lưu **UTF-8 có BOM**. Khi chạy bằng dòng lệnh, thêm `-f 65001` cho `sqlcmd` (hoặc dùng SSMS / Azure Data Studio) để tránh lỗi mã hoá tiếng Việt.

> Script `QuanLyQuanAn.sql` sẽ **xóa các bảng cũ** trong database `QuanLyQuanAn` rồi tạo lại. Chỉ chạy khi bạn muốn reset dữ liệu.

## Cấu trúc database

```text
QuanLyQuanAn
├── BanAn              (12 bàn)
├── MonAn              (18 món)
├── HoaDon             (14 hóa đơn mẫu)
├── ChiTietHoaDon      (32 dòng chi tiết)
├── TaiKhoan           (2 tài khoản mẫu: admin / nhanvien)
├── KhuyenMai          (2 khuyến mãi mẫu)
├── CauHinhThanhToan   (1 dòng cấu hình ngân hàng)
└── TuyChonGhiChu      (10 tùy chọn ghi chú nhanh)
```

Quan hệ:

```text
BanAn 1 ─── n HoaDon 1 ─── n ChiTietHoaDon
MonAn 1 ─── n ChiTietHoaDon   (không đặt FK vì đây là dữ liệu snapshot)
KhuyenMai 1 ─── n HoaDon
TaiKhoan                      (độc lập – xác thực và phân quyền)
CauHinhThanhToan              (độc lập – tài khoản nhận chuyển khoản)
TuyChonGhiChu                 (độc lập – gợi ý ghi chú khi gọi món)
```

---

## Cách 1 – Chạy bằng SSMS (khuyến nghị)

1. Mở **SQL Server Management Studio**.
2. Ở ô **Server name**, nhập:

   ```text
   (localdb)\MSSQLLocalDB
   ```

   hoặc nếu dùng SQL Server Express:

   ```text
   .\SQLEXPRESS
   ```

3. Chọn **Windows Authentication** → **Connect**.
4. Menu **File → Open → File...**, chọn:

   ```text
   database\QuanLyQuanAn.sql
   ```

5. Nhấn **Execute** (hoặc `F5`).
6. Ở cửa sổ **Messages**, cuối cùng phải thấy:

   ```text
   HOÀN TẤT: database QuanLyQuanAn đã sẵn sàng.
   ```

7. Ở cửa sổ **Results**, kiểm tra:

   ```text
   BanAn           12
   MonAn           18
   HoaDon          14
   ChiTietHoaDon   32
   KhuyenMai        2
   CauHinhThanhToan 1
   TuyChonGhiChu   10
   ```

---

## Cách 2 – Chạy bằng sqlcmd

Mở PowerShell tại thư mục gốc project:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i ".\database\QuanLyQuanAn.sql"
```

Nếu dùng SQL Server Express:

```powershell
sqlcmd -S ".\SQLEXPRESS" -i ".\database\QuanLyQuanAn.sql"
```

---

## Chuỗi kết nối

### LocalDB

```text
Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;
```

### SQL Server Express

```text
Server=.\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;
```

### SQL Server có tài khoản

```text
Server=localhost;Database=QuanLyQuanAn;User Id=sa;Password=MatKhauCuaBan;TrustServerCertificate=True;
```

---

## Reverse Engineering (sinh entity)

Project dùng **EF Core Power Tools** (Database First). Sau khi đã chạy các script SQL:

1. Chuột phải project `QuanLyQuanAn` → **EF Core Power Tools → Reverse Engineer**.
2. Chọn kết nối `.\SQLEXPRESS`, database `QuanLyQuanAn`.
3. Tick đủ **8 bảng**: `BanAn`, `MonAn`, `HoaDon`, `ChiTietHoaDon`, `TaiKhoan`, `KhuyenMai`, `CauHinhThanhToan`, `TuyChonGhiChu`.
4. Đặt **Output folder** = `Models`, context = `QuanLyQuanAnContext`, namespace `QuanLyQuanAn.Models`.
5. Bấm **OK** để sinh entity.

Kết quả mong đợi:

```text
QuanLyQuanAn/
├── Models/
│   ├── QuanLyQuanAnContext.cs
│   ├── QuanLyQuanAnContext.Connection.cs
│   ├── BanAn.cs
│   ├── MonAn.cs
│   ├── HoaDon.cs
│   ├── ChiTietHoaDon.cs
│   ├── KhuyenMai.cs
│   ├── CauHinhThanhToan.cs
│   ├── TuyChonGhiChu.cs
│   └── TaiKhoan.cs
```

> Có thể dùng `dotnet ef dbcontext scaffold` thay thế, nhưng project này đã thống nhất dùng EF Core Power Tools. Nếu scaffold lại, giữ nguyên file `QuanLyQuanAnContext.Connection.cs` (chứa chuỗi kết nối) và cấu hình trong `efpt.config.json`.
