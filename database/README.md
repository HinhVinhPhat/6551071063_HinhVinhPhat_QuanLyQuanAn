# Database SQL Server – Quản Lý Quán Ăn

Thư mục này chứa script tạo database cho phiên bản **SQL Server + EF Core Database First**.

## File

| File | Mục đích |
|---|---|
| `QuanLyQuanAn.sql` | Tạo database, 4 bảng, dữ liệu mẫu và kiểm tra |

> Script sẽ **xóa 4 bảng cũ** trong database `QuanLyQuanAn` rồi tạo lại. Chỉ chạy khi bạn muốn reset dữ liệu.

## Cấu trúc database

```text
QuanLyQuanAn
├── BanAn           (12 bàn)
├── MonAn           (18 món)
├── HoaDon          (14 hóa đơn mẫu)
└── ChiTietHoaDon   (32 dòng chi tiết)
```

Quan hệ:

```text
BanAn 1 ─── n HoaDon 1 ─── n ChiTietHoaDon
MonAn 1 ─── n ChiTietHoaDon   (không đặt FK vì đây là dữ liệu snapshot)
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

## Bước tiếp theo – Reverse Engineering

Sau khi database đã có dữ liệu, cài EF Core 10 và scaffold:

```powershell
cd C:\Users\V.Phat\source\repos\HinhVinhPhat\QuanLyQuanAn

dotnet add .\QuanLyQuanAn\QuanLyQuanAn.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add .\QuanLyQuanAn\QuanLyQuanAn.csproj package Microsoft.EntityFrameworkCore.Design

dotnet tool update --global dotnet-ef

dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;" `
  Microsoft.EntityFrameworkCore.SqlServer `
  --project .\QuanLyQuanAn\QuanLyQuanAn.csproj `
  --output-dir Data\Entities `
  --context-dir Data `
  --context QuanLyQuanAnContext `
  --no-onconfiguring `
  --force
```

Hoặc trong **Package Manager Console** của Visual Studio:

```powershell
Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;" `
  Microsoft.EntityFrameworkCore.SqlServer `
  -OutputDir Data\Entities `
  -ContextDir Data `
  -Context QuanLyQuanAnContext `
  -NoOnConfiguring `
  -Force
```

Sau khi scaffold xong sẽ có:

```text
QuanLyQuanAn/
├── Data/
│   ├── QuanLyQuanAnContext.cs
│   └── Entities/
│       ├── BanAn.cs
│       ├── MonAn.cs
│       ├── HoaDon.cs
│       └── ChiTietHoaDon.cs
```
