using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCSoDoBan : UserControl
{
    public event EventHandler<BanCard>? BanDuocChon;

    private readonly List<BanCard> _tatCa = new();
    private Label? _lblTongBan;
    private Label? _lblBanTrong;
    private Label? _lblCoKhach;
    private Label? _lblDoanhThu;

    public UCSoDoBan()
    {
        InitializeComponent();
        TaoTheThongKe();

        cboKhuVuc.Items.Add("Tất cả khu vực");
        cboKhuVuc.SelectedIndex = 0;

        NapDuLieuMau();

        foreach (var kv in new[] { "Tầng trệt", "Tầng 1", "Sân vườn", "Phòng VIP" })
            cboKhuVuc.Items.Add(kv);
    }

    private void TaoTheThongKe()
    {
        var dinhNghia = new (string TieuDe, string GiaTri)[]
        {
            ("Tổng bàn", "0"),
            ("Bàn trống", "0"),
            ("Bàn có khách", "0"),
            ("Doanh thu hôm nay", "0đ")
        };

        _lblTongBan = ThemThe(0, dinhNghia[0].TieuDe, dinhNghia[0].GiaTri);
        _lblBanTrong = ThemThe(1, dinhNghia[1].TieuDe, dinhNghia[1].GiaTri);
        _lblCoKhach = ThemThe(2, dinhNghia[2].TieuDe, dinhNghia[2].GiaTri);
        _lblDoanhThu = ThemThe(3, dinhNghia[3].TieuDe, dinhNghia[3].GiaTri);
    }

    private Label ThemThe(int cot, string tieuDe, string giaTri)
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Card,
            Margin = new Padding(0, 0, 10, 0)
        };

        var lblTieuDe = Theme.Label(tieuDe, 8.5f, Theme.Muted);
        lblTieuDe.Location = new Point(16, 14);

        var lblGiaTri = Theme.Label(giaTri, 15f, Theme.TextColor, FontStyle.Bold);
        lblGiaTri.Location = new Point(15, 40);

        pnl.Controls.Add(lblGiaTri);
        pnl.Controls.Add(lblTieuDe);
        tlpStats.Controls.Add(pnl, cot, 0);
        return lblGiaTri;
    }

    private void NapDuLieuMau()
    {
        var ds = new (string Ten, string KhuVuc, int Cho, bool CoKhach, int Mon, decimal Tien)[]
        {
            ("Bàn 01", "Tầng trệt", 4, false, 0, 0),
            ("Bàn 02", "Tầng trệt", 4, true, 3, 245000),
            ("Bàn 03", "Tầng trệt", 4, false, 0, 0),
            ("Bàn 04", "Tầng trệt", 2, true, 2, 120000),
            ("Bàn 05", "Tầng 1", 4, true, 3, 245000),
            ("Bàn 06", "Tầng 1", 4, false, 0, 0),
            ("Bàn 07", "Tầng 1", 6, true, 5, 410000),
            ("Bàn 08", "Tầng 1", 6, false, 0, 0),
            ("Bàn 09", "Sân vườn", 6, false, 0, 0),
            ("Bàn 10", "Sân vườn", 6, true, 4, 320000),
            ("Bàn 11", "Phòng VIP", 8, false, 0, 0),
            ("Bàn 12", "Phòng VIP", 10, false, 0, 0)
        };

        for (var i = 0; i < ds.Length; i++)
        {
            var b = ds[i];
            ThemBan(i + 1, b.Ten, b.KhuVuc, b.Cho, b.CoKhach, b.Mon, b.Tien);
        }
    }

    public void XoaHetBan()
    {
        _tatCa.Clear();
        flpBan.Controls.Clear();
    }

    public void ThemBan(int id, string ten, string khuVuc, int soCho,
        bool coKhach, int soMon, decimal tongTien)
    {
        var card = new BanCard
        {
            BanId = id,
            Tag = id
        };
        card.CapNhat(ten, khuVuc, soCho, coKhach, soMon, tongTien);
        card.Click += (_, _) => BanDuocChon?.Invoke(this, card);

        _tatCa.Add(card);
        flpBan.Controls.Add(card);
        CapNhatThongKe();
        ApDungLoc();
    }

    public void CapNhatThongKe()
    {
        var tong = _tatCa.Count;
        var coKhach = _tatCa.Count(x => x.CoKhach);
        var homNay = 2450000m;

        if (_lblTongBan != null) _lblTongBan.Text = tong.ToString();
        if (_lblBanTrong != null) _lblBanTrong.Text = (tong - coKhach).ToString();
        if (_lblCoKhach != null) _lblCoKhach.Text = coKhach.ToString();
        if (_lblDoanhThu != null) _lblDoanhThu.Text = homNay.ToString("N0") + "đ";
    }

    private void ApDungLoc()
    {
        if (flpBan.Controls.Count == 0) return;

        var tuKhoa = txtTim.Text.Trim().ToLowerInvariant();
        var khuVuc = cboKhuVuc.SelectedIndex <= 0 ? null : cboKhuVuc.SelectedItem?.ToString();

        foreach (var card in _tatCa)
        {
            var khopTuKhoa = string.IsNullOrEmpty(tuKhoa) ||
                             card.TenBan.ToLowerInvariant().Contains(tuKhoa);
            var khopKhuVuc = khuVuc == null || card.KhuVuc == khuVuc;
            card.Visible = khopTuKhoa && khopKhuVuc;
        }
    }

    private void txtTim_TextChanged(object? sender, EventArgs e) => ApDungLoc();

    private void cboKhuVuc_SelectedIndexChanged(object? sender, EventArgs e) => ApDungLoc();

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        txtTim.Clear();
        cboKhuVuc.SelectedIndex = 0;
        ApDungLoc();
    }

    private void btnThemBan_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Form thêm bàn sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void ApDungPhanQuyen()
    {
        btnThemBan.Visible = Session.LaQuanLy;
    }
}
