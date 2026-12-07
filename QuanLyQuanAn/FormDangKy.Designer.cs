using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

partial class FormDangKy
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSub = new Label();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        lblNhapLai = new Label();
        txtNhapLai = new TextBox();
        lblVaiTro = new Label();
        txtVaiTro = new TextBox();
        chkHienMatKhau = new CheckBox();
        lblNote = new Label();
        btnHuy = new Button();
        btnDangKy = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.Location = new Point(30, 22);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(280, 46);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Đăng ký tài khoản";
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 9F);
        lblSub.ForeColor = Theme.Muted;
        lblSub.Location = new Point(33, 70);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(300, 20);
        lblSub.TabIndex = 1;
        lblSub.Text = "Tạo tài khoản nhân viên để bắt đầu làm việc";
        // 
        // lblHoTen
        // 
        lblHoTen.AutoSize = true;
        lblHoTen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblHoTen.Location = new Point(33, 106);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(70, 19);
        lblHoTen.TabIndex = 2;
        lblHoTen.Text = "Họ và tên";
        // 
        // txtHoTen
        // 
        txtHoTen.BorderStyle = BorderStyle.FixedSingle;
        txtHoTen.Font = new Font("Segoe UI", 10.5F);
        txtHoTen.Location = new Point(33, 128);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(492, 31);
        txtHoTen.TabIndex = 3;
        // 
        // lblTen
        // 
        lblTen.AutoSize = true;
        lblTen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblTen.Location = new Point(33, 172);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(103, 19);
        lblTen.TabIndex = 4;
        lblTen.Text = "Tên đăng nhập";
        // 
        // txtTen
        // 
        txtTen.BorderStyle = BorderStyle.FixedSingle;
        txtTen.Font = new Font("Segoe UI", 10.5F);
        txtTen.Location = new Point(33, 194);
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(492, 31);
        txtTen.TabIndex = 5;
        // 
        // lblMatKhau
        // 
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMatKhau.Location = new Point(33, 238);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(70, 19);
        lblMatKhau.TabIndex = 6;
        lblMatKhau.Text = "Mật khẩu";
        // 
        // txtMatKhau
        // 
        txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        txtMatKhau.Font = new Font("Segoe UI", 10.5F);
        txtMatKhau.Location = new Point(33, 260);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(492, 31);
        txtMatKhau.TabIndex = 7;
        txtMatKhau.UseSystemPasswordChar = true;
        // 
        // lblNhapLai
        // 
        lblNhapLai.AutoSize = true;
        lblNhapLai.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblNhapLai.Location = new Point(33, 304);
        lblNhapLai.Name = "lblNhapLai";
        lblNhapLai.Size = new Size(132, 19);
        lblNhapLai.TabIndex = 8;
        lblNhapLai.Text = "Nhập lại mật khẩu";
        // 
        // txtNhapLai
        // 
        txtNhapLai.BorderStyle = BorderStyle.FixedSingle;
        txtNhapLai.Font = new Font("Segoe UI", 10.5F);
        txtNhapLai.Location = new Point(33, 326);
        txtNhapLai.Name = "txtNhapLai";
        txtNhapLai.Size = new Size(492, 31);
        txtNhapLai.TabIndex = 9;
        txtNhapLai.UseSystemPasswordChar = true;
        // 
        // lblVaiTro
        // 
        lblVaiTro.AutoSize = true;
        lblVaiTro.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblVaiTro.Location = new Point(33, 370);
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Size = new Size(53, 19);
        lblVaiTro.TabIndex = 10;
        lblVaiTro.Text = "Vai trò";
        // 
        // txtVaiTro
        // 
        txtVaiTro.BackColor = Color.FromArgb(248, 250, 252);
        txtVaiTro.BorderStyle = BorderStyle.FixedSingle;
        txtVaiTro.Font = new Font("Segoe UI", 10.5F);
        txtVaiTro.Location = new Point(33, 392);
        txtVaiTro.Name = "txtVaiTro";
        txtVaiTro.ReadOnly = true;
        txtVaiTro.Size = new Size(492, 31);
        txtVaiTro.TabIndex = 11;
        txtVaiTro.TabStop = false;
        txtVaiTro.Text = "Nhân viên";
        // 
        // chkHienMatKhau
        // 
        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Font = new Font("Segoe UI", 8.5F);
        chkHienMatKhau.ForeColor = Theme.Muted;
        chkHienMatKhau.Location = new Point(33, 434);
        chkHienMatKhau.Name = "chkHienMatKhau";
        chkHienMatKhau.Size = new Size(123, 23);
        chkHienMatKhau.TabIndex = 12;
        chkHienMatKhau.Text = "Hiện mật khẩu";
        chkHienMatKhau.UseVisualStyleBackColor = true;
        chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
        // 
        // lblNote
        // 
        lblNote.Font = new Font("Segoe UI", 8.5F);
        lblNote.ForeColor = Theme.Muted;
        lblNote.Location = new Point(33, 466);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(492, 40);
        lblNote.TabIndex = 13;
        lblNote.Text = "Tài khoản đăng ký mới luôn có vai trò Nhân viên.\nTài khoản Quản lý do quản lý tạo trong mục quản lý tài khoản.";
        // 
        // btnHuy
        // 
        btnHuy.BackColor = Color.White;
        btnHuy.Cursor = Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = Theme.Line;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9.5F);
        btnHuy.ForeColor = Theme.Navy2;
        btnHuy.Location = new Point(290, 516);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(110, 40);
        btnHuy.TabIndex = 14;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        btnHuy.Click += btnHuy_Click;
        // 
        // btnDangKy
        // 
        btnDangKy.BackColor = Theme.Orange;
        btnDangKy.Cursor = Cursors.Hand;
        btnDangKy.FlatAppearance.BorderSize = 0;
        btnDangKy.FlatAppearance.MouseDownBackColor = Theme.OrangeDark;
        btnDangKy.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnDangKy.FlatStyle = FlatStyle.Flat;
        btnDangKy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDangKy.ForeColor = Color.White;
        btnDangKy.Location = new Point(410, 516);
        btnDangKy.Name = "btnDangKy";
        btnDangKy.Size = new Size(116, 40);
        btnDangKy.TabIndex = 15;
        btnDangKy.Text = "Đăng ký";
        btnDangKy.UseVisualStyleBackColor = false;
        btnDangKy.Click += btnDangKy_Click;
        // 
        // FormDangKy
        // 
        AcceptButton = btnDangKy;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnHuy;
        ClientSize = new Size(560, 590);
        Controls.Add(btnDangKy);
        Controls.Add(btnHuy);
        Controls.Add(lblNote);
        Controls.Add(chkHienMatKhau);
        Controls.Add(txtVaiTro);
        Controls.Add(lblVaiTro);
        Controls.Add(txtNhapLai);
        Controls.Add(lblNhapLai);
        Controls.Add(txtMatKhau);
        Controls.Add(lblMatKhau);
        Controls.Add(txtTen);
        Controls.Add(lblTen);
        Controls.Add(txtHoTen);
        Controls.Add(lblHoTen);
        Controls.Add(lblSub);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormDangKy";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đăng ký tài khoản";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSub;
    private Label lblHoTen;
    private TextBox txtHoTen;
    private Label lblTen;
    private TextBox txtTen;
    private Label lblMatKhau;
    private TextBox txtMatKhau;
    private Label lblNhapLai;
    private TextBox txtNhapLai;
    private Label lblVaiTro;
    private TextBox txtVaiTro;
    private CheckBox chkHienMatKhau;
    private Label lblNote;
    private Button btnHuy;
    private Button btnDangKy;
}
