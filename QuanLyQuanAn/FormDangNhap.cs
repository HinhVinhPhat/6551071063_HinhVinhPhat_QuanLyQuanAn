using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn;

public partial class FormDangNhap : Form
{
    public FormDangNhap()
    {
        InitializeComponent();
        pnlLeft.Paint += VeNenTrai;
        AcceptButton = btnDangNhap;
        ActiveControl = txtTen;
    }

    private void VeNenTrai(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                   pnlLeft.ClientRectangle,
                   Theme.Navy,
                   Color.FromArgb(23, 37, 84),
                   35f))
        {
            g.FillRectangle(brush, pnlLeft.ClientRectangle);
        }

        using (var brush = new SolidBrush(Color.FromArgb(38, Theme.Orange)))
            g.FillEllipse(brush, pnlLeft.Width - 170, -90, 300, 300);

        using (var brush = new SolidBrush(Color.FromArgb(20, Theme.Orange)))
            g.FillEllipse(brush, -110, pnlLeft.Height - 210, 280, 280);

        using var pen = new Pen(Color.FromArgb(28, Color.White));
        g.DrawEllipse(pen, pnlLeft.Width - 330, pnlLeft.Height - 260, 380, 380);
    }

    private void lnkDangKy_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var f = new FormDangKy();
        f.ShowDialog(this);
    }

    private void btnDangNhap_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTen.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
        {
            MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // TODO (backend): thay bằng AuthService.DangNhap(txtTen.Text, txtMatKhau.Text)
        // Tạm thời cho vào thẳng MainForm để xem giao diện.
        Session.TenDangNhap = txtTen.Text.Trim();
        Session.HoTen = txtTen.Text.Trim() == "nhanvien" ? "Nhân viên quán" : "Quản lý quán";
        Session.VaiTro = txtTen.Text.Trim() == "nhanvien" ? "Nhân viên" : "Quản lý";

        var main = new MainForm();
        main.Show();
        Hide();
    }

    private void lnkQuenMatKhau_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show("Chức năng quên mật khẩu sẽ được nối ở bước backend.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
