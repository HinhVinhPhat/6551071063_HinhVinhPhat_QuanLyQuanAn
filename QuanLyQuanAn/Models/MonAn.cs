namespace QuanLyQuanAn.Models;

/// <summary>
/// Một món ăn / đồ uống trong thực đơn của quán.
/// </summary>
public class MonAn
{
    public int Id { get; set; }
    public string Ten { get; set; } = string.Empty;
    public string Loai { get; set; } = "Món chính";
    public decimal DonGia { get; set; }
    public string DonVi { get; set; } = "Phần";
    public bool DangBan { get; set; } = true;
}
