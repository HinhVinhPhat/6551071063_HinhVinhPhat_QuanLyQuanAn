using QuanLyQuanAn.Views;

namespace QuanLyQuanAn.Forms;

/// <summary>
/// Cửa sổ chính: sidebar điều hướng + vùng nội dung.
/// </summary>
public class MainForm : Form
{
    private readonly Panel _host;
    private readonly Label _pageTitle;
    private readonly Label _pageSubtitle;
    private readonly Label _clock;
    private readonly Dictionary<string, Button> _navButtons = new();
    private string _current = string.Empty;

    public MainForm()
    {
        Text = "Quản Lý Quán Ăn · Hình Vĩnh Phát (6551071063)";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1220, 760);
        Size = new Size(1420, 880);
        BackColor = Theme.Background;
        Font = Theme.FontBase;
        DoubleBuffered = true;
        AutoScaleMode = AutoScaleMode.Dpi;
        KeyPreview = true;

        var sidebar = BuildSidebar();

        var root = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Background
        };

        _host = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Background,
            Padding = new Padding(28, 0, 28, 24)
        };

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 94,
            BackColor = Theme.Background,
            Padding = new Padding(28, 16, 28, 10)
        };

        _pageTitle = Theme.CreateLabel("Sơ đồ bàn", Theme.FontH1, Theme.Text);
        _pageTitle.SetBounds(28, 12, 700, 38);

        _pageSubtitle = Theme.CreateLabel("Theo dõi trạng thái bàn và mở order cho khách", Theme.FontSmall, Theme.Muted);
        _pageSubtitle.SetBounds(30, 52, 700, 22);

        _clock = Theme.CreateLabel(string.Empty, Theme.FontSmall, Theme.Muted, ContentAlignment.MiddleRight);
        _clock.SetBounds(header.Width - 360, 24, 330, 22);
        _clock.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        header.Controls.Add(_pageTitle);
        header.Controls.Add(_pageSubtitle);
        header.Controls.Add(_clock);

        root.Controls.Add(_host);
        root.Controls.Add(header);

        Controls.Add(root);
        Controls.Add(sidebar);

        var timer = new System.Windows.Forms.Timer { Interval = 30_000 };
        timer.Tick += (_, _) => UpdateClock();
        timer.Start();
        UpdateClock();

        KeyDown += MainForm_KeyDown;

        ShowView("ban");
    }

    private Panel BuildSidebar()
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 236,
            BackColor = Theme.Sidebar
        };

        var brand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 104,
            BackColor = Theme.Sidebar
        };

        var logo = new Panel
        {
            BackColor = Theme.Accent,
            Location = new Point(20, 24),
            Size = new Size(46, 46)
        };
        Theme.MakeRounded(logo, 12);
        var logoText = Theme.CreateLabel("Q", new Font("Segoe UI", 20F, FontStyle.Bold), Color.White, ContentAlignment.MiddleCenter);
        logoText.Dock = DockStyle.Fill;
        logo.Controls.Add(logoText);

        var appName = Theme.CreateLabel("QUÁN ĂN", new Font("Segoe UI", 15F, FontStyle.Bold), Color.White);
        appName.SetBounds(78, 24, 140, 26);

        var appSub = Theme.CreateLabel("Quản lý nhà hàng", Theme.FontSmall, Color.FromArgb(148, 163, 184));
        appSub.SetBounds(79, 50, 140, 20);

        brand.Controls.Add(logo);
        brand.Controls.Add(appName);
        brand.Controls.Add(appSub);

        var navLabel = Theme.CreateLabel("  CHỨC NĂNG", Theme.FontSmall, Color.FromArgb(100, 116, 139));
        navLabel.Dock = DockStyle.Top;
        navLabel.Height = 30;
        navLabel.Padding = new Padding(18, 10, 0, 0);

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 220,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Theme.Sidebar,
            Padding = new Padding(14, 2, 14, 8)
        };

        AddNavButton(nav, "ban", "Sơ đồ bàn", "▦");
        AddNavButton(nav, "thucdon", "Thực đơn", "☰");
        AddNavButton(nav, "thongke", "Thống kê", "◔");

        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 118,
            BackColor = Theme.Sidebar
        };

        var footerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Theme.Sidebar,
            Padding = new Padding(22, 12, 22, 10)
        };
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var line = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(45, 60, 76)
        };

        var user = Theme.CreateLabel("Hình Vĩnh Phát", Theme.FontBold, Color.White);
        user.Dock = DockStyle.Fill;

        var mssv = Theme.CreateLabel("MSSV: 6551071063", Theme.FontSmall, Color.FromArgb(148, 163, 184));
        mssv.Dock = DockStyle.Fill;

        var version = Theme.CreateLabel("Quản Lý Quán Ăn · v1.0.0", Theme.FontSmall, Color.FromArgb(100, 116, 139));
        version.Dock = DockStyle.Fill;

        footerLayout.Controls.Add(line, 0, 0);
        footerLayout.Controls.Add(user, 0, 2);
        footerLayout.Controls.Add(mssv, 0, 3);
        footerLayout.Controls.Add(version, 0, 4);
        footer.Controls.Add(footerLayout);

        sidebar.Controls.Add(footer);
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(navLabel);
        sidebar.Controls.Add(brand);

        return sidebar;
    }

    private void AddNavButton(FlowLayoutPanel parent, string key, string text, string icon)
    {
        var button = new Button
        {
            Text = $"   {icon}    {text}",
            Width = 208,
            Height = 50,
            Margin = new Padding(0, 0, 0, 6),
            FlatStyle = FlatStyle.Flat,
            BackColor = Theme.Sidebar,
            ForeColor = Color.FromArgb(190, 200, 211),
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Theme.NavyLight;
        button.FlatAppearance.MouseDownBackColor = Theme.NavyLight;
        Theme.MakeRounded(button, 8);
        button.Click += (_, _) => ShowView(key);
        parent.Controls.Add(button);
        _navButtons[key] = button;
    }

    private void ShowView(string key)
    {
        if (_current == key)
        {
            return;
        }

        UserControl view;
        string title;
        string subtitle;

        switch (key)
        {
            case "thucdon":
                view = new ThucDonView();
                title = "Quản lý thực đơn";
                subtitle = "Thêm, sửa, xóa món ăn và trạng thái đang bán";
                break;
            case "thongke":
                view = new ThongKeView();
                title = "Thống kê doanh thu";
                subtitle = "Doanh thu theo ngày và các món bán chạy";
                break;
            default:
                view = new SoDoBanView();
                title = "Sơ đồ bàn";
                subtitle = "Theo dõi trạng thái bàn và mở order cho khách";
                key = "ban";
                break;
        }

        foreach (Control control in _host.Controls)
        {
            control.Dispose();
        }

        _host.Controls.Clear();
        view.Dock = DockStyle.Fill;
        _host.Controls.Add(view);

        _pageTitle.Text = title;
        _pageSubtitle.Text = subtitle;
        _current = key;

        foreach (var item in _navButtons)
        {
            bool active = item.Key == key;
            item.Value.BackColor = active ? Theme.Accent : Theme.Sidebar;
            item.Value.ForeColor = active ? Color.White : Color.FromArgb(190, 200, 211);
            item.Value.FlatAppearance.MouseOverBackColor = active ? Theme.Accent : Theme.NavyLight;
        }
    }

    private void UpdateClock()
    {
        _clock.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy  ·  HH:mm");
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F1)
        {
            ShowView("ban");
        }
        else if (e.KeyCode == Keys.F2)
        {
            ShowView("thucdon");
        }
        else if (e.KeyCode == Keys.F3)
        {
            ShowView("thongke");
        }
    }
}
