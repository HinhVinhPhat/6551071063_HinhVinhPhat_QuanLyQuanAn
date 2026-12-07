using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Controls;

/// <summary>Biểu đồ cột đơn giản cho màn hình thống kê.</summary>
public class BieuDoCot : Control
{
    public record Cot(string Nhan, decimal GiaTri);

    private readonly List<Cot> _duLieu = new();

    public BieuDoCot()
    {
        DoubleBuffered = true;
        BackColor = Theme.Card;
        Font = Theme.F(8f);
    }

    public void NapDuLieu(IEnumerable<Cot> duLieu)
    {
        _duLieu.Clear();
        _duLieu.AddRange(duLieu);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var trai = 14;
        var phai = Width - 14;
        var tren = 28;
        var duoi = Height - 30;
        if (phai <= trai || duoi <= tren) return;

        using var butLuoi = new Pen(Color.FromArgb(241, 245, 249));
        for (var i = 0; i <= 4; i++)
        {
            var y = tren + (duoi - tren) * i / 4;
            g.DrawLine(butLuoi, trai, y, phai, y);
        }

        if (_duLieu.Count == 0)
        {
            using var font = Theme.F(9f);
            using var brush = new SolidBrush(Theme.Muted);
            g.DrawString("Chưa có dữ liệu", font, brush, trai + 8, tren + 8);
            return;
        }

        var max = _duLieu.Max(x => x.GiaTri);
        if (max <= 0) max = 1;

        var khoang = (phai - trai) / (float)_duLieu.Count;
        var rongCot = Math.Min(44f, khoang * 0.52f);

        for (var i = 0; i < _duLieu.Count; i++)
        {
            var cot = _duLieu[i];
            var tiLe = (float)(cot.GiaTri / max);
            var cao = Math.Max(2f, (duoi - tren - 10) * tiLe);
            var x = trai + khoang * i + (khoang - rongCot) / 2;
            var y = duoi - cao;
            var rect = new RectangleF(x, y, rongCot, cao);

            using var path = BoGoc(rect, 5);
            using var brush = new SolidBrush(Theme.Orange);
            g.FillPath(brush, path);

            using var fontNhan = Theme.F(7.5f);
            using var brushNhan = new SolidBrush(Theme.Muted);
            var size = g.MeasureString(cot.Nhan, fontNhan);
            g.DrawString(cot.Nhan, fontNhan, brushNhan,
                x + (rongCot - size.Width) / 2, duoi + 6);

            if (cot.GiaTri > 0)
            {
                using var fontGiaTri = Theme.F(7.5f, FontStyle.Bold);
                using var brushGiaTri = new SolidBrush(Theme.OrangeDark);
                var text = cot.GiaTri >= 1_000_000
                    ? (cot.GiaTri / 1_000_000m).ToString("0.#") + "tr"
                    : cot.GiaTri.ToString("N0");
                var s2 = g.MeasureString(text, fontGiaTri);
                g.DrawString(text, fontGiaTri, brushGiaTri,
                    x + (rongCot - s2.Width) / 2, Math.Max(4, y - 15));
            }
        }
    }

    private static System.Drawing.Drawing2D.GraphicsPath BoGoc(RectangleF r, float banKinh)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        var d = banKinh * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
        path.CloseFigure();
        return path;
    }
}
