using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

/// <summary>Một dòng món cần lưu cho hóa đơn đang mở.</summary>
public sealed record ChiTietMoi(
    int MonAnId, string TenMon, decimal DonGia, int SoLuong, string GhiChu = "",
    string TrangThai = "ChoCheBien", int? KhuyenMaiId = null, string ComboChiTiet = "");

/// <summary>Một dòng món đang chờ/sẵn sàng phục vụ ở màn hình bếp.</summary>
public sealed record MonBep(
    int ChiTietId, int BanId, string TenBan, string TenMon, int SoLuong,
    string GhiChu, string TrangThai, DateTime ThoiGianMo, string ComboChiTiet = "");

/// <summary>Khuyến mãi theo món đang áp dụng cho một món trong thực đơn.</summary>
public sealed record KmMonAn(
    int KhuyenMaiId, string TenKhuyenMai, string LoaiGiam, decimal GiaTri,
    decimal GiaGoc, decimal GiaSauGiam)
{
    public string Nhan =>
        LoaiGiam == "PhanTram"
            ? $"Giảm {GiaTri:0.##}%"
            : $"Giảm {GiaTri:N0}đ";

    public string NhanNgan =>
        LoaiGiam == "PhanTram"
            ? $"-{GiaTri:0.##}%"
            : $"-{GiaTri:N0}đ";
}

/// <summary>Một món thành phần của combo.</summary>
public sealed record ComboMon(int MonAnId, string TenMon, int SoLuong, decimal DonGia);

/// <summary>Một combo đang áp dụng, sẵn sàng gọi ở màn hình đặt món.</summary>
public sealed record ComboDangDung(
    int KhuyenMaiId, string Ten, string MoTa, decimal GiaCombo, decimal TongGiaMonAn,
    IReadOnlyList<ComboMon> MonAns)
{
    public decimal TietKiem => Math.Max(0, TongGiaMonAn - GiaCombo);

    public string ChiTietMon =>
        string.Join(", ", MonAns.Select(m => $"{m.TenMon} x{m.SoLuong}"));
}

/// <summary>Thông tin một bàn kèm hóa đơn đang mở (nếu có).</summary>
public sealed record BanSoDo(BanAn Ban, int SoMon, decimal TongTien)
{
    public int BanId => Ban.Id;
    public string TenBan => Ban.Ten;
    public string KhuVuc => Ban.KhuVuc;
    public int SoCho => Ban.SoCho;
    public bool CoKhach => Ban.TrangThai == "CoKhach";
}

/// <summary>Một món trong bảng xếp hạng bán chạy.</summary>
public sealed record MonBanChay(string TenMon, int SoLuong, decimal DoanhThu);

/// <summary>Doanh thu một ngày dùng để vẽ biểu đồ.</summary>
public sealed record DoanhThuNgay(DateTime Ngay, decimal DoanhThu);

/// <summary>Toàn bộ số liệu của màn hình thống kê.</summary>
public sealed record ThongKe(
    decimal DoanhThu,
    int SoHoaDon,
    int SoMon,
    decimal TrungBinhHoaDon,
    List<DoanhThuNgay> TheoNgay,
    List<MonBanChay> TopMon);

/// <summary>
/// Truy vấn và cập nhật dữ liệu quán ăn trên SQLite.
/// Mỗi phương thức mở một DbContext ngắn hạn để tránh giữ kết nối lâu.
/// </summary>
public class DataService
{
    private static bool _daKhoiTao;

    /// <summary>
    /// Tạo file cơ sở dữ liệu SQLite và dữ liệu mẫu trong lần chạy đầu tiên.
    /// Những lần sau chỉ kiểm tra kết nối, không ghi đè dữ liệu người dùng đã nhập.
    /// </summary>
    public static void KhoiTaoDuLieu()
    {
        if (_daKhoiTao) return;

        try
        {
            using var db = new QuanLyQuanAnContext();
            db.Database.EnsureCreated();
            BoSungCotTrangThai(db);
            TaoDuLieuMau(db);
            _daKhoiTao = true;
        }
        catch
        {
            // Không tạo được file database (ví dụ thư mục chỉ đọc):
            // các màn hình sẽ dùng dữ liệu mẫu/ngoại tuyến.
        }
    }

    /// <summary>
    /// EnsureCreated không sửa bảng đã có, nên database của bản cũ cần thêm cột TrangThai.
    /// </summary>
    private static void BoSungCotTrangThai(QuanLyQuanAnContext db)
    {
        var soCot = db.Database
            .SqlQueryRaw<int>(
                "SELECT COUNT(*) AS Value FROM pragma_table_info('TaiKhoan') WHERE name = 'TrangThai'")
            .AsEnumerable()
            .Single();

        if (soCot == 0)
            db.Database.ExecuteSqlRaw(
                "ALTER TABLE TaiKhoan ADD COLUMN TrangThai TEXT NOT NULL DEFAULT 'HoatDong'");
    }

    /// <summary>Chèn dữ liệu mẫu cho từng bảng nếu bảng còn trống.</summary>
    private static void TaoDuLieuMau(QuanLyQuanAnContext db)
    {
        if (!db.TaiKhoans.Any())
        {
            const string matKhauMacDinh =
                "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92"; // 123456
            db.TaiKhoans.AddRange(
                new TaiKhoan
                {
                    HoTen = "Quản lý quán",
                    TenDangNhap = "admin",
                    MatKhauHash = matKhauMacDinh,
                    VaiTro = "Quản lý",
                    NgayTao = DateTime.Now
                },
                new TaiKhoan
                {
                    HoTen = "Nhân viên quán",
                    TenDangNhap = "nhanvien",
                    MatKhauHash = matKhauMacDinh,
                    VaiTro = "Nhân viên",
                    NgayTao = DateTime.Now
                });
            db.SaveChanges();
        }

        if (!db.BanAns.Any())
        {
            db.BanAns.AddRange(
                new BanAn { Ten = "Bàn 01", KhuVuc = "Tầng trệt", SoCho = 4, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 02", KhuVuc = "Tầng trệt", SoCho = 4, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 03", KhuVuc = "Tầng trệt", SoCho = 4, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 04", KhuVuc = "Tầng trệt", SoCho = 2, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 05", KhuVuc = "Tầng 1", SoCho = 4, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 06", KhuVuc = "Tầng 1", SoCho = 4, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 07", KhuVuc = "Tầng 1", SoCho = 6, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 08", KhuVuc = "Tầng 1", SoCho = 6, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 09", KhuVuc = "Sân vườn", SoCho = 6, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 10", KhuVuc = "Sân vườn", SoCho = 6, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 11", KhuVuc = "Phòng VIP", SoCho = 8, TrangThai = "Trong" },
                new BanAn { Ten = "Bàn 12", KhuVuc = "Phòng VIP", SoCho = 10, TrangThai = "Trong" });
            db.SaveChanges();
        }

        if (!db.MonAns.Any())
        {
            db.MonAns.AddRange(
                new MonAn { Ten = "Chả giò chiên", Loai = "Khai vị", DonGia = 45000, DonVi = "Phần", DangBan = true },
                new MonAn { Ten = "Gỏi cuốn tôm thịt", Loai = "Khai vị", DonGia = 40000, DonVi = "Phần", DangBan = true },
                new MonAn { Ten = "Bánh xèo miền Tây", Loai = "Khai vị", DonGia = 55000, DonVi = "Cái", DangBan = true },
                new MonAn { Ten = "Cơm tấm sườn bì", Loai = "Món chính", DonGia = 65000, DonVi = "Phần", DangBan = true },
                new MonAn { Ten = "Cơm gà xối mỡ", Loai = "Món chính", DonGia = 55000, DonVi = "Phần", DangBan = true },
                new MonAn { Ten = "Mì xào hải sản", Loai = "Món chính", DonGia = 65000, DonVi = "Phần", DangBan = true },
                new MonAn { Ten = "Lẩu Thái hải sản", Loai = "Món chính", DonGia = 189000, DonVi = "Nồi", DangBan = true },
                new MonAn { Ten = "Phở bò tái nạm", Loai = "Món nước", DonGia = 55000, DonVi = "Tô", DangBan = true },
                new MonAn { Ten = "Bún bò Huế", Loai = "Món nước", DonGia = 50000, DonVi = "Tô", DangBan = true },
                new MonAn { Ten = "Hủ tiếu Nam Vang", Loai = "Món nước", DonGia = 50000, DonVi = "Tô", DangBan = true },
                new MonAn { Ten = "Bún chả Hà Nội", Loai = "Món nước", DonGia = 50000, DonVi = "Phần", DangBan = true },
                new MonAn { Ten = "Trà đá", Loai = "Đồ uống", DonGia = 5000, DonVi = "Ly", DangBan = true },
                new MonAn { Ten = "Trà chanh sả", Loai = "Đồ uống", DonGia = 20000, DonVi = "Ly", DangBan = true },
                new MonAn { Ten = "Cà phê sữa đá", Loai = "Đồ uống", DonGia = 25000, DonVi = "Ly", DangBan = true },
                new MonAn { Ten = "Nước ngọt lon", Loai = "Đồ uống", DonGia = 15000, DonVi = "Lon", DangBan = true },
                new MonAn { Ten = "Bia Sài Gòn", Loai = "Đồ uống", DonGia = 20000, DonVi = "Chai", DangBan = true },
                new MonAn { Ten = "Chè ba màu", Loai = "Tráng miệng", DonGia = 25000, DonVi = "Ly", DangBan = true },
                new MonAn { Ten = "Bánh flan caramel", Loai = "Tráng miệng", DonGia = 20000, DonVi = "Cái", DangBan = true });
            db.SaveChanges();
        }

        if (!db.KhuyenMais.Any())
        {
            var homNay = DateTime.Today;
            db.KhuyenMais.AddRange(
                new KhuyenMai
                {
                    Ten = "Giảm 10% hóa đơn",
                    MoTa = "Áp dụng cho mọi hóa đơn trong thời gian khuyến mãi.",
                    LoaiGiam = "PhanTram",
                    GiaTri = 10,
                    NgayBatDau = homNay.AddDays(-30),
                    NgayKetThuc = homNay.AddDays(365),
                    DangHoatDong = true,
                    SoNguoiToiThieu = 0,
                    LoaiApDung = "HoaDon"
                },
                new KhuyenMai
                {
                    Ten = "Giảm 20.000đ cho bàn đông",
                    MoTa = "Giảm trực tiếp 20.000đ cho bàn từ 4 người.",
                    LoaiGiam = "SoTien",
                    GiaTri = 20000,
                    NgayBatDau = homNay.AddDays(-30),
                    NgayKetThuc = homNay.AddDays(365),
                    DangHoatDong = true,
                    SoNguoiToiThieu = 4,
                    LoaiApDung = "HoaDon"
                });
            db.SaveChanges();
        }

        if (!db.TuyChonGhiChus.Any())
        {
            var ghiChu = new[]
            {
                "Không ớt", "Ít ớt", "Không hành", "Không đá", "Ít đá",
                "Nhiều đá", "Không đường", "Ít đường", "Không bột ngọt", "Mang về"
            };
            for (var i = 0; i < ghiChu.Length; i++)
                db.TuyChonGhiChus.Add(new TuyChonGhiChu
                {
                    Ten = ghiChu[i],
                    ThuTu = i + 1,
                    DangDung = true
                });
            db.SaveChanges();
        }

        if (!db.CauHinhThanhToans.Any())
        {
            db.CauHinhThanhToans.Add(new CauHinhThanhToan
            {
                TenNganHang = "Vietcombank",
                MaNganHang = "970436",
                SoTaiKhoan = "",
                ChuTaiKhoan = ""
            });
            db.SaveChanges();
        }

        if (!db.HoaDons.Any())
            TaoHoaDonMau(db);
    }

    /// <summary>14 hóa đơn đã thanh toán trong 7 ngày gần nhất để màn hình thống kê có số liệu.</summary>
    private static void TaoHoaDonMau(QuanLyQuanAnContext db)
    {
        var bans = db.BanAns.OrderBy(b => b.Id).ToList();
        var monAns = db.MonAns.OrderBy(m => m.Id).ToList();
        if (bans.Count == 0 || monAns.Count == 0) return;

        var homNay = DateTime.Today;

        // (Bàn, số ngày trước, giờ, phút, giảm giá %, VAT %)
        var hoaDonMau = new (int BanId, int DaysAgo, int Gio, int Phut, decimal GiamGia, decimal Vat)[]
        {
            (2, 0, 12, 15, 0, 8), (5, 0, 13, 30, 0, 8), (9, 0, 14, 45, 10, 8),
            (1, 1, 15, 0, 0, 8), (7, 1, 16, 15, 5, 8),
            (11, 2, 17, 30, 15, 10), (3, 2, 18, 45, 0, 8),
            (6, 3, 11, 0, 0, 8), (10, 3, 12, 15, 5, 8),
            (8, 4, 13, 30, 0, 8),
            (4, 5, 14, 45, 0, 8), (5, 5, 15, 0, 0, 8),
            (12, 6, 16, 15, 10, 10), (1, 6, 17, 30, 0, 8)
        };

        // (Hóa đơn thứ, mã món, số lượng)
        var chiTietMau = new (int HoaDon, int MonAnId, int SoLuong)[]
        {
            (1, 4, 2), (1, 12, 2),
            (2, 8, 1), (2, 14, 1),
            (3, 7, 1), (3, 16, 4), (3, 1, 2),
            (4, 5, 2), (4, 13, 2),
            (5, 9, 3), (5, 17, 3),
            (6, 7, 2), (6, 16, 6), (6, 2, 2),
            (7, 6, 2), (7, 15, 2),
            (8, 3, 2), (8, 12, 2),
            (9, 10, 4), (9, 14, 4),
            (10, 4, 3), (10, 16, 3), (10, 18, 3),
            (11, 11, 2), (11, 13, 2),
            (12, 8, 2), (12, 1, 1),
            (13, 7, 1), (13, 16, 8), (13, 17, 4),
            (14, 5, 2), (14, 15, 2)
        };

        var hoaDons = new List<HoaDon>();
        foreach (var mau in hoaDonMau)
        {
            var ban = bans.FirstOrDefault(b => b.Id == mau.BanId);
            if (ban == null) continue;

            var thanhToan = homNay.AddDays(-mau.DaysAgo)
                .AddHours(mau.Gio).AddMinutes(mau.Phut);
            hoaDons.Add(new HoaDon
            {
                BanId = ban.Id,
                TenBan = ban.Ten,
                ThoiGianMo = thanhToan.AddMinutes(-45),
                ThoiGianThanhToan = thanhToan,
                GiamGiaPhanTram = mau.GiamGia,
                VatphanTram = mau.Vat,
                DaThanhToan = true,
                GhiChu = "",
                SoNguoi = 2,
                TienKhuyenMai = 0,
                PhuongThucThanhToan = "Tiền mặt"
            });
        }

        db.HoaDons.AddRange(hoaDons);
        db.SaveChanges();

        foreach (var ct in chiTietMau)
        {
            if (ct.HoaDon < 1 || ct.HoaDon > hoaDons.Count) continue;

            var mon = monAns.FirstOrDefault(m => m.Id == ct.MonAnId);
            if (mon == null) continue;

            db.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                HoaDonId = hoaDons[ct.HoaDon - 1].Id,
                MonAnId = mon.Id,
                TenMon = mon.Ten,
                DonGia = mon.DonGia,
                SoLuong = ct.SoLuong,
                GhiChu = "",
                TrangThaiMon = "DaPhucVu",
                ComboChiTiet = ""
            });
        }

        db.SaveChanges();
    }

    /// <summary>Kiểm tra nhanh xem có kết nối được cơ sở dữ liệu hay không.</summary>
    public static bool CoKetNoi()
    {
        try
        {
            KhoiTaoDuLieu();

            using var db = new QuanLyQuanAnContext();
            return db.Database.CanConnect();
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Chuẩn hóa trạng thái món về 3 giá trị cố định.</summary>
    public static string ChuanHoaTrangThai(string? trangThai)
    {
        return trangThai switch
        {
            "SanSang" => "SanSang",
            "DaPhucVu" => "DaPhucVu",
            _ => "ChoCheBien"
        };
    }

    /// <summary>Gộp trạng thái khi hai dòng trùng món: ưu tiên trạng thái chưa xong.</summary>
    private static string GopTrangThai(string? a, string? b)
    {
        var x = ChuanHoaTrangThai(a);
        var y = ChuanHoaTrangThai(b);

        if (x == "ChoCheBien" || y == "ChoCheBien") return "ChoCheBien";
        if (x == "SanSang" || y == "SanSang") return "SanSang";
        return "DaPhucVu";
    }

    /// <summary>
    /// Tính tổng tiền sau giảm giá, khuyến mãi và VAT (làm tròn đồng).
    /// Thứ tự: tạm tính → giảm giá % → trừ khuyến mãi → cộng VAT.
    /// </summary>
    public static decimal TinhTong(IEnumerable<ChiTietHoaDon> chiTiet,
        decimal giamGiaPhanTram, decimal vatPhanTram, decimal tienKhuyenMai = 0)
    {
        var tamTinh = chiTiet.Sum(x => x.DonGia * x.SoLuong);
        var sauGiam = tamTinh * (1 - giamGiaPhanTram / 100m) - tienKhuyenMai;
        if (sauGiam < 0) sauGiam = 0;

        var tong = sauGiam * (1 + vatPhanTram / 100m);
        return Math.Round(tong, 0, MidpointRounding.AwayFromZero);
    }

    // ------------------------------------------------------------------
    // BÀN ĂN
    // ------------------------------------------------------------------

    /// <summary>Lấy sơ đồ bàn kèm số món và tổng tiền của hóa đơn đang mở.</summary>
    public List<BanSoDo> LaySoDoBan()
    {
        using var db = new QuanLyQuanAnContext();

        var bans = db.BanAns.AsNoTracking()
            .Where(b => !b.DaXoa)
            .OrderBy(b => b.Id)
            .ToList();

        var hoaDonMo = db.HoaDons.AsNoTracking()
            .Include(h => h.ChiTietHoaDons)
            .Where(h => !h.DaThanhToan)
            .ToList();

        return bans.Select(ban =>
        {
            var hoaDon = hoaDonMo.FirstOrDefault(h => h.BanId == ban.Id);
            var soMon = hoaDon?.ChiTietHoaDons.Sum(c => c.SoLuong) ?? 0;
            var tongTien = hoaDon == null
                ? 0
                : TinhTong(hoaDon.ChiTietHoaDons, hoaDon.GiamGiaPhanTram,
                    hoaDon.VatphanTram, hoaDon.TienKhuyenMai);

            return new BanSoDo(ban, soMon, tongTien);
        }).ToList();
    }

    public List<string> LayKhuVuc()
    {
        using var db = new QuanLyQuanAnContext();

        return db.BanAns
            .AsNoTracking()
            .Where(b => !b.DaXoa)
            .Select(b => b.KhuVuc)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }

    public (bool Ok, string Loi) ThemBan(string ten, string khuVuc, int soCho)
    {
        ten = ten.Trim();
        khuVuc = khuVuc.Trim();

        if (ten.Length == 0) return (false, "Tên bàn không được để trống.");
        if (khuVuc.Length == 0) return (false, "Khu vực không được để trống.");
        if (soCho <= 0) return (false, "Số chỗ phải lớn hơn 0.");

        try
        {
            using var db = new QuanLyQuanAnContext();

            if (db.BanAns.Any(b => !b.DaXoa && b.Ten == ten))
                return (false, "Tên bàn đã tồn tại.");

            db.BanAns.Add(new BanAn
            {
                Ten = ten,
                KhuVuc = khuVuc,
                SoCho = soCho,
                TrangThai = "Trong"
            });

            db.SaveChanges();
            return (true, "Đã thêm bàn.");
        }
        catch (Exception ex)
        {
            return (false, "Không thêm được bàn.\n" + ex.Message);
        }
    }

    public (bool Ok, string Loi) SuaBan(int banId, string ten, string khuVuc, int soCho)
    {
        ten = ten.Trim();
        khuVuc = khuVuc.Trim();

        if (ten.Length == 0) return (false, "Tên bàn không được để trống.");
        if (khuVuc.Length == 0) return (false, "Khu vực không được để trống.");
        if (soCho <= 0) return (false, "Số chỗ phải lớn hơn 0.");

        try
        {
            using var db = new QuanLyQuanAnContext();

            var ban = db.BanAns.FirstOrDefault(b => b.Id == banId && !b.DaXoa);
            if (ban == null) return (false, "Không tìm thấy bàn.");

            if (db.BanAns.Any(b => b.Id != banId && !b.DaXoa && b.Ten == ten))
                return (false, "Tên bàn đã tồn tại.");

            ban.Ten = ten;
            ban.KhuVuc = khuVuc;
            ban.SoCho = soCho;

            // Cập nhật tên bàn trên hóa đơn đang mở để phiếu in luôn đúng.
            var hoaDonMo = db.HoaDons.FirstOrDefault(h => h.BanId == banId && !h.DaThanhToan);
            if (hoaDonMo != null) hoaDonMo.TenBan = ten;

            db.SaveChanges();
            return (true, "Đã cập nhật bàn.");
        }
        catch (Exception ex)
        {
            return (false, "Không cập nhật được bàn.\n" + ex.Message);
        }
    }

    public (bool Ok, string Loi) XoaBan(int banId)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var ban = db.BanAns.FirstOrDefault(b => b.Id == banId && !b.DaXoa);
            if (ban == null) return (false, "Không tìm thấy bàn.");

            if (db.HoaDons.Any(h => h.BanId == banId && !h.DaThanhToan))
                return (false,
                    "Bàn đang có hóa đơn chưa thanh toán nên không thể xóa.\n" +
                    "Hãy thanh toán hoặc xóa hết món của bàn trước.");

            if (db.HoaDons.Any(h => h.BanId == banId))
            {
                // Bàn đã có hóa đơn cũ: xóa mềm để giữ lịch sử hóa đơn.
                ban.DaXoa = true;
                ban.TrangThai = "Trong";
                db.SaveChanges();
                return (true,
                    "Đã xóa bàn khỏi sơ đồ. Hóa đơn cũ của bàn vẫn được giữ để tra cứu.");
            }

            db.BanAns.Remove(ban);
            db.SaveChanges();
            return (true, "Đã xóa bàn.");
        }
        catch (Exception ex)
        {
            return (false, "Không xóa được bàn.\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // MÓN ĂN
    // ------------------------------------------------------------------

    public List<MonAn> LayThucDon(bool chiMonDangBan = false)
    {
        using var db = new QuanLyQuanAnContext();

        var query = db.MonAns.AsNoTracking().AsQueryable();

        if (chiMonDangBan)
            query = query.Where(m => m.DangBan);

        return query
            .OrderBy(m => m.Id)
            .ToList();
    }

    /// <summary>Thêm món mới (Id = 0) hoặc cập nhật món đã có.</summary>
    public (bool Ok, string Loi) LuuMon(MonAn mon)
    {
        var ten = (mon.Ten ?? "").Trim();
        var loai = (mon.Loai ?? "").Trim();
        var donVi = (mon.DonVi ?? "").Trim();

        if (ten.Length == 0) return (false, "Tên món không được để trống.");
        if (loai.Length == 0) return (false, "Loại món không được để trống.");
        if (donVi.Length == 0) return (false, "Đơn vị tính không được để trống.");
        if (mon.DonGia < 0) return (false, "Đơn giá không được âm.");

        try
        {
            using var db = new QuanLyQuanAnContext();

            MonAn? muc;

            if (mon.Id == 0)
            {
                muc = new MonAn();
                db.MonAns.Add(muc);
            }
            else
            {
                muc = db.MonAns.FirstOrDefault(m => m.Id == mon.Id);
                if (muc == null) return (false, "Không tìm thấy món cần sửa.");
            }

            muc.Ten = ten;
            muc.Loai = loai;
            muc.DonGia = mon.DonGia;
            muc.DonVi = donVi;
            muc.DangBan = mon.DangBan;

            db.SaveChanges();
            return (true, mon.Id == 0 ? "Đã thêm món." : "Đã cập nhật món.");
        }
        catch (Exception ex)
        {
            return (false, "Không lưu được món.\n" + ex.Message);
        }
    }

    public (bool Ok, string Loi) XoaMon(int monId)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var mon = db.MonAns.FirstOrDefault(m => m.Id == monId);
            if (mon == null) return (false, "Không tìm thấy món.");

            if (db.KhuyenMaiMonAns.Any(c => c.MonAnId == monId))
                return (false,
                    "Món đang được dùng trong khuyến mãi hoặc combo nên không thể xóa.\n" +
                    "Hãy bỏ món khỏi khuyến mãi trước.");

            // ChiTietHoaDon không có khóa ngoại tới MonAn nên xóa món
            // không ảnh hưởng hóa đơn cũ.
            db.MonAns.Remove(mon);
            db.SaveChanges();
            return (true, "Đã xóa món.");
        }
        catch (Exception ex)
        {
            return (false, "Không xóa được món.\n" + ex.Message);
        }
    }

    public (bool Ok, string Loi) DoiTrangThaiMon(int monId, bool dangBan)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var mon = db.MonAns.FirstOrDefault(m => m.Id == monId);
            if (mon == null) return (false, "Không tìm thấy món.");

            mon.DangBan = dangBan;
            db.SaveChanges();

            return (true, dangBan ? "Món đã được mở bán." : "Món đã ngừng bán.");
        }
        catch (Exception ex)
        {
            return (false, "Không đổi được trạng thái món.\n" + ex.Message);
        }
    }

    /// <summary>Doanh thu (chưa trừ giảm giá/VAT) của từng món trong các hóa đơn đã thanh toán.</summary>
    public Dictionary<int, decimal> LayDoanhThuTheoMon()
    {
        using var db = new QuanLyQuanAnContext();

        return db.ChiTietHoaDons
            .AsNoTracking()
            .Where(c => c.HoaDon.DaThanhToan)
            .GroupBy(c => c.MonAnId)
            .Select(g => new
            {
                MonAnId = g.Key,
                DoanhThu = g.Sum(x => x.DonGia * x.SoLuong)
            })
            .ToDictionary(x => x.MonAnId, x => x.DoanhThu);
    }

    // ------------------------------------------------------------------
    // HÓA ĐƠN / ORDER
    // ------------------------------------------------------------------

    public HoaDon? LayHoaDonDangMo(int banId)
    {
        using var db = new QuanLyQuanAnContext();

        return db.HoaDons
            .AsNoTracking()
            .Include(h => h.ChiTietHoaDons)
            .FirstOrDefault(h => h.BanId == banId && !h.DaThanhToan);
    }

    /// <summary>
    /// Đồng bộ toàn bộ order của bàn xuống hóa đơn đang mở.
    /// Nếu danh sách rỗng thì xóa hóa đơn nháp và trả bàn về trạng thái trống.
    /// </summary>
    public (bool Ok, string Loi) LuuOrder(int banId, decimal giamGia,
        decimal vat, IReadOnlyList<ChiTietMoi> chiTiet, int soNguoi = 1)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var ban = db.BanAns.FirstOrDefault(b => b.Id == banId && !b.DaXoa);
            if (ban == null) return (false, "Không tìm thấy bàn.");

            var hoaDon = db.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefault(h => h.BanId == banId && !h.DaThanhToan);

            // Không còn món nào -> xóa hóa đơn nháp, bàn trống.
            if (chiTiet.Count == 0)
            {
                if (hoaDon != null)
                {
                    db.ChiTietHoaDons.RemoveRange(hoaDon.ChiTietHoaDons);
                    db.HoaDons.Remove(hoaDon);
                }

                ban.TrangThai = "Trong";
                db.SaveChanges();
                return (true, "");
            }

            if (hoaDon == null)
            {
                hoaDon = new HoaDon
                {
                    BanId = banId,
                    TenBan = ban.Ten,
                    ThoiGianMo = DateTime.Now,
                    DaThanhToan = false,
                    GhiChu = "",
                    SoNguoi = Math.Max(1, soNguoi)
                };
                db.HoaDons.Add(hoaDon);
            }

            hoaDon.GiamGiaPhanTram = giamGia;
            hoaDon.VatphanTram = vat;
            hoaDon.SoNguoi = Math.Max(1, soNguoi);

            // Giữ tiến độ bếp: nếu dòng món đã được đánh dấu sẵn sàng/đã phục vụ
            // thì không reset về "chờ chế biến" khi lưu lại order.
            var trangThaiCu = hoaDon.ChiTietHoaDons
                .GroupBy(c => (c.MonAnId, c.GhiChu ?? "", c.KhuyenMaiId, c.ComboChiTiet ?? ""))
                .ToDictionary(g => g.Key, g => g.First().TrangThaiMon);

            if (hoaDon.Id != 0)
                db.ChiTietHoaDons.RemoveRange(hoaDon.ChiTietHoaDons);

            hoaDon.ChiTietHoaDons.Clear();

            foreach (var ct in chiTiet)
            {
                var trangThai = ChuanHoaTrangThai(ct.TrangThai);
                if (trangThai == "ChoCheBien" &&
                    trangThaiCu.TryGetValue(
                        (ct.MonAnId, ct.GhiChu ?? "", ct.KhuyenMaiId, ct.ComboChiTiet ?? ""),
                        out var cu) &&
                    cu != "ChoCheBien")
                {
                    trangThai = cu;
                }

                hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MonAnId = ct.MonAnId,
                    TenMon = ct.TenMon,
                    DonGia = ct.DonGia,
                    SoLuong = ct.SoLuong,
                    GhiChu = ct.GhiChu ?? "",
                    TrangThaiMon = trangThai,
                    KhuyenMaiId = ct.KhuyenMaiId,
                    ComboChiTiet = string.IsNullOrWhiteSpace(ct.ComboChiTiet) ? null : ct.ComboChiTiet
                });
            }

            ban.TrangThai = "CoKhach";
            db.SaveChanges();

            return (true, "");
        }
        catch (Exception ex)
        {
            return (false, "Không lưu được order.\n" + ex.Message);
        }
    }

    /// <summary>Chuyển hóa đơn đang mở sang bàn trống khác.</summary>
    public (bool Ok, string Loi) ChuyenBan(int tuBanId, int denBanId)
    {
        if (tuBanId == denBanId) return (false, "Bàn nguồn và bàn đích phải khác nhau.");

        try
        {
            using var db = new QuanLyQuanAnContext();

            var nguon = db.BanAns.FirstOrDefault(b => b.Id == tuBanId && !b.DaXoa);
            var dich = db.BanAns.FirstOrDefault(b => b.Id == denBanId && !b.DaXoa);
            if (nguon == null || dich == null) return (false, "Không tìm thấy bàn.");

            var hoaDon = db.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefault(h => h.BanId == tuBanId && !h.DaThanhToan);

            if (hoaDon == null) return (false, "Bàn nguồn chưa có order.");

            var dichDangMo = db.HoaDons.Any(h => h.BanId == denBanId && !h.DaThanhToan);
            if (dichDangMo) return (false, "Bàn đích đang có khách, hãy dùng chức năng gộp bàn.");

            hoaDon.BanId = denBanId;
            hoaDon.TenBan = dich.Ten;

            nguon.TrangThai = "Trong";
            dich.TrangThai = "CoKhach";

            db.SaveChanges();
            return (true, $"Đã chuyển order sang {dich.Ten}.");
        }
        catch (Exception ex)
        {
            return (false, "Không chuyển được bàn.\n" + ex.Message);
        }
    }

    /// <summary>Gộp order của bàn nguồn vào bàn đích.</summary>
    public (bool Ok, string Loi) GopBan(int tuBanId, int denBanId)
    {
        if (tuBanId == denBanId) return (false, "Bàn nguồn và bàn đích phải khác nhau.");

        try
        {
            using var db = new QuanLyQuanAnContext();

            var nguon = db.BanAns.FirstOrDefault(b => b.Id == tuBanId && !b.DaXoa);
            var dich = db.BanAns.FirstOrDefault(b => b.Id == denBanId && !b.DaXoa);
            if (nguon == null || dich == null) return (false, "Không tìm thấy bàn.");

            var hoaDonNguon = db.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefault(h => h.BanId == tuBanId && !h.DaThanhToan);

            if (hoaDonNguon == null) return (false, "Bàn nguồn chưa có order.");

            var hoaDonDich = db.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefault(h => h.BanId == denBanId && !h.DaThanhToan);

            if (hoaDonDich == null)
            {
                // Bàn đích trống: gộp chính là chuyển bàn.
                hoaDonNguon.BanId = denBanId;
                hoaDonNguon.TenBan = dich.Ten;
            }
            else
            {
                foreach (var ct in hoaDonNguon.ChiTietHoaDons.ToList())
                {
                    var trung = hoaDonDich.ChiTietHoaDons.FirstOrDefault(
                        x => x.MonAnId == ct.MonAnId &&
                             x.DonGia == ct.DonGia &&
                             x.KhuyenMaiId == ct.KhuyenMaiId &&
                             (x.ComboChiTiet ?? "") == (ct.ComboChiTiet ?? ""));

                    if (trung != null)
                    {
                        trung.SoLuong += ct.SoLuong;
                        trung.TrangThaiMon = GopTrangThai(trung.TrangThaiMon, ct.TrangThaiMon);
                    }
                    else
                    {
                        hoaDonDich.ChiTietHoaDons.Add(new ChiTietHoaDon
                        {
                            MonAnId = ct.MonAnId,
                            TenMon = ct.TenMon,
                            DonGia = ct.DonGia,
                            SoLuong = ct.SoLuong,
                            GhiChu = ct.GhiChu,
                            TrangThaiMon = ChuanHoaTrangThai(ct.TrangThaiMon),
                            KhuyenMaiId = ct.KhuyenMaiId,
                            ComboChiTiet = ct.ComboChiTiet
                        });
                    }
                }

                hoaDonDich.SoNguoi = Math.Max(1, hoaDonDich.SoNguoi + hoaDonNguon.SoNguoi);

                db.ChiTietHoaDons.RemoveRange(hoaDonNguon.ChiTietHoaDons);
                db.HoaDons.Remove(hoaDonNguon);
            }

            nguon.TrangThai = "Trong";
            dich.TrangThai = "CoKhach";

            db.SaveChanges();
            return (true, $"Đã gộp order vào {dich.Ten}.");
        }
        catch (Exception ex)
        {
            return (false, "Không gộp được bàn.\n" + ex.Message);
        }
    }

    /// <summary>Thanh toán hóa đơn đang mở và trả bàn về trống.</summary>
    public (bool Ok, string Loi, HoaDon? HoaDon) ThanhToan(int banId,
        decimal giamGia, decimal vat, string ghiChu,
        int? khuyenMaiId = null, decimal tienKhuyenMai = 0,
        string phuongThucThanhToan = "Tiền mặt", int soNguoi = 0)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var ban = db.BanAns.FirstOrDefault(b => b.Id == banId && !b.DaXoa);
            if (ban == null) return (false, "Không tìm thấy bàn.", null);

            var hoaDon = db.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefault(h => h.BanId == banId && !h.DaThanhToan);

            if (hoaDon == null || hoaDon.ChiTietHoaDons.Count == 0)
                return (false, "Bàn chưa có món nào để thanh toán.", null);

            if (phuongThucThanhToan != "Tiền mặt" && phuongThucThanhToan != "Chuyển khoản")
                phuongThucThanhToan = "Tiền mặt";

            if (khuyenMaiId != null &&
                !db.KhuyenMais.Any(k => k.Id == khuyenMaiId && !k.DaXoa))
                khuyenMaiId = null;

            hoaDon.GiamGiaPhanTram = Math.Clamp(giamGia, 0, 100);
            hoaDon.VatphanTram = Math.Clamp(vat, 0, 100);
            hoaDon.GhiChu = ghiChu ?? "";
            if (soNguoi > 0) hoaDon.SoNguoi = soNguoi;
            hoaDon.KhuyenMaiId = khuyenMaiId;
            hoaDon.TienKhuyenMai = Math.Max(0, Math.Round(tienKhuyenMai, 0));
            hoaDon.PhuongThucThanhToan = phuongThucThanhToan;
            hoaDon.DaThanhToan = true;
            hoaDon.ThoiGianThanhToan = DateTime.Now;

            ban.TrangThai = "Trong";

            db.SaveChanges();
            return (true, "Thanh toán thành công.", hoaDon);
        }
        catch (Exception ex)
        {
            return (false, "Không thanh toán được.\n" + ex.Message, null);
        }
    }

    // ------------------------------------------------------------------
    // KHUYẾN MÃI
    // ------------------------------------------------------------------

    public List<KhuyenMai> LayKhuyenMai()
    {
        using var db = new QuanLyQuanAnContext();

        return db.KhuyenMais
            .AsNoTracking()
            .Where(k => !k.DaXoa)
            .OrderByDescending(k => k.DangHoatDong)
            .ThenByDescending(k => k.NgayBatDau)
            .ThenByDescending(k => k.Id)
            .ToList();
    }

    /// <summary>Khuyến mãi hóa đơn đang bật, trong thời gian hiệu lực và phù hợp số người.</summary>
    public List<KhuyenMai> LayKhuyenMaiDangApDung(DateTime? luc = null, int soNguoi = 0)
    {
        var now = luc ?? DateTime.Now;

        using var db = new QuanLyQuanAnContext();

        return db.KhuyenMais
            .AsNoTracking()
            .Where(k => !k.DaXoa &&
                        k.DangHoatDong &&
                        k.LoaiApDung == "HoaDon" &&
                        k.NgayBatDau <= now &&
                        k.NgayKetThuc >= now &&
                        (soNguoi <= 0 || k.SoNguoiToiThieu <= soNguoi))
            .OrderBy(k => k.Ten)
            .ToList();
    }

    /// <summary>Giá sau khi áp khuyến mãi (làm tròn đồng).</summary>
    public static decimal TinhGiaSauGiam(decimal gia, string loaiGiam, decimal giaTri)
    {
        var giam = loaiGiam == "PhanTram" ? gia * giaTri / 100m : giaTri;
        var giaSauGiam = Math.Round(gia - giam, 0, MidpointRounding.AwayFromZero);
        return Math.Max(0, giaSauGiam);
    }

    /// <summary>Khuyến mãi theo món đang áp dụng, gắn theo mã món (chọn mức giảm tốt nhất).</summary>
    public Dictionary<int, KmMonAn> LayKhuyenMaiMonAnDangApDung(DateTime? luc = null, int soNguoi = 0)
    {
        var now = luc ?? DateTime.Now;

        using var db = new QuanLyQuanAnContext();

        var khuyenMais = db.KhuyenMais
            .AsNoTracking()
            .Include(k => k.KhuyenMaiMonAns)
            .Where(k => !k.DaXoa &&
                        k.DangHoatDong &&
                        k.LoaiApDung == "MonAn" &&
                        k.NgayBatDau <= now &&
                        k.NgayKetThuc >= now &&
                        (soNguoi <= 0 || k.SoNguoiToiThieu <= soNguoi))
            .ToList();

        var giaMon = db.MonAns.AsNoTracking().ToDictionary(m => m.Id, m => m.DonGia);

        var ketQua = new Dictionary<int, KmMonAn>();

        foreach (var km in khuyenMais)
        {
            foreach (var mon in km.KhuyenMaiMonAns)
            {
                if (!giaMon.TryGetValue(mon.MonAnId, out var gia)) continue;

                var item = new KmMonAn(
                    km.Id, km.Ten, km.LoaiGiam, km.GiaTri, gia,
                    TinhGiaSauGiam(gia, km.LoaiGiam, km.GiaTri));

                if (!ketQua.TryGetValue(mon.MonAnId, out var hienTai) ||
                    item.GiaSauGiam < hienTai.GiaSauGiam)
                {
                    ketQua[mon.MonAnId] = item;
                }
            }
        }

        return ketQua;
    }

    /// <summary>Các combo đang áp dụng, kèm món thành phần và giá bán của combo.</summary>
    public List<ComboDangDung> LayComboDangApDung(DateTime? luc = null, int soNguoi = 0)
    {
        var now = luc ?? DateTime.Now;

        using var db = new QuanLyQuanAnContext();

        var khuyenMais = db.KhuyenMais
            .AsNoTracking()
            .Include(k => k.KhuyenMaiMonAns).ThenInclude(c => c.MonAn)
            .Where(k => !k.DaXoa &&
                        k.DangHoatDong &&
                        k.LoaiApDung == "Combo" &&
                        k.NgayBatDau <= now &&
                        k.NgayKetThuc >= now &&
                        (soNguoi <= 0 || k.SoNguoiToiThieu <= soNguoi))
            .ToList();

        return khuyenMais
            .Select(km =>
            {
                var monAns = km.KhuyenMaiMonAns
                    .Where(c => c.MonAn != null)
                    .Select(c => new ComboMon(c.MonAnId, c.MonAn!.Ten, c.SoLuong, c.MonAn.DonGia))
                    .OrderBy(c => c.TenMon)
                    .ToList();

                return new ComboDangDung(
                    km.Id, km.Ten, km.MoTa, km.GiaTri,
                    monAns.Sum(c => c.DonGia * c.SoLuong), monAns);
            })
            .Where(c => c.MonAns.Count > 0)
            .OrderBy(c => c.Ten)
            .ToList();
    }

    /// <summary>Danh sách món (và số lượng) đã gắn cho một khuyến mãi.</summary>
    public List<KhuyenMaiMonAn> LayMonAnCuaKhuyenMai(int khuyenMaiId)
    {
        using var db = new QuanLyQuanAnContext();

        return db.KhuyenMaiMonAns
            .AsNoTracking()
            .Include(c => c.MonAn)
            .Where(c => c.KhuyenMaiId == khuyenMaiId)
            .OrderBy(c => c.MonAn!.Ten)
            .ToList();
    }

    public (bool Ok, string Loi) LuuKhuyenMai(KhuyenMai km, List<KhuyenMaiMonAn>? monAns = null)
    {
        var ten = (km.Ten ?? "").Trim();
        var loaiApDung = km.LoaiApDung switch
        {
            "MonAn" => "MonAn",
            "Combo" => "Combo",
            _ => "HoaDon"
        };
        var moTa = (km.MoTa ?? "").Trim();

        if (ten.Length == 0) return (false, "Tên khuyến mãi không được để trống.");
        if (km.NgayKetThuc.Date < km.NgayBatDau.Date)
            return (false, "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");

        // Với combo, GiaTri là giá bán cố định của combo nên luôn là số tiền.
        var loai = loaiApDung == "Combo" ? "SoTien" : km.LoaiGiam == "SoTien" ? "SoTien" : "PhanTram";

        if (loaiApDung == "HoaDon" || loaiApDung == "MonAn")
        {
            if (km.GiaTri <= 0) return (false, "Giá trị giảm phải lớn hơn 0.");
            if (loai == "PhanTram" && km.GiaTri > 100)
                return (false, "Giảm theo % không được vượt quá 100%.");
        }

        var danhSachMon = (monAns ?? new List<KhuyenMaiMonAn>())
            .Where(m => m.MonAnId > 0 && m.SoLuong > 0)
            .GroupBy(m => m.MonAnId)
            .Select(g => new KhuyenMaiMonAn { MonAnId = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
            .ToList();

        if (loaiApDung == "MonAn" && danhSachMon.Count == 0)
            return (false, "Chọn ít nhất một món áp dụng cho khuyến mãi theo món.");

        if (loaiApDung == "Combo")
        {
            if (danhSachMon.Count == 0)
                return (false, "Chọn ít nhất một món thành phần cho combo.");
            if (km.GiaTri <= 0)
                return (false, "Giá combo phải lớn hơn 0.");
        }

        try
        {
            using var db = new QuanLyQuanAnContext();

            KhuyenMai? muc;

            if (km.Id == 0)
            {
                muc = new KhuyenMai();
                db.KhuyenMais.Add(muc);
            }
            else
            {
                muc = db.KhuyenMais.FirstOrDefault(k => k.Id == km.Id && !k.DaXoa);
                if (muc == null) return (false, "Không tìm thấy khuyến mãi cần sửa.");
            }

            muc.Ten = ten;
            muc.MoTa = moTa;
            muc.LoaiGiam = loai;
            muc.GiaTri = Math.Round(km.GiaTri, 0);
            muc.NgayBatDau = km.NgayBatDau.Date;
            muc.NgayKetThuc = km.NgayKetThuc.Date.AddDays(1).AddSeconds(-1);
            muc.DangHoatDong = km.DangHoatDong;
            muc.SoNguoiToiThieu = Math.Max(0, km.SoNguoiToiThieu);
            muc.LoaiApDung = loaiApDung;

            if (loaiApDung != "HoaDon")
            {
                var cu = db.KhuyenMaiMonAns.Where(c => c.KhuyenMaiId == muc.Id).ToList();
                db.KhuyenMaiMonAns.RemoveRange(cu);

                foreach (var mon in danhSachMon)
                {
                    muc.KhuyenMaiMonAns.Add(new KhuyenMaiMonAn
                    {
                        MonAnId = mon.MonAnId,
                        SoLuong = mon.SoLuong
                    });
                }
            }

            db.SaveChanges();
            var tenLoai = loaiApDung == "Combo" ? "combo" : "khuyến mãi";
            return (true, km.Id == 0 ? $"Đã thêm {tenLoai}." : $"Đã cập nhật {tenLoai}.");
        }
        catch (Exception ex)
        {
            var loi = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Không lưu được {(loaiApDung == "Combo" ? "combo" : "khuyến mãi")}.\n" + loi);
        }
    }

    public (bool Ok, string Loi) XoaKhuyenMai(int id)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var km = db.KhuyenMais.FirstOrDefault(k => k.Id == id && !k.DaXoa);
            if (km == null) return (false, "Không tìm thấy khuyến mãi.");
            var tenLoai = km.LoaiApDung == "Combo" ? "combo" : "khuyến mãi";

            if (db.HoaDons.Any(h => h.KhuyenMaiId == id) ||
                db.ChiTietHoaDons.Any(c => c.KhuyenMaiId == id))
            {
                // Khuyến mãi đã dùng trong hóa đơn: xóa mềm để không làm hỏng lịch sử.
                km.DaXoa = true;
                km.DangHoatDong = false;
                db.SaveChanges();
                return (true,
                    $"Đã xóa {tenLoai} khỏi danh sách. Hóa đơn cũ vẫn được giữ để tra cứu.");
            }

            db.KhuyenMaiMonAns.RemoveRange(db.KhuyenMaiMonAns.Where(c => c.KhuyenMaiId == id));
            db.KhuyenMais.Remove(km);
            db.SaveChanges();
            return (true, $"Đã xóa {tenLoai}.");
        }
        catch (Exception ex)
        {
            return (false, "Không xóa được khuyến mãi.\n" + ex.Message);
        }
    }

    public (bool Ok, string Loi) DoiTrangThaiKhuyenMai(int id, bool hoatDong)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var km = db.KhuyenMais.FirstOrDefault(k => k.Id == id && !k.DaXoa);
            if (km == null) return (false, "Không tìm thấy khuyến mãi.");

            km.DangHoatDong = hoatDong;
            db.SaveChanges();

            var tenLoai = km.LoaiApDung == "Combo" ? "combo" : "khuyến mãi";
            return (true, hoatDong ? $"Đã bật {tenLoai}." : $"Đã tắt {tenLoai}.");
        }
        catch (Exception ex)
        {
            return (false, "Không đổi được trạng thái khuyến mãi.\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // CẤU HÌNH THANH TOÁN
    // ------------------------------------------------------------------

    public CauHinhThanhToan LayCauHinhThanhToan()
    {
        using var db = new QuanLyQuanAnContext();

        return db.CauHinhThanhToans.AsNoTracking().FirstOrDefault(x => x.Id == 1)
               ?? new CauHinhThanhToan { Id = 1 };
    }

    public (bool Ok, string Loi) LuuCauHinhThanhToan(CauHinhThanhToan cauHinh)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var muc = db.CauHinhThanhToans.FirstOrDefault(x => x.Id == 1);
            if (muc == null)
            {
                muc = new CauHinhThanhToan { Id = 1 };
                db.CauHinhThanhToans.Add(muc);
            }

            muc.TenNganHang = (cauHinh.TenNganHang ?? "").Trim();
            muc.MaNganHang = (cauHinh.MaNganHang ?? "").Trim();
            muc.SoTaiKhoan = (cauHinh.SoTaiKhoan ?? "").Trim();
            muc.ChuTaiKhoan = (cauHinh.ChuTaiKhoan ?? "").Trim();

            db.SaveChanges();
            return (true, "Đã lưu cấu hình thanh toán.");
        }
        catch (Exception ex)
        {
            return (false, "Không lưu được cấu hình.\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // BẾP - TRẠNG THÁI MÓN
    // ------------------------------------------------------------------

    /// <summary>Lấy các dòng món của hóa đơn đang mở để hiển thị ở màn hình bếp.</summary>
    public List<MonBep> LayMonBep(bool chiLayChoCheBien = false)
    {
        using var db = new QuanLyQuanAnContext();

        var query = db.ChiTietHoaDons
            .AsNoTracking()
            .Where(c => !c.HoaDon.DaThanhToan);

        if (chiLayChoCheBien)
            query = query.Where(c => c.TrangThaiMon == "ChoCheBien");

        return query
            .OrderBy(c => c.HoaDon.ThoiGianMo)
            .ThenBy(c => c.HoaDon.BanId)
            .ThenBy(c => c.Id)
            .Select(c => new MonBep(
                c.Id,
                c.HoaDon.BanId,
                c.HoaDon.TenBan,
                c.TenMon,
                c.SoLuong,
                c.GhiChu,
                c.TrangThaiMon,
                c.HoaDon.ThoiGianMo,
                c.ComboChiTiet ?? ""))
            .ToList();
    }

    public (bool Ok, string Loi) DoiTrangThaiMonCheBien(int chiTietId, string trangThai)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var ct = db.ChiTietHoaDons.FirstOrDefault(c => c.Id == chiTietId);
            if (ct == null) return (false, "Không tìm thấy dòng món.");

            if (ct.HoaDonId != 0 && db.HoaDons.Any(h => h.Id == ct.HoaDonId && h.DaThanhToan))
                return (false, "Hóa đơn đã thanh toán, không thể đổi trạng thái món.");

            ct.TrangThaiMon = ChuanHoaTrangThai(trangThai);
            db.SaveChanges();
            return (true, "Đã cập nhật trạng thái món.");
        }
        catch (Exception ex)
        {
            return (false, "Không đổi được trạng thái món.\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // TÙY CHỌN GHI CHÚ NHANH
    // ------------------------------------------------------------------

    public List<TuyChonGhiChu> LayTuyChonGhiChu(bool chiDangDung = true)
    {
        using var db = new QuanLyQuanAnContext();

        var query = db.TuyChonGhiChus.AsNoTracking();

        if (chiDangDung) query = query.Where(x => x.DangDung);

        return query
            .OrderBy(x => x.ThuTu)
            .ThenBy(x => x.Ten)
            .ToList();
    }

    public (bool Ok, string Loi) LuuTuyChonGhiChu(TuyChonGhiChu tuyChon)
    {
        var ten = (tuyChon.Ten ?? "").Trim();
        if (ten.Length == 0) return (false, "Nội dung ghi chú không được để trống.");

        try
        {
            using var db = new QuanLyQuanAnContext();

            TuyChonGhiChu? muc;

            if (tuyChon.Id == 0)
            {
                muc = new TuyChonGhiChu();
                db.TuyChonGhiChus.Add(muc);
            }
            else
            {
                muc = db.TuyChonGhiChus.FirstOrDefault(x => x.Id == tuyChon.Id);
                if (muc == null) return (false, "Không tìm thấy tùy chọn ghi chú.");
            }

            muc.Ten = ten;
            muc.ThuTu = tuyChon.ThuTu;
            muc.DangDung = tuyChon.DangDung;

            db.SaveChanges();
            return (true, tuyChon.Id == 0 ? "Đã thêm tùy chọn ghi chú." : "Đã cập nhật tùy chọn ghi chú.");
        }
        catch (Exception ex)
        {
            return (false, "Không lưu được tùy chọn ghi chú.\n" + ex.Message);
        }
    }

    public (bool Ok, string Loi) XoaTuyChonGhiChu(int id)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            var muc = db.TuyChonGhiChus.FirstOrDefault(x => x.Id == id);
            if (muc == null) return (false, "Không tìm thấy tùy chọn ghi chú.");

            db.TuyChonGhiChus.Remove(muc);
            db.SaveChanges();
            return (true, "Đã xóa tùy chọn ghi chú.");
        }
        catch (Exception ex)
        {
            return (false, "Không xóa được tùy chọn ghi chú.\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------
    // THỐNG KÊ
    // ------------------------------------------------------------------

    /// <summary>Lấy doanh thu trong khoảng ngày (tính cả hai đầu mút).</summary>
    public ThongKe LayThongKe(DateTime tuNgay, DateTime denNgay)
    {
        var tu = tuNgay.Date;
        var denNgayChuan = denNgay.Date;

        if (tu > denNgayChuan)
            (tu, denNgayChuan) = (denNgayChuan, tu);

        var den = denNgayChuan.AddDays(1);

        using var db = new QuanLyQuanAnContext();

        var hoaDons = db.HoaDons
            .AsNoTracking()
            .Include(h => h.ChiTietHoaDons)
            .Where(h => h.DaThanhToan &&
                        h.ThoiGianThanhToan != null &&
                        h.ThoiGianThanhToan >= tu &&
                        h.ThoiGianThanhToan < den)
            .ToList();

        var doanhThu = hoaDons.Sum(h =>
            TinhTong(h.ChiTietHoaDons, h.GiamGiaPhanTram, h.VatphanTram, h.TienKhuyenMai));

        var soHoaDon = hoaDons.Count;
        var soMon = hoaDons.Sum(h => h.ChiTietHoaDons.Sum(c => c.SoLuong));
        var trungBinh = soHoaDon > 0 ? Math.Round(doanhThu / soHoaDon, 0) : 0;

        var theoNgay = new List<DoanhThuNgay>();
        for (var ngay = tu; ngay < den; ngay = ngay.AddDays(1))
        {
            var tien = hoaDons
                .Where(h => h.ThoiGianThanhToan!.Value.Date == ngay)
                .Sum(h => TinhTong(h.ChiTietHoaDons, h.GiamGiaPhanTram,
                    h.VatphanTram, h.TienKhuyenMai));

            theoNgay.Add(new DoanhThuNgay(ngay, tien));
        }

        var topMon = hoaDons
            .SelectMany(h => h.ChiTietHoaDons)
            .GroupBy(c => c.TenMon)
            .Select(g => new MonBanChay(
                g.Key,
                g.Sum(x => x.SoLuong),
                g.Sum(x => x.DonGia * x.SoLuong)))
            .OrderByDescending(x => x.SoLuong)
            .ThenByDescending(x => x.DoanhThu)
            .Take(10)
            .ToList();

        return new ThongKe(doanhThu, soHoaDon, soMon, trungBinh, theoNgay, topMon);
    }

    public decimal LayDoanhThuHomNay()
        => LayThongKe(DateTime.Today, DateTime.Today).DoanhThu;
}