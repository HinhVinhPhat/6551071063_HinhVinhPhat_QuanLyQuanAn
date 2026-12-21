using System.Globalization;
using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;
using QuanLyQuanAn.Views;

namespace QuanLyQuanAn.Forms;

public partial class MainForm : Form
{
    private readonly UCSoDoBan _soDoBan = new();
    private readonly UCThucDon _thucDon = new();
    private readonly UCThongKe _thongKe = new();
    private readonly UCQuanTri _quanTri = new();
    private readonly UCBep _bep = new();
    private UCGoiMon? _goiMon;

    /// <summary>True khi người dùng bấm Đăng xuất (để quay lại form đăng nhập).</summary>
    public bool DaDangXuat { get; private set; }

    public MainForm()
    {
        InitializeComponent();

        KeyPreview = true;
        KeyDown += MainForm_KeyDown;

        pnlContent.Controls.Add(_thongKe);
        pnlContent.Controls.Add(_thucDon);
        pnlContent.Controls.Add(_bep);
        pnlContent.Controls.Add(_soDoBan);
        pnlContent.Controls.Add(_quanTri);

        foreach (Control c in pnlContent.Controls)
            c.Dock = DockStyle.Fill;

        _soDoBan.BanDuocChon += SoDoBan_BanDuocChon;

        HienThiThongTin();
        ApDungPhanQuyen();
        MoManHinh(_soDoBan, btnSoDo, "Sơ đồ bàn", "Theo dõi bàn trống và bàn có khách");
    }

    private void HienThiThongTin()
    {
        lblTenUser.Text = string.IsNullOrWhiteSpace(Session.HoTen) ? "Khách" : Session.HoTen;
        lblVaiTro.Text = Session.LaQuanLy ? "● Quản lý" : "● Nhân viên";
        lblMssv.Text = "6551071063 · CQ.65.CNTT";
        lblNgay.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy",
            new CultureInfo("vi-VN"));

        var tu = lblTenUser.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        lblAvatar.Text = tu.Length >= 2
            ? $"{tu[^2][0]}{tu[^1][0]}"
            : lblTenUser.Text[..Math.Min(2, lblTenUser.Text.Length)].ToUpperInvariant();
    }

    private void ApDungPhanQuyen()
    {
        btnThongKe.Visible = Session.LaQuanLy;
        btnQuanTri.Visible = Session.LaQuanLy;
        _soDoBan.ApDungPhanQuyen();
        _thucDon.ApDungPhanQuyen();
    }

    private void MoManHinh(UserControl manHinh, Button nut, string tieuDe, string phuDe)
    {
        foreach (Control c in pnlContent.Controls)
            c.Visible = ReferenceEquals(c, manHinh);

        manHinh.BringToFront();

        lblTitle.Text = tieuDe;
        lblSub.Text = phuDe;

        Theme.SetNavActive(btnSoDo, ReferenceEquals(nut, btnSoDo));
        Theme.SetNavActive(btnThucDon, ReferenceEquals(nut, btnThucDon));
        Theme.SetNavActive(btnBep, ReferenceEquals(nut, btnBep));
        Theme.SetNavActive(btnThongKe, ReferenceEquals(nut, btnThongKe));
        Theme.SetNavActive(btnQuanTri, ReferenceEquals(nut, btnQuanTri));
    }

    private void btnSoDo_Click(object? sender, EventArgs e)
    {
        _soDoBan.NapDuLieu();
        MoManHinh(_soDoBan, btnSoDo, "Sơ đồ bàn", "Theo dõi bàn trống và bàn có khách");
    }

    private void btnThucDon_Click(object? sender, EventArgs e)
    {
        _thucDon.NapDuLieu();

        if (!Session.LaQuanLy)
        {
            MoManHinh(_thucDon, btnThucDon, "Thực đơn", "Xem danh sách món (chỉ xem)");
            return;
        }

        MoManHinh(_thucDon, btnThucDon, "Quản lý thực đơn", "Thêm, sửa, xóa và ngừng bán món");
    }

    private void btnThongKe_Click(object? sender, EventArgs e)
    {
        _thongKe.NapDuLieu();
        MoManHinh(_thongKe, btnThongKe, "Thống kê doanh thu", "Chỉ tính hóa đơn đã thanh toán");
    }

    private void btnBep_Click(object? sender, EventArgs e)
    {
        _bep.NapDuLieu();
        MoManHinh(_bep, btnBep, "Bếp", "Món đang chờ chế biến và món đã sẵn sàng");
    }

    private void btnQuanTri_Click(object? sender, EventArgs e)
    {
        _quanTri.NapDuLieu();
        MoManHinh(_quanTri, btnQuanTri, "Quản trị",
            "Khuyến mãi, chuyển khoản và tài khoản nhân viên");
    }

    private void SoDoBan_BanDuocChon(object? sender, BanCard card)
        => MoGoiMon(card.BanId, card.TenBan, card.KhuVuc, card.SoCho, card.CoKhach);

    public void MoGoiMon(int banId, string tenBan, string khuVuc, int soCho, bool coKhach)
    {
        if (_goiMon == null)
        {
            _goiMon = new UCGoiMon();
            _goiMon.Dock = DockStyle.Fill;
            _goiMon.DaThanhToan += (_, _) => btnSoDo.PerformClick();
            _goiMon.QuayVe += (_, _) => btnSoDo.PerformClick();
            _goiMon.MoBanKhac += (_, ban) =>
                MoGoiMon(ban.BanId, ban.TenBan, ban.KhuVuc, ban.SoCho, ban.CoKhach);
            pnlContent.Controls.Add(_goiMon);
        }

        _goiMon.NapBan(banId, tenBan, khuVuc, soCho, coKhach);

        foreach (Control c in pnlContent.Controls)
            c.Visible = ReferenceEquals(c, _goiMon);

        _goiMon.BringToFront();
        lblTitle.Text = "Gọi món · " + tenBan;
        lblSub.Text = $"{khuVuc} · {(coKhach ? "Đang có khách" : "Bàn trống")}";
        Theme.SetNavActive(btnSoDo, true);
        Theme.SetNavActive(btnThucDon, false);
        Theme.SetNavActive(btnBep, false);
        Theme.SetNavActive(btnThongKe, false);
        Theme.SetNavActive(btnQuanTri, false);
    }

    public void MoThucDon() => btnThucDon.PerformClick();

    public void MoThongKe() => btnThongKe.PerformClick();

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.F1:
                btnSoDo.PerformClick();
                break;
            case Keys.F2:
                btnThucDon.PerformClick();
                break;
            case Keys.F3:
                btnBep.PerformClick();
                break;
            case Keys.F4:
                if (Session.LaQuanLy) btnThongKe.PerformClick();
                break;
            case Keys.F5:
                if (Session.LaQuanLy) btnQuanTri.PerformClick();
                break;
        }
    }

    private void btnDangXuat_Click(object? sender, EventArgs e)
    {
        var traLoi = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận đăng xuất",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (traLoi != DialogResult.Yes) return;

        Session.DangXuat();
        DaDangXuat = true;
        Close();
    }
}
