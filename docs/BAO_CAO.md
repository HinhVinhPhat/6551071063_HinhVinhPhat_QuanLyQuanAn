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
| Repo | https://github.com/HinhVinhPhat/QuanLyQuanAn |

---

## 1. Mục tiêu bài tập

Xây dựng ứng dụng desktop quản lý quán ăn với các yêu cầu:

- Tối thiểu **3–5 chức năng chính**, **2–4 màn hình/form**.
- Có **lưu trữ dữ liệu** (JSON/CSV/SQLite) – dữ liệu không mất khi tắt app.
- Thực hiện trong **3 buổi**, mỗi buổi **≥ 3 commit** có nội dung rõ ràng.
- Có README, ảnh chụp màn hình, video demo 3–5 phút, file `.exe`/installer.
- Được phép dùng AI hỗ trợ nhưng phải hiểu và giải thích được mã nguồn.

---

## 2. Phân tích nghiệp vụ

### 2.1. Thực thể chính

| Thực thể | Thuộc tính chính |
|---|---|
| **Bàn ăn** (`BanAn`) | Mã, tên bàn, khu vực, sức chứa, trạng thái (Trống / Có khách) |
| **Món ăn** (`MonAn`) | Mã, tên, loại, đơn giá, đơn vị tính, đang bán / ngừng bán |
| **Hóa đơn** (`HoaDon`) | Mã, bàn, thời gian mở, thời gian thanh toán, danh sách món, giảm giá %, VAT %, trạng thái |
| **Chi tiết hóa đơn** (`ChiTietHoaDon`) | Món, tên món (chụp lại), đơn giá (chụp lại), số lượng, ghi chú |
| **Dữ liệu gốc** (`AppData`) | Danh sách bàn, món, hóa đơn |

### 2.2. Quan hệ

```text
AppData
 ├── List<BanAn>      1 ─── n  HoaDon (mỗi bàn tối đa 1 hóa đơn đang mở)
 ├── List<MonAn>      1 ─── n  ChiTietHoaDon
 └── List<HoaDon>     1 ─── n  ChiTietHoaDon
```

### 2.3. Quy tắc nghiệp vụ

1. Bàn có 2 trạng thái: **Trống** và **Có khách**. Mở bàn / gọi món lần đầu → *Có khách*. Thanh toán hoặc chuyển hết order → *Trống*.
2. Mỗi bàn chỉ có **tối đa một hóa đơn chưa thanh toán**. Mở lại bàn sẽ tiếp tục order cũ.
3. Khi gọi món, **tên món và đơn giá được chụp lại** vào chi tiết hóa đơn → sửa giá sau đó không làm thay đổi hóa đơn cũ.
4. **Chuyển bàn:** chỉ cho phép chuyển sang bàn **Trống**.
5. **Gộp bàn:** gộp các dòng trùng *món + đơn giá + ghi chú*, xóa hóa đơn nguồn, trả bàn nguồn về *Trống*.
6. **Giảm giá / VAT:**
   ```text
   Tạm tính      = Σ (đơn giá × số lượng)
   Giảm giá      = Tạm tính × giảm giá%
   VAT           = (Tạm tính − Giảm giá) × VAT%
   Tổng thanh toán = Tạm tính − Giảm giá + VAT
   ```
7. **Thống kê:** chỉ tính hóa đơn **đã thanh toán**, dựa trên **ngày thanh toán**.

---

## 3. Kiến trúc và công nghệ

### 3.1. Kiến trúc tổng thể

```text
Program.cs
   └── MainForm (khung chính + sidebar)
          ├── SoDoBanView      (sơ đồ bàn)
          │      └── BanAnCard (thẻ bàn tự vẽ)
          ├── ThucDonView      (quản lý thực đơn)
          │      └── MonAnCard (thẻ món tự vẽ)
          └── ThongKeView      (thống kê)
                 └── BarChartPanel (biểu đồ cột tự vẽ)

Forms modal:
   GoiMonForm      – gọi món, chuyển/gộp bàn, thanh toán
   InvoiceForm     – hiển thị phiếu tạm tính / hóa đơn
   ChonBanDialog   – chọn bàn đích khi chuyển/gộp
   PromptDialog    – nhập giảm giá / VAT

Services:
   DataService     – đọc/ghi JSON, sinh dữ liệu mẫu, xử lý nghiệp vụ, thống kê
   HoaDonPrinter   – PrintDocument + PrintPreviewDialog

Models:
   MonAn, BanAn, HoaDon, ChiTietHoaDon, AppData
```

### 3.2. Công nghệ

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# 12 |
| Framework | .NET 8 – Windows Forms (`net8.0-windows`) |
| Lưu trữ | `System.Text.Json` – file `data.json` |
| Giao diện | GDI+ / `System.Drawing` (tự vẽ thẻ bàn, thẻ món, biểu đồ) |
| In ấn | `System.Drawing.Printing` (PrintDocument + PrintPreviewDialog) |
| Đóng gói | `dotnet publish` self-contained single-file `win-x64` |

### 3.3. Vị trí lưu dữ liệu

```text
%APPDATA%\QuanLyQuanAn\data.json
```

- Lần chạy đầu: tự sinh **18 món**, **12 bàn**, **14 hóa đơn mẫu** trong 7 ngày gần nhất.
- File JSON lỗi: tự sao lưu thành `data.loi.<thời-gian>.json` rồi tạo lại dữ liệu mẫu.

---

## 4. Tiến độ 3 buổi

### Buổi 1 – Khảo sát, thiết kế, dựng khung

- Đọc đề tài ĐT02, liệt kê chức năng và quy tắc nghiệp vụ.
- Thiết kế model: `MonAn`, `BanAn`, `HoaDon`, `ChiTietHoaDon`, `AppData`.
- Tạo project WinForms `net8.0-windows`, `Theme.cs` (màu sắc, font, helper bo góc).
- Viết `DataService`: lưu/đọc JSON, sinh dữ liệu mẫu.
- Dựng `MainForm` với sidebar và 3 view rỗng.

### Buổi 2 – Sơ đồ bàn, gọi món, chuyển/gộp bàn

- Vẽ `BanAnCard` hiển thị trạng thái bàn, đếm món, số tiền.
- Hoàn thiện `SoDoBanView`: thẻ thống kê, lọc khu vực, tìm kiếm.
- Xây `GoiMonForm`: chọn món theo loại, tìm kiếm, +/- số lượng, ghi chú, xóa món, tính tổng.
- Nghiệp vụ chuyển bàn, gộp bàn, mở/đóng hóa đơn.
- Form `ChonBanDialog`, `PromptDialog`.

### Buổi 3 – Thanh toán, in hóa đơn, thực đơn, thống kê, đóng gói

- Áp dụng giảm giá / VAT, xác nhận thanh toán.
- `InvoiceForm` + `HoaDonPrinter` (Print Preview).
- `ThucDonView`: thêm/sửa/xóa/ngừng bán món.
- `ThongKeView` + `BarChartPanel`: thống kê theo khoảng ngày, top món bán chạy.
- Chụp ảnh màn hình, viết README, đóng gói `.exe`, quay video demo.

> Lịch sử commit thực tế xem bằng: `git log --oneline --graph --all`. Mỗi buổi có nhiều commit độc lập, mỗi commit là một phần chức năng hoàn chỉnh và build được.

---

## 5. Kiểm thử

| STT | Tình huống | Các bước | Kết quả mong đợi | Kết quả |
|---|---|---|---|---|
| 1 | Mở bàn trống và thêm món | Bấm bàn trống → chọn món → lưu | Bàn chuyển **Có khách**, order hiển thị đúng | ✅ |
| 2 | Đóng form khi chưa thêm món | Mở bàn trống → đóng form | Hóa đơn rỗng bị xóa, bàn về **Trống** | ✅ |
| 3 | Tăng/giảm/xóa món | Trong form gọi món bấm +/−, xóa | Tổng tiền và số món cập nhật ngay | ✅ |
| 4 | Ghi chú món | Bấm Ghi chú → nhập nội dung | Ghi chú hiện trên order và hóa đơn | ✅ |
| 5 | Giảm giá + VAT | Nhập giảm 10%, VAT 8% | Tổng = Tạm tính − 10% + 8% phần còn lại | ✅ |
| 6 | Chuyển bàn | Mở bàn có khách → Đổi bàn → chọn bàn trống | Order sang bàn đích, bàn nguồn trống | ✅ |
| 7 | Chuyển sang bàn có khách | Chọn bàn đang có khách | Bị chặn / không cho chọn | ✅ |
| 8 | Gộp bàn | Mở bàn có khách → Gộp bàn → chọn bàn có khách | Món được gộp, hóa đơn nguồn xóa, bàn nguồn trống | ✅ |
| 9 | Thanh toán | Nhập giảm/VAT → Xác nhận | Hóa đơn ghi nhận, bàn trống, hiện phiếu | ✅ |
| 10 | In tạm tính / hóa đơn | Bấm In tạm tính / In hóa đơn | Mở Print Preview đúng nội dung | ✅ |
| 11 | Thêm/sửa/xóa món | Tab Thực đơn → thao tác | Thực đơn và form gọi món cập nhật | ✅ |
| 12 | Ngừng bán món | Chọn món → Ngừng bán | Món bị ẩn khỏi form gọi món | ✅ |
| 13 | Thống kê theo ngày | Chọn Hôm nay / 7 ngày / Tháng này | Số liệu, biểu đồ, top món đúng | ✅ |
| 14 | Tắt và mở lại app | Đóng app → mở lại | Bàn, order đang mở, thực đơn giữ nguyên | ✅ |
| 15 | File JSON bị lỗi | Sửa hỏng data.json → mở app | Tự backup và tạo lại dữ liệu mẫu | ✅ |

---

## 6. Hạn chế và hướng phát triển

**Hạn chế**

- Chưa có đăng nhập / phân quyền nhân viên.
- Chưa quản lý kho nguyên liệu, nhà cung cấp, ca làm việc.
- Chưa xuất báo cáo Excel/PDF.
- Chưa hỗ trợ máy in nhiệt ESC/POS.
- Dữ liệu lưu JSON phù hợp quán nhỏ; dữ liệu rất lớn nên chuyển SQLite.

**Hướng phát triển**

- Thêm đăng nhập, phân quyền (quản lý / thu ngân / phục vụ).
- Quản lý kho, định lượng nguyên liệu theo món.
- Xuất hóa đơn PDF/Excel, gửi email.
- Đồng bộ nhiều máy qua LAN hoặc API server.
- Chuyển sang SQLite/Entity Framework khi mở rộng.

---

## 7. Câu hỏi vấn đáp thường gặp

**1. Vì sao chọn WinForms mà không phải WPF/Web?**
> WinForms phù hợp bài tập desktop, dựng giao diện nhanh, chạy ổn định trên Windows, không cần server. WPF mạnh hơn về styling nhưng thời gian học và dựng giao diện lâu hơn trong phạm vi 3 buổi.

**2. Dữ liệu lưu ở đâu, định dạng gì?**
> Lưu file JSON tại `%APPDATA%\QuanLyQuanAn\data.json` bằng `System.Text.Json`. Chọn AppData vì ghi được không cần quyền admin và không bị mất khi cập nhật app.

**3. Tại sao phải "chụp lại" tên món và đơn giá vào hóa đơn?**
> Để bảo toàn lịch sử. Nếu sau này quản lý đổi giá món, hóa đơn cũ vẫn giữ đúng giá tại thời điểm bán – giống nghiệp vụ kế toán thực tế.

**4. Công thức tính tiền?**
> `Tạm tính = Σ đơn giá × số lượng`; `Giảm giá = Tạm tính × %giảm`; `VAT = (Tạm tính − Giảm giá) × %VAT`; `Tổng = Tạm tính − Giảm giá + VAT`.

**5. Chuyển bàn khác gộp bàn thế nào?**
> Chuyển bàn: dời nguyên order sang bàn trống, bàn nguồn trống. Gộp bàn: cộng dồn món vào bàn đích (gộp dòng trùng món + giá + ghi chú), xóa hóa đơn nguồn.

**6. Làm sao đảm bảo mỗi bàn chỉ có một hóa đơn mở?**
> `DataService` tìm hóa đơn chưa thanh toán theo mã bàn; nếu có thì mở tiếp, nếu không mới tạo mới. Không cho tạo trùng.

**7. Thống kê tính hóa đơn nào?**
> Chỉ hóa đơn **đã thanh toán**, nhóm theo **ngày thanh toán** trong khoảng ngày đã chọn.

**8. Tại sao dùng GDI+ để vẽ thẻ bàn/biểu đồ thay vì control có sẵn?**
> Để giao diện đẹp, bo góc, đổi màu theo trạng thái và vẽ biểu đồ cột gọn nhẹ, không cần thư viện chart bên thứ ba.

**9. In hóa đơn thực hiện thế nào?**
> Dùng `PrintDocument` vẽ nội dung phiếu, mở `PrintPreviewDialog`. Cùng một hàm vẽ dùng cho cả xem trước và in thật.

**10. Phần nào dùng AI hỗ trợ?**
> AI gợi ý bố cục, rà soát lỗi biên dịch và kiểm tra công thức nghiệp vụ. Sinh viên đã đọc, chạy thử, sửa và hiểu toàn bộ mã nguồn trước khi nộp.

**11. Nếu file JSON bị hỏng thì sao?**
> `DataService` bắt exception khi đọc, đổi tên file lỗi thành `data.loi.<thời-gian>.json`, rồi sinh lại dữ liệu mẫu để app vẫn chạy.

**12. Làm sao chạy app trên máy chưa cài .NET 8?**
> Dùng bản publish **self-contained single-file** `win-x64`: chỉ cần chạy `QuanLyQuanAn.exe`, không cần cài .NET.

---

## 8. Kết luận

Ứng dụng đã hoàn thành đầy đủ 5 nhóm chức năng chính của đề tài ĐT02: **sơ đồ bàn, gọi món, chuyển/gộp bàn, thanh toán & in hóa đơn, quản lý thực đơn, thống kê doanh thu**. Dữ liệu được lưu bền vững bằng JSON. Giao diện trực quan, có ảnh chụp màn hình, README, script đóng gói `.exe` và kịch bản video demo.

Qua bài tập, em đã rèn luyện được: phân tích nghiệp vụ, thiết kế model, lập trình WinForms, xử lý sự kiện, vẽ GDI+, in ấn, lưu trữ JSON và quy trình đóng gói phát hành phần mềm.
