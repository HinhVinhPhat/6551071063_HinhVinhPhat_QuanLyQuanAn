using System.Globalization;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCGoiMon : UserControl
{
    private sealed record Mon(string Ten, decimal Gia, string Loai);

    private static readonly string[] LoaiMon =
    {
        "Tất cả", "Khai vị", "Món chính", "Món nước", "Đồ uống", "Tráng miệng"
    };

    private readonly List<Mon> _thucDon = new()
    {
        new("Chả giò chiên", 45000, "Khai vị"),
        new("Gỏi cuốn tôm thịt", 40000, "Khai vị"),
        new("Bánh xèo miền Tây", 55000, "Khai vị"),
        new("Cơm tấm sườn bì", 65000, "Món chính"),
        new("Cơm gà xối mỡ", 55000, "Món chính"),
        new("Mì xào hải sản", 65000, "Món chính"),
        new("Lẩu Thái hải sản", 189000, "Món chính"),
        new("Phở bò tái nạm", 55000, "Món nước"),
        new("Bún bò Huế", 50000, "Món nước"),
        new("Hủ tiếu Nam Vang", 50000, "Món nước"),
        new("Bún chả Hà Nội", 50000, "Món nước"),
        new("Trà đá", 5000, "Đồ uống"),
        new("Trà chanh sả", 20000, "Đồ uống"),
        new("Cà phê sữa đá", 25000, "Đồ uống"),
        new("Nước ngọt lon", 15000, "Đồ uống"),
        new("Bia Sài Gòn", 20000, "Đồ uống"),
        new("Chè ba màu", 25000, "Tráng miệng"),
        new("Bánh flan caramel", 20000, "Tráng miệng")
    };

    private string _loaiDangChon = "Tất cả";

    public UCGoiMon()
    {
        InitializeComponent();
        var vi = new CultureInfo("vi-VN");
        colDonGia.DefaultCellStyle.FormatProvider = vi;
        colThanhTien.DefaultCellStyle.FormatProvider = vi;
        TaoChipLoai();
        TaoDanhSachMon();
        NapOrderMau();
        TinhTien();
    }

    public void NapBan(int banId, string tenBan, string khuVuc, int soCho, bool coKhach)
    {
        lblBanInfo.Text = $"{tenBan} · {khuVuc} · {soCho} chỗ";
        lblOrderTitle.Text = "Order " + tenBan.ToLowerInvariant();
    }

    private void TaoChipLoai()
    {
        flpLoai.Controls.Clear();

        foreach (var loai in LoaiMon)
        {
            var chip = new Button
            {
                Text = loai,
                AutoSize = true,
                Height = 28,
                Margin = new Padding(0, 0, 4, 0),
                Padding = new Padding(8, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Font = Theme.F(8.2f, loai == _loaiDangChon ? FontStyle.Bold : FontStyle.Regular),
                BackColor = loai == _loaiDangChon ? Theme.Orange : Color.FromArgb(241, 245, 249),
                ForeColor = loai == _loaiDangChon ? Color.White : Theme.Navy3,
                Cursor = Cursors.Hand,
                Tag = loai
            };
            chip.FlatAppearance.BorderSize = 0;
            chip.Click += ChipLoai_Click;
            flpLoai.Controls.Add(chip);
        }
    }

    private void ChipLoai_Click(object? sender, EventArgs e)
    {
        if (sender is not Button chip || chip.Tag is not string loai) return;

        _loaiDangChon = loai;
        foreach (Button b in flpLoai.Controls)
        {
            var active = (string?)b.Tag == loai;
            b.BackColor = active ? Theme.Orange : Color.FromArgb(241, 245, 249);
            b.ForeColor = active ? Color.White : Theme.Navy3;
            b.Font = Theme.F(8.2f, active ? FontStyle.Bold : FontStyle.Regular);
        }

        LocMon();
    }

    private void TaoDanhSachMon()
    {
        flpMon.Controls.Clear();

        foreach (var mon in _thucDon)
        {
            var the = new Panel
            {
                Size = new Size(190, 72),
                BackColor = Theme.Card,
                Margin = new Padding(0, 0, 8, 8),
                Cursor = Cursors.Hand,
                Tag = mon
            };

            var lblTen = Theme.Label(mon.Ten, 9f, Theme.TextColor, FontStyle.Bold);
            lblTen.Location = new Point(10, 8);
            lblTen.Size = new Size(140, 34);
            lblTen.AutoSize = false;
            lblTen.AutoEllipsis = true;

            var lblGia = Theme.Label(mon.Gia.ToString("N0") + "đ", 9f, Theme.OrangeDark, FontStyle.Bold);
            lblGia.Location = new Point(10, 44);

            var lblThem = new Label
            {
                Text = "+",
                Size = new Size(24, 24),
                Location = new Point(158, 40),
                BackColor = Theme.OrangeSoft,
                ForeColor = Theme.Orange,
                Font = Theme.F(11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            the.Controls.Add(lblThem);
            the.Controls.Add(lblGia);
            the.Controls.Add(lblTen);

            the.Click += TheMon_Click;
            foreach (Control c in the.Controls)
                c.Click += TheMon_Click;

            flpMon.Controls.Add(the);
        }
    }

    private void TheMon_Click(object? sender, EventArgs e)
    {
        var control = sender as Control;
        var the = control as Panel ?? control?.Parent as Panel;
        if (the?.Tag is not Mon mon) return;

        foreach (DataGridViewRow row in dgvOrder.Rows)
        {
            if (row.IsNewRow) continue;
            if (row.Cells["colTen"].Value?.ToString() == mon.Ten)
            {
                var sl = Convert.ToInt32(row.Cells["colSL"].Value ?? 0) + 1;
                row.Cells["colSL"].Value = sl;
                TinhTien();
                return;
            }
        }

        dgvOrder.Rows.Add(mon.Ten, 1, mon.Gia, mon.Gia);
        TinhTien();
    }

    private void NapOrderMau()
    {
        dgvOrder.Rows.Add("Phở bò tái nạm", 1, 55000m, 55000m);
        dgvOrder.Rows.Add("Cơm tấm sườn bì", 2, 65000m, 130000m);
        dgvOrder.Rows.Add("Trà đá", 2, 5000m, 10000m);
    }

    private void LocMon()
    {
        var tuKhoa = txtTimMon.Text.Trim().ToLowerInvariant();

        foreach (Panel the in flpMon.Controls)
        {
            if (the.Tag is not Mon mon) continue;
            var khopLoai = _loaiDangChon == "Tất cả" || mon.Loai == _loaiDangChon;
            var khopTen = string.IsNullOrEmpty(tuKhoa) ||
                          mon.Ten.ToLowerInvariant().Contains(tuKhoa);
            the.Visible = khopLoai && khopTen;
        }
    }

    private void txtTimMon_TextChanged(object? sender, EventArgs e) => LocMon();

    private void TinhTien()
    {
        decimal tamTinh = 0;

        foreach (DataGridViewRow row in dgvOrder.Rows)
        {
            if (row.IsNewRow) continue;

            var soLuong = Convert.ToInt32(row.Cells["colSL"].Value ?? 0);
            var donGia = Convert.ToDecimal(row.Cells["colDonGia"].Value ?? 0m);
            var thanhTien = soLuong * donGia;

            row.Cells["colThanhTien"].Value = thanhTien;
            tamTinh += thanhTien;
        }

        var giamGia = DocPhanTram(txtGiamGia.Text);
        var vat = DocPhanTram(txtVat.Text);
        var tong = tamTinh * (1 - giamGia / 100m) * (1 + vat / 100m);

        lblTamTinh.Text = tamTinh.ToString("N0") + "đ";
        lblTong.Text = tong.ToString("N0") + "đ";
        lblMonOrder.Text = $"{dgvOrder.Rows.Count} món";
    }

    private static decimal DocPhanTram(string text)
    {
        return decimal.TryParse(text.Replace("%", "").Trim(), out var value)
            ? Math.Clamp(value, 0, 100)
            : 0;
    }

    private void txtGiamGia_TextChanged(object? sender, EventArgs e) => TinhTien();

    private void txtVat_TextChanged(object? sender, EventArgs e) => TinhTien();

    private void btnTang_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        var sl = Convert.ToInt32(dgvOrder.CurrentRow.Cells["colSL"].Value ?? 0) + 1;
        dgvOrder.CurrentRow.Cells["colSL"].Value = sl;
        TinhTien();
    }

    private void btnGiam_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        var sl = Convert.ToInt32(dgvOrder.CurrentRow.Cells["colSL"].Value ?? 0);
        if (sl <= 1) return;
        dgvOrder.CurrentRow.Cells["colSL"].Value = sl - 1;
        TinhTien();
    }

    private void btnXoaMon_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        dgvOrder.Rows.Remove(dgvOrder.CurrentRow);
        TinhTien();
    }

    private void btnInTamTinh_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Chức năng in tạm tính sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDoiBan_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Chức năng đổi bàn sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnGopBan_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Chức năng gộp bàn sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnThanhToan_Click(object? sender, EventArgs e)
    {
        var traLoi = MessageBox.Show($"Xác nhận thanh toán {lblTong.Text}?",
            "Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (traLoi != DialogResult.Yes) return;

        // TODO (backend): lưu hóa đơn đã thanh toán, cập nhật trạng thái bàn.
        MessageBox.Show("Phần lưu hóa đơn sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
