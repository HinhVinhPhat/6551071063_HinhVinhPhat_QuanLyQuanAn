using System.Text.Json.Serialization;

namespace QuanLyQuanAn.Models;

/// <summary>
/// Hóa đơn của một bàn. Hóa đơn chưa thanh toán chính là order đang mở của bàn.
/// </summary>
public class HoaDon
{
    public int Id { get; set; }
    public int BanId { get; set; }
    public string TenBan { get; set; } = string.Empty;
    public DateTime ThoiGianMo { get; set; } = DateTime.Now;
    public DateTime? ThoiGianThanhToan { get; set; }
    public List<ChiTietHoaDon> ChiTiet { get; set; } = new();
    public decimal GiamGiaPhanTram { get; set; }
    public decimal VATPhanTram { get; set; }
    public bool DaThanhToan { get; set; }
    public string GhiChu { get; set; } = string.Empty;

    [JsonIgnore]
    public decimal TamTinh => ChiTiet.Sum(x => x.ThanhTien);

    [JsonIgnore]
    public decimal TienGiam => Math.Round(TamTinh * GiamGiaPhanTram / 100m, 0);

    [JsonIgnore]
    public decimal TienVAT => Math.Round((TamTinh - TienGiam) * VATPhanTram / 100m, 0);

    [JsonIgnore]
    public decimal TongThanhToan => TamTinh - TienGiam + TienVAT;

    [JsonIgnore]
    public int TongSoMon => ChiTiet.Sum(x => x.SoLuong);
}
