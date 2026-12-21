# 🍜 Quản Lý Quán Ăn

Ứng dụng desktop quản lý quán ăn xây dựng bằng **C# WinForms (.NET 8)** cho bài tập cá nhân môn **Lập trình trực quan**, lưu trữ trên **SQL Server** và truy cập dữ liệu bằng **EF Core (Database First)**.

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
| Nền tảng | WinForms – .NET 8 (C#) |
| Cơ sở dữ liệu | SQL Server (EF Core Database First) |
| Repo | https://github.com/HinhVinhPhat/6551071063_HinhVinhPhat_QuanLyQuanAn |
| Video demo | https://youtu.be/sYeqthvRFa8 |

---

## 2. Giới thiệu

**Quản Lý Quán Ăn** là ứng dụng desktop giúp nhân viên và quản lý quán ăn:

- Đăng nhập theo tài khoản, phân quyền **Quản lý** / **Nhân viên**.
- Quản trị tài khoản nhân viên, xác nhận tài khoản mới đăng ký – chỉ Quản lý.
- Theo dõi tình trạng bàn ăn theo khu vực.
- Mở bàn, gọi món (kể cả **combo**), điều chỉnh số lượng và ghi chú món.
- Chuyển order sang bàn khác hoặc gộp nhiều bàn.
- Áp dụng giảm giá và VAT, thanh toán và in phiếu tạm tính / hóa đơn.
- Quản lý thực đơn (thêm, sửa, xóa, ngừng bán) – chỉ Quản lý.
- Quản lý khuyến mãi theo **toàn hóa đơn**, **theo món** hoặc **theo combo** – chỉ Quản lý.
- Xem doanh thu, số hóa đơn, số món bán ra và top món bán chạy – chỉ Quản lý.

Dữ liệu được lưu trong **SQL Server** với 9 bảng: `BanAn`, `MonAn`, `HoaDon`, `ChiTietHoaDon`, `TaiKhoan`, `KhuyenMai`, `KhuyenMaiMonAn`, `CauHinhThanhToan`, `TuyChonGhiChu`.

---

## 3. Công nghệ sử dụng

- **C# / .NET 8** – Windows Forms (`net8.0-windows`)
- **SQL Server** (SQL Server Express `.\SQLEXPRESS`)
- **Entity Framework Core 8.0.34** – Database First
- **EF Core Power Tools** – reverse engineering entity từ database có sẵn
- **GDI+ / System.Drawing** – vẽ thẻ bàn, biểu đồ cột, giao diện tùy biến

---

## 4. Tài khoản và phân quyền

| Vai trò | Quyền chính |
|---|---|
| **Quản lý** | Toàn quyền: thêm/sửa/xóa bàn, quản lý thực đơn, khuyến mãi, tài khoản nhân viên, tài khoản nhận chuyển khoản, xem thống kê |
| **Nhân viên** | Gọi món, chuyển/gộp bàn, thanh toán; xem thực đơn (chỉ đọc); **không** xem thống kê |

**Tài khoản mẫu** (mật khẩu `123456`):

| Tên đăng nhập | Vai trò |
|---|---|
| `admin` | Quản lý |
| `nhanvien` | Nhân viên |

- Mật khẩu lưu dạng **SHA-256 hex**.
- Đăng ký mới qua form **Đăng ký** luôn tạo tài khoản **Nhân viên** ở trạng thái **chờ xác nhận**; Quản lý xác nhận thì mới đăng nhập được.
- Quản lý thêm, sửa, đặt lại mật khẩu, khóa / mở khóa, xóa tài khoản tại **Quản trị → Tài khoản nhân viên**.

---

## 5. Chức năng chính

| # | Chức năng | Mô tả |
|---|---|---|
| 1 | **Đăng nhập / Đăng ký** | Màn hình chia đôi, đăng nhập theo tài khoản trong bảng `TaiKhoan`; đăng ký mở modal riêng, vai trò cố định Nhân viên, chờ Quản lý xác nhận. |
| 2 | **Sơ đồ bàn** | Hiển thị bàn theo khu vực, thẻ bàn đổi màu theo trạng thái Trống / Có khách; thống kê nhanh; lọc khu vực, tìm theo tên bàn. |
| 3 | **Gọi món** | Chọn món theo loại/tìm kiếm, thêm vào order; nhập **số người** của bàn; tăng/giảm số lượng, **ghi chú nhanh nhiều lựa chọn** hoặc ghi chú tay, xóa món; món đang có khuyến mãi hiện **badge giảm giá** + giá sau giảm (giá gốc gạch ngang); chọn **combo** (giá cố định, hiện thành phần và số tiền tiết kiệm); tổng tiền cập nhật tức thời, ô giảm giá và VAT **chỉ đọc**; có nút **quay về sơ đồ bàn**. |
| 4 | **Chuyển / Gộp bàn** | Chuyển order sang bàn trống; gộp order vào bàn có khách; cập nhật trạng thái bàn nguồn/đích. |
| 5 | **Thanh toán & in hóa đơn** | Hộp thoại thanh toán: giảm giá % và VAT hiển thị **chỉ đọc** theo giá trị của hóa đơn, chọn khuyến mãi, chọn **thu tiền mặt** hoặc **chuyển khoản QR**; in phiếu tạm tính / hóa đơn; bàn về trống sau khi thanh toán. |
| 6 | **Quản lý thực đơn** | Thêm, sửa, xóa món; quản lý loại, đơn giá, đơn vị tính, trạng thái đang bán / ngừng bán. Mặc định sắp theo mã tăng dần, có thể sắp theo doanh thu và xem cột doanh thu từng món. |
| 7 | **Thống kê** | Lọc theo khoảng ngày; tổng doanh thu, số hóa đơn, số món, trung bình mỗi hóa đơn; top món bán chạy kèm **best seller**; biểu đồ doanh thu theo ngày. |
| 8 | **Bếp** | Danh sách món của các bàn đang mở, lọc món **chờ chế biến** hoặc xem tất cả; đổi sang **sẵn sàng** / **đã phục vụ** bằng nút hoặc nhấp đúp; tự tải lại để nhân viên biết món nào đã xong. |
| 9 | **Quản trị** | Quản lý **khuyến mãi** theo 3 loại áp dụng: **toàn hóa đơn**, **theo món** (chọn các món được giảm), **theo combo** (chọn thành phần + giá bán cố định); giảm % hoặc số tiền, khoảng ngày, bật/tắt, **số người tối thiểu**; quản lý **tài khoản ngân hàng nhận chuyển khoản** để tạo QR VietQR, và **tùy chọn ghi chú nhanh** cho màn hình gọi món; **quản trị tài khoản nhân viên**. Chỉ Quản lý. |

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
│   ├── QuanLyQuanAn.sql        # tạo mới đầy đủ 8 bảng + dữ liệu mẫu
│   ├── NangCap.sql             # nâng cấp DB cũ: KhuyenMai, CauHinhThanhToan, cột HoaDon
│   ├── NangCap2.sql            # nâng cấp: SoNguoi, SoNguoiToiThieu, TrangThaiMon, TuyChonGhiChu
│   ├── NangCap3.sql            # nâng cấp: KhuyenMai.LoaiApDung + bảng KhuyenMaiMonAn
│   ├── NangCap4.sql            # nâng cấp: ChiTietHoaDon.KhuyenMaiId / ComboChiTiet
│   ├── TaiKhoan.sql            # bảng TaiKhoan + 2 tài khoản mẫu
│   ├── NangCap5.sql            # xóa mềm bàn ăn, khuyến mãi
│   └── NangCap6.sql            # trạng thái tài khoản
├── docs/
│   ├── mockups/                # wireframe HTML/JPEG
│   └── screenshots/            # ảnh chụp màn hình
└── QuanLyQuanAn/
    ├── QuanLyQuanAn.csproj
    ├── Program.cs              # entry point, culture vi-VN
    ├── FormDangNhap.cs         # đăng nhập
    ├── FormDangKy.cs           # đăng ký (modal)
    ├── MainForm.cs             # khung chính + sidebar + điều hướng
    ├── Forms/
    │   ├── FormBan.cs          # thêm / sửa bàn
    │   ├── FormChonBan.cs      # chọn bàn để chuyển / gộp
    │   ├── FormChonMonKhuyenMai.cs # chọn món cho khuyến mãi / thành phần combo
    │   └── FormThanhToan.cs    # thanh toán: khuyến mãi, VAT, tiền mặt / QR
    ├── UI/
    │   └── Theme.cs            # màu sắc, font, control dùng chung
    ├── Models/                 # entity EF Core Power Tools
    │   ├── QuanLyQuanAnContext.cs
    │   ├── QuanLyQuanAnContext.Connection.cs
    │   ├── BanAn.cs
    │   ├── MonAn.cs
    │   ├── HoaDon.cs
    │   ├── ChiTietHoaDon.cs
    │   ├── KhuyenMai.cs
    │   ├── KhuyenMaiMonAn.cs
    │   ├── CauHinhThanhToan.cs
    │   ├── TuyChonGhiChu.cs
    │   └── TaiKhoan.cs
    ├── Services/
    │   ├── Session.cs          # tài khoản đang đăng nhập
    │   ├── AuthService.cs      # đăng nhập / đăng ký SHA-256
    │   ├── DataService.cs      # truy vấn & cập nhật dữ liệu
    │   ├── HoaDonPrinter.cs    # in phiếu tạm tính / hóa đơn
    │   ├── ThongKePrinter.cs   # in báo cáo thống kê
    │   ├── ChuIn.cs            # vẽ chữ tiếng Việt khi in
    │   ├── TaiKhoanService.cs  # quản trị tài khoản
    │   └── VietQrHelper.cs     # tạo mã QR chuyển khoản VietQR
    ├── Views/
    │   ├── UCSoDoBan.cs        # sơ đồ bàn
    │   ├── UCGoiMon.cs         # gọi món / thanh toán / số người / ghi chú
    │   ├── UCBep.cs            # màn hình bếp: chờ chế biến → sẵn sàng
    │   ├── UCThucDon.cs        # quản lý thực đơn
    │   ├── UCThongKe.cs        # thống kê
    │   ├── UCTaiKhoan.cs       # tài khoản nhân viên
    │   └── UCQuanTri.cs        # khuyến mãi + tài khoản nhận chuyển khoản + ghi chú
    └── Controls/
        ├── BanCard.cs          # thẻ bàn
        └── BieuDoCot.cs        # biểu đồ cột
```

---

## 8. Thiết kế cơ sở dữ liệu

```text
BanAn 1 ─── n HoaDon 1 ─── n ChiTietHoaDon
MonAn 1 ─── n ChiTietHoaDon   (không đặt FK – tên món/đơn giá là dữ liệu snapshot)
KhuyenMai 1 ─── n HoaDon      (khuyến mãi áp dụng cho hóa đơn)
KhuyenMai 1 ─── n KhuyenMaiMonAn n ─── 1 MonAn   (món được giảm / thành phần combo)
KhuyenMai 1 ─── n ChiTietHoaDon                    (khuyến mãi áp dụng cho dòng món)

TaiKhoan          (độc lập – xác thực và phân quyền đăng nhập)
CauHinhThanhToan  (độc lập – tài khoản ngân hàng nhận chuyển khoản)
TuyChonGhiChu     (độc lập – gợi ý ghi chú nhanh khi gọi món)
```

| Bảng | Vai trò |
|---|---|
| `BanAn` | Danh sách bàn, khu vực, số chỗ, trạng thái |
| `MonAn` | Thực đơn: tên, loại, đơn giá, đơn vị, đang bán |
| `HoaDon` | Hóa đơn theo bàn, thời gian mở/thanh toán, giảm giá, khuyến mãi, VAT, hình thức thanh toán, trạng thái |
| `ChiTietHoaDon` | Dòng món trong hóa đơn (snapshot tên + giá đã giảm), `KhuyenMaiId` và `ComboChiTiet` cho món/combo có khuyến mãi |
| `TaiKhoan` | Tài khoản đăng nhập (mật khẩu SHA-256), vai trò, trạng thái |
| `KhuyenMai` | Khuyến mãi theo % hoặc số tiền, `LoaiApDung` = `HoaDon` / `MonAn` / `Combo`, khoảng ngày, bật/tắt, số người tối thiểu; với combo `GiaTri` là giá bán cố định |
| `KhuyenMaiMonAn` | Món được áp dụng khuyến mãi hoặc thành phần combo (kèm số lượng) |
| `CauHinhThanhToan` | Ngân hàng, mã BIN, số tài khoản, chủ tài khoản để tạo QR |
| `TuyChonGhiChu` | Tùy chọn ghi chú nhanh dùng ở màn hình gọi món |

Chi tiết tạo database và chuỗi kết nối: xem [`database/README.md`](database/README.md).

---

## 9. Cài đặt và chạy

### Yêu cầu

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (hoặc Visual Studio 2022)
- SQL Server (SQL Server Express hoặc LocalDB)

### 1. Tạo database

Làm theo hướng dẫn trong [`database/README.md`](database/README.md):

```text
database\QuanLyQuanAn.sql   → tạo database + 8 bảng + dữ liệu mẫu
database\TaiKhoan.sql       → tạo bảng TaiKhoan + 2 tài khoản mẫu
database\NangCap5.sql       → thêm cột xóa mềm
database\NangCap6.sql       → thêm cột trạng thái tài khoản
```

> Nếu đang có database cũ và muốn giữ dữ liệu, chạy `NangCap.sql` → `NangCap2.sql` → `NangCap3.sql` → `NangCap4.sql` (mỗi script an toàn khi chạy lại). `NangCap3.sql` thêm cột `KhuyenMai.LoaiApDung` và bảng `KhuyenMaiMonAn`; `NangCap4.sql` thêm `ChiTietHoaDon.KhuyenMaiId` và `ChiTietHoaDon.ComboChiTiet`.

### 2. Kiểm tra chuỗi kết nối

Mở `QuanLyQuanAn/Models/QuanLyQuanAnContext.Connection.cs` và chỉnh nếu cần:

```csharp
Server=.\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;
```

### 3. Chạy ứng dụng

```bash
git clone https://github.com/HinhVinhPhat/6551071063_HinhVinhPhat_QuanLyQuanAn.git
cd 6551071063_HinhVinhPhat_QuanLyQuanAn
dotnet run --project QuanLyQuanAn/QuanLyQuanAn.csproj
```

Hoặc mở `QuanLyQuanAn.sln` trong Visual Studio, chọn project `QuanLyQuanAn` và nhấn `F5`.

### Phím tắt

| Phím | Chức năng |
|---|---|
| `F1` | Sơ đồ bàn |
| `F2` | Thực đơn |
| `F3` | Bếp |
| `F4` | Thống kê (chỉ Quản lý) |
| `F5` | Quản trị (chỉ Quản lý) |

---

## 10. Trạng thái thực hiện

### ✅ Đã hoàn thành

- [x] Giao diện đầy đủ 7 màn hình: đăng nhập, sơ đồ bàn, gọi món, bếp, thực đơn, thống kê, quản trị.
- [x] Khung chính: sidebar tối, header, phím tắt, footer (tên, vai trò, MSSV, đăng xuất).
- [x] Phân quyền ẩn/hiện theo vai trò Quản lý / Nhân viên.
- [x] Định dạng tiền tệ theo `vi-VN` (`55.000đ`).
- [x] Database 8 bảng + dữ liệu mẫu (`database/*.sql`).
- [x] Entity EF Core (Power Tools) cho cả 8 bảng, chuỗi kết nối hoạt động.
- [x] `AuthService`: đăng nhập / đăng ký thật bằng SHA-256, có chế độ ngoại tuyến khi mất SQL Server.
- [x] Sơ đồ bàn nạp dữ liệu thật: trạng thái bàn, số món, tổng tiền, doanh thu hôm nay.
- [x] CRUD bàn (thêm / sửa / xóa bằng menu chuột phải) và CRUD thực đơn, ngừng bán món.
- [x] Lưu order theo bàn, tăng/giảm số lượng, ghi chú món; hiển thị giảm giá và VAT.
- [x] Quản trị tài khoản nhân viên; tài khoản đăng ký mới phải được Quản lý xác nhận.
- [x] Nhập số người của bàn; khuyến mãi có thể giới hạn số người tối thiểu.
- [x] Ghi chú nhanh nhiều lựa chọn (không ớt, không đá...) do Quản lý cấu hình, vẫn nhập được ghi chú tay.
- [x] Màn hình Bếp: theo dõi món chờ chế biến và chuyển sang sẵn sàng / đã phục vụ.
- [x] Nút quay về sơ đồ bàn ngay trong màn hình gọi món.
- [x] Chuyển bàn / gộp bàn, thanh toán và trả bàn về trống.
- [x] In / xem trước phiếu tạm tính và hóa đơn.
- [x] Thống kê theo khoảng ngày: doanh thu, số hóa đơn, số món, trung bình, top món, biểu đồ.
- [x] Best seller: làm nổi bật món bán chạy nhất trong màn hình thống kê.
- [x] Thực đơn mặc định sắp theo mã tăng dần; sắp xếp theo doanh thu và hiển thị doanh thu từng món.
- [x] Quản lý khuyến mãi: giảm %, giảm số tiền, khoảng ngày, bật/tắt; áp dụng khi thanh toán.
- [x] Khuyến mãi theo **toàn hóa đơn / theo món / theo combo**; chọn món cho khuyến mãi và thành phần combo (kèm số lượng).
- [x] Màn hình gọi món hiển thị **badge khuyến mãi** trên món, giá sau giảm (giá gốc gạch ngang) và **combo** (giá cố định + thành phần + số tiền tiết kiệm); khuyến mãi theo món tự động áp dụng khi gọi.
- [x] Combo được lưu thành một dòng order riêng (kèm thành phần), hiển thị ở bếp và trên phiếu in.
- [x] Thanh toán chọn thu tiền mặt hoặc chuyển khoản QR VietQR.
- [x] Quản lý cấu hình tài khoản ngân hàng nhận chuyển khoản (chỉ Quản lý).

### 🚧 Hướng phát triển

- [ ] Quản lý kho nguyên liệu, nhà cung cấp.
- [ ] Xuất báo cáo Excel/PDF, in bill qua máy in nhiệt ESC/POS.
- [ ] Quản lý nhiều ca làm việc, nhiều quầy thu ngân.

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
- [x] Hoàn thiện backend (đăng nhập, lưu hóa đơn, thống kê thật).
- [x] Đổi tên repository theo quy định `6551071063_HinhVinhPhat_QuanLyQuanAn`.
- [x] Video demo: https://youtu.be/sYeqthvRFa8
- [x] Đóng gói và tải file `.zip` lên GitHub Releases / Google Drive.
- [ ] Cập nhật link release vào README.

---

## 13. Ghi chú sử dụng AI

Trong quá trình thực hiện, AI được dùng để hỗ trợ gợi ý bố cục giao diện, kiểm tra lỗi biên dịch và rà soát nghiệp vụ. Sinh viên đã đọc, chạy thử và hiểu toàn bộ mã nguồn trước khi hoàn thiện.

---

## 14. Giấy phép

Dự án phục vụ mục đích học tập – bài tập cá nhân môn Lập trình trực quan.