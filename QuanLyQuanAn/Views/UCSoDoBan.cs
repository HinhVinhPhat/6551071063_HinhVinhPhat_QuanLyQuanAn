using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCSoDoBan : UserControl
{
    public event EventHandler<BanCard>? BanDuocChon;

    private readonly DataService _data = new();
    private readonly List<BanCard> _tatCa = new();
    private List<BanSoDo> _dsBan = new();

    private bool _ngoaiTuyen;
    private decimal _doanhThuHomNay;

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

        NapDuLieu();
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

    /// <summary>Tải lại toàn bộ sơ đồ bàn từ cơ sở dữ liệu.</summary>
    public void NapDuLieu()
    {
        _tatCa.Clear();
        flpBan.Controls.Clear();

        if (DataService.CoKetNoi())
        {
            try
            {
                _dsBan = _data.LaySoDoBan();
                _doanhThuHomNay = _data.LayDoanhThuHomNay();
                _ngoaiTuyen = false;
            }
            catch
            {
                _ngoaiTuyen = true;
                TaoDuLieuMau();
            }
        }
        else
        {
            _ngoaiTuyen = true;
            TaoDuLieuMau();
        }

        foreach (var ban in _dsBan)
            DungTheBan(ban);

        CapNhatKhuVuc();
        CapNhatThongKe();
        ApDungLoc();
    }

    private void TaoDuLieuMau()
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

        _dsBan = ds.Select((b, i) => new BanSoDo(new BanAn
        {
            Id = i + 1,
            Ten = b.Ten,
            KhuVuc = b.KhuVuc,
            SoCho = b.Cho,
            TrangThai = b.CoKhach ? "CoKhach" : "Trong"
        }, b.Mon, b.Tien)).ToList();

        _doanhThuHomNay = 2450000m;
    }

    private void DungTheBan(BanSoDo ban)
    {
        var card = new BanCard
        {
            BanId = ban.BanId,
            Tag = ban.BanId
        };
        card.CapNhat(ban.TenBan, ban.KhuVuc, ban.SoCho,
            ban.CoKhach, ban.SoMon, ban.TongTien);
        card.Click += (_, _) => BanDuocChon?.Invoke(this, card);

        if (Session.LaQuanLy && !_ngoaiTuyen)
            GanMenuBan(card, ban);

        _tatCa.Add(card);
        flpBan.Controls.Add(card);
    }

    private void GanMenuBan(BanCard card, BanSoDo ban)
    {
        var menu = new ContextMenuStrip();
        menu.Font = Theme.F(9f);

        var sua = new ToolStripMenuItem("Sửa bàn");
        sua.Click += (_, _) => SuaBan(ban);

        var xoa = new ToolStripMenuItem("Xóa bàn");
        xoa.ForeColor = Theme.Red;
        xoa.Click += (_, _) => XoaBan(ban);

        menu.Items.Add(sua);
        menu.Items.Add(xoa);

        card.ContextMenuStrip = menu;
        foreach (Control con in card.Controls)
            con.ContextMenuStrip = menu;
    }

    private void SuaBan(BanSoDo ban)
    {
        using var form = new FormBan(ban.Ban, _data.LayKhuVuc());
        if (form.ShowDialog(this) != DialogResult.OK) return;

        var kq = _data.SuaBan(ban.BanId, form.TenBan, form.KhuVuc, form.SoCho);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không lưu được", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    private void XoaBan(BanSoDo ban)
    {
        var traLoi = MessageBox.Show($"Xóa {ban.TenBan}?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (traLoi != DialogResult.Yes) return;

        var kq = _data.XoaBan(ban.BanId);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không xóa được", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    private void CapNhatKhuVuc()
    {
        var dangChon = cboKhuVuc.SelectedItem?.ToString();

        cboKhuVuc.Items.Clear();
        cboKhuVuc.Items.Add("Tất cả khu vực");

        foreach (var khuVuc in _dsBan.Select(b => b.KhuVuc).Distinct().OrderBy(x => x))
            cboKhuVuc.Items.Add(khuVuc);

        if (dangChon != null && cboKhuVuc.Items.Contains(dangChon))
            cboKhuVuc.SelectedItem = dangChon;
        else
            cboKhuVuc.SelectedIndex = 0;
    }

    public void CapNhatThongKe()
    {
        var tong = _tatCa.Count;
        var coKhach = _tatCa.Count(x => x.CoKhach);

        if (_lblTongBan != null) _lblTongBan.Text = tong.ToString();
        if (_lblBanTrong != null) _lblBanTrong.Text = (tong - coKhach).ToString();
        if (_lblCoKhach != null) _lblCoKhach.Text = coKhach.ToString();
        if (_lblDoanhThu != null) _lblDoanhThu.Text = _doanhThuHomNay.ToString("N0") + "đ";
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
        NapDuLieu();
    }

    private void btnThemBan_Click(object? sender, EventArgs e)
    {
        if (_ngoaiTuyen)
        {
            MessageBox.Show("Cần kết nối cơ sở dữ liệu để thêm bàn.",
                "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new FormBan(null, _data.LayKhuVuc());
        if (form.ShowDialog(this) != DialogResult.OK) return;

        var kq = _data.ThemBan(form.TenBan, form.KhuVuc, form.SoCho);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không thêm được bàn", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    public void ApDungPhanQuyen()
    {
        btnThemBan.Visible = Session.LaQuanLy;
    }
}
