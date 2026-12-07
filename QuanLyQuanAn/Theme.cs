using System.Drawing.Drawing2D;
using System.Reflection;

namespace QuanLyQuanAn;

/// <summary>
/// Bảng màu, font và các hàm hỗ trợ giao diện dùng chung.
/// </summary>
public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(23, 33, 43);
    public static readonly Color NavyLight = Color.FromArgb(34, 47, 61);
    public static readonly Color Sidebar = Color.FromArgb(18, 27, 36);
    public static readonly Color Accent = Color.FromArgb(240, 124, 34);
    public static readonly Color AccentLight = Color.FromArgb(255, 240, 226);
    public static readonly Color Background = Color.FromArgb(244, 246, 249);
    public static readonly Color Card = Color.White;
    public static readonly Color Border = Color.FromArgb(226, 230, 236);
    public static readonly Color Text = Color.FromArgb(31, 41, 55);
    public static readonly Color Muted = Color.FromArgb(107, 114, 128);
    public static readonly Color Green = Color.FromArgb(22, 163, 74);
    public static readonly Color GreenLight = Color.FromArgb(230, 248, 238);
    public static readonly Color Red = Color.FromArgb(220, 38, 38);
    public static readonly Color RedLight = Color.FromArgb(254, 236, 236);
    public static readonly Color Blue = Color.FromArgb(37, 99, 235);
    public static readonly Color Purple = Color.FromArgb(124, 58, 237);

    public static readonly Font FontBase = new("Segoe UI", 9.5F);
    public static readonly Font FontSmall = new("Segoe UI", 8.5F);
    public static readonly Font FontBold = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font FontH1 = new("Segoe UI", 20F, FontStyle.Bold);
    public static readonly Font FontH2 = new("Segoe UI", 14F, FontStyle.Bold);
    public static readonly Font FontH3 = new("Segoe UI", 11.5F, FontStyle.Bold);
    public static readonly Font FontNumber = new("Segoe UI", 17F, FontStyle.Bold);
    public static readonly Font FontMono = new("Consolas", 10F);

    public static string Tien(decimal value) => value.ToString("#,##0") + " đ";

    public static GraphicsPath RoundedPath(Rectangle bounds, int radius)
    {
        int d = Math.Max(1, radius * 2);
        var path = new GraphicsPath();
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        d = Math.Min(d, Math.Min(bounds.Width, bounds.Height));
        var arc = new Rectangle(bounds.X, bounds.Y, d, d);
        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - d;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - d;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.X;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void MakeRounded(Control control, int radius)
    {
        void Apply()
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            using var path = RoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius);
            control.Region = new Region(path);
        }

        control.Resize += (_, _) => Apply();
        Apply();
    }

    public static void EnableDoubleBuffer(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true);
    }

    public static Button CreateButton(
        string text,
        Color backColor,
        Color foreColor,
        int height = 40,
        int radius = 8,
        Color? borderColor = null)
    {
        var button = new Button
        {
            Text = text,
            BackColor = borderColor ?? backColor,
            ForeColor = foreColor,
            Font = FontBold,
            Height = height,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            TabStop = false
        };
        button.FlatAppearance.BorderSize = borderColor.HasValue ? 1 : 0;
        button.FlatAppearance.BorderColor = borderColor ?? backColor;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.08f);
        button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.05f);
        if (borderColor.HasValue)
        {
            var inner = backColor;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(inner, 0.04f);
            button.BackColor = inner;
        }

        MakeRounded(button, radius);
        return button;
    }

    public static Label CreateLabel(
        string text,
        Font font,
        Color color,
        ContentAlignment align = ContentAlignment.MiddleLeft)
    {
        return new Label
        {
            Text = text,
            Font = font,
            ForeColor = color,
            BackColor = Color.Transparent,
            TextAlign = align,
            AutoSize = false
        };
    }

    public static void StyleGrid(DataGridView grid, bool readOnly = true)
    {
        EnableDoubleBuffer(grid);
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = Card;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(247, 248, 250),
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(247, 248, 250),
            SelectionForeColor = Muted,
            Padding = new Padding(8, 0, 8, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Card,
            ForeColor = Text,
            Font = FontBase,
            SelectionBackColor = AccentLight,
            SelectionForeColor = Text,
            Padding = new Padding(8, 0, 8, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(251, 251, 252),
            SelectionBackColor = AccentLight,
            SelectionForeColor = Text,
            Padding = new Padding(8, 0, 8, 0)
        };
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.ReadOnly = readOnly;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowTemplate.Height = 40;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
    }

    public static Panel CreateSummaryCard(string title, Color accent, out Label valueLabel, out Label noteLabel)
    {
        var card = new Panel
        {
            BackColor = Card,
            Margin = new Padding(0, 0, 14, 0),
            Height = 104
        };

        var strip = new Panel
        {
            BackColor = accent,
            Location = new Point(0, 0),
            Size = new Size(5, card.Height)
        };
        card.Resize += (_, _) => strip.Height = card.Height;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(18, 10, 14, 8),
            BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

        var titleLabel = CreateLabel(title, FontSmall, Muted);
        titleLabel.Dock = DockStyle.Fill;

        valueLabel = CreateLabel("0", FontNumber, Text);
        valueLabel.Dock = DockStyle.Fill;

        noteLabel = CreateLabel(string.Empty, FontSmall, Muted);
        noteLabel.Dock = DockStyle.Fill;

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(valueLabel, 0, 1);
        layout.Controls.Add(noteLabel, 0, 2);

        card.Controls.Add(layout);
        card.Controls.Add(strip);
        strip.BringToFront();
        MakeRounded(card, 10);
        return card;
    }
}
