using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

public class DataService
{
    public List<BanAn> LayDanhSachBan()
    {
        using var db = new QuanLyQuanAnContext();

        return db.BanAns
            .OrderBy(b => b.Id)
            .ToList();
    }

    public List<string> LayKhuVuc()
    {
        using var db = new QuanLyQuanAnContext();

        return db.BanAns
            .Select(b => b.KhuVuc)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }

    public List<MonAn> LayThucDon(bool chiMonDangBan = false)
    {
        using var db = new QuanLyQuanAnContext();

        var query = db.MonAns.AsQueryable();

        if (chiMonDangBan)
        {
            query = query.Where(m => m.DangBan);
        }

        return query
            .OrderBy(m => m.Loai)
            .ThenBy(m => m.Ten)
            .ToList();
    }

    public HoaDon? LayHoaDonDangMo(int banId)
    {
        using var db = new QuanLyQuanAnContext();

        return db.HoaDons
            .Include(h => h.ChiTietHoaDons)
            .FirstOrDefault(h => h.BanId == banId && !h.DaThanhToan);
    }
}