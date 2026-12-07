using System.Text.Json.Serialization;

namespace QuanLyQuanAn.Models;

/// <summary>
/// Toàn bộ dữ liệu được lưu xuống file JSON.
/// </summary>
public class AppData
{
    public List<MonAn> MonAns { get; set; } = new();
    public List<BanAn> BanAns { get; set; } = new();
    public List<HoaDon> HoaDons { get; set; } = new();
}

/// <summary>
/// Kết quả thống kê doanh thu trong khoảng thời gian được chọn.
/// </summary>
public class KetQuaThongKe
{
    public decimal DoanhThu { get; set; }
    public int SoHoaDon { get; set; }
    public int SoMonDaBan { get; set; }
    [JsonIgnore]
    public decimal TrungBinhMoiHoaDon => SoHoaDon == 0 ? 0 : DoanhThu / SoHoaDon;
    public List<MonBanChay> TopMon { get; set; } = new();
    public List<DoanhThuTheoNgay> TheoNgay { get; set; } = new();
}

public class MonBanChay
{
    public string TenMon { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DoanhThu { get; set; }
}

public class DoanhThuTheoNgay
{
    public DateTime Ngay { get; set; }
    public int SoHoaDon { get; set; }
    public decimal DoanhThu { get; set; }
}
