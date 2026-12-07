using System.Text.Json.Serialization;

namespace QuanLyQuanAn.Models;

/// <summary>
/// Một dòng món trong hóa đơn. Tên và đơn giá được chụp lại tại thời điểm gọi món
/// để hóa đơn cũ không bị thay đổi khi thực đơn được cập nhật.
/// </summary>
public class ChiTietHoaDon
{
    public int Id { get; set; }
    public int MonAnId { get; set; }
    public string TenMon { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public string GhiChu { get; set; } = string.Empty;

    [JsonIgnore]
    public decimal ThanhTien => DonGia * SoLuong;
}
