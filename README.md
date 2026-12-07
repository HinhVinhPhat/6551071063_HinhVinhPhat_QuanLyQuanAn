# 🍜 Quản Lý Quán Ăn

Ứng dụng desktop quản lý quán ăn được xây dựng bằng **C# WinForms (.NET 8)** cho bài tập cá nhân môn **Lập trình trực quan**.

> **Đề tài ĐT02 – Quản lý quán ăn**  
> Sơ đồ bàn · Gọi món theo bàn · Chuyển/Gộp bàn · In hóa đơn · Thống kê món bán chạy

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
| Repo hiện tại | https://github.com/HinhVinhPhat/QuanLyQuanAn |

> ⚠️ **Tên repository theo quy định:** `6551071063_HinhVinhPhat_QuanLyQuanAn`  
> Repo hiện tại cần được đổi tên trên GitHub (Settings → Rename repository) và cập nhật remote:
>
> ```bash
> git remote set-url origin https://github.com/HinhVinhPhat/6551071063_HinhVinhPhat_QuanLyQuanAn.git
> ```

---

## 2. Giới thiệu

**Quản Lý Quán Ăn** là ứng dụng desktop giúp nhân viên/quản lý quán ăn:

- Theo dõi tình trạng bàn ăn theo khu vực.
- Mở bàn, gọi món, điều chỉnh số lượng và ghi chú món.
- Chuyển order sang bàn khác hoặc gộp nhiều bàn.
- Áp dụng giảm giá và VAT, in phiếu tạm tính / hóa đơn.
- Quản lý thực đơn (thêm, sửa, xóa, ngừng bán).
- Xem doanh thu, số hóa đơn, số món bán ra và top món bán chạy.

Dữ liệu được lưu tự động xuống file **JSON** nên không bị mất khi tắt ứng dụng.

---

## 3. Chức năng chính

| # | Chức năng | Mô tả |
|---|---|---|
| 1 | **Sơ đồ bàn** | Hiển thị 12 bàn theo 4 khu vực, thẻ bàn đổi màu theo trạng thái Trống / Có khách; thống kê nhanh tổng bàn, bàn trống, bàn có khách và doanh thu hôm nay; lọc theo khu vực, tìm theo tên bàn. |
| 2 | **Gọi món** | Chọn món từ thực đơn theo loại/tìm kiếm, chọn số lượng, thêm nhiều món vào order; tăng/giảm số lượng, ghi chú, xóa món; tổng tiền cập nhật tức thời. |
| 3 | **Chuyển / Gộp bàn** | Chuyển order đang mở sang bàn trống; gộp order vào bàn đang có khách; tự động trả bàn nguồn về trạng thái trống và cập nhật bàn đích. |
| 4 | **Thanh toán & in hóa đơn** | Áp dụng giảm giá %, VAT %; xác nhận thanh toán; in phiếu tạm tính / hóa đơn qua Print Preview; bàn tự trả về trống sau khi thanh toán. |
| 5 | **Quản lý thực đơn** | Thêm, sửa, xóa món; quản lý loại món, đơn giá, đơn vị tính, trạng thái đang bán / ngừng bán. |
| 6 | **Thống kê** | Lọc theo khoảng ngày (hôm nay, 7 ngày, tháng này); tổng doanh thu, số hóa đơn, số món, trung bình mỗi hóa đơn; top 10 món bán chạy; biểu đồ doanh thu theo ngày. |

---

## 4. Nghiệp vụ đã xử lý

- **Trạng thái bàn:** Khi mở bàn hoặc gọi món lần đầu, bàn chuyển `Trống → Có khách`. Khi thanh toán hoặc chuyển hết order, bàn trở về `Trống`.
- **Hóa đơn đang mở:** Mỗi bàn chỉ có tối đa một hóa đơn chưa thanh toán. Mở lại bàn sẽ tiếp tục order cũ.
- **Giá món:** Tên món và đơn giá được **chụp lại** tại thời điểm gọi món, nên sửa giá sau đó không làm thay đổi hóa đơn cũ.
- **Chuyển bàn:** Chỉ cho phép chuyển sang bàn trống.
- **Gộp bàn:** Gộp các dòng món trùng món + trùng đơn giá + trùng ghi chú; hóa đơn nguồn bị xóa sau khi gộp.
- **Giảm giá / VAT:** Giảm giá tính trên tạm tính; VAT tính trên (tạm tính − giảm giá).
  - `Tổng thanh toán = Tạm tính − Giảm giá + VAT`
- **Thống kê:** Chỉ tính các hóa đơn **đã thanh toán**, dựa trên ngày thanh toán.
- **Dữ liệu mẫu:** Lần chạy đầu tiên tự sinh 18 món, 12 bàn và 14 hóa đơn mẫu trong 7 ngày gần nhất để màn hình thống kê có dữ liệu.

---

## 5. Công nghệ sử dụng

- **C# 12 / .NET 8 – Windows Forms**
- **System.Text.Json** – lưu trữ dữ liệu local
- **GDI+ / System.Drawing** – vẽ thẻ bàn, biểu đồ cột, giao diện
- **System.Drawing.Printing** – in hóa đơn, xem trước bản in
- Không dùng thư viện bên thứ ba, không cần cơ sở dữ liệu / server

---

## 6. Giao diện

### 6.1. Sơ đồ bàn

![Sơ đồ bàn](docs/screenshots/01-so-do-ban.png)

### 6.2. Quản lý thực đơn

![Quản lý thực đơn](docs/screenshots/02-thuc-don.png)

### 6.3. Thống kê doanh thu

![Thống kê doanh thu](docs/screenshots/03-thong-ke.png)

### 6.4. Gọi món

![Gọi món](docs/screenshots/04-goi-mon.png)

### 6.5. Phiếu tạm tính

![Phiếu tạm tính](docs/screenshots/05-phieu-tam-tinh.png)

---

## 7. Cấu trúc project

```text
QuanLyQuanAn/
├── QuanLyQuanAn.sln
├── README.md
├── docs/
│   ├── BAO_CAO.md
│   ├── KICH_BAN_DEMO.md
│   └── screenshots/
├── scripts/
│   └── build-release.ps1
└── QuanLyQuanAn/
    ├── QuanLyQuanAn.csproj
    ├── Program.cs
    ├── Theme.cs
    ├── Models/
    │   ├── MonAn.cs
    │   ├── BanAn.cs
    │   ├── HoaDon.cs
    │   ├── ChiTietHoaDon.cs
    │   └── AppData.cs
    ├── Services/
    │   ├── DataService.cs
    │   └── HoaDonPrinter.cs
    ├── Forms/
    │   ├── MainForm.cs
    │   ├── GoiMonForm.cs
    │   ├── InvoiceForm.cs
    │   ├── ChonBanDialog.cs
    │   └── PromptDialog.cs
    ├── Views/
    │   ├── SoDoBanView.cs
    │   ├── ThucDonView.cs
    │   └── ThongKeView.cs
    └── Controls/
        ├── BanAnCard.cs
        ├── MonAnCard.cs
        └── BarChartPanel.cs
```

---

## 8. Cài đặt và chạy

### Yêu cầu

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (hoặc mở bằng Visual Studio 2022)

### Chạy bằng dòng lệnh

```bash
git clone https://github.com/HinhVinhPhat/QuanLyQuanAn.git
cd QuanLyQuanAn
dotnet run --project QuanLyQuanAn/QuanLyQuanAn.csproj
```

### Chạy bằng Visual Studio

1. Mở `QuanLyQuanAn.sln`.
2. Chọn project `QuanLyQuanAn`.
3. Nhấn `F5`.

### Dữ liệu lưu ở đâu?

```text
%APPDATA%\QuanLyQuanAn\data.json
```

Ví dụ: `C:\Users\<TênUser>\AppData\Roaming\QuanLyQuanAn\data.json`

- Xóa file này để ứng dụng tự sinh lại dữ liệu mẫu.
- Nếu file JSON bị lỗi, ứng dụng tự sao lưu thành `data.loi.<thời-gian>.json` và tạo lại dữ liệu mẫu.

---

## 9. Đóng gói file .exe

Chạy script:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/build-release.ps1
```

Kết quả:

```text
dist/6551071063_HinhVinhPhat_QuanLyQuanAn_v1.0.0.zip
publish/win-x64/QuanLyQuanAn.exe
```

Bản publish là **self-contained single-file** cho `win-x64`, không cần cài .NET trên máy đích.

Hoặc chạy trực tiếp:

```powershell
dotnet publish QuanLyQuanAn/QuanLyQuanAn.csproj -c Release -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true `
  -o publish/win-x64
```

> File `.zip` cần được tải lên mục **Releases** của GitHub (hoặc Google Drive) theo yêu cầu bài nộp.

---

## 10. Kiểm thử

| STT | Tình huống | Kết quả mong đợi |
|---|---|---|
| 1 | Mở bàn trống, thêm món | Bàn chuyển sang **Có khách**, order hiển thị đúng món, số lượng, thành tiền |
| 2 | Đóng form gọi món khi chưa thêm món | Hóa đơn rỗng bị xóa, bàn trở về **Trống** |
| 3 | Tăng/giảm/xóa món | Tổng tiền và số món cập nhật ngay, dữ liệu được lưu |
| 4 | Ghi chú món | Ghi chú hiển thị trên order và trên hóa đơn |
| 5 | Giảm giá 10%, VAT 8% | Tổng tiền = Tạm tính − 10% + 8% trên phần còn lại |
| 6 | Chuyển bàn sang bàn trống | Order chuyển sang bàn đích, bàn nguồn trống |
| 7 | Gộp bàn | Món được gộp, hóa đơn nguồn bị xóa, bàn nguồn trống |
| 8 | Thanh toán | Hóa đơn được ghi nhận, bàn trống, phiếu thanh toán hiển thị |
| 9 | In tạm tính / hóa đơn | Mở cửa sổ xem trước bản in |
| 10 | Thêm/sửa/xóa món | Thực đơn và màn hình gọi món cập nhật theo |
| 11 | Thống kê theo khoảng ngày | Doanh thu, số hóa đơn, top món và biểu đồ đúng dữ liệu |
| 12 | Tắt ứng dụng và mở lại | Dữ liệu bàn, order đang mở, thực đơn được giữ nguyên |

Chi tiết kịch bản kiểm thử và demo: xem [`docs/BAO_CAO.md`](docs/BAO_CAO.md) và [`docs/KICH_BAN_DEMO.md`](docs/KICH_BAN_DEMO.md).

---

## 11. Hạn chế và hướng phát triển

- Chưa có đăng nhập / phân quyền nhân viên.
- Chưa quản lý kho nguyên liệu, nhà cung cấp.
- Chưa hỗ trợ nhiều ca làm việc, nhiều quầy thu ngân.
- Chưa xuất báo cáo Excel/PDF.
- Có thể nâng cấp sang SQLite nếu dữ liệu lớn hơn.
- Có thể bổ sung in bill qua máy in nhiệt (ESC/POS).

---

## 12. Checklist nộp bài

- [x] Source code trên GitHub, có `.gitignore` chuẩn Visual Studio.
- [x] README.md mô tả đầy đủ.
- [x] Giao diện chạy được với 3–5 chức năng chính, 5 màn hình/hộp thoại.
- [x] Lưu dữ liệu bằng JSON, không mất khi tắt ứng dụng.
- [x] Commit thường xuyên với nội dung rõ ràng.
- [x] Ảnh chụp màn hình trong `docs/screenshots/`.
- [x] Script đóng gói `.exe` self-contained.
- [ ] Đổi tên repository theo quy định `6551071063_HinhVinhPhat_QuanLyQuanAn`.
- [ ] Quay video demo 3–5 phút, đăng YouTube/Google Drive.
- [ ] Tải file `.zip` lên GitHub Releases / Google Drive.
- [ ] Cập nhật link video + link release vào README.

---

## 13. Ghi chú sử dụng AI

Trong quá trình thực hiện, AI được dùng để hỗ trợ gợi ý bố cục giao diện, kiểm tra lỗi biên dịch và rà soát nghiệp vụ. Sinh viên đã đọc, chạy thử và hiểu toàn bộ mã nguồn trước khi hoàn thiện.

---

## 14. Giấy phép

Dự án phục vụ mục đích học tập – bài tập cá nhân môn Lập trình trực quan.
