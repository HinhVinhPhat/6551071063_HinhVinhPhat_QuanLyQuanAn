using System.Globalization;
using QuanLyQuanAn.Controls;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCThongKe : UserControl
{
    private Label? _lblDoanhThu;
    private Label? _lblHoaDon;
    private Label? _lblMon;
    private Label? _lblTrungBinh;

    public UCThongKe()
    {
        InitializeComponent();

        colDoanhThu.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");

        TaoTheKpi();
        NapBieuDo();
        NapTopMon();

        dtpTu.Value = DateTime.Today.AddDays(-6);
        dtpDen.Value = DateTime.Today;
    }

    private void TaoTheKpi()
    {
        _lblDoanhThu = ThemThe(0, "Doanh thu", "12.450.000đ");
        _lblHoaDon = ThemThe(1, "Số hóa đơn", "48");
        _lblMon = ThemThe(2, "Số món bán ra", "186");
        _lblTrungBinh = ThemThe(3, "Trung bình/hóa đơn", "259.000đ");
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

    private void NapBieuDo()
    {
        var duLieu = new List<BieuDoCot.Cot>
        {
            new("01/12", 1250000m),
            new("02/12", 1780000m),
            new("03/12", 1420000m),
            new("04/12", 2150000m),
            new("05/12", 1690000m),
            new("06/12", 2410000m),
            new("07/12", 1980000m)
        };

        bieuDo.NapDuLieu(duLieu);
    }

    private void NapTopMon()
    {
        var ds = new (string Ten, int SoLuong, decimal DoanhThu)[]
        {
            ("Cơm tấm sườn bì", 32, 2080000),
            ("Phở bò tái nạm", 28, 1540000),
            ("Trà đá", 45, 225000),
            ("Bún bò Huế", 21, 1050000),
            ("Lẩu Thái hải sản", 6, 1134000)
        };

        foreach (var m in ds)
            dgvTop.Rows.Add(m.Ten, m.SoLuong, m.DoanhThu);
    }

    private void ChonNhanh(int soNgay)
    {
        dtpTu.Value = DateTime.Today.AddDays(-(soNgay - 1));
        dtpDen.Value = DateTime.Today;
        // TODO (backend): tải lại số liệu theo khoảng ngày.
    }

    private void btnHomNay_Click(object? sender, EventArgs e) => ChonNhanh(1);

    private void btn7Ngay_Click(object? sender, EventArgs e) => ChonNhanh(7);

    private void btnThangNay_Click(object? sender, EventArgs e)
    {
        dtpTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpDen.Value = DateTime.Today;
    }

    private void btnXem_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Phần tải số liệu theo khoảng ngày sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
