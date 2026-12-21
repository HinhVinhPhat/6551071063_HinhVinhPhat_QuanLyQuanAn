using Microsoft.EntityFrameworkCore;

namespace QuanLyQuanAn.Models;

public partial class QuanLyQuanAnContext
{
    /// <summary>
    /// File cơ sở dữ liệu SQLite đặt cạnh file chạy (.exe) để dữ liệu luôn đi kèm ứng dụng.
    /// </summary>
    public static string DuongDanDatabase { get; } =
        Path.Combine(AppContext.BaseDirectory, "QuanLyQuanAn.db");

    private static string ConnectionString =>
        $"Data Source={DuongDanDatabase};Cache=Shared";

    public QuanLyQuanAnContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(ConnectionString);
        }
    }
}
