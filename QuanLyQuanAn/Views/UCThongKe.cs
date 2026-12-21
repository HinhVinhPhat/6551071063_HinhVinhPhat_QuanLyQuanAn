using System.Globalization;
using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCThongKe : UserControl
{
    private readonly DataService _data = new();
    private bool _dangDoiNgay;

    private Label? _lblDoanhThu;
    private Label? _lblHoaDon;
    private Label? _lblMon;
    private Label? _lblTrungBinh;
    private ThongKe? _thongKeHienTai;
    private DateTime _tuDangXem;
    private DateTime _denDangXem;

    public UCThongKe()
    {
        InitializeComponent();

        colDoanhThu.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");

        TaoTheKpi();

        _dangDoiNgay = true;
        dtpTu.Value = DateTime.Today.AddDays(-6);
        dtpDen.Value = DateTime.Today;
        _dangDoiNgay = false;

        dtpTu.ValueChanged += (_, _) => { if (!_dangDoiNgay) NapDuLieu(); };
        dtpDen.ValueChanged += (_, _) => { if (!_dangDoiNgay) NapDuLieu(); };

        dgvTop.CellFormatting += DgvTop_CellFormatting;

        NapDuLieu();
    }

    private void TaoTheKpi()
    {
        _lblDoanhThu = ThemThe(0, "Doanh thu", "0đ");
        _lblHoaDon = ThemThe(1, "Số hóa đơn", "0");
        _lblMon = ThemThe(2, "Số món bán ra", "0");
        _lblTrungBinh = ThemThe(3, "Trung bình/hóa đơn", "0đ");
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
        tlpKpi.Controls.Add(pnl, cot, 0);
        return lblGiaTri;
    }

    /// <summary>Tải số liệu thống kê theo khoảng ngày đang chọn.</summary>
    public void NapDuLieu()
    {
        var tu = dtpTu.Value.Date;
        var den = dtpDen.Value.Date;

        if (tu > den)
        {
            (tu, den) = (den, tu);
            _dangDoiNgay = true;
            dtpTu.Value = tu;
            dtpDen.Value = den;
            _dangDoiNgay = false;
        }

        ThongKe thongKe;

        if (DataService.CoKetNoi())
        {
            try
            {
                thongKe = _data.LayThongKe(tu, den);
            }
            catch
            {
                thongKe = TaoThongKeMau(tu, den);
            }
        }
        else
        {
            thongKe = TaoThongKeMau(tu, den);
        }

        _thongKeHienTai = thongKe;
        _tuDangXem = tu;
        _denDangXem = den;

        if (_lblDoanhThu != null) _lblDoanhThu.Text = thongKe.DoanhThu.ToString("N0") + "đ";
        if (_lblHoaDon != null) _lblHoaDon.Text = thongKe.SoHoaDon.ToString("N0");
        if (_lblMon != null) _lblMon.Text = thongKe.SoMon.ToString("N0");
        if (_lblTrungBinh != null) _lblTrungBinh.Text = thongKe.TrungBinhHoaDon.ToString("N0") + "đ";

        bieuDo.NapDuLieu(thongKe.TheoNgay
            .Select(d => new BieuDoCot.Cot(d.Ngay.ToString("dd/MM"), d.DoanhThu)));

        dgvTop.Rows.Clear();
        foreach (var mon in thongKe.TopMon)
            dgvTop.Rows.Add(mon.TenMon, mon.SoLuong, mon.DoanhThu);

        if (thongKe.TopMon.Count > 0)
        {
            var best = thongKe.TopMon[0];
            lblTopTitle.Text = $"Top món bán chạy · ★ Best seller: {best.TenMon}";
            lblNote1.Text = $"• Bán chạy nhất: {best.TenMon} — {best.SoLuong:N0} món, " +
                            $"doanh thu {best.DoanhThu:N0}đ.";
            lblNote1.ForeColor = Theme.OrangeDark;
        }
        else
        {
            lblTopTitle.Text = "Top món bán chạy";
            lblNote1.Text = "• Chưa có dữ liệu bán hàng trong khoảng ngày đã chọn.";
            lblNote1.ForeColor = Theme.Muted;
        }

        lblChartSub.Text = $"{tu:dd/MM/yyyy} – {den:dd/MM/yyyy}";
    }

    private void DgvTop_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex != 0 || e.CellStyle == null) return;

        e.CellStyle.BackColor = Theme.OrangeSoft;
        e.CellStyle.Font = Theme.F(9f, FontStyle.Bold);
        e.CellStyle.ForeColor = Theme.OrangeDark;
    }

    private static ThongKe TaoThongKeMau(DateTime tu, DateTime den)
    {
        var theoNgay = new List<DoanhThuNgay>();
        var giaTri = new decimal[]
        {
            1250000, 1780000, 1420000, 2150000, 1690000, 2410000, 1980000
        };

        var i = 0;
        for (var ngay = tu; ngay <= den; ngay = ngay.AddDays(1))
        {
            theoNgay.Add(new DoanhThuNgay(ngay, giaTri[i % giaTri.Length]));
            i++;
        }

        var top = new List<MonBanChay>
        {
            new("Cơm tấm sườn bì", 32, 2080000),
            new("Phở bò tái nạm", 28, 1540000),
            new("Trà đá", 45, 225000),
            new("Bún bò Huế", 21, 1050000),
            new("Lẩu Thái hải sản", 6, 1134000)
        };

        var doanhThu = theoNgay.Sum(x => x.DoanhThu);
        const int soHoaDon = 48;

        return new ThongKe(
            doanhThu,
            soHoaDon,
            186,
            Math.Round(doanhThu / soHoaDon, 0),
            theoNgay,
            top);
    }

    private void DatKhoang(DateTime tu, DateTime den)
    {
        _dangDoiNgay = true;
        dtpTu.Value = tu;
        dtpDen.Value = den;
        _dangDoiNgay = false;
        NapDuLieu();
    }

    private void btnHomNay_Click(object? sender, EventArgs e)
        => DatKhoang(DateTime.Today, DateTime.Today);

    private void btn7Ngay_Click(object? sender, EventArgs e)
        => DatKhoang(DateTime.Today.AddDays(-6), DateTime.Today);

    private void btnThangNay_Click(object? sender, EventArgs e)
        => DatKhoang(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);

    private void btnInBaoCao_Click(object? sender, EventArgs e)
    {
        if (_thongKeHienTai == null)
            NapDuLieu();

        if (_thongKeHienTai != null)
            ThongKePrinter.XemTruoc(_thongKeHienTai, _tuDangXem, _denDangXem);
    }

    private void btnXem_Click(object? sender, EventArgs e) => NapDuLieu();
}
