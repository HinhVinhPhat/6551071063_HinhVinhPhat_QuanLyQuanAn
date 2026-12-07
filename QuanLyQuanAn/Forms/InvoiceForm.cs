using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Forms;

/// <summary>
/// Màn hình xem hóa đơn / phiếu tạm tính và mở hộp thoại in.
/// </summary>
public class InvoiceForm : Form
{
    private readonly HoaDon _hoaDon;
    private readonly bool _tamTinh;
    private readonly RichTextBox _rtb;

    public InvoiceForm(HoaDon hoaDon, bool tamTinh)
    {
        _hoaDon = hoaDon;
        _tamTinh = tamTinh;

        Text = tamTinh ? "Phiếu tạm tính" : "Hóa đơn thanh toán";
        Size = new Size(720, 820);
        MinimumSize = new Size(640, 700);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Theme.Background;
        Font = Theme.FontBase;

        // Header
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Theme.Navy
        };

        var title = Theme.CreateLabel(
            tamTinh ? "PHIẾU TẠM TÍNH" : "HÓA ĐƠN THANH TOÁN",
            new Font("Segoe UI", 16F, FontStyle.Bold),
            Color.White);
        title.SetBounds(24, 12, 520, 32);

        var sub = Theme.CreateLabel(
            $"{_hoaDon.TenBan}  ·  Order #{_hoaDon.Id:0000}" + (tamTinh ? "  ·  Chưa thanh toán" : "  ·  Đã thanh toán"),
            Theme.FontSmall,
            Color.FromArgb(170, 184, 198));
        sub.SetBounds(26, 45, 620, 20);

        header.Controls.Add(title);
        header.Controls.Add(sub);

        // Vùng hóa đơn
        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 18, 24, 10),
            BackColor = Theme.Background
        };

        var receipt = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(24, 18, 24, 18)
        };
        Theme.MakeRounded(receipt, 10);

        _rtb = new RichTextBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            BackColor = Color.White,
            Font = new Font("Consolas", 10.5F),
            DetectUrls = false,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            WordWrap = false
        };
        receipt.Controls.Add(_rtb);
        content.Controls.Add(receipt);

        // Nút thao tác
        var bottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 74,
            BackColor = Theme.Background,
            Padding = new Padding(24, 14, 24, 14)
        };

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 400,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Theme.Background
        };

        var btnDong = Theme.CreateButton("Đóng", Color.White, Theme.Text, 44, 8, Theme.Border);
        btnDong.Width = 110;
        btnDong.Margin = new Padding(0, 0, 10, 0);
        btnDong.Click += (_, _) => Close();

        var btnIn = Theme.CreateButton("In " + (tamTinh ? "phiếu" : "hóa đơn"), Theme.Accent, Color.White, 44, 8);
        btnIn.Width = 190;
        btnIn.Click += (_, _) => HoaDonPrinter.ShowPreview(this, _hoaDon, _tamTinh);

        actions.Controls.Add(btnDong);
        actions.Controls.Add(btnIn);
        bottom.Controls.Add(actions);

        Controls.Add(content);
        Controls.Add(bottom);
        Controls.Add(header);

        BuildReceipt();
    }

    private void BuildReceipt()
    {
        _rtb.Clear();

        var navy = Theme.Navy;
        var muted = Theme.Muted;
        var text = Theme.Text;
        var accent = Theme.Accent;

        AddLine(HoaDonPrinter.TenQuan, new Font("Segoe UI", 17F, FontStyle.Bold), navy, HorizontalAlignment.Center);
        AddLine(HoaDonPrinter.DiaChi, new Font("Consolas", 9F), muted, HorizontalAlignment.Center);
        AddLine(HoaDonPrinter.DienThoai, new Font("Consolas", 9F), muted, HorizontalAlignment.Center);
        AddLine(new string('─', 46), new Font("Consolas", 9F), Theme.Border, HorizontalAlignment.Center);
        AddLine(_tamTinh ? "PHIẾU TẠM TÍNH" : "HÓA ĐƠN THANH TOÁN", new Font("Segoe UI", 12F, FontStyle.Bold), text, HorizontalAlignment.Center);
        AddLine($"Số: HD{_hoaDon.Id:0000}", new Font("Consolas", 9.5F), muted, HorizontalAlignment.Center);
        AddLine(string.Empty, new Font("Consolas", 5F), text, HorizontalAlignment.Left);
        AddLine($"Bàn: {_hoaDon.TenBan}", new Font("Consolas", 10F), text, HorizontalAlignment.Left);
        AddLine($"Mở lúc: {_hoaDon.ThoiGianMo:dd/MM/yyyy HH:mm}", new Font("Consolas", 10F), text, HorizontalAlignment.Left);
        if (_hoaDon.ThoiGianThanhToan.HasValue)
        {
            AddLine($"Thanh toán: {_hoaDon.ThoiGianThanhToan:dd/MM/yyyy HH:mm}", new Font("Consolas", 10F), text, HorizontalAlignment.Left);
        }

        AddLine($"Thu ngân: {HoaDonPrinter.ThuNgan}", new Font("Consolas", 10F), text, HorizontalAlignment.Left);
        AddLine($"Trạng thái: {(_hoaDon.DaThanhToan ? "Đã thanh toán" : "Chưa thanh toán")}", new Font("Consolas", 9.5F), _hoaDon.DaThanhToan ? Theme.Green : Theme.Red, HorizontalAlignment.Left);
        AddLine(new string('─', 46), new Font("Consolas", 9F), Theme.Border, HorizontalAlignment.Center);
        AddLine("Món", new Font("Consolas", 9F, FontStyle.Bold), muted, HorizontalAlignment.Left);

        foreach (var dong in _hoaDon.ChiTiet)
        {
            AddLine(dong.TenMon, new Font("Consolas", 10F, FontStyle.Bold), text, HorizontalAlignment.Left);
            string dongTien = $"   {dong.SoLuong,2} x {Theme.Tien(dong.DonGia),10}   {Theme.Tien(dong.ThanhTien),14}";
            AddLine(dongTien, new Font("Consolas", 9.5F), muted, HorizontalAlignment.Left);
            if (!string.IsNullOrWhiteSpace(dong.GhiChu))
            {
                AddLine($"   * {dong.GhiChu}", new Font("Consolas", 8.5F), muted, HorizontalAlignment.Left);
            }
        }

        AddLine(new string('─', 46), new Font("Consolas", 9F), Theme.Border, HorizontalAlignment.Center);
        AddLine($"{"Tạm tính",-28}{Theme.Tien(_hoaDon.TamTinh),16}", new Font("Consolas", 10F), text, HorizontalAlignment.Left);
        if (_hoaDon.GiamGiaPhanTram > 0)
        {
            AddLine($"{"Giảm giá (" + _hoaDon.GiamGiaPhanTram.ToString("0.#") + "%)",-28}{"-" + Theme.Tien(_hoaDon.TienGiam),16}", new Font("Consolas", 10F), muted, HorizontalAlignment.Left);
        }

        if (_hoaDon.VATPhanTram > 0)
        {
            AddLine($"{"VAT (" + _hoaDon.VATPhanTram.ToString("0.#") + "%)",-28}{"+" + Theme.Tien(_hoaDon.TienVAT),16}", new Font("Consolas", 10F), muted, HorizontalAlignment.Left);
        }

        AddLine(new string('─', 46), new Font("Consolas", 9F), Theme.Border, HorizontalAlignment.Center);
        AddLine($"{"TỔNG THANH TOÁN",-24}{Theme.Tien(_hoaDon.TongThanhToan),20}", new Font("Consolas", 12.5F, FontStyle.Bold), accent, HorizontalAlignment.Left);
        AddLine(string.Empty, new Font("Consolas", 5F), text, HorizontalAlignment.Left);
        AddLine("Hình thức thanh toán: Tiền mặt", new Font("Consolas", 9F), muted, HorizontalAlignment.Left);
        AddLine(string.Empty, new Font("Consolas", 5F), text, HorizontalAlignment.Left);
        AddLine("Cảm ơn quý khách và hẹn gặp lại!", new Font("Segoe UI", 10F, FontStyle.Italic), muted, HorizontalAlignment.Center);
        AddLine("Hóa đơn được tạo bởi ứng dụng Quản Lý Quán Ăn", new Font("Segoe UI", 8F), muted, HorizontalAlignment.Center);

        // Đưa vị trí xem về đầu hóa đơn sau khi thêm nội dung.
        _rtb.SelectionStart = 0;
        _rtb.SelectionLength = 0;
        _rtb.ScrollToCaret();
    }

    private void AddLine(string text, Font font, Color color, HorizontalAlignment align)
    {
        _rtb.SelectionStart = _rtb.TextLength;
        _rtb.SelectionLength = 0;
        _rtb.SelectionFont = font;
        _rtb.SelectionColor = color;
        _rtb.SelectionAlignment = align;
        _rtb.AppendText(text + Environment.NewLine);
    }
}
