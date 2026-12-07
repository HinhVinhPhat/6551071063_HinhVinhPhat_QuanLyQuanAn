using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình thống kê doanh thu và món bán chạy theo khoảng thời gian.
/// </summary>
public class ThongKeView : UserControl
{
    private readonly DataService _data = DataService.Instance;

    private readonly DateTimePicker _dtpTu;
    private readonly DateTimePicker _dtpDen;
    private readonly Label _lblDoanhThu;
    private readonly Label _lblSoHoaDon;
    private readonly Label _lblSoMon;
    private readonly Label _lblTrungBinh;
    private readonly Label _noteDoanhThu;
    private readonly Label _noteHoaDon;
    private readonly Label _noteMon;
    private readonly Label _noteTrungBinh;

    private readonly DataGridView _gridTopMon;
    private readonly DataGridView _gridTheoNgay;
    private readonly BarChartPanel _chart;
    private readonly Label _lblKhoangThoiGian;

    private bool _dangNap;

    public ThongKeView()
    {
        BackColor = Theme.Background;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Theme.Background,
            Margin = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 12));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ---------- Bộ lọc thời gian ----------
        var filterCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16, 9, 16, 9),
            Margin = Padding.Empty
        };
        Theme.MakeRounded(filterCard, 10);

        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White
        };

        var lblTu = Theme.CreateLabel("Từ ngày", Theme.FontBold, Theme.Text);
        lblTu.AutoSize = true;
        lblTu.Margin = new Padding(0, 8, 6, 0);

        _dtpTu = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Width = 126,
            Font = Theme.FontBase,
            Margin = new Padding(0, 5, 16, 0),
            Value = DateTime.Today.AddDays(-6)
        };

        var lblDen = Theme.CreateLabel("Đến ngày", Theme.FontBold, Theme.Text);
        lblDen.AutoSize = true;
        lblDen.Margin = new Padding(0, 8, 6, 0);

        _dtpDen = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Width = 126,
            Font = Theme.FontBase,
            Margin = new Padding(0, 5, 18, 0),
            Value = DateTime.Today
        };

        _dtpTu.ValueChanged += (_, _) =>
        {
            if (_dangNap)
            {
                return;
            }

            if (_dtpTu.Value.Date > _dtpDen.Value.Date)
            {
                _dangNap = true;
                _dtpDen.Value = _dtpTu.Value;
                _dangNap = false;
            }

            LoadData();
        };

        _dtpDen.ValueChanged += (_, _) =>
        {
            if (_dangNap)
            {
                return;
            }

            if (_dtpDen.Value.Date < _dtpTu.Value.Date)
            {
                _dangNap = true;
                _dtpTu.Value = _dtpDen.Value;
                _dangNap = false;
            }

            LoadData();
        };

        var btnHomNay = Theme.CreateButton("Hôm nay", Color.White, Theme.Text, 34, 7, Theme.Border);
        btnHomNay.Width = 92;
        btnHomNay.Margin = new Padding(0, 4, 8, 0);
        btnHomNay.Click += (_, _) => DatKhoang(DateTime.Today, DateTime.Today);

        var btnBayNgay = Theme.CreateButton("7 ngày qua", Color.White, Theme.Text, 34, 7, Theme.Border);
        btnBayNgay.Width = 108;
        btnBayNgay.Margin = new Padding(0, 4, 8, 0);
        btnBayNgay.Click += (_, _) => DatKhoang(DateTime.Today.AddDays(-6), DateTime.Today);

        var btnThang = Theme.CreateButton("Tháng này", Color.White, Theme.Text, 34, 7, Theme.Border);
        btnThang.Width = 108;
        btnThang.Margin = new Padding(0, 4, 8, 0);
        btnThang.Click += (_, _) => DatKhoang(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);

        filters.Controls.Add(lblTu);
        filters.Controls.Add(_dtpTu);
        filters.Controls.Add(lblDen);
        filters.Controls.Add(_dtpDen);
        filters.Controls.Add(btnHomNay);
        filters.Controls.Add(btnBayNgay);
        filters.Controls.Add(btnThang);

        _lblKhoangThoiGian = Theme.CreateLabel(string.Empty, Theme.FontSmall, Theme.Muted, ContentAlignment.MiddleRight);
        _lblKhoangThoiGian.Dock = DockStyle.Right;
        _lblKhoangThoiGian.Width = 300;

        filterCard.Controls.Add(filters);
        filterCard.Controls.Add(_lblKhoangThoiGian);

        // ---------- Thẻ tổng quan ----------
        var summary = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Theme.Background,
            Margin = Padding.Empty
        };
        for (int i = 0; i < 4; i++)
        {
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        var cardDoanhThu = Theme.CreateSummaryCard("Tổng doanh thu", Theme.Accent, out _lblDoanhThu, out _noteDoanhThu);
        cardDoanhThu.Dock = DockStyle.Fill;
        cardDoanhThu.Margin = new Padding(0, 0, 14, 0);

        var cardHoaDon = Theme.CreateSummaryCard("Số hóa đơn", Theme.Blue, out _lblSoHoaDon, out _noteHoaDon);
        cardHoaDon.Dock = DockStyle.Fill;
        cardHoaDon.Margin = new Padding(0, 0, 14, 0);

        var cardMon = Theme.CreateSummaryCard("Số món đã bán", Theme.Green, out _lblSoMon, out _noteMon);
        cardMon.Dock = DockStyle.Fill;
        cardMon.Margin = new Padding(0, 0, 14, 0);

        var cardTrungBinh = Theme.CreateSummaryCard("TB mỗi hóa đơn", Theme.Purple, out _lblTrungBinh, out _noteTrungBinh);
        cardTrungBinh.Dock = DockStyle.Fill;
        cardTrungBinh.Margin = Padding.Empty;

        summary.Controls.Add(cardDoanhThu, 0, 0);
        summary.Controls.Add(cardHoaDon, 1, 0);
        summary.Controls.Add(cardMon, 2, 0);
        summary.Controls.Add(cardTrungBinh, 3, 0);

        // ---------- Nội dung ----------
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Background,
            Margin = Padding.Empty
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Món bán chạy
        var topCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 12, 0)
        };
        Theme.MakeRounded(topCard, 12);

        var topLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 6));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        var topHeader = Theme.CreateLabel("MÓN BÁN CHẠY", Theme.FontH3, Theme.Text);
        topHeader.Dock = DockStyle.Fill;

        _gridTopMon = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
        Theme.StyleGrid(_gridTopMon);
        _gridTopMon.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Hang",
            HeaderText = "#",
            FillWeight = 10,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        _gridTopMon.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ten", HeaderText = "Món", FillWeight = 62 });
        _gridTopMon.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "SoLuong",
            HeaderText = "SL",
            FillWeight = 22,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        _gridTopMon.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DoanhThu",
            HeaderText = "Doanh thu",
            FillWeight = 38,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _gridTopMon.Columns["Ten"]!.DefaultCellStyle.Font = Theme.FontBold;

        var topNote = Theme.CreateLabel("Chỉ tính các hóa đơn đã thanh toán trong khoảng thời gian.", Theme.FontSmall, Theme.Muted);
        topNote.Dock = DockStyle.Fill;

        topLayout.Controls.Add(topHeader, 0, 0);
        topLayout.Controls.Add(_gridTopMon, 0, 2);
        topLayout.Controls.Add(topNote, 0, 3);
        topCard.Controls.Add(topLayout);

        // Doanh thu theo ngày
        var chartCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = Padding.Empty
        };
        Theme.MakeRounded(chartCard, 12);

        var chartLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 6));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 46));

        var chartHeader = Theme.CreateLabel("DOANH THU THEO NGÀY", Theme.FontH3, Theme.Text);
        chartHeader.Dock = DockStyle.Fill;

        _chart = new BarChartPanel { Dock = DockStyle.Fill };

        _gridTheoNgay = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
        Theme.StyleGrid(_gridTheoNgay);
        _gridTheoNgay.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ngay", HeaderText = "Ngày", FillWeight = 45 });
        _gridTheoNgay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "SoHoaDon",
            HeaderText = "Số hóa đơn",
            FillWeight = 30,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        _gridTheoNgay.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DoanhThu",
            HeaderText = "Doanh thu",
            FillWeight = 45,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });

        chartLayout.Controls.Add(chartHeader, 0, 0);
        chartLayout.Controls.Add(_chart, 0, 2);
        chartLayout.Controls.Add(_gridTheoNgay, 0, 4);
        chartCard.Controls.Add(chartLayout);

        content.Controls.Add(topCard, 0, 0);
        content.Controls.Add(chartCard, 1, 0);

        root.Controls.Add(filterCard, 0, 0);
        root.Controls.Add(summary, 0, 2);
        root.Controls.Add(content, 0, 4);
        Controls.Add(root);

        LoadData();
    }

    private void DatKhoang(DateTime tu, DateTime den)
    {
        _dangNap = true;
        _dtpTu.Value = tu;
        _dtpDen.Value = den;
        _dangNap = false;
        LoadData();
    }

    private void LoadData()
    {
        var tu = _dtpTu.Value.Date;
        var den = _dtpDen.Value.Date;
        if (tu > den)
        {
            (tu, den) = (den, tu);
        }

        var ketQua = _data.ThongKe(tu, den);

        _lblDoanhThu.Text = Theme.Tien(ketQua.DoanhThu);
        _lblSoHoaDon.Text = ketQua.SoHoaDon.ToString();
        _lblSoMon.Text = ketQua.SoMonDaBan.ToString();
        _lblTrungBinh.Text = Theme.Tien(ketQua.TrungBinhMoiHoaDon);

        _noteDoanhThu.Text = "Đã thanh toán trong kỳ";
        _noteHoaDon.Text = "Hóa đơn hoàn tất";
        _noteMon.Text = "Tổng số lượng món";
        _noteTrungBinh.Text = "Doanh thu / hóa đơn";
        _lblKhoangThoiGian.Text = $"{tu:dd/MM/yyyy}  →  {den:dd/MM/yyyy}  ·  {ketQua.SoHoaDon} hóa đơn";

        _gridTopMon.Rows.Clear();
        for (int i = 0; i < ketQua.TopMon.Count; i++)
        {
            var mon = ketQua.TopMon[i];
            _gridTopMon.Rows.Add(i + 1, mon.TenMon, mon.SoLuong, Theme.Tien(mon.DoanhThu));
        }

        _gridTheoNgay.Rows.Clear();
        foreach (var ngay in ketQua.TheoNgay)
        {
            _gridTheoNgay.Rows.Add(ngay.Ngay.ToString("dd/MM/yyyy"), ngay.SoHoaDon, Theme.Tien(ngay.DoanhThu));
        }

        _chart.SetData(ketQua.TheoNgay);
    }
}
