using System.Drawing.Drawing2D;
using System.Text;

namespace QuanLyQuanAn.Services;

/// <summary>
/// Vẽ chữ khi in bằng đường nét (GraphicsPath) để máy in / driver không tự thay font
/// hay giãn chữ, tránh vỡ và lệch dấu tiếng Việt.
/// </summary>
internal static class ChuIn
{
    private static StringFormat DinhDang() => new(StringFormat.GenericTypographic)
    {
        FormatFlags = StringFormat.GenericTypographic.FormatFlags |
                      StringFormatFlags.MeasureTrailingSpaces
    };

    // Gộp chữ và dấu rời (Unicode tổ hợp) thành một ký tự dựng sẵn.
    private static string ChuanHoa(string text) => text.Normalize(NormalizationForm.FormC);

    public static SizeF Do(Graphics g, string text, Font font)
    {
        using var dinhDang = DinhDang();
        return g.MeasureString(ChuanHoa(text), font, PointF.Empty, dinhDang);
    }

    public static void Ve(Graphics g, string text, Font font, Brush but, float x, float y)
    {
        using var dinhDang = DinhDang();
        using var duongNet = new GraphicsPath();
        // Đơn vị trang in là 1/100 inch, cỡ font tính bằng point (1/72 inch).
        duongNet.AddString(ChuanHoa(text), font.FontFamily, (int)font.Style,
            font.SizeInPoints * 100f / 72f, new PointF(x, y), dinhDang);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.FillPath(but, duongNet);
    }

    /// <summary>Ngắt một đoạn chữ dài thành nhiều dòng vừa với bề rộng cho trước.</summary>
    public static List<string> NgatDong(Graphics g, string text, Font font, float rong)
    {
        var ketQua = new List<string>();
        var dong = "";

        foreach (var tu in ChuanHoa(text).Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var thu = dong.Length == 0 ? tu : dong + " " + tu;
            if (dong.Length > 0 && Do(g, thu, font).Width > rong)
            {
                ketQua.Add(dong);
                dong = tu;
            }
            else dong = thu;
        }

        if (dong.Length > 0) ketQua.Add(dong);
        return ketQua;
    }
}
