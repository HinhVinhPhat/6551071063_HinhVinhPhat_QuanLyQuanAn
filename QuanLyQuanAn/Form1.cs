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
        var danhSachBan = _data.LaySoDoBan()
            .Select(b => new
            {
                b.Ban.Id,
                b.Ban.Ten,
                b.Ban.KhuVuc,
                b.Ban.SoCho,
                b.Ban.TrangThai
            })
            .ToList();

        dgvBan.DataSource = danhSachBan;
    }
}