using System.Globalization;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCThucDon : UserControl
{
    private static readonly string[] LoaiMon =
    {
        "Khai vị", "Món chính", "Món nước", "Đồ uống", "Tráng miệng"
    };

    public UCThucDon()
    {
        InitializeComponent();

        colDonGia.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");

        cboLoai.Items.AddRange(LoaiMon);
        cboLoai.SelectedIndex = 0;

        cboLocLoai.Items.Add("Tất cả loại");
        cboLocLoai.Items.AddRange(LoaiMon);
        cboLocLoai.SelectedIndex = 0;

        NapDuLieuMau();
    }

    private void NapDuLieuMau()
    {
        var ds = new (int Ma, string Ten, string Loai, decimal Gia, string DonVi, bool DangBan)[]
        {
            (1, "Chả giò chiên", "Khai vị", 45000, "Phần", true),
            (2, "Gỏi cuốn tôm thịt", "Khai vị", 40000, "Phần", true),
            (3, "Bánh xèo miền Tây", "Khai vị", 55000, "Cái", true),
            (4, "Cơm tấm sườn bì", "Món chính", 65000, "Phần", true),
            (5, "Cơm gà xối mỡ", "Món chính", 55000, "Phần", true),
            (6, "Mì xào hải sản", "Món chính", 65000, "Phần", true),
            (7, "Lẩu Thái hải sản", "Món chính", 189000, "Nồi", true),
            (8, "Phở bò tái nạm", "Món nước", 55000, "Tô", true),
            (9, "Bún bò Huế", "Món nước", 50000, "Tô", true),
            (10, "Hủ tiếu Nam Vang", "Món nước", 50000, "Tô", true),
            (11, "Bún chả Hà Nội", "Món nước", 50000, "Phần", true),
            (12, "Trà đá", "Đồ uống", 5000, "Ly", false),
            (13, "Trà chanh sả", "Đồ uống", 20000, "Ly", true),
            (14, "Cà phê sữa đá", "Đồ uống", 25000, "Ly", true),
            (15, "Nước ngọt lon", "Đồ uống", 15000, "Lon", true),
            (16, "Bia Sài Gòn", "Đồ uống", 20000, "Chai", true),
            (17, "Chè ba màu", "Tráng miệng", 25000, "Ly", true),
            (18, "Bánh flan caramel", "Tráng miệng", 20000, "Cái", true)
        };

        foreach (var m in ds)
            dgvMon.Rows.Add(m.Ma, m.Ten, m.Loai, m.Gia, m.DonVi,
                m.DangBan ? "Đang bán" : "Ngừng bán");
    }

    private void dgvMon_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvMon.CurrentRow == null) return;

        var row = dgvMon.CurrentRow;
        lblDangChon.Text = "Đang chọn #" + row.Cells["colMa"].Value;
        txtTenMon.Text = row.Cells["colTen"].Value?.ToString();
        cboLoai.SelectedItem = row.Cells["colLoai"].Value?.ToString();
        txtDonGia.Text = row.Cells["colDonGia"].Value is decimal gia
            ? gia.ToString("N0")
            : row.Cells["colDonGia"].Value?.ToString();
        txtDonVi.Text = row.Cells["colDonVi"].Value?.ToString();
        chkDangBan.Checked = row.Cells["colTrangThai"].Value?.ToString() == "Đang bán";
    }

    private void btnThemMon_Click(object? sender, EventArgs e)
    {
        dgvMon.ClearSelection();
        lblDangChon.Text = "Món mới";
        txtTenMon.Clear();
        txtDonGia.Clear();
        txtDonVi.Clear();
        cboLoai.SelectedIndex = 0;
        chkDangBan.Checked = true;
        txtTenMon.Focus();
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenMon.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
        {
            MessageBox.Show("Vui lòng nhập tên món và đơn giá.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // TODO (backend): thêm/sửa món trong bảng MonAn.
        MessageBox.Show("Phần lưu món sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnXoaMon_Click(object? sender, EventArgs e)
    {
        if (dgvMon.CurrentRow == null) return;

        var traLoi = MessageBox.Show("Xóa món đang chọn?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (traLoi != DialogResult.Yes) return;

        dgvMon.Rows.Remove(dgvMon.CurrentRow);
    }

    private void btnNgungBan_Click(object? sender, EventArgs e)
    {
        if (dgvMon.CurrentRow == null) return;

        var row = dgvMon.CurrentRow;
        var dangBan = row.Cells["colTrangThai"].Value?.ToString() == "Đang bán";
        row.Cells["colTrangThai"].Value = dangBan ? "Ngừng bán" : "Đang bán";
        chkDangBan.Checked = !dangBan;
    }

    private void txtTimMon_TextChanged(object? sender, EventArgs e)
    {
        var tuKhoa = txtTimMon.Text.Trim().ToLowerInvariant();
        dgvMon.CurrentCell = null;

        foreach (DataGridViewRow row in dgvMon.Rows)
        {
            if (row.IsNewRow) continue;

            var ten = row.Cells["colTen"].Value?.ToString()?.ToLowerInvariant() ?? "";
            var loai = row.Cells["colLoai"].Value?.ToString();
            var khopLoai = cboLocLoai.SelectedIndex <= 0 || loai == cboLocLoai.SelectedItem?.ToString();
            row.Visible = khopLoai && (string.IsNullOrEmpty(tuKhoa) || ten.Contains(tuKhoa));
        }
    }

    private void cboLocLoai_SelectedIndexChanged(object? sender, EventArgs e) => txtTimMon_TextChanged(sender, e);

    private void dgvMon_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvMon.Columns[e.ColumnIndex].Name != "colTrangThai" || e.Value == null || e.CellStyle == null) return;

        var dangBan = e.Value.ToString() == "Đang bán";
        e.CellStyle.ForeColor = dangBan ? Color.FromArgb(4, 120, 87) : Theme.Red;
        e.CellStyle.Font = Theme.F(8.5f, FontStyle.Bold);
    }

    public void ApDungPhanQuyen()
    {
        var laQuanLy = Session.LaQuanLy;

        btnThemMon.Visible = laQuanLy;
        btnXoaMon.Visible = laQuanLy;
        btnNgungBan.Visible = laQuanLy;
        pnlForm.Visible = laQuanLy;

        tlpBody.ColumnStyles[0].Width = laQuanLy ? 64F : 100F;
        tlpBody.ColumnStyles[1].Width = laQuanLy ? 36F : 0F;
    }
}
