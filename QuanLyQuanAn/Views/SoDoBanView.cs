using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình sơ đồ bàn: thống kê nhanh + lọc khu vực + danh sách bàn.
/// </summary>
public class SoDoBanView : UserControl
{
    private readonly DataService _data = DataService.Instance;
    private readonly FlowLayoutPanel _flow;
    private readonly ComboBox _cboKhuVuc;
    private readonly TextBox _txtTim;
    private readonly Label _lblTongBan;
    private readonly Label _lblBanTrong;
    private readonly Label _lblCoKhach;
    private readonly Label _lblDoanhThu;
    private readonly Label _noteTongBan;
    private readonly Label _noteBanTrong;
    private readonly Label _noteCoKhach;
    private readonly Label _noteDoanhThu;

    public SoDoBanView()
    {
        BackColor = Theme.Background;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Theme.Background,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ---- 4 thẻ thống kê nhanh ----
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

        var cardTong = Theme.CreateSummaryCard("Tổng số bàn", Theme.Blue, out _lblTongBan, out _noteTongBan);
        cardTong.Dock = DockStyle.Fill;
        cardTong.Margin = new Padding(0, 0, 14, 0);

        var cardTrong = Theme.CreateSummaryCard("Bàn đang trống", Theme.Green, out _lblBanTrong, out _noteBanTrong);
        cardTrong.Dock = DockStyle.Fill;
        cardTrong.Margin = new Padding(0, 0, 14, 0);

        var cardKhach = Theme.CreateSummaryCard("Bàn có khách", Theme.Accent, out _lblCoKhach, out _noteCoKhach);
        cardKhach.Dock = DockStyle.Fill;
        cardKhach.Margin = new Padding(0, 0, 14, 0);

        var cardDoanhThu = Theme.CreateSummaryCard("Doanh thu hôm nay", Theme.Purple, out _lblDoanhThu, out _noteDoanhThu);
        cardDoanhThu.Dock = DockStyle.Fill;
        cardDoanhThu.Margin = Padding.Empty;

        summary.Controls.Add(cardTong, 0, 0);
        summary.Controls.Add(cardTrong, 1, 0);
        summary.Controls.Add(cardKhach, 2, 0);
        summary.Controls.Add(cardDoanhThu, 3, 0);

        // ---- Thanh lọc ----
        var filterCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 12, 10),
            Margin = Padding.Empty
        };
        Theme.MakeRounded(filterCard, 10);

        var filterFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 680,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        var lblKhuVuc = Theme.CreateLabel("Khu vực", Theme.FontBold, Theme.Text);
        lblKhuVuc.AutoSize = true;
        lblKhuVuc.Margin = new Padding(0, 8, 6, 0);

        _cboKhuVuc = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 175,
            Font = Theme.FontBase,
            Margin = new Padding(0, 5, 18, 0)
        };
        _cboKhuVuc.SelectedIndexChanged += OnKhuVucChanged;

        var lblTim = Theme.CreateLabel("Tìm bàn", Theme.FontBold, Theme.Text);
        lblTim.AutoSize = true;
        lblTim.Margin = new Padding(0, 8, 6, 0);

        _txtTim = new TextBox
        {
            Width = 230,
            Font = Theme.FontBase,
            PlaceholderText = "Nhập tên bàn...",
            Margin = new Padding(0, 5, 0, 0)
        };
        _txtTim.TextChanged += (_, _) => BuildCards();

        filterFlow.Controls.Add(lblKhuVuc);
        filterFlow.Controls.Add(_cboKhuVuc);
        filterFlow.Controls.Add(lblTim);
        filterFlow.Controls.Add(_txtTim);

        var btnLamMoi = Theme.CreateButton("↻  Làm mới", Color.White, Theme.Text, 34, 8, Theme.Border);
        btnLamMoi.Dock = DockStyle.Right;
        btnLamMoi.Width = 122;
        btnLamMoi.Click += (_, _) => LoadData();

        var legend = Theme.CreateLabel("● Trống     ● Có khách", Theme.FontSmall, Theme.Muted, ContentAlignment.MiddleRight);
        legend.Dock = DockStyle.Right;
        legend.Width = 170;

        filterCard.Controls.Add(filterFlow);
        filterCard.Controls.Add(legend);
        filterCard.Controls.Add(btnLamMoi);

        // ---- Danh sách bàn ----
        _flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Theme.Background,
            Padding = new Padding(0, 12, 0, 0),
            Margin = Padding.Empty
        };

        root.Controls.Add(summary, 0, 0);
        root.Controls.Add(filterCard, 0, 2);
        root.Controls.Add(_flow, 0, 4);
        Controls.Add(root);

        LoadData();
    }

    private void LoadData()
    {
        string? dangChon = _cboKhuVuc.SelectedItem?.ToString();

        _cboKhuVuc.SelectedIndexChanged -= OnKhuVucChanged;
        _cboKhuVuc.Items.Clear();
        _cboKhuVuc.Items.Add("Tất cả khu vực");
        foreach (var khuVuc in _data.LayKhuVuc())
        {
            _cboKhuVuc.Items.Add(khuVuc);
        }

        _cboKhuVuc.SelectedItem = dangChon != null && _cboKhuVuc.Items.Contains(dangChon)
            ? dangChon
            : "Tất cả khu vực";
        _cboKhuVuc.SelectedIndexChanged += OnKhuVucChanged;

        var bans = _data.LayDanhSachBan();
        int trong = bans.Count(b => b.TrangThai == TrangThaiBan.Trong);
        int coKhach = bans.Count(b => b.TrangThai == TrangThaiBan.CoKhach);
        var homNay = _data.ThongKe(DateTime.Today, DateTime.Today);

        _lblTongBan.Text = bans.Count.ToString();
        _noteTongBan.Text = $"{_data.LayKhuVuc().Count} khu vực phục vụ";

        _lblBanTrong.Text = trong.ToString();
        _noteBanTrong.Text = "Sẵn sàng đón khách";

        _lblCoKhach.Text = coKhach.ToString();
        _noteCoKhach.Text = coKhach == 0 ? "Chưa có bàn nào mở" : "Đang phục vụ";

        _lblDoanhThu.Text = Theme.Tien(homNay.DoanhThu);
        _noteDoanhThu.Text = $"{homNay.SoHoaDon} hóa đơn đã thanh toán";

        BuildCards();
    }

    private void OnKhuVucChanged(object? sender, EventArgs e) => BuildCards();

    private void BuildCards()
    {
        _flow.SuspendLayout();
        foreach (Control control in _flow.Controls)
        {
            control.Dispose();
        }

        _flow.Controls.Clear();

        string khuVuc = _cboKhuVuc.SelectedItem?.ToString() ?? "Tất cả khu vực";
        string tuKhoa = _txtTim.Text.Trim();

        var bans = _data.LayDanhSachBan().AsEnumerable();
        if (khuVuc != "Tất cả khu vực")
        {
            bans = bans.Where(b => b.KhuVuc == khuVuc);
        }

        if (tuKhoa.Length > 0)
        {
            bans = bans.Where(b => b.Ten.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase));
        }

        var danhSach = bans.ToList();
        foreach (var ban in danhSach)
        {
            var hoaDon = _data.LayHoaDonDangMo(ban.Id);
            var card = new BanAnCard(ban, hoaDon);
            card.Chon += (_, _) => MoBan(ban);
            _flow.Controls.Add(card);
        }

        if (danhSach.Count == 0)
        {
            var empty = Theme.CreateLabel(
                "Không tìm thấy bàn phù hợp với bộ lọc.",
                Theme.FontBase,
                Theme.Muted,
                ContentAlignment.MiddleCenter);
            empty.Size = new Size(460, 80);
            empty.Margin = new Padding(4, 10, 0, 0);
            _flow.Controls.Add(empty);
        }

        _flow.ResumeLayout();
    }

    private void MoBan(BanAn ban)
    {
        try
        {
            var hoaDon = _data.MoBan(ban.Id);
            using var form = new GoiMonForm(ban, hoaDon);
            form.ShowDialog(FindForm());
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể mở bàn.\n\n" + ex.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
