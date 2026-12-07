namespace QuanLyQuanAn.Models;

public enum TrangThaiBan
{
    Trong,
    CoKhach
}

/// <summary>
/// Bàn ăn trong quán. Trạng thái được cập nhật tự động khi mở / thanh toán order.
/// </summary>
public class BanAn
{
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
    public string KhuVuc { get; set; } = "Tầng trệt";
    public int SoCho { get; set; } = 4;
    public TrangThaiBan TrangThai { get; set; } = TrangThaiBan.Trong;
}
