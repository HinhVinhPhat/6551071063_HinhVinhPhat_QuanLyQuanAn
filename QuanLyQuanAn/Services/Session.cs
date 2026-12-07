namespace QuanLyQuanAn.Services;

/// <summary>
/// Lưu tài khoản đang đăng nhập trong phiên làm việc.
/// Phần đăng nhập thật sẽ được nối ở bước backend (AuthService).
/// </summary>
public static class Session
{
    public static string HoTen { get; set; } = "";
    public static string TenDangNhap { get; set; } = "";
    public static string VaiTro { get; set; } = "";

    public static bool DaDangNhap => !string.IsNullOrWhiteSpace(TenDangNhap);
    public static bool LaQuanLy => VaiTro == "Quản lý";

    public static void DangXuat()
    {
        HoTen = "";
        TenDangNhap = "";
        VaiTro = "";
    }
}
