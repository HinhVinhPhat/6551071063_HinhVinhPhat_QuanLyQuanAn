namespace QuanLyQuanAn.UI;

/// <summary>
/// Màu sắc, font và các hàm tạo control dùng chung cho toàn bộ giao diện.
/// </summary>
public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(15, 23, 42);
    public static readonly Color Navy2 = Color.FromArgb(30, 41, 59);
    public static readonly Color Navy3 = Color.FromArgb(51, 65, 85);
    public static readonly Color Orange = Color.FromArgb(249, 115, 22);
    public static readonly Color OrangeDark = Color.FromArgb(194, 65, 12);
    public static readonly Color OrangeSoft = Color.FromArgb(255, 247, 237);
    public static readonly Color Background = Color.FromArgb(241, 245, 249);
    public static readonly Color Card = Color.White;
    public static readonly Color Line = Color.FromArgb(226, 232, 240);
    public static readonly Color TextColor = Color.FromArgb(15, 23, 42);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Green = Color.FromArgb(16, 185, 129);
    public static readonly Color GreenSoft = Color.FromArgb(236, 253, 245);
    public static readonly Color Red = Color.FromArgb(239, 68, 68);
    public static readonly Color RedSoft = Color.FromArgb(254, 242, 242);
    public static readonly Color SidebarText = Color.FromArgb(203, 213, 225);

    public static Font F(float size, FontStyle style = FontStyle.Regular)
        => new("Segoe UI", size, style, GraphicsUnit.Point);

    public static Button Primary(string text, int height = 38)
    {
        var b = new Button
        {
            Text = text,
            Height = height,
            BackColor = Orange,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = F(9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        b.FlatAppearance.MouseDownBackColor = OrangeDark;
        return b;
    }

    public static Button Secondary(string text, int height = 38)
    {
        var b = new Button
        {
            Text = text,
            Height = height,
            BackColor = Card,
            ForeColor = Navy2,
            FlatStyle = FlatStyle.Flat,
            Font = F(9.5f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderColor = Line;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        return b;
    }

    public static Button Danger(string text, int height = 38)
    {
        var b = Secondary(text, height);
        b.ForeColor = Red;
        b.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        b.FlatAppearance.MouseOverBackColor = RedSoft;
        return b;
    }

    public static TextBox Input()
        => new()
        {
            BorderStyle = BorderStyle.FixedSingle,
            Font = F(10f),
            BackColor = Card,
            ForeColor = TextColor
        };

    public static Label Label(string text, float size = 9.5f,
        Color? color = null, FontStyle style = FontStyle.Regular)
        => new()
        {
            Text = text,
            AutoSize = true,
            Font = F(size, style),
            ForeColor = color ?? TextColor,
            BackColor = Color.Transparent
        };

    /// <summary>Thẻ trắng dùng làm khung nội dung.</summary>
    public static Panel CardPanel()
        => new() { BackColor = Card, Padding = new Padding(16) };

    /// <summary>Nút menu trên sidebar.</summary>
    public static Button NavButton(string text)
    {
        var b = new Button
        {
            Text = "   " + text,
            Height = 42,
            Dock = DockStyle.Top,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Navy,
            ForeColor = SidebarText,
            FlatStyle = FlatStyle.Flat,
            Font = F(10f),
            Cursor = Cursors.Hand,
            Padding = new Padding(8, 0, 0, 0)
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Navy2;
        return b;
    }

    public static void SetNavActive(Button nut, bool active)
    {
        nut.BackColor = active ? Orange : Navy;
        nut.ForeColor = active ? Color.White : SidebarText;
        nut.Font = F(10f, active ? FontStyle.Bold : FontStyle.Regular);
    }
}
