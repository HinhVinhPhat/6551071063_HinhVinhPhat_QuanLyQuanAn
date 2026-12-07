# 🎬 Kịch bản video demo – Quản Lý Quán Ăn

> Thời lượng mục tiêu: **3–5 phút**. Quay màn hình toàn bộ cửa sổ ứng dụng, thu âm giọng nói.
> Chuẩn bị trước: mở ứng dụng, để dữ liệu mẫu (hoặc dữ liệu sạch), tắt thông báo hệ thống.

---

## 0. Chuẩn bị (ngoài video)

1. Chạy `QuanLyQuanAn.exe` (bản publish) hoặc `dotnet run --project QuanLyQuanAn/QuanLyQuanAn.csproj`.
2. Nếu muốn quay với dữ liệu mới: đóng app, xóa `%APPDATA%\QuanLyQuanAn\data.json`, mở lại.
3. Mở sẵn trang GitHub repo và file `README.md` để giới thiệu ở đầu video (tùy chọn).
4. Đặt cửa sổ ứng dụng ở độ phân giải ≥ 1440×900 để hiển thị đầy đủ.

---

## 1. Giới thiệu (0:00 – 0:30)

**Lời nói gợi ý:**

> "Xin chào thầy/cô, em là **Hình Vĩnh Phát**, MSSV **6551071063**, lớp **CQ.65.CNTT**.
> Bài tập cá nhân của em là đề tài **ĐT02 – Quản lý quán ăn**, xây dựng bằng **C# WinForms trên .NET 8**.
> Ứng dụng gồm các chức năng chính: sơ đồ bàn, gọi món theo bàn, chuyển/gộp bàn, in hóa đơn, quản lý thực đơn và thống kê doanh thu.
> Dữ liệu được lưu tự động vào file JSON nên không bị mất khi tắt ứng dụng."

**Thao tác:** mở ứng dụng, để màn hình **Sơ đồ bàn** hiển thị.

---

## 2. Sơ đồ bàn (0:30 – 1:10)

**Thao tác:**

1. Chỉ vào thanh bên trái: **Sơ đồ bàn / Thực đơn / Thống kê**.
2. Chỉ vào 4 thẻ thống kê: *Tổng bàn, Bàn trống, Bàn có khách, Doanh thu hôm nay*.
3. Chỉ vào các thẻ bàn: màu xanh là **Trống**, màu cam là **Có khách**.
4. Thử **lọc theo khu vực** (Khu A / Khu B / Sân vườn / Tầng 2).
5. Thử **tìm theo tên bàn** (gõ "Bàn 1").
6. Bấm **Làm mới** để tải lại dữ liệu.

**Lời nói gợi ý:**

> "Đây là màn hình sơ đồ bàn. Mỗi thẻ bàn hiển thị tên bàn, khu vực, sức chứa, trạng thái và số món/số tiền đang gọi. Em có thể lọc theo khu vực hoặc tìm nhanh theo tên bàn."

---

## 3. Gọi món (1:10 – 2:10) ⭐ trọng tâm

**Thao tác:**

1. Bấm vào một **bàn trống** (ví dụ *Bàn 5*) → mở form **Gọi món**.
2. Chọn loại món ở cột trái (Khai vị / Món chính / Tráng miệng / Đồ uống).
3. Bấm **thêm** một món (ví dụ *Phở bò*), sau đó thêm một món khác (*Trà đá*).
4. Bấm **+ / −** để tăng giảm số lượng; bấm **Ghi chú** để thêm ghi chú (ví dụ "ít hành").
5. Chỉ vào phần **Tạm tính** cập nhật tức thời.
6. Bấm **Lưu / Đóng**.
7. Quay lại sơ đồ: *Bàn 5* đã chuyển sang **Có khách**, hiển thị số món và số tiền.

**Lời nói gợi ý:**

> "Khi mở bàn, em chọn món từ thực đơn bên trái. Mỗi lần thêm món, phần tạm tính cập nhật ngay. Em có thể tăng giảm số lượng, thêm ghi chú cho từng món. Sau khi lưu, bàn tự động chuyển sang trạng thái Có khách."

---

## 4. Chuyển / gộp bàn (2:10 – 2:40)

**Thao tác:**

1. Mở lại *Bàn 5* (đang có khách).
2. Bấm **Đổi bàn** → chọn một bàn trống (ví dụ *Bàn 6*) → xác nhận chuyển.
3. Chỉ ra: *Bàn 5* trống, *Bàn 6* có khách.
4. Mở *Bàn 6*, bấm **Gộp bàn** → chọn *Bàn 7* (đang có khách) → xác nhận.
5. Chỉ ra: order được gộp, *Bàn 7* hiển thị tổng món, *Bàn 6* trở về trống.

**Lời nói gợi ý:**

> "Ứng dụng hỗ trợ chuyển order sang bàn trống, hoặc gộp order vào bàn đang có khách. Khi gộp, các món trùng nhau được cộng dồn và bàn nguồn tự trả về trống."

---

## 5. Thanh toán & in hóa đơn (2:40 – 3:30)

**Thao tác:**

1. Mở *Bàn 7* (đang có khách) → bấm **Thanh toán**.
2. Nhập **Giảm giá 10%**, **VAT 8%** → chỉ ra dòng tổng thanh toán thay đổi đúng công thức.
3. Bấm **In tạm tính** → mở cửa sổ **Print Preview** → đóng.
4. Bấm **Xác nhận thanh toán** → hiện phiếu thanh toán.
5. Đóng phiếu → quay lại sơ đồ: *Bàn 7* đã trống.
6. Mở **Thống kê** để thấy doanh thu/hóa đơn vừa tăng.

**Lời nói gợi ý:**

> "Khi thanh toán, em có thể áp dụng giảm giá và VAT. Tổng thanh toán = tạm tính − giảm giá + VAT. Em có thể xem trước và in phiếu tạm tính hoặc hóa đơn. Sau khi thanh toán, bàn tự động trả về trống và hóa đơn được ghi nhận vào thống kê."

---

## 6. Quản lý thực đơn (3:30 – 4:00)

**Thao tác:**

1. Chuyển sang tab **Thực đơn**.
2. Bấm **Thêm món** → nhập tên, loại, đơn giá, đơn vị → lưu.
3. Chọn món vừa tạo → bấm **Sửa** → đổi giá → lưu.
4. Bấm **Ngừng bán** (hoặc **Xóa**) → chỉ ra trạng thái thay đổi.
5. Quay lại **Gọi món** để thấy món mới xuất hiện / món ngừng bán bị ẩn.

**Lời nói gợi ý:**

> "Màn hình thực đơn cho phép thêm, sửa, xóa món và bật/tắt trạng thái đang bán. Thay đổi được áp dụng ngay vào màn hình gọi món."

---

## 7. Thống kê (4:00 – 4:40)

**Thao tác:**

1. Chuyển sang **Thống kê**.
2. Chọn khoảng ngày **Hôm nay** → **7 ngày** → **Tháng này**.
3. Chỉ vào 4 thẻ: *Doanh thu, Số hóa đơn, Số món bán ra, Trung bình/hóa đơn*.
4. Chỉ vào **biểu đồ doanh thu theo ngày**.
5. Chỉ vào bảng **Top 10 món bán chạy**.

**Lời nói gợi ý:**

> "Màn hình thống kê tổng hợp doanh thu theo khoảng ngày, số hóa đơn, số món bán ra, trung bình mỗi hóa đơn, kèm biểu đồ doanh thu theo ngày và top món bán chạy. Chỉ các hóa đơn đã thanh toán mới được tính."

---

## 8. Kết thúc (4:40 – 5:00)

**Thao tác:** quay lại **Sơ đồ bàn**, có thể tắt app rồi mở lại để chứng minh dữ liệu được lưu.

**Lời nói gợi ý:**

> "Dữ liệu được lưu vào file JSON trong thư mục AppData, nên khi tắt và mở lại ứng dụng, bàn, order đang mở và thực đơn vẫn được giữ nguyên.
> Source code và file .exe em đã đăng trên GitHub. Em xin cảm ơn thầy/cô đã theo dõi."

---

## Checklist trước khi xuất video

- [ ] Âm thanh rõ, không lẫn tạp âm.
- [ ] Không lộ thông tin cá nhân khác trên màn hình (thông báo, email, tab trình duyệt).
- [ ] Đã thực hiện đủ 5 chức năng chính: sơ đồ bàn, gọi món, chuyển/gộp bàn, thanh toán/in, thực đơn, thống kê.
- [ ] Video dài 3–5 phút, độ phân giải ≥ 1080p.
- [ ] Đã tải lên YouTube (unlisted/public) hoặc Google Drive (chia sẻ "Anyone with the link").
- [ ] Đã dán link video vào README và bài nộp.

---

## Mẹo quay nhanh bằng PowerPoint + OBS

1. Dùng **OBS Studio** hoặc **Xbox Game Bar (Win + G)** để quay màn hình + micro.
2. Quay từng đoạn nhỏ theo mục, nếu sai thì quay lại đoạn đó.
3. Ghép bằng Clipchamp (có sẵn trên Windows) hoặc CapCut.
4. Xuất MP4 1080p, sau đó upload YouTube dạng **Unlisted**.
