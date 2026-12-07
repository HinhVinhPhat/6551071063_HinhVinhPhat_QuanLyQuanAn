using QuanLyQuanAn.Services;

namespace QuanLyQuanAn;

public partial class Form1 : Form
{
    private readonly DataService _data = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        var danhSachBan = _data.LayDanhSachBan()
            .Select(b => new
            {
                b.Id,
                b.Ten,
                b.KhuVuc,
                b.SoCho,
                b.TrangThai
            })
            .ToList();

        dgvBan.DataSource = danhSachBan;
    }
}