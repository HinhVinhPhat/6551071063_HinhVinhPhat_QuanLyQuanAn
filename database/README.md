# Database SQL Server – Quản Lý Quán Ăn

Thư mục này chứa script tạo database cho phiên bản **SQL Server + EF Core Database First**.

## File

| File | Mục đích |
|---|---|
| `QuanLyQuanAn.sql` | Tạo database, 4 bảng, dữ liệu mẫu và kiểm tra |
| `TaiKhoan.sql` | Tạo bảng `TaiKhoan` + seed tài khoản `admin` / `nhanvien` |

> Thứ tự chạy: `QuanLyQuanAn.sql` trước, sau đó `TaiKhoan.sql`. File `TaiKhoan.sql` an toàn khi chạy lại (không tạo trùng bảng/tài khoản).

> Script sẽ **xóa 4 bảng cũ** trong database `QuanLyQuanAn` rồi tạo lại. Chỉ chạy khi bạn muốn reset dữ liệu.

## Cấu trúc database

```text
QuanLyQuanAn
├── BanAn           (12 bàn)
├── MonAn           (18 món)
├── HoaDon          (14 hóa đơn mẫu)
├── ChiTietHoaDon   (32 dòng chi tiết)
└── TaiKhoan        (2 tài khoản mẫu: admin / nhanvien)
```

Quan hệ:

```text
BanAn 1 ─── n HoaDon 1 ─── n ChiTietHoaDon
MonAn 1 ─── n ChiTietHoaDon   (không đặt FK vì đây là dữ liệu snapshot)
TaiKhoan                      (độc lập – xác thực và phân quyền)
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

Project dùng **EF Core Power Tools** (Database First). Sau khi đã chạy cả hai script SQL:

1. Chuột phải project `QuanLyQuanAn` → **EF Core Power Tools → Reverse Engineer**.
2. Chọn kết nối `.\SQLEXPRESS`, database `QuanLyQuanAn`.
3. Tick đủ **5 bảng**: `BanAn`, `MonAn`, `HoaDon`, `ChiTietHoaDon`, `TaiKhoan`.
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
│   └── TaiKhoan.cs
```

> Có thể dùng `dotnet ef dbcontext scaffold` thay thế, nhưng project này đã thống nhất dùng EF Core Power Tools. Nếu scaffold lại, giữ nguyên file `QuanLyQuanAnContext.Connection.cs` (chứa chuỗi kết nối) và cấu hình trong `efpt.config.json`.
