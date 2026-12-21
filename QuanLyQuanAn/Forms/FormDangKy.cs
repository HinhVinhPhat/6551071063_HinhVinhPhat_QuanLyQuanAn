using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

public partial class FormDangKy : Form
{
    public FormDangKy()
    {
        InitializeComponent();
        ActiveControl = txtHoTen;
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        var hien = chkHienMatKhau.Checked;
        txtMatKhau.UseSystemPasswordChar = !hien;
        txtNhapLai.UseSystemPasswordChar = !hien;
    }

    private void btnDangKy_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
            string.IsNullOrWhiteSpace(txtTen.Text) ||
            string.IsNullOrWhiteSpace(txtMatKhau.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ họ tên, tên đăng nhập và mật khẩu.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (txtMatKhau.Text.Length < 6)
        {
            MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.",
                "Mật khẩu quá ngắn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (txtMatKhau.Text != txtNhapLai.Text)
        {
            MessageBox.Show("Mật khẩu nhập lại không khớp.",
                "Sai mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ketQua = AuthService.DangKy(txtHoTen.Text, txtTen.Text, txtMatKhau.Text);

        if (!ketQua.ThanhCong)
        {
            MessageBox.Show(ketQua.ThongDiep, "Đăng ký thất bại",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(ketQua.ThongDiep, "Đăng ký thành công",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
