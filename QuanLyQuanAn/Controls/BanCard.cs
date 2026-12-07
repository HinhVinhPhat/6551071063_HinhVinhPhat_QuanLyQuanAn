using System.ComponentModel;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Controls;

/// <summary>Thẻ hiển thị một bàn trong sơ đồ bàn.</summary>
public class BanCard : Panel
{
    private readonly Panel _vach;
    private readonly Label _lblTen;
    private readonly Label _lblTrangThai;
    private readonly Label _lblMeta;
    private readonly Label _lblTien;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int BanId { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TenBan { get; private set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string KhuVuc { get; private set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CoKhach { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SoCho { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SoMon { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal TongTien { get; private set; }

    public BanCard()
    {
        Size = new Size(228, 108);
        Margin = new Padding(0, 0, 12, 12);
        BackColor = Theme.Card;
        Cursor = Cursors.Hand;

        _vach = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = Theme.Green
        };

        _lblTen = Theme.Label("Bàn", 11f, Theme.TextColor, FontStyle.Bold);
        _lblTen.Location = new Point(16, 12);

        _lblTrangThai = new Label
        {
            AutoSize = true,
            Font = Theme.F(8f, FontStyle.Bold),
            ForeColor = Theme.Green,
            BackColor = Theme.GreenSoft,
            Padding = new Padding(7, 3, 7, 3),
            Location = new Point(150, 12)
        };

        _lblMeta = Theme.Label("", 8.5f, Theme.Muted);
        _lblMeta.Location = new Point(16, 42);

        _lblTien = Theme.Label("", 10f, Theme.OrangeDark, FontStyle.Bold);
        _lblTien.Location = new Point(16, 76);

        Controls.Add(_lblTien);
        Controls.Add(_lblMeta);
        Controls.Add(_lblTrangThai);
        Controls.Add(_lblTen);
        Controls.Add(_vach);

        foreach (Control c in Controls)
        {
            c.Cursor = Cursors.Hand;
            c.Click += (_, e) => OnClick(e);
        }

        MouseEnter += (_, _) => BackColor = Color.FromArgb(248, 250, 252);
        MouseLeave += (_, _) => BackColor = Theme.Card;
    }

    public void CapNhat(string ten, string khuVuc, int soCho, bool coKhach, int soMon, decimal tongTien)
    {
        CoKhach = coKhach;
        TenBan = ten;
        KhuVuc = khuVuc;
        SoMon = soMon;
        SoCho = soCho;
        TongTien = tongTien;
        _lblTen.Text = ten;
        _lblMeta.Text = $"{khuVuc} · {soCho} chỗ" + (coKhach ? $" · {soMon} món" : "");
        _lblTrangThai.Text = coKhach ? "Có khách" : "Trống";
        _lblTrangThai.ForeColor = coKhach ? Theme.OrangeDark : Color.FromArgb(4, 120, 87);
        _lblTrangThai.BackColor = coKhach ? Theme.OrangeSoft : Theme.GreenSoft;
        _vach.BackColor = coKhach ? Theme.Orange : Theme.Green;
        _lblTien.Text = coKhach ? tongTien.ToString("N0") + "đ" : "";
        _lblTrangThai.Left = Width - _lblTrangThai.Width - 8;
    }
}
