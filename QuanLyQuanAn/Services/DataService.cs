using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

/// <summary>
/// Tầng dữ liệu của ứng dụng: đọc/ghi file JSON và xử lý các nghiệp vụ chính.
/// Dữ liệu được lưu tại %APPDATA%\QuanLyQuanAn\data.json nên không mất khi tắt ứng dụng.
/// </summary>
public sealed class DataService
{
    private static readonly Lazy<DataService> LazyInstance = new(() => new DataService());
    public static DataService Instance => LazyInstance.Value;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public AppData Data { get; private set; } = new();
    public string DataFolder { get; }
    public string DataFile { get; }

    /// <summary>Phát sinh mỗi khi dữ liệu thay đổi và đã được ghi xuống file.</summary>
    public event Action? DataChanged;

    private DataService()
    {
        DataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QuanLyQuanAn");
        DataFile = Path.Combine(DataFolder, "data.json");
    }

    // ==================== ĐỌC / GHI DỮ LIỆU ====================

    public void Load()
    {
        Directory.CreateDirectory(DataFolder);

        if (!File.Exists(DataFile))
        {
            Data = TaoDuLieuMau();
            Save(notify: false);
            return;
        }

        try
        {
            string json = File.ReadAllText(DataFile, Encoding.UTF8);
            Data = JsonSerializer.Deserialize<AppData>(json, JsonOptions) ?? throw new InvalidDataException("File dữ liệu rỗng.");
            ChuanHoaDuLieu();
        }
        catch (Exception)
        {
            // Sao lưu file lỗi rồi tạo lại dữ liệu mẫu để ứng dụng vẫn chạy được.
            try
            {
                string backup = Path.Combine(DataFolder, $"data.loi.{DateTime.Now:yyyyMMddHHmmss}.json");
                File.Copy(DataFile, backup, overwrite: true);
            }
            catch
            {
                // Bỏ qua nếu không thể sao lưu.
            }

            Data = TaoDuLieuMau();
            Save(notify: false);
        }
    }

    public void Save(bool notify = true)
    {
        Directory.CreateDirectory(DataFolder);
        string json = JsonSerializer.Serialize(Data, JsonOptions);
        string temp = DataFile + ".tmp";
        File.WriteAllText(temp, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        File.Move(temp, DataFile, overwrite: true);

        if (notify)
        {
            DataChanged?.Invoke();
        }
    }

    private void ChuanHoaDuLieu()
    {
        Data.MonAns ??= new List<MonAn>();
        Data.BanAns ??= new List<BanAn>();
        Data.HoaDons ??= new List<HoaDon>();

        foreach (var hoaDon in Data.HoaDons)
        {
            hoaDon.ChiTiet ??= new List<ChiTietHoaDon>();
        }

        // Đồng bộ lại trạng thái bàn theo các hóa đơn còn mở.
        foreach (var ban in Data.BanAns)
        {
            ban.TrangThai = Data.HoaDons.Any(h => h.BanId == ban.Id && !h.DaThanhToan)
                ? TrangThaiBan.CoKhach
                : TrangThaiBan.Trong;
        }
    }

    // ==================== THỰC ĐƠN ====================

    public List<MonAn> LayThucDon(bool chiMonDangBan = false)
    {
        var query = Data.MonAns.AsEnumerable();
        if (chiMonDangBan)
        {
            query = query.Where(m => m.DangBan);
        }

        return query
            .OrderBy(m => ThuTuLoai(m.Loai))
            .ThenBy(m => m.Ten, StringComparer.CurrentCulture)
            .ToList();
    }

    private static readonly string[] ThuTuLoaiMacDinh =
    {
        "Khai vị", "Món chính", "Món nước", "Đồ uống", "Tráng miệng"
    };

    private static int ThuTuLoai(string loai)
    {
        int index = Array.IndexOf(ThuTuLoaiMacDinh, loai);
        return index < 0 ? int.MaxValue : index;
    }

    public MonAn ThemMonAn(MonAn mon)
    {
        mon.Id = Data.MonAns.Count == 0 ? 1 : Data.MonAns.Max(m => m.Id) + 1;
        Data.MonAns.Add(mon);
        Save();
        return mon;
    }

    public void CapNhatMonAn(MonAn mon)
    {
        var hienTai = Data.MonAns.FirstOrDefault(m => m.Id == mon.Id);
        if (hienTai == null)
        {
            return;
        }

        hienTai.Ten = mon.Ten;
        hienTai.Loai = mon.Loai;
        hienTai.DonGia = mon.DonGia;
        hienTai.DonVi = mon.DonVi;
        hienTai.DangBan = mon.DangBan;
        Save();
    }

    public bool XoaMonAn(int id)
    {
        var mon = Data.MonAns.FirstOrDefault(m => m.Id == id);
        if (mon == null)
        {
            return false;
        }

        Data.MonAns.Remove(mon);
        Save();
        return true;
    }

    // ==================== BÀN & ORDER ====================

    public BanAn? LayBan(int id) => Data.BanAns.FirstOrDefault(b => b.Id == id);

    public List<BanAn> LayDanhSachBan() => Data.BanAns.OrderBy(b => b.Id).ToList();

    public List<string> LayKhuVuc() => Data.BanAns.Select(b => b.KhuVuc).Distinct().OrderBy(x => x).ToList();

    public List<BanAn> LayBanTrong(int? truBanId = null) =>
        Data.BanAns
            .Where(b => b.TrangThai == TrangThaiBan.Trong && b.Id != truBanId)
            .OrderBy(b => b.Id)
            .ToList();

    public List<BanAn> LayBanCoKhach(int? truBanId = null) =>
        Data.BanAns
            .Where(b => b.TrangThai == TrangThaiBan.CoKhach && b.Id != truBanId)
            .OrderBy(b => b.Id)
            .ToList();

    public HoaDon? LayHoaDonDangMo(int banId) =>
        Data.HoaDons.FirstOrDefault(h => h.BanId == banId && !h.DaThanhToan);

    /// <summary>
    /// Mở bàn: nếu bàn đã có order thì trả về order đó, ngược lại tạo hóa đơn mới.
    /// </summary>
    public HoaDon MoBan(int banId)
    {
        var dangMo = LayHoaDonDangMo(banId);
        if (dangMo != null)
        {
            return dangMo;
        }

        var ban = LayBan(banId) ?? throw new InvalidOperationException("Không tìm thấy bàn.");
        var hoaDon = new HoaDon
        {
            Id = Data.HoaDons.Count == 0 ? 1 : Data.HoaDons.Max(h => h.Id) + 1,
            BanId = ban.Id,
            TenBan = ban.Ten,
            ThoiGianMo = DateTime.Now
        };

        Data.HoaDons.Add(hoaDon);
        ban.TrangThai = TrangThaiBan.CoKhach;
        Save();
        return hoaDon;
    }

    /// <summary>Xóa hóa đơn nếu khách chưa gọi món và đóng form gọi món.</summary>
    public void HuyHoaDonNeuRong(int hoaDonId)
    {
        var hoaDon = Data.HoaDons.FirstOrDefault(h => h.Id == hoaDonId);
        if (hoaDon == null || hoaDon.DaThanhToan || hoaDon.ChiTiet.Count > 0)
        {
            return;
        }

        Data.HoaDons.Remove(hoaDon);
        if (!Data.HoaDons.Any(h => h.BanId == hoaDon.BanId && !h.DaThanhToan))
        {
            var ban = LayBan(hoaDon.BanId);
            if (ban != null)
            {
                ban.TrangThai = TrangThaiBan.Trong;
            }
        }

        Save();
    }

    public void ThemMon(HoaDon hoaDon, MonAn mon, int soLuong, string? ghiChu = null)
    {
        if (soLuong <= 0)
        {
            return;
        }

        ghiChu = (ghiChu ?? string.Empty).Trim();
        var dong = hoaDon.ChiTiet.FirstOrDefault(c => c.MonAnId == mon.Id && c.GhiChu == ghiChu);
        if (dong != null)
        {
            dong.SoLuong += soLuong;
        }
        else
        {
            hoaDon.ChiTiet.Add(new ChiTietHoaDon
            {
                Id = hoaDon.ChiTiet.Count == 0 ? 1 : hoaDon.ChiTiet.Max(c => c.Id) + 1,
                MonAnId = mon.Id,
                TenMon = mon.Ten,
                DonGia = mon.DonGia,
                SoLuong = soLuong,
                GhiChu = ghiChu
            });
        }

        Save();
    }

    public void CapNhatSoLuong(HoaDon hoaDon, int chiTietId, int soLuong)
    {
        var dong = hoaDon.ChiTiet.FirstOrDefault(c => c.Id == chiTietId);
        if (dong == null)
        {
            return;
        }

        if (soLuong <= 0)
        {
            hoaDon.ChiTiet.Remove(dong);
        }
        else
        {
            dong.SoLuong = soLuong;
        }

        Save();
    }

    public void XoaChiTiet(HoaDon hoaDon, int chiTietId)
    {
        var dong = hoaDon.ChiTiet.FirstOrDefault(c => c.Id == chiTietId);
        if (dong != null)
        {
            hoaDon.ChiTiet.Remove(dong);
            Save();
        }
    }

    public void CapNhatGhiChu(HoaDon hoaDon, int chiTietId, string ghiChu)
    {
        var dong = hoaDon.ChiTiet.FirstOrDefault(c => c.Id == chiTietId);
        if (dong == null)
        {
            return;
        }

        dong.GhiChu = ghiChu.Trim();
        Save();
    }

    public void CapNhatChietKhau(HoaDon hoaDon, decimal giamGiaPhanTram, decimal vatPhanTram)
    {
        hoaDon.GiamGiaPhanTram = Math.Clamp(giamGiaPhanTram, 0m, 100m);
        hoaDon.VATPhanTram = Math.Clamp(vatPhanTram, 0m, 100m);
        Save();
    }

    /// <summary>
    /// Thanh toán hóa đơn: lưu giảm giá, VAT, đánh dấu đã thanh toán và trả bàn về trạng thái trống.
    /// </summary>
    public void ThanhToan(HoaDon hoaDon, decimal giamGiaPhanTram, decimal vatPhanTram)
    {
        CapNhatChietKhau(hoaDon, giamGiaPhanTram, vatPhanTram);
        hoaDon.DaThanhToan = true;
        hoaDon.ThoiGianThanhToan = DateTime.Now;

        var ban = LayBan(hoaDon.BanId);
        if (ban != null)
        {
            ban.TrangThai = TrangThaiBan.Trong;
        }

        Save();
    }

    /// <summary>
    /// Chuyển order sang bàn khác. Nếu gộp bàn, order của bàn nguồn được gộp vào bàn đích.
    /// </summary>
    public void ChuyenBan(int tuBanId, int denBanId, bool gopBan)
    {
        var nguon = LayHoaDonDangMo(tuBanId) ?? throw new InvalidOperationException("Bàn nguồn không có order đang mở.");
        var banNguon = LayBan(tuBanId) ?? throw new InvalidOperationException("Không tìm thấy bàn nguồn.");
        var banDich = LayBan(denBanId) ?? throw new InvalidOperationException("Không tìm thấy bàn đích.");

        if (tuBanId == denBanId)
        {
            throw new InvalidOperationException("Bàn nguồn và bàn đích phải khác nhau.");
        }

        var dich = LayHoaDonDangMo(denBanId);

        if (gopBan && dich != null)
        {
            foreach (var dong in nguon.ChiTiet)
            {
                var trung = dich.ChiTiet.FirstOrDefault(c =>
                    c.MonAnId == dong.MonAnId &&
                    c.DonGia == dong.DonGia &&
                    c.GhiChu == dong.GhiChu);
                if (trung == null)
                {
                    dich.ChiTiet.Add(new ChiTietHoaDon
                    {
                        Id = dich.ChiTiet.Count == 0 ? 1 : dich.ChiTiet.Max(c => c.Id) + 1,
                        MonAnId = dong.MonAnId,
                        TenMon = dong.TenMon,
                        DonGia = dong.DonGia,
                        SoLuong = dong.SoLuong,
                        GhiChu = dong.GhiChu
                    });
                }
                else
                {
                    trung.SoLuong += dong.SoLuong;
                }
            }

            Data.HoaDons.Remove(nguon);
        }
        else
        {
            if (dich != null)
            {
                throw new InvalidOperationException("Bàn đích đang có khách. Hãy chọn chức năng Gộp bàn.");
            }

            nguon.BanId = banDich.Id;
            nguon.TenBan = banDich.Ten;
            banDich.TrangThai = TrangThaiBan.CoKhach;
        }

        banNguon.TrangThai = TrangThaiBan.Trong;
        Save();
    }

    // ==================== THỐNG KÊ ====================

    public KetQuaThongKe ThongKe(DateTime tuNgay, DateTime denNgay)
    {
        var tu = tuNgay.Date;
        var den = denNgay.Date;

        var hoaDons = Data.HoaDons
            .Where(h => h.DaThanhToan &&
                        h.ThoiGianThanhToan.HasValue &&
                        h.ThoiGianThanhToan.Value.Date >= tu &&
                        h.ThoiGianThanhToan.Value.Date <= den)
            .ToList();

        var ketQua = new KetQuaThongKe
        {
            DoanhThu = hoaDons.Sum(h => h.TongThanhToan),
            SoHoaDon = hoaDons.Count,
            SoMonDaBan = hoaDons.Sum(h => h.TongSoMon),
            TopMon = hoaDons
                .SelectMany(h => h.ChiTiet)
                .GroupBy(c => c.TenMon)
                .Select(g => new MonBanChay
                {
                    TenMon = g.Key,
                    SoLuong = g.Sum(c => c.SoLuong),
                    DoanhThu = g.Sum(c => c.ThanhTien)
                })
                .OrderByDescending(m => m.SoLuong)
                .ThenByDescending(m => m.DoanhThu)
                .Take(10)
                .ToList()
        };

        // Điền đủ mọi ngày trong khoảng để biểu đồ doanh thu liên tục.
        for (var ngay = tu; ngay <= den; ngay = ngay.AddDays(1))
        {
            var trongNgay = hoaDons.Where(h => h.ThoiGianThanhToan!.Value.Date == ngay).ToList();
            ketQua.TheoNgay.Add(new DoanhThuTheoNgay
            {
                Ngay = ngay,
                SoHoaDon = trongNgay.Count,
                DoanhThu = trongNgay.Sum(h => h.TongThanhToan)
            });
        }

        return ketQua;
    }

    // ==================== DỮ LIỆU MẪU ====================

    private static AppData TaoDuLieuMau()
    {
        var data = new AppData();

        var thucDon = new (string Ten, string Loai, decimal Gia, string DonVi)[]
        {
            ("Chả giò chiên", "Khai vị", 45000, "Phần"),
            ("Gỏi cuốn tôm thịt", "Khai vị", 40000, "Phần"),
            ("Bánh xèo miền Tây", "Khai vị", 55000, "Cái"),
            ("Cơm tấm sườn bì", "Món chính", 65000, "Phần"),
            ("Cơm gà xối mỡ", "Món chính", 55000, "Phần"),
            ("Mì xào hải sản", "Món chính", 65000, "Phần"),
            ("Lẩu Thái hải sản", "Món chính", 189000, "Nồi"),
            ("Phở bò tái nạm", "Món nước", 55000, "Tô"),
            ("Bún bò Huế", "Món nước", 50000, "Tô"),
            ("Hủ tiếu Nam Vang", "Món nước", 50000, "Tô"),
            ("Bún chả Hà Nội", "Món nước", 50000, "Phần"),
            ("Trà đá", "Đồ uống", 5000, "Ly"),
            ("Trà chanh sả", "Đồ uống", 20000, "Ly"),
            ("Cà phê sữa đá", "Đồ uống", 25000, "Ly"),
            ("Nước ngọt lon", "Đồ uống", 15000, "Lon"),
            ("Bia Sài Gòn", "Đồ uống", 20000, "Chai"),
            ("Chè ba màu", "Tráng miệng", 25000, "Ly"),
            ("Bánh flan caramel", "Tráng miệng", 20000, "Cái")
        };

        int id = 1;
        foreach (var mon in thucDon)
        {
            data.MonAns.Add(new MonAn
            {
                Id = id++,
                Ten = mon.Ten,
                Loai = mon.Loai,
                DonGia = mon.Gia,
                DonVi = mon.DonVi,
                DangBan = true
            });
        }

        var ban = new (string Ten, string KhuVuc, int SoCho)[]
        {
            ("Bàn 01", "Tầng trệt", 4),
            ("Bàn 02", "Tầng trệt", 4),
            ("Bàn 03", "Tầng trệt", 4),
            ("Bàn 04", "Tầng trệt", 2),
            ("Bàn 05", "Tầng 1", 4),
            ("Bàn 06", "Tầng 1", 4),
            ("Bàn 07", "Tầng 1", 6),
            ("Bàn 08", "Tầng 1", 6),
            ("Bàn 09", "Sân vườn", 6),
            ("Bàn 10", "Sân vườn", 6),
            ("Bàn 11", "Phòng VIP", 8),
            ("Bàn 12", "Phòng VIP", 10)
        };

        id = 1;
        foreach (var b in ban)
        {
            data.BanAns.Add(new BanAn
            {
                Id = id++,
                Ten = b.Ten,
                KhuVuc = b.KhuVuc,
                SoCho = b.SoCho,
                TrangThai = TrangThaiBan.Trong
            });
        }

        // Một số hóa đơn mẫu trong 7 ngày gần nhất để màn hình thống kê có dữ liệu.
        var mau = new (int DaysAgo, int BanId, (string Ten, int Sl)[] Mon, decimal GiamGia, decimal Vat)[]
        {
            (0, 2, new[] { ("Cơm tấm sườn bì", 2), ("Trà đá", 2) }, 0, 8),
            (0, 5, new[] { ("Phở bò tái nạm", 1), ("Cà phê sữa đá", 1) }, 0, 8),
            (0, 9, new[] { ("Lẩu Thái hải sản", 1), ("Bia Sài Gòn", 4), ("Chả giò chiên", 2) }, 10, 8),
            (1, 1, new[] { ("Cơm gà xối mỡ", 2), ("Trà chanh sả", 2) }, 0, 8),
            (1, 7, new[] { ("Bún bò Huế", 3), ("Chè ba màu", 3) }, 5, 8),
            (2, 11, new[] { ("Lẩu Thái hải sản", 2), ("Bia Sài Gòn", 6), ("Gỏi cuốn tôm thịt", 2) }, 15, 10),
            (2, 3, new[] { ("Mì xào hải sản", 2), ("Nước ngọt lon", 2) }, 0, 8),
            (3, 6, new[] { ("Bánh xèo miền Tây", 2), ("Trà đá", 2) }, 0, 8),
            (3, 10, new[] { ("Hủ tiếu Nam Vang", 4), ("Cà phê sữa đá", 4) }, 5, 8),
            (4, 8, new[] { ("Cơm tấm sườn bì", 3), ("Bia Sài Gòn", 3), ("Bánh flan caramel", 3) }, 0, 8),
            (5, 4, new[] { ("Bún chả Hà Nội", 2), ("Trà chanh sả", 2) }, 0, 8),
            (5, 5, new[] { ("Phở bò tái nạm", 2), ("Chả giò chiên", 1) }, 0, 8),
            (6, 12, new[] { ("Lẩu Thái hải sản", 1), ("Bia Sài Gòn", 8), ("Chè ba màu", 4) }, 10, 10),
            (6, 1, new[] { ("Cơm gà xối mỡ", 2), ("Nước ngọt lon", 2) }, 0, 8)
        };

        int hoaDonId = 1;
        int chiTietId = 1;
        foreach (var hd in mau)
        {
            DateTime thoiDiem = DateTime.Today.AddDays(-hd.DaysAgo).AddHours(11 + (hoaDonId % 8)).AddMinutes(15 * (hoaDonId % 4));
            var hoaDon = new HoaDon
            {
                Id = hoaDonId++,
                BanId = hd.BanId,
                TenBan = data.BanAns.First(b => b.Id == hd.BanId).Ten,
                ThoiGianMo = thoiDiem.AddMinutes(-45),
                ThoiGianThanhToan = thoiDiem,
                DaThanhToan = true,
                GiamGiaPhanTram = hd.GiamGia,
                VATPhanTram = hd.Vat
            };

            foreach (var (ten, sl) in hd.Mon)
            {
                var mon = data.MonAns.First(m => m.Ten == ten);
                hoaDon.ChiTiet.Add(new ChiTietHoaDon
                {
                    Id = chiTietId++,
                    MonAnId = mon.Id,
                    TenMon = mon.Ten,
                    DonGia = mon.DonGia,
                    SoLuong = sl
                });
            }

            data.HoaDons.Add(hoaDon);
        }

        return data;
    }
}
