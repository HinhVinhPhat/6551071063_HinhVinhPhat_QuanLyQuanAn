using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Controls;

/// <summary>
/// Thẻ hiển thị một bàn ăn trên sơ đồ bàn.
/// </summary>
public class BanAnCard : Panel
{
    private readonly BanAn _ban;
    private readonly HoaDon? _hoaDon;
    private bool _hover;

    public event EventHandler? Chon;

    public BanAn Ban => _ban;

    public BanAnCard(BanAn ban, HoaDon? hoaDon)
    {
        _ban = ban;
        _hoaDon = hoaDon;

        Size = new Size(232, 150);
        Margin = new Padding(0, 0, 16, 16);
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        Theme.EnableDoubleBuffer(this);
        Theme.MakeRounded(this, 12);

        bool coKhach = hoaDon != null;

        var lblTen = Theme.CreateLabel(ban.Ten, Theme.FontH2, Theme.Text);
        lblTen.SetBounds(18, 14, 120, 30);
        lblTen.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        var lblTrangThai = Theme.CreateLabel(
            coKhach ? "● Có khách" : "● Trống",
            Theme.FontSmall,
            coKhach ? Theme.Accent : Theme.Green,
            ContentAlignment.MiddleRight);
        lblTrangThai.SetBounds(128, 18, 86, 22);

        var lblThongTin = Theme.CreateLabel(
            $"{ban.SoCho} chỗ  ·  {ban.KhuVuc}",
            Theme.FontSmall,
            Theme.Muted);
        lblThongTin.SetBounds(18, 46, 196, 20);

        Controls.Add(lblTen);
        Controls.Add(lblTrangThai);
        Controls.Add(lblThongTin);

        if (coKhach && hoaDon != null)
        {
            var lblTong = Theme.CreateLabel(Theme.Tien(hoaDon.TongThanhToan), Theme.FontH3, Theme.Accent);
            lblTong.SetBounds(18, 92, 130, 24);

            var lblThoiGian = Theme.CreateLabel(ThoiGianMo(hoaDon.ThoiGianMo), Theme.FontSmall, Theme.Muted, ContentAlignment.MiddleRight);
            lblThoiGian.SetBounds(150, 95, 64, 20);

            var lblSoMon = Theme.CreateLabel($"{hoaDon.TongSoMon} món", Theme.FontSmall, Theme.Muted);
            lblSoMon.SetBounds(18, 116, 196, 18);

            Controls.Add(lblTong);
            Controls.Add(lblThoiGian);
            Controls.Add(lblSoMon);

            foreach (Control child in Controls)
            {
                child.Click += (_, _) => Chon?.Invoke(this, EventArgs.Empty);
            }
        }
        else
        {
            var lblGoiY = Theme.CreateLabel("Nhấn để gọi món  →", Theme.FontSmall, Color.FromArgb(156, 163, 175));
            lblGoiY.SetBounds(18, 104, 196, 20);
            Controls.Add(lblGoiY);

            foreach (Control child in Controls)
            {
                child.Click += (_, _) => Chon?.Invoke(this, EventArgs.Empty);
            }
        }

        Click += (_, _) => Chon?.Invoke(this, EventArgs.Empty);
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
        foreach (Control child in Controls)
        {
            child.MouseEnter += (_, _) => { _hover = true; Invalidate(); };
            child.MouseLeave += (_, _) => { _hover = false; Invalidate(); };
        }

        Paint += BanAnCard_Paint;
    }

    private static string ThoiGianMo(DateTime thoiGianMo)
    {
        var span = DateTime.Now - thoiGianMo;
        if (span.TotalMinutes < 1)
        {
            return "Vừa mở";
        }

        if (span.TotalHours < 1)
        {
            return $"{(int)span.TotalMinutes} phút";
        }

        return $"{(int)span.TotalHours}h {span.Minutes:D2}p";
    }

    private void BanAnCard_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        bool coKhach = _hoaDon != null;
        Color border = _hover ? Theme.Accent : (coKhach ? Color.FromArgb(247, 196, 151) : Theme.Border);
        float width = _hover ? 2f : 1f;

        using var path = Theme.RoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 12);
        using var pen = new Pen(border, width);
        e.Graphics.DrawPath(pen, path);

        // Vạch màu trạng thái bên trái thẻ bàn.
        using var stripe = Theme.RoundedPath(new Rectangle(1, 1, 8, Height - 3), 4);
        using var brush = new SolidBrush(coKhach ? Theme.Accent : Theme.Green);
        e.Graphics.FillPath(brush, stripe);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Không có tài nguyên cần giải phóng riêng.
        }

        base.Dispose(disposing);
    }
}
