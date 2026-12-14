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

        var ketQua = AuthService.DangNhap(txtTen.Text, txtMatKhau.Text);

        if (!ketQua.ThanhCong)
        {
            MessageBox.Show(ketQua.ThongDiep, "Đăng nhập thất bại",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMatKhau.SelectAll();
            txtMatKhau.Focus();
            return;
        }

        Session.HoTen = ketQua.HoTen;
        Session.TenDangNhap = ketQua.TenDangNhap;
        Session.VaiTro = ketQua.VaiTro;

        if (ketQua.NgoaiTuyen)
        {
            MessageBox.Show(
                "Không kết nối được SQL Server nên đang dùng tài khoản mẫu.\n" +
                "Giao diện vẫn mở bình thường để xem trước.",
                "Chế độ ngoại tuyến", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        var main = new MainForm();

        // Đóng MainForm bằng nút X -> thoát app.
        // Bấm Đăng xuất (DaDangXuat = true) -> quay lại form đăng nhập này.
        main.FormClosed += (_, _) =>
        {
            if (main.DaDangXuat)
            {
                txtMatKhau.Clear();
                Show();
                Activate();
                txtTen.Focus();
            }
            else
            {
                Close();
            }
        };

        Hide();
        main.Show();
    }

    private void lnkQuenMatKhau_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show("Chức năng quên mật khẩu chưa được hỗ trợ.\nVui lòng liên hệ quản lý để cấp lại mật khẩu.",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
