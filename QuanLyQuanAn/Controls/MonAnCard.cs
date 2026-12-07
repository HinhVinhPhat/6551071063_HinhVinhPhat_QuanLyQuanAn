using System.Drawing.Drawing2D;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Controls;

/// <summary>
/// Thẻ món ăn trong thực đơn của màn hình gọi món.
/// </summary>
public class MonAnCard : Button
{
    private readonly MonAn _mon;
    private bool _hover;

    public MonAnCard(MonAn mon)
    {
        _mon = mon;
        Size = new Size(198, 86);
        Margin = new Padding(0, 0, 10, 10);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        TabStop = false;
        Text = mon.Ten;
        AccessibleName = mon.Ten;
        Theme.EnableDoubleBuffer(this);
        Theme.MakeRounded(this, 10);

        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(_hover ? Theme.AccentLight : Color.White);

        using var path = Theme.RoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 10);
        using var pen = new Pen(_hover ? Theme.Accent : Theme.Border, _hover ? 1.6f : 1f);
        e.Graphics.DrawPath(pen, path);

        var tenRect = new Rectangle(14, 12, Width - 54, 40);
        TextRenderer.DrawText(
            e.Graphics,
            _mon.Ten,
            Theme.FontBold,
            tenRect,
            Theme.Text,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(
            e.Graphics,
            Theme.Tien(_mon.DonGia),
            new Font("Segoe UI", 10.5F, FontStyle.Bold),
            new Rectangle(14, 56, Width - 60, 22),
            Theme.Accent,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        TextRenderer.DrawText(
            e.Graphics,
            _mon.DonVi,
            Theme.FontSmall,
            new Rectangle(Width - 52, 58, 40, 18),
            Theme.Muted,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        var circle = new Rectangle(Width - 38, 13, 24, 24);
        using var circleBrush = new SolidBrush(_hover ? Theme.Accent : Theme.AccentLight);
        e.Graphics.FillEllipse(circleBrush, circle);
        TextRenderer.DrawText(
            e.Graphics,
            "+",
            new Font("Segoe UI", 12F, FontStyle.Bold),
            circle,
            _hover ? Color.White : Theme.Accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
