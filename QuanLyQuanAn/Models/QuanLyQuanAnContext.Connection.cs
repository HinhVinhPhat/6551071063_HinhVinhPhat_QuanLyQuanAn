using Microsoft.EntityFrameworkCore;

namespace QuanLyQuanAn.Models;

public partial class QuanLyQuanAnContext
{
    private const string ConnectionString =
     @"Server=.\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=True;TrustServerCertificate=True;";
    public QuanLyQuanAnContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }
}