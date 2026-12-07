using System.Drawing.Drawing2D;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Controls;

/// <summary>
/// Biểu đồ cột đơn giản vẽ doanh thu theo ngày bằng GDI+.
/// </summary>
public class BarChartPanel : Panel
{
    private List<DoanhThuTheoNgay> _duLieu = new();

    public BarChartPanel()
    {
        BackColor = Color.White;
        DoubleBuffered = true;
        Resize += (_, _) => Invalidate();
    }

    public void SetData(IEnumerable<DoanhThuTheoNgay> duLieu)
    {
        _duLieu = duLieu.ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (_duLieu.Count == 0)
        {
            TextRenderer.DrawText(
                g,
                "Chưa có dữ liệu doanh thu",
                Theme.FontBase,
                ClientRectangle,
                Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        const int left = 62;
        const int top = 22;
        const int right = 16;
        const int bottom = 40;

        var plot = new Rectangle(left, top, Math.Max(10, Width - left - right), Math.Max(10, Height - top - bottom));
        if (plot.Width <= 5 || plot.Height <= 5)
        {
            return;
        }

        decimal max = _duLieu.Max(x => x.DoanhThu);
        if (max <= 0)
        {
            max = 1;
        }

        // Làm tròn mốc trên cho dễ nhìn.
        decimal buoc = max / 4m;
        decimal scaleMax = max;
        if (buoc > 0)
        {
            decimal donVi = buoc >= 1_000_000 ? 1_000_000m : (buoc >= 100_000 ? 100_000m : 10_000m);
            decimal lamTron = Math.Ceiling(buoc / donVi) * donVi;
            scaleMax = lamTron * 4;
        }

        using var penGrid = new Pen(Color.FromArgb(235, 238, 242), 1f);
        using var penAxis = new Pen(Theme.Border, 1f);
        using var brushText = new SolidBrush(Theme.Muted);
        using var brushBar = new SolidBrush(Theme.Accent);
        using var brushBarNhat = new SolidBrush(Color.FromArgb(255, 195, 143));
        using var fontNho = new Font("Segoe UI", 7.5F);

        for (int i = 0; i <= 4; i++)
        {
            float y = plot.Bottom - plot.Height * i / 4f;
            g.DrawLine(penGrid, plot.Left, y, plot.Right, y);

            decimal value = scaleMax * i / 4m;
            string label = value >= 1_000_000
                ? $"{value / 1_000_000m:0.#}tr"
                : $"{value / 1_000m:0}k";
            var size = g.MeasureString(label, fontNho);
            g.DrawString(label, fontNho, brushText, plot.Left - size.Width - 8, y - size.Height / 2);
        }

        g.DrawLine(penAxis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        int n = _duLieu.Count;
        float slot = plot.Width / (float)n;
        float barWidth = Math.Min(32f, slot * 0.58f);
        if (barWidth < 3)
        {
            barWidth = Math.Max(2, slot * 0.8f);
        }

        int nhanMoi = Math.Max(1, (int)Math.Ceiling(n / 10f));

        for (int i = 0; i < n; i++)
        {
            var item = _duLieu[i];
            float centerX = plot.Left + slot * (i + 0.5f);
            float height = (float)(item.DoanhThu / scaleMax) * plot.Height;
            if (height < 2 && item.DoanhThu > 0)
            {
                height = 2;
            }

            var bar = new RectangleF(centerX - barWidth / 2, plot.Bottom - height, barWidth, height);
            if (bar.Height > 0)
            {
                using var path = Theme.RoundedPath(Rectangle.Round(bar), Math.Min(4, (int)barWidth / 2));
                g.FillPath(i == n - 1 ? brushBar : brushBarNhat, path);
            }

            if (i % nhanMoi == 0 || i == n - 1)
            {
                string label = item.Ngay.ToString("dd/MM");
                var size = g.MeasureString(label, fontNho);
                g.DrawString(label, fontNho, brushText, centerX - size.Width / 2, plot.Bottom + 10);
            }
        }

        // Đường viền trục tung.
        g.DrawLine(penAxis, plot.Left, plot.Top, plot.Left, plot.Bottom);
    }
}
