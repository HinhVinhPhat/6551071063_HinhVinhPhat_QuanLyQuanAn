using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

/// <summary>Quản lý tài khoản. Chỉ vai trò Quản lý được thay đổi dữ liệu.</summary>
public static class TaiKhoanService
{
    public static List<TaiKhoan> LayDanhSach()
    {
        using var db = new QuanLyQuanAnContext();
        return db.TaiKhoans.AsNoTracking()
            .OrderBy(x => x.TrangThai == "ChoDuyet" ? 0 : 1)
            .ThenBy(x => x.HoTen)
            .ToList();
    }

    public static (bool Ok, string Loi) Them(string hoTen, string ten, string matKhau, string vaiTro)
    {
        hoTen = hoTen.Trim();
        ten = ten.Trim();
        if (hoTen.Length == 0 || ten.Length == 0)
            return (false, "Vui lòng nhập họ tên và tên đăng nhập.");
        if (matKhau.Length < 6) return (false, "Mật khẩu phải có ít nhất 6 ký tự.");

        return ThucHien(db =>
        {
            if (db.TaiKhoans.Any(x => x.TenDangNhap == ten))
                return (false, "Tên đăng nhập đã tồn tại.");

            db.TaiKhoans.Add(new TaiKhoan
            {
                HoTen = hoTen,
                TenDangNhap = ten,
                MatKhauHash = AuthService.BamMatKhau(matKhau),
                VaiTro = vaiTro,
                TrangThai = "HoatDong",
                NgayTao = DateTime.Now
            });
            return (true, "Đã thêm tài khoản.");
        });
    }

    public static (bool Ok, string Loi) Sua(int id, string hoTen, string vaiTro, string matKhauMoi)
    {
        if (hoTen.Trim().Length == 0) return (false, "Họ tên không được để trống.");
        if (matKhauMoi.Length > 0 && matKhauMoi.Length < 6)
            return (false, "Mật khẩu phải có ít nhất 6 ký tự.");

        return ThucHien(db =>
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return (false, "Không tìm thấy tài khoản.");
            if (LaChinhMinh(tk) && tk.VaiTro != vaiTro)
                return (false, "Không thể tự đổi vai trò của mình.");

            tk.HoTen = hoTen.Trim();
            tk.VaiTro = vaiTro;
            if (matKhauMoi.Length > 0) tk.MatKhauHash = AuthService.BamMatKhau(matKhauMoi);
            return (true, "Đã cập nhật tài khoản.");
        });
    }

    public static (bool Ok, string Loi) DoiTrangThai(int id, string trangThai)
        => ThucHien(db =>
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return (false, "Không tìm thấy tài khoản.");
            if (LaChinhMinh(tk)) return (false, "Không thể khóa tài khoản đang đăng nhập.");

            tk.TrangThai = trangThai;
            return (true, trangThai == "Khoa" ? "Đã khóa tài khoản." : "Đã xác nhận / mở tài khoản.");
        });

    public static (bool Ok, string Loi) Xoa(int id)
        => ThucHien(db =>
        {
            var tk = db.TaiKhoans.Find(id);
            if (tk == null) return (false, "Không tìm thấy tài khoản.");
            if (LaChinhMinh(tk)) return (false, "Không thể xóa tài khoản đang đăng nhập.");

            db.TaiKhoans.Remove(tk);
            return (true, "Đã xóa tài khoản.");
        });

    private static bool LaChinhMinh(TaiKhoan tk)
        => string.Equals(tk.TenDangNhap, Session.TenDangNhap, StringComparison.OrdinalIgnoreCase);

    private static (bool Ok, string Loi) ThucHien(
        Func<QuanLyQuanAnContext, (bool Ok, string Loi)> viec)
    {
        if (!Session.LaQuanLy) return (false, "Chỉ quản lý được thực hiện thao tác này.");

        try
        {
            using var db = new QuanLyQuanAnContext();
            var kq = viec(db);
            if (kq.Ok) db.SaveChanges();
            return kq;
        }
        catch (Exception ex)
        {
            return (false, "Không lưu được.\n" + (ex.InnerException?.Message ?? ex.Message));
        }
    }
}
