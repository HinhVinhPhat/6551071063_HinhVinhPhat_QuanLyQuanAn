# 📘 Báo cáo bài tập cá nhân – Quản Lý Quán Ăn (ĐT02)

| Thông tin | Nội dung |
|---|---|
| Họ và tên | **Hình Vĩnh Phát** |
| MSSV | **6551071063** |
| Lớp | CQ.65.CNTT |
| Học phần | Lập trình trực quan – 1 – 26 – CQ.65.CNTT_N_3 |
| Mã học phần | IT1.114.3 |
| Giảng viên | Trần Quốc Khánh |
| Đề tài | **ĐT02 – Quản lý quán ăn** |
| Nền tảng | C# WinForms – .NET 8 |
| Cơ sở dữ liệu | SQL Server (EF Core Database First) |
| Repo | https://github.com/HinhVinhPhat/QuanLyQuanAn |

---

## 1. Mục tiêu bài tập

Xây dựng ứng dụng desktop quản lý quán ăn với các yêu cầu:

- Tối thiểu **3–5 chức năng chính**, **2–4 màn hình/form**.
- Có **lưu trữ dữ liệu** – dữ liệu không mất khi tắt ứng dụng.
- Thực hiện trong **3 buổi**, mỗi buổi **≥ 3 commit** có nội dung rõ ràng.
- Có README, ảnh chụp màn hình, video demo 3–5 phút, file `.exe`/installer.
- Được phép dùng AI hỗ trợ nhưng phải hiểu và giải thích được mã nguồn.

Ứng dụng hiện thực hiện **9 nhóm chức năng** trên **7 màn hình chính**, lưu trữ trên **SQL Server** với **9 bảng**:

1. Đăng nhập / Đăng ký và phân quyền Quản lý – Nhân viên.
2. Sơ đồ bàn theo khu vực, thêm/sửa/xóa bàn.
3. Gọi món theo bàn: món thường, món khuyến mãi, combo; số người, ghi chú nhanh/tay, giảm giá, VAT.
4. Chuyển bàn / Gộp bàn.
5. Màn hình bếp: Chờ chế biến → Sẵn sàng → Đã phục vụ.
6. Thanh toán: khuyến mãi toàn hóa đơn, tiền mặt hoặc chuyển khoản QR VietQR, in phiếu tạm tính / hóa đơn.
7. Quản lý thực đơn (chỉ Quản lý).
8. Quản lý khuyến mãi theo hóa đơn / theo món / theo combo + tab Combo riêng + cấu hình ngân hàng + ghi chú nhanh (chỉ Quản lý).
9. Thống kê doanh thu, top món bán chạy, biểu đồ theo ngày (chỉ Quản lý).

---

## 2. Phân tích nghiệp vụ

### 2.1. Tác nhân

| Tác nhân | Mô tả |
|---|---|
| **Nhân viên** | Đăng nhập, mở bàn, gọi món, chuyển/gộp bàn, theo dõi bếp, thanh toán, in hóa đơn; chỉ xem thực đơn, không xem thống kê và không vào màn hình Quản trị |
| **Quản lý** | Toàn bộ quyền của Nhân viên + quản lý thực đơn, khuyến mãi/combo, tài khoản ngân hàng, ghi chú nhanh, xem thống kê |

### 2.2. Quy trình nghiệp vụ chính

```text
Đăng nhập → Phân quyền theo vai trò → Sơ đồ bàn
   → Mở bàn (nhập số người) → Gọi món (món thường / món khuyến mãi / combo, ghi chú)
   → Lưu order → Bếp (Chờ chế biến → Sẵn sàng → Đã phục vụ)
   → [Tuỳ chọn] Chuyển bàn / Gộp bàn
   → Thanh toán (khuyến mãi hóa đơn, VAT, Tiền mặt / QR VietQR)
   → In phiếu tạm tính / hóa đơn → Bàn về Trống → Thống kê doanh thu
```

Sơ đồ quy trình đầy đủ (HTML + ảnh): `docs/workflow.html`, `docs/workflow.png`.

![Sơ đồ quy trình hoạt động](workflow.png)

### 2.3. Quy tắc nghiệp vụ

1. **Bàn** có 2 trạng thái: `Trong` (Trống) và `CoKhach` (Có khách). Mở bàn hoặc gọi món lần đầu → Có khách. Thanh toán hoặc chuyển hết order → Trống.
2. Mỗi bàn có **tối đa một hóa đơn chưa thanh toán**. Mở lại bàn sẽ tiếp tục order cũ.
3. Khi gọi món, **tên món và đơn giá được chụp lại** vào `ChiTietHoaDon` → sửa giá thực đơn sau đó không làm thay đổi hóa đơn cũ.
4. Các dòng order trùng **món + ghi chú** (và cùng combo) được cộng dồn số lượng thay vì tạo dòng mới.
5. **Chuyển bàn:** chỉ cho phép chuyển sang bàn **Trống**.
6. **Gộp bàn:** cộng dồn các dòng trùng *món + ghi chú*, xóa hóa đơn nguồn, trả bàn nguồn về *Trống*.
7. **Khuyến mãi** có 3 phạm vi áp dụng (`KhuyenMai.LoaiApDung`):
   - `HoaDon` – toàn hóa đơn: chọn ở hộp thoại thanh toán, chỉ áp dụng khi hóa đơn đang mở, đang bật, trong khoảng ngày và đủ số người tối thiểu.
   - `MonAn` – theo món: gắn danh sách món được giảm; món đang có khuyến mãi hiển thị badge + giá sau giảm ở màn hình Gọi món và tự động áp dụng khi gọi.
   - `Combo` – combo: danh sách món thành phần + số lượng, `GiaTri` là **giá bán cố định** của combo.
8. Nếu nhiều khuyến mãi cùng áp dụng cho một món, hệ thống chọn mức giá sau giảm **thấp nhất**.
9. **Gọi combo:** giá combo được phân bổ theo tỷ lệ giá gốc các món thành phần (dòng cuối nhận phần chênh lệch làm tròn) sao cho tổng các dòng luôn bằng đúng giá combo; mỗi dòng lưu `ComboChiTiet` để bếp biết món thuộc combo nào.
10. **Giảm giá / VAT / Tổng thanh toán:**

```text
Tạm tính        = Σ (đơn giá × số lượng)          (đơn giá đã là giá sau giảm nếu là món khuyến mãi)
Giảm giá %      = Tạm tính × GiảmGiáPhanTram / 100
Khuyến mãi HĐ   = giảm theo % hoặc số tiền cố định (nếu đủ điều kiện)
VAT             = (Tạm tính − Giảm giá % − Khuyến mãi HĐ) × VATPhanTram / 100
Tổng thanh toán = Tạm tính − Giảm giá % − Khuyến mãi HĐ + VAT
```

11. **Tính giá sau giảm:** giảm % → `giá gốc × GiaTri / 100`; giảm tiền → `GiaTri`; làm tròn đến đồng, không âm.
12. **Thống kê:** chỉ tính hóa đơn **đã thanh toán**, dựa trên **ngày thanh toán**.
13. **Tài khoản:** mật khẩu lưu dạng **SHA-256 hex**; đăng ký mới luôn tạo vai trò *Nhân viên*.
14. **Xóa dữ liệu:** khuyến mãi/combo đã dùng trong hóa đơn không xóa được (chỉ tắt hoạt động); xóa món sẽ xóa liên kết `KhuyenMaiMonAn` trước.

---

## 3. Kiến trúc và công nghệ

### 3.1. Công nghệ

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ / nền tảng | C# 12, .NET 8 (`net8.0-windows`) |
| Giao diện | Windows Forms, GDI+ / System.Drawing (vẽ thẻ bàn, biểu đồ cột, bo góc, badge) |
| Cơ sở dữ liệu | SQL Server Express `.\SQLEXPRESS`, database `QuanLyQuanAn` |
| Truy cập dữ liệu | Entity Framework Core 8.0.34 – Database First (EF Core Power Tools) |
| Xác thực | SHA-256 (`System.Security.Cryptography`) |
| Thanh toán QR | VietQR (img.vietqr.io) + hiển thị QR trong hộp thoại thanh toán |
| In ấn | `HoaDonPrinter` – phiếu tạm tính / hóa đơn |

### 3.2. Kiến trúc phân lớp

```text
┌─────────────────────────────────────────────────────────────┐
│  Presentation (Forms / Views / Controls)                    │
│  FormDangNhap · FormDangKy · MainForm                       │
│  UCSoDoBan · UCGoiMon · UCBep · UCThucDon · UCThongKe ·     │
│  UCQuanTri · FormThanhToan · FormBan · FormChonBan ·        │
│  FormChonMonKhuyenMai · BanCard · BieuDoCot · Theme         │
└──────────────────────────┬──────────────────────────────────┘
                           │ gọi phương thức
┌──────────────────────────▼──────────────────────────────────┐
│  Services                                                   │
│  AuthService (đăng nhập/đăng ký) · Session (phiên)         │
│  DataService (nghiệp vụ bàn, món, order, khuyến mãi, combo,│
│               thanh toán, thống kê, bếp, cấu hình)          │
│  HoaDonPrinter (in) · VietQrHelper (tạo QR)                 │
└──────────────────────────┬──────────────────────────────────┘
                           │ EF Core
┌──────────────────────────▼──────────────────────────────────┐
│  Data Access (Models – EF Core Database First)              │
│  QuanLyQuanAnContext · BanAn · MonAn · HoaDon ·             │
│  ChiTietHoaDon · TaiKhoan · KhuyenMai · KhuyenMaiMonAn ·    │
│  CauHinhThanhToan · TuyChonGhiChu                           │
└──────────────────────────┬──────────────────────────────────┘
                           │
                    SQL Server – QuanLyQuanAn
```

- Khi không kết nối được SQL Server, `DataService.CoKetNoi()` phát hiện và ứng dụng có **chế độ ngoại tuyến** (`_ngoaiTuyen`) với dữ liệu mẫu để vẫn chạy thử giao diện.

### 3.3. Cấu trúc thư mục

```text
QuanLyQuanAn/
├── QuanLyQuanAn.sln
├── README.md
├── database/
│   ├── README.md
│   ├── QuanLyQuanAn.sql        # tạo database + bảng + dữ liệu mẫu
│   ├── TaiKhoan.sql            # bảng TaiKhoan + 2 tài khoản mẫu
│   ├── NangCap.sql             # nâng cấp: KhuyenMai, CauHinhThanhToan, cột HoaDon
│   ├── NangCap2.sql            # nâng cấp: SoNguoi, SoNguoiToiThieu, TrangThaiMon, TuyChonGhiChu
│   ├── NangCap3.sql            # nâng cấp: KhuyenMai.LoaiApDung + bảng KhuyenMaiMonAn
│   ├── NangCap4.sql            # nâng cấp: ChiTietHoaDon.KhuyenMaiId / ComboChiTiet
│   └── SuaLoiUnicode.sql       # sửa dữ liệu mẫu lỗi mã hóa tiếng Việt
├── docs/
│   ├── BAO_CAO.md              # báo cáo này
│   ├── workflow.html / .png    # sơ đồ quy trình hoạt động
│   ├── mockups/                # wireframe thiết kế ban đầu
│   └── screenshots/            # ảnh chụp màn hình
└── QuanLyQuanAn/
    ├── Program.cs              # entry point, culture vi-VN
    ├── FormDangNhap.cs / FormDangKy.cs
    ├── MainForm.cs             # sidebar, header, phím tắt F1–F5, footer
    ├── Forms/                  # FormBan, FormChonBan, FormChonMonKhuyenMai, FormThanhToan
    ├── Views/                  # UCSoDoBan, UCGoiMon, UCBep, UCThucDon, UCThongKe, UCQuanTri
    ├── Controls/               # BanCard, BieuDoCot
    ├── Models/                 # entity EF Core + QuanLyQuanAnContext
    ├── Services/               # AuthService, DataService, HoaDonPrinter, VietQrHelper, Session
    └── UI/                     # Theme (màu sắc, font, control dùng chung)
```

---

## 4. Thiết kế cơ sở dữ liệu

### 4.1. Sơ đồ quan hệ

```text
BanAn 1 ─── n HoaDon 1 ─── n ChiTietHoaDon
MonAn 1 ─── n ChiTietHoaDon        (không đặt FK – tên món/đơn giá là snapshot)
KhuyenMai 1 ─── n HoaDon            (khuyến mãi toàn hóa đơn)
KhuyenMai 1 ─── n KhuyenMaiMonAn n ─── 1 MonAn   (món được giảm / thành phần combo)
KhuyenMai 1 ─── n ChiTietHoaDon     (khuyến mãi áp cho dòng món / combo)

TaiKhoan          (độc lập – xác thực và phân quyền)
CauHinhThanhToan  (độc lập – tài khoản ngân hàng nhận chuyển khoản)
TuyChonGhiChu     (độc lập – gợi ý ghi chú nhanh)
```

### 4.2. Mô tả các bảng

| Bảng | Vai trò | Cột chính |
|---|---|---|
| `BanAn` | Danh sách bàn | `Id`, `Ten`, `KhuVuc`, `SoCho`, `TrangThai` (`Trong` / `CoKhach`) |
| `MonAn` | Thực đơn | `Id`, `Ten`, `Loai`, `DonGia`, `DonViTinh`, `DangBan` |
| `HoaDon` | Hóa đơn theo bàn | `Id`, `BanId`, `ThoiGianMo`, `ThoiGianThanhToan`, `GiamGiaPhanTram`, `VATPhanTram`, `KhuyenMaiId`, `SoNguoi`, `PhuongThucThanhToan` (`Tiền mặt` / `Chuyển khoản`), `TrangThai` |
| `ChiTietHoaDon` | Dòng món trong hóa đơn | `Id`, `HoaDonId`, `MonAnId`, `TenMon`, `DonGia`, `SoLuong`, `GhiChu`, `TrangThaiMon` (`ChoCheBien` / `SanSang` / `DaPhucVu`), `KhuyenMaiId`, `ComboChiTiet` |
| `TaiKhoan` | Tài khoản đăng nhập | `Id`, `TenDangNhap`, `MatKhauHash` (SHA-256), `HoTen`, `VaiTro` (`Quản lý` / `Nhân viên`) |
| `KhuyenMai` | Khuyến mãi & combo | `Id`, `Ten`, `MoTa`, `LoaiGiam` (`PhanTram` / `SoTien`), `GiaTri`, `NgayBatDau`, `NgayKetThuc`, `DangHoatDong`, `SoNguoiToiThieu`, `LoaiApDung` (`HoaDon` / `MonAn` / `Combo`) |
| `KhuyenMaiMonAn` | Món áp dụng khuyến mãi / thành phần combo | `Id`, `KhuyenMaiId`, `MonAnId`, `SoLuong` (khuyến mãi món = 1; combo ≥ 1) |
| `CauHinhThanhToan` | Tài khoản nhận chuyển khoản | `Id`, `TenNganHang`, `MaBin`, `SoTaiKhoan`, `ChuTaiKhoan` |
| `TuyChonGhiChu` | Ghi chú nhanh | `Id`, `NoiDung`, `ThuTu`, `DangDung` |

### 4.3. Ràng buộc và chỉ mục đáng chú ý

- `KhuyenMai.LoaiApDung` có ràng buộc `CHECK` chỉ nhận `HoaDon`, `MonAn`, `Combo`; mặc định `HoaDon`.
- `KhuyenMaiMonAn` có duy nhất cặp `(KhuyenMaiId, MonAnId)`; FK tới `KhuyenMai` `ON DELETE CASCADE`; FK tới `MonAn` là NO ACTION.
- `ChiTietHoaDon.KhuyenMaiId` tham chiếu `KhuyenMai(Id)` `ON DELETE SET NULL`.
- Dữ liệu mẫu: 12 bàn, 18 món, 14 hóa đơn, 32 dòng chi tiết, 2 tài khoản, 2 khuyến mãi hóa đơn, 1 khuyến mãi món ("Giảm 20% món nước"), 2 combo ("Combo cơm tấm + trà đá", "Combo lẩu Thái 2 người"), 10 ghi chú nhanh.

### 4.4. Script tạo và nâng cấp database

Thứ tự chạy mới: `QuanLyQuanAn.sql` → `TaiKhoan.sql`.

Nếu đang có database cũ và muốn giữ dữ liệu: chạy `NangCap.sql` → `NangCap2.sql` → `NangCap3.sql` → `NangCap4.sql` (mỗi script an toàn khi chạy lại); nếu dữ liệu mẫu bị lỗi mã hóa tiếng Việt, chạy thêm `SuaLoiUnicode.sql`. Tất cả file `.sql` đều lưu **UTF-8 có BOM**; khi chạy bằng dòng lệnh dùng `sqlcmd -f 65001`.

Chuỗi kết nối nằm ở `QuanLyQuanAn/Models/QuanLyQuanAnContext.Connection.cs`:

```csharp
Server=.\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;
```

---

## 5. Chức năng chi tiết

### 5.1. Đăng nhập / Đăng ký

- Form đăng nhập chia đôi, kiểm tra `TaiKhoan` qua `AuthService` (băm SHA-256 mật khẩu).
- Form đăng ký mở modal riêng, tạo tài khoản vai trò **Nhân viên**.
- Phân quyền trên `MainForm`: ẩn **Thống kê**, **Quản trị** và các nút quản lý đối với Nhân viên.
- Tài khoản mẫu: `admin` / `123456` (Quản lý), `nhanvien` / `123456` (Nhân viên).

### 5.2. Sơ đồ bàn

- Hiển thị bàn theo khu vực bằng thẻ `BanCard` tự vẽ (màu theo trạng thái Trống / Có khách).
- Hiển thị nhanh số món và tổng tiền của bàn đang có khách; lọc theo khu vực và tìm theo tên bàn.
- Menu chuột phải (chỉ Quản lý): thêm / sửa / xóa bàn (`FormBan`); mở bàn, chuyển bàn, gộp bàn, thanh toán.

### 5.3. Gọi món

- Bố cục 3 cột: danh mục món (có chip **Combo**), danh sách món dạng thẻ, hóa đơn đang mở.
- **Món khuyến mãi:** thẻ món hiện badge `KM`/`-20%`, giá sau giảm và giá gốc gạch ngang; khi gọi dùng giá sau giảm.
- **Combo:** thẻ combo hiện thành phần và số tiền tiết kiệm; khi gọi combo, các món thành phần được thêm thành dòng order kèm `ComboChiTiet = "Combo: <Tên combo>"`, giá phân bổ theo tỷ lệ.
- Nhập **số người** của bàn (dùng để xét khuyến mãi tối thiểu).
- Tăng/giảm số lượng, xóa món, ghi chú nhanh nhiều lựa chọn (do Quản lý cấu hình) hoặc ghi chú tay.
- Giảm giá % và VAT nhập trên hóa đơn; tổng tiền cập nhật tức thời.
- Nút quay về sơ đồ bàn; nút thanh toán mở `FormThanhToan`.

### 5.4. Chuyển bàn / Gộp bàn

- Chuyển: chọn bàn trống đích (`FormChonBan`), chuyển hóa đơn và trạng thái bàn.
- Gộp: chọn bàn có khách đích, cộng dồn dòng trùng món + ghi chú (cùng thông tin combo), xóa hóa đơn nguồn, trả bàn nguồn về Trống.

### 5.5. Màn hình Bếp

- Liệt kê món của các bàn đang mở; lọc **Chờ chế biến** hoặc xem tất cả.
- Đổi trạng thái món: `ChoCheBien` → `SanSang` → `DaPhucVu` bằng nút hoặc nhấp đúp; tự động tải lại.
- Hiển thị ghi chú món và tên combo nếu món thuộc combo.

### 5.6. Thanh toán và in hóa đơn

- `FormThanhToan`: hiển thị tạm tính, giảm giá % và VAT **chỉ đọc** đúng giá trị đã nhập khi gọi món.
- Chọn **khuyến mãi toàn hóa đơn** đang áp dụng (chỉ `LoaiApDung = HoaDon`, đang bật, trong khoảng ngày, đủ số người tối thiểu).
- Chọn hình thức: **Tiền mặt** hoặc **Chuyển khoản** – hiển thị mã QR VietQR theo cấu hình ngân hàng và nội dung chuyển khoản.
- Xem trước / in phiếu tạm tính hoặc hóa đơn qua `HoaDonPrinter`.
- Sau khi thanh toán: cập nhật `HoaDon` (thời gian, phương thức, khuyến mãi), trả bàn về Trống.

### 5.7. Quản lý thực đơn (Quản lý)

- Thêm / sửa / xóa món: tên, loại, đơn giá, đơn vị tính, trạng thái đang bán / ngừng bán.
- Mặc định sắp theo mã tăng dần; có thể sắp theo doanh thu và xem cột doanh thu từng món.
- Xóa món sẽ xóa các liên kết `KhuyenMaiMonAn` liên quan trước.

### 5.8. Quản trị khuyến mãi, combo, ngân hàng, ghi chú (Quản lý)

`UCQuanTri` gồm 4 tab:

1. **Khuyến mãi:** danh sách và form thêm/sửa/xóa/bật tắt; chọn loại áp dụng **Toàn hóa đơn / Khuyến mãi món / Combo**; giảm % hoặc số tiền; khoảng ngày; số người tối thiểu; chọn món áp dụng hoặc thành phần combo qua `FormChonMonKhuyenMai`.
2. **Combo:** tab riêng để quản lý combo – danh sách (tên, thành phần, giá combo, giá gốc, tiết kiệm, trạng thái), thêm mới, sửa, xóa, bật/tắt, chọn thành phần kèm số lượng, đặt giá combo cố định, xem tóm tắt tiết kiệm.
3. **Tài khoản nhận chuyển khoản:** ngân hàng, mã BIN, số tài khoản, chủ tài khoản; xem trước QR VietQR.
4. **Tùy chọn ghi chú:** thêm/sửa/xóa ghi chú nhanh dùng ở màn hình Gọi món.

### 5.9. Thống kê (Quản lý)

- Lọc theo khoảng ngày.
- Tổng doanh thu, số hóa đơn, số món, trung bình mỗi hóa đơn.
- Top món bán chạy kèm nhãn **best seller**.
- Biểu đồ cột doanh thu theo ngày (`BieuDoCot`).

---

## 6. Giao diện

| Màn hình | Ảnh |
|---|---|
| Đăng nhập | `docs/screenshots/00-dang-nhap.png` |
| Sơ đồ bàn | `docs/screenshots/01-so-do-ban.png` |
| Gọi món | `docs/screenshots/02-goi-mon.png` |
| Quản lý thực đơn | `docs/screenshots/03-thuc-don.png` |
| Thống kê doanh thu | `docs/screenshots/04-thong-ke.png` |
| Sơ đồ quy trình | `docs/workflow.png` |

> Bản wireframe thiết kế ban đầu nằm ở `docs/mockups/wireframes.html`.

Phong cách giao diện thống nhất qua `UI/Theme.cs`: nền sáng, sidebar tối, màu nhấn cam, font Segoe UI, control bo góc; định dạng tiền tệ `vi-VN` (`55.000đ`).

---

## 7. Kiểm thử

| # | Kịch bản | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| 1 | Đăng nhập sai mật khẩu | Báo lỗi, không vào được | Đạt |
| 2 | Đăng nhập `admin` / `nhanvien` | Vào đúng vai trò; Nhân viên bị ẩn Thống kê & Quản trị | Đạt |
| 3 | Mở bàn trống, nhập số người, gọi món | Hóa đơn mở, bàn chuyển Có khách, dòng chi tiết lưu snapshot tên + giá | Đạt |
| 4 | Gọi món đang khuyến mãi món | Thẻ món hiện badge + giá sau giảm; hóa đơn tính giá sau giảm | Đạt |
| 5 | Gọi combo | Dòng order kèm thành phần combo; tổng giá các dòng bằng đúng giá combo | Đạt |
| 6 | Ghi chú nhanh / ghi chú tay | Lưu vào `ChiTietHoaDon.GhiChu`, hiển thị ở bếp | Đạt |
| 7 | Chuyển bàn sang bàn trống | Hóa đơn và trạng thái chuyển sang bàn đích | Đạt |
| 8 | Gộp bàn | Dòng trùng món + ghi chú cộng dồn; bàn nguồn về Trống | Đạt |
| 9 | Bếp đổi trạng thái món | `ChoCheBien` → `SanSang` → `DaPhucVu` | Đạt |
| 10 | Thanh toán tiền mặt | Trừ đúng giảm giá/VAT/khuyến mãi; hóa đơn Đã thanh toán; bàn về Trống | Đạt |
| 11 | Thanh toán chuyển khoản | Hiển thị QR VietQR đúng cấu hình ngân hàng | Đạt |
| 12 | Hộp thoại thanh toán | Chỉ liệt kê khuyến mãi `LoaiApDung = HoaDon` đang áp dụng | Đạt |
| 13 | Thêm/sửa/xóa combo ở tab Combo | Lưu đúng thành phần + số lượng + giá; combo rỗng bị chặn | Đạt |
| 14 | Xóa khuyến mãi/combo đã dùng | Bị chặn, gợi ý tắt hoạt động | Đạt |
| 15 | Thống kê theo khoảng ngày | Doanh thu, số hóa đơn, top món, biểu đồ đúng dữ liệu | Đạt |
| 16 | Mất kết nối SQL Server | Ứng dụng chuyển chế độ ngoại tuyến, không crash | Đạt |
| 17 | Biên dịch toàn project | 0 lỗi, 0 cảnh báo | Đạt |

---

## 8. Hạn chế và hướng phát triển

- Chưa quản lý kho nguyên liệu, nhà cung cấp.
- Chưa hỗ trợ nhiều ca làm việc, nhiều quầy thu ngân.
- Chưa xuất báo cáo Excel/PDF; có thể bổ sung in bill qua máy in nhiệt ESC/POS.
- Có thể thêm nhật ký thao tác (audit log) cho các thao tác quản lý.
- Có thể đóng gói installer thay vì chạy từ thư mục publish.

---

## 9. Kết luận

Ứng dụng đã đáp ứng đầy đủ yêu cầu của đề tài ĐT02 và mở rộng thêm các nghiệp vụ thực tế của quán ăn: phân quyền, sơ đồ bàn, gọi món với khuyến mãi theo món và combo, màn hình bếp, chuyển/gộp bàn, thanh toán tiền mặt/QR VietQR, quản trị khuyến mãi – combo – ngân hàng – ghi chú nhanh và thống kê doanh thu. Qua bài tập, em đã rèn luyện được phân tích nghiệp vụ, thiết kế cơ sở dữ liệu quan hệ, lập trình WinForms, sử dụng EF Core và xử lý sự kiện, vẽ giao diện tùy biến bằng GDI+.

---

## Phụ lục

### A. Phím tắt

| Phím | Chức năng |
|---|---|
| `F1` | Sơ đồ bàn |
| `F2` | Thực đơn |
| `F3` | Bếp |
| `F4` | Thống kê (chỉ Quản lý) |
| `F5` | Quản trị (chỉ Quản lý) |

### B. Cách chạy nhanh

```bash
# 1. Tạo database: chạy database/QuanLyQuanAn.sql rồi database/TaiKhoan.sql
#    (hoặc chạy NangCap.sql → NangCap2.sql → NangCap3.sql → NangCap4.sql nếu đã có DB cũ)

# 2. Chạy ứng dụng
dotnet run --project QuanLyQuanAn/QuanLyQuanAn.csproj
```

Hoặc mở `QuanLyQuanAn.sln` bằng Visual Studio 2022, chọn project `QuanLyQuanAn` và nhấn `F5`.

### C. Ghi chú sử dụng AI

Trong quá trình thực hiện, AI được dùng để hỗ trợ gợi ý bố cục giao diện, kiểm tra lỗi biên dịch và rà soát nghiệp vụ. Sinh viên đã đọc, chạy thử và hiểu toàn bộ mã nguồn trước khi hoàn thiện.
