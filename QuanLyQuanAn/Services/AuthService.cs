using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

/// <summary>
/// Xác thực đăng nhập / đăng ký dựa trên bảng TaiKhoan.
/// Nếu chưa kết nối được cơ sở dữ liệu, cho phép đăng nhập bằng tài khoản mẫu
/// để vẫn mở được giao diện chính khi demo.
/// </summary>
public static class AuthService
{
    public record KetQuaDangNhap(
        bool ThanhCong,
        string ThongDiep,
        string HoTen = "",
        string TenDangNhap = "",
        string VaiTro = "",
        bool NgoaiTuyen = false);

    /// <summary>Băm mật khẩu SHA-256, trả về chuỗi hex 64 ký tự.</summary>
    public static string BamMatKhau(string matKhau)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(matKhau)))
                  .ToLowerInvariant();

    public static KetQuaDangNhap DangNhap(string tenDangNhap, string matKhau)
    {
        tenDangNhap = tenDangNhap.Trim();

        try
        {
            using var db = new QuanLyQuanAnContext();

            var tk = db.TaiKhoans.AsNoTracking()
                .FirstOrDefault(x => x.TenDangNhap == tenDangNhap);

            if (tk == null)
                return new(false, "Tên đăng nhập không tồn tại.");

            var hash = BamMatKhau(matKhau);
            if (!string.Equals(tk.MatKhauHash, hash, StringComparison.OrdinalIgnoreCase))
                return new(false, "Mật khẩu không đúng.");

            if (tk.TrangThai == "ChoDuyet")
                return new(false, "Tài khoản đang chờ quản lý xác nhận.");
            if (tk.TrangThai == "Khoa")
                return new(false, "Tài khoản đã bị khóa. Vui lòng liên hệ quản lý.");

            return new(true, "Đăng nhập thành công.",
                tk.HoTen, tk.TenDangNhap, tk.VaiTro);
        }
        catch (Exception)
        {
            // Không kết nối được cơ sở dữ liệu -> dùng tài khoản mẫu để xem giao diện.
            return DangNhapNgoaiTuyen(tenDangNhap, matKhau);
        }
    }

    private static KetQuaDangNhap DangNhapNgoaiTuyen(string tenDangNhap, string matKhau)
    {
        if (matKhau != "123456")
            return new(false,
                "Không kết nối được cơ sở dữ liệu.\nTài khoản mẫu dùng mật khẩu 123456.");

        return tenDangNhap switch
        {
            "admin" => new(true, "Đăng nhập ngoại tuyến (tài khoản mẫu).",
                "Quản lý quán", "admin", "Quản lý", true),
            "nhanvien" => new(true, "Đăng nhập ngoại tuyến (tài khoản mẫu).",
                "Nhân viên quán", "nhanvien", "Nhân viên", true),
            _ => new(false,
                "Không kết nối được cơ sở dữ liệu.\nChỉ đăng nhập được admin / nhanvien (mật khẩu 123456).")
        };
    }

    public static (bool ThanhCong, string ThongDiep) DangKy(
        string hoTen, string tenDangNhap, string matKhau)
    {
        hoTen = hoTen.Trim();
        tenDangNhap = tenDangNhap.Trim();

        try
        {
            using var db = new QuanLyQuanAnContext();

            if (db.TaiKhoans.Any(x => x.TenDangNhap == tenDangNhap))
                return (false, "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.");

            db.TaiKhoans.Add(new TaiKhoan
            {
                HoTen = hoTen,
                TenDangNhap = tenDangNhap,
                MatKhauHash = BamMatKhau(matKhau),
                VaiTro = "Nhân viên",
                TrangThai = "ChoDuyet",
                NgayTao = DateTime.Now
            });
            db.SaveChanges();

            return (true, "Đăng ký thành công. Vui lòng chờ quản lý xác nhận trước khi đăng nhập.");
        }
        catch (Exception ex)
        {
            return (false, "Không lưu được tài khoản.\n" + ex.Message);
        }
    }
}