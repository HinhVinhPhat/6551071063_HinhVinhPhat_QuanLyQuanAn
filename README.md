# 🍜 Quản Lý Quán Ăn

Ứng dụng desktop quản lý quán ăn xây dựng bằng **C# WinForms (.NET 10)** cho bài tập cá nhân môn **Lập trình trực quan**, lưu trữ trên **SQL Server** và truy cập dữ liệu bằng **EF Core (Database First)**.

> **Đề tài ĐT02 – Quản lý quán ăn**
> Sơ đồ bàn · Gọi món theo bàn · Chuyển/Gộp bàn · In hóa đơn · Quản lý thực đơn · Thống kê doanh thu

---

## 1. Thông tin sinh viên

| Thông tin | Nội dung |
|---|---|
| Họ và tên | **Hình Vĩnh Phát** |
| MSSV | **6551071063** |
| Lớp | CQ.65.CNTT |
| Lớp học phần | Lập trình trực quan – 1 – 26 – CQ.65.CNTT_N_3 |
| Mã học phần | IT1.114.3 |
| Giảng viên | Trần Quốc Khánh |
| Đề tài | ĐT02 – Quản lý quán ăn |
| Nền tảng | WinForms – .NET 10 (C#) |
| Cơ sở dữ liệu | SQL Server (EF Core Database First) |
| Repo | https://github.com/HinhVinhPhat/QuanLyQuanAn |

> ⚠️ **Tên repository theo quy định:** `6551071063_HinhVinhPhat_QuanLyQuanAn`
> Repo hiện tại cần được đổi tên trên GitHub (Settings → Rename repository) và cập nhật remote:
>
> ```bash
> git remote set-url origin https://github.com/HinhVinhPhat/6551071063_HinhVinhPhat_QuanLyQuanAn.git
> ```

---

## 2. Giới thiệu

**Quản Lý Quán Ăn** là ứng dụng desktop giúp nhân viên và quản lý quán ăn:

- Đăng nhập theo tài khoản, phân quyền **Quản lý** / **Nhân viên**.
- Theo dõi tình trạng bàn ăn theo khu vực.
- Mở bàn, gọi món, điều chỉnh số lượng và ghi chú món.
- Chuyển order sang bàn khác hoặc gộp nhiều bàn.
- Áp dụng giảm giá và VAT, thanh toán và in phiếu tạm tính / hóa đơn.
- Quản lý thực đơn (thêm, sửa, xóa, ngừng bán) – chỉ Quản lý.
- Xem doanh thu, số hóa đơn, số món bán ra và top món bán chạy – chỉ Quản lý.

Dữ liệu được lưu trong **SQL Server** với 5 bảng: `BanAn`, `MonAn`, `HoaDon`, `ChiTietHoaDon`, `TaiKhoan`.

---

## 3. Công nghệ sử dụng

- **C# / .NET 10** – Windows Forms (`net10.0-windows`)
- **SQL Server** (SQL Server Express `.\SQLEXPRESS`)
- **Entity Framework Core 10.0.11** – Database First
- **EF Core Power Tools** – reverse engineering entity từ database có sẵn
- **GDI+ / System.Drawing** – vẽ thẻ bàn, biểu đồ cột, giao diện tùy biến

---

## 4. Tài khoản và phân quyền

| Vai trò | Quyền chính |
|---|---|
| **Quản lý** | Toàn quyền: thêm/sửa/xóa bàn, quản lý thực đơn, quản lý tài khoản, xem thống kê |
| **Nhân viên** | Gọi món, chuyển/gộp bàn, thanh toán; xem thực đơn (chỉ đọc); **không** xem thống kê |

**Tài khoản mẫu** (mật khẩu `123456`):

| Tên đăng nhập | Vai trò |
|---|---|
| `admin` | Quản lý |
| `nhanvien` | Nhân viên |

- Mật khẩu lưu dạng **SHA-256 hex**.
- Đăng ký mới qua form **Đăng ký** luôn tạo tài khoản **Nhân viên**; tài khoản Quản lý do Quản lý tạo.

---

## 5. Chức năng chính

| # | Chức năng | Mô tả |
|---|---|---|
| 1 | **Đăng nhập / Đăng ký** | Màn hình chia đôi, đăng nhập theo tài khoản trong bảng `TaiKhoan`; đăng ký mở modal riêng, vai trò cố định Nhân viên. |
| 2 | **Sơ đồ bàn** | Hiển thị bàn theo khu vực, thẻ bàn đổi màu theo trạng thái Trống / Có khách; thống kê nhanh; lọc khu vực, tìm theo tên bàn. |
| 3 | **Gọi món** | Chọn món theo loại/tìm kiếm, thêm vào order; tăng/giảm số lượng, ghi chú, xóa món; tổng tiền, giảm giá, VAT cập nhật tức thời. |
| 4 | **Chuyển / Gộp bàn** | Chuyển order sang bàn trống; gộp order vào bàn có khách; cập nhật trạng thái bàn nguồn/đích. |
| 5 | **Thanh toán & in hóa đơn** | Áp dụng giảm giá %, VAT %; xác nhận thanh toán; in phiếu tạm tính / hóa đơn; bàn về trống sau khi thanh toán. |
| 6 | **Quản lý thực đơn** | Thêm, sửa, xóa món; quản lý loại, đơn giá, đơn vị tính, trạng thái đang bán / ngừng bán. |
| 7 | **Thống kê** | Lọc theo khoảng ngày; tổng doanh thu, số hóa đơn, số món, trung bình mỗi hóa đơn; top món bán chạy; biểu đồ doanh thu theo ngày. |

---

## 6. Giao diện

### 6.1. Đăng nhập

![Đăng nhập](docs/screenshots/00-dang-nhap.png)

### 6.2. Sơ đồ bàn

![Sơ đồ bàn](docs/screenshots/01-so-do-ban.png)

### 6.3. Gọi món

![Gọi món](docs/screenshots/02-goi-mon.png)

### 6.4. Quản lý thực đơn

![Quản lý thực đơn](docs/screenshots/03-thuc-don.png)

### 6.5. Thống kê doanh thu

![Thống kê doanh thu](docs/screenshots/04-thong-ke.png)

> Bản wireframe thiết kế ban đầu nằm ở `docs/mockups/wireframes.html`.

---

## 7. Cấu trúc project

```text
QuanLyQuanAn/
├── QuanLyQuanAn.sln
├── README.md
├── database/
│   ├── README.md
│   ├── QuanLyQuanAn.sql        # 4 bảng + dữ liệu mẫu
│   └── TaiKhoan.sql            # bảng TaiKhoan + 2 tài khoản mẫu
├── docs/
│   ├── mockups/                # wireframe HTML/JPEG
│   └── screenshots/            # ảnh chụp màn hình
└── QuanLyQuanAn/
    ├── QuanLyQuanAn.csproj
    ├── Program.cs              # entry point, culture vi-VN
    ├── FormDangNhap.cs         # đăng nhập
    ├── FormDangKy.cs           # đăng ký (modal)
    ├── MainForm.cs             # khung chính + sidebar + điều hướng
    ├── UI/
    │   └── Theme.cs            # màu sắc, font, control dùng chung
    ├── Models/                 # entity EF Core Power Tools
    │   ├── QuanLyQuanAnContext.cs
    │   ├── QuanLyQuanAnContext.Connection.cs
    │   ├── BanAn.cs
    │   ├── MonAn.cs
    │   ├── HoaDon.cs
    │   ├── ChiTietHoaDon.cs
    │   └── TaiKhoan.cs
    ├── Services/
    │   ├── Session.cs          # tài khoản đang đăng nhập
    │   └── DataService.cs      # truy vấn dữ liệu
    ├── Views/
    │   ├── UCSoDoBan.cs        # sơ đồ bàn
    │   ├── UCGoiMon.cs         # gọi món / thanh toán
    │   ├── UCThucDon.cs        # quản lý thực đơn
    │   └── UCThongKe.cs        # thống kê
    └── Controls/
        ├── BanCard.cs          # thẻ bàn
        └── BieuDoCot.cs        # biểu đồ cột
```

---

## 8. Thiết kế cơ sở dữ liệu

```text
BanAn 1 ─── n HoaDon 1 ─── n ChiTietHoaDon
MonAn 1 ─── n ChiTietHoaDon   (không đặt FK – tên món/đơn giá là dữ liệu snapshot)

TaiKhoan   (độc lập – xác thực và phân quyền đăng nhập)
```

| Bảng | Vai trò |
|---|---|
| `BanAn` | Danh sách bàn, khu vực, số chỗ, trạng thái |
| `MonAn` | Thực đơn: tên, loại, đơn giá, đơn vị, đang bán |
| `HoaDon` | Hóa đơn theo bàn, thời gian mở/thanh toán, giảm giá, VAT, trạng thái |
| `ChiTietHoaDon` | Dòng món trong hóa đơn (snapshot tên + giá) |
| `TaiKhoan` | Tài khoản đăng nhập (mật khẩu SHA-256), vai trò |

Chi tiết tạo database và chuỗi kết nối: xem [`database/README.md`](database/README.md).

---

## 9. Cài đặt và chạy

### Yêu cầu

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (hoặc Visual Studio 2022+ hỗ trợ .NET 10)
- SQL Server (SQL Server Express hoặc LocalDB)

### 1. Tạo database

Làm theo hướng dẫn trong [`database/README.md`](database/README.md):

```text
database\QuanLyQuanAn.sql   → tạo database + 4 bảng + dữ liệu mẫu
database\TaiKhoan.sql       → tạo bảng TaiKhoan + 2 tài khoản mẫu
```

### 2. Kiểm tra chuỗi kết nối

Mở `QuanLyQuanAn/Models/QuanLyQuanAnContext.Connection.cs` và chỉnh nếu cần:

```csharp
Server=.\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;
```

### 3. Chạy ứng dụng

```bash
git clone https://github.com/HinhVinhPhat/QuanLyQuanAn.git
cd QuanLyQuanAn
dotnet run --project QuanLyQuanAn/QuanLyQuanAn.csproj
```

Hoặc mở `QuanLyQuanAn.sln` trong Visual Studio, chọn project `QuanLyQuanAn` và nhấn `F5`.

### Phím tắt

| Phím | Chức năng |
|---|---|
| `F1` | Sơ đồ bàn |
| `F2` | Thực đơn |
| `F3` | Thống kê (chỉ Quản lý) |

---

## 10. Trạng thái thực hiện

### ✅ Đã hoàn thành

- [x] Giao diện đầy đủ 5 màn hình: đăng nhập, sơ đồ bàn, gọi món, thực đơn, thống kê.
- [x] Khung chính: sidebar tối, header, phím tắt, footer (tên, vai trò, MSSV, đăng xuất).
- [x] Phân quyền ẩn/hiện theo vai trò Quản lý / Nhân viên.
- [x] Định dạng tiền tệ theo `vi-VN` (`55.000đ`).
- [x] Database 5 bảng + dữ liệu mẫu (`database/*.sql`).
- [x] Entity EF Core (Power Tools) cho cả 5 bảng, chuỗi kết nối hoạt động.

### 🚧 Đang triển khai (backend)

- [ ] `AuthService`: đăng nhập / đăng ký thật bằng SHA-256, thay logic đăng nhập tạm.
- [ ] Nạp dữ liệu thật từ `DataService` vào các màn hình.
- [ ] CRUD bàn, lưu order, thanh toán và in hóa đơn.
- [ ] Truy vấn thống kê theo khoảng ngày.

---

## 11. Hạn chế và hướng phát triển

- Chưa quản lý kho nguyên liệu, nhà cung cấp.
- Chưa hỗ trợ nhiều ca làm việc, nhiều quầy thu ngân.
- Chưa xuất báo cáo Excel/PDF.
- Có thể bổ sung in bill qua máy in nhiệt (ESC/POS).
- Có thể thêm nhật ký thao tác (audit log) cho thao tác quản lý.

---

## 12. Checklist nộp bài

- [x] Source code trên GitHub, có `.gitignore` chuẩn Visual Studio.
- [x] README.md mô tả đầy đủ.
- [x] Giao diện chạy được với các chức năng chính.
- [x] Database SQL Server + script tạo dữ liệu mẫu.
- [x] Ảnh chụp màn hình trong `docs/screenshots/`.
- [ ] Hoàn thiện backend (đăng nhập, lưu hóa đơn, thống kê thật).
- [ ] Đổi tên repository theo quy định `6551071063_HinhVinhPhat_QuanLyQuanAn`.
- [ ] Quay video demo 3–5 phút, đăng YouTube/Google Drive.
- [ ] Đóng gói và tải file `.zip` lên GitHub Releases / Google Drive.
- [ ] Cập nhật link video + link release vào README.

---

## 13. Ghi chú sử dụng AI

Trong quá trình thực hiện, AI được dùng để hỗ trợ gợi ý bố cục giao diện, kiểm tra lỗi biên dịch và rà soát nghiệp vụ. Sinh viên đã đọc, chạy thử và hiểu toàn bộ mã nguồn trước khi hoàn thiện.

---

## 14. Giấy phép

Dự án phục vụ mục đích học tập – bài tập cá nhân môn Lập trình trực quan.
