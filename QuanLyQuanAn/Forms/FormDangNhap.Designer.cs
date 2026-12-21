using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

partial class FormDangNhap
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
        pnlLeft = new Panel();
        lblFooter = new Label();
        lblFeature4 = new Label();
        lblFeature3 = new Label();
        lblFeature2 = new Label();
        lblFeature1 = new Label();
        lblDesc = new Label();
        lblSlogan = new Label();
        lblBrand = new Label();
        pnlLogo = new Panel();
        lblLogo = new Label();
        pnlRight = new Panel();
        pnlLogin = new Panel();
        pnlNote = new Panel();
        lblNote = new Label();
        lnkDangKy = new LinkLabel();
        lblChuaCo = new Label();
        btnDangNhap = new Button();
        lnkQuenMatKhau = new LinkLabel();
        chkGhiNho = new CheckBox();
        txtMatKhau = new TextBox();
        lblMatKhau = new Label();
        txtTen = new TextBox();
        lblTen = new Label();
        lblHello = new Label();
        lblTitle = new Label();
        pnlLeft.SuspendLayout();
        pnlLogo.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlLogin.SuspendLayout();
        pnlNote.SuspendLayout();
        SuspendLayout();
        // 
        // pnlLeft
        // 
        pnlLeft.BackColor = Theme.Navy;
        pnlLeft.Controls.Add(lblFooter);
        pnlLeft.Controls.Add(lblFeature4);
        pnlLeft.Controls.Add(lblFeature3);
        pnlLeft.Controls.Add(lblFeature2);
        pnlLeft.Controls.Add(lblFeature1);
        pnlLeft.Controls.Add(lblDesc);
        pnlLeft.Controls.Add(lblSlogan);
        pnlLeft.Controls.Add(lblBrand);
        pnlLeft.Controls.Add(pnlLogo);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 0);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Size = new Size(600, 680);
        pnlLeft.TabIndex = 0;
        // 
        // lblFooter
        // 
        lblFooter.AutoSize = true;
        lblFooter.BackColor = Color.Transparent;
        lblFooter.Font = new Font("Segoe UI", 8.5F);
        lblFooter.ForeColor = Color.FromArgb(148, 163, 184);
        lblFooter.Location = new Point(58, 612);
        lblFooter.Name = "lblFooter";
        lblFooter.Size = new Size(225, 20);
        lblFooter.TabIndex = 8;
        lblFooter.Text = "Hình Vĩnh Phát · 6551071063 · CQ.65.CNTT";
        // 
        // lblFeature4
        // 
        lblFeature4.AutoSize = true;
        lblFeature4.BackColor = Color.Transparent;
        lblFeature4.Font = new Font("Segoe UI", 9.5F);
        lblFeature4.ForeColor = Color.FromArgb(226, 232, 240);
        lblFeature4.Location = new Point(58, 462);
        lblFeature4.Name = "lblFeature4";
        lblFeature4.Size = new Size(300, 21);
        lblFeature4.TabIndex = 7;
        lblFeature4.Text = "✓   Báo cáo doanh thu và top món bán chạy";
        // 
        // lblFeature3
        // 
        lblFeature3.AutoSize = true;
        lblFeature3.BackColor = Color.Transparent;
        lblFeature3.Font = new Font("Segoe UI", 9.5F);
        lblFeature3.ForeColor = Color.FromArgb(226, 232, 240);
        lblFeature3.Location = new Point(58, 426);
        lblFeature3.Name = "lblFeature3";
        lblFeature3.Size = new Size(270, 21);
        lblFeature3.TabIndex = 6;
        lblFeature3.Text = "✓   In tạm tính và hóa đơn thanh toán";
        // 
        // lblFeature2
        // 
        lblFeature2.AutoSize = true;
        lblFeature2.BackColor = Color.Transparent;
        lblFeature2.Font = new Font("Segoe UI", 9.5F);
        lblFeature2.ForeColor = Color.FromArgb(226, 232, 240);
        lblFeature2.Location = new Point(58, 390);
        lblFeature2.Name = "lblFeature2";
        lblFeature2.Size = new Size(300, 21);
        lblFeature2.TabIndex = 5;
        lblFeature2.Text = "✓   Gọi món, chuyển bàn, gộp bàn nhanh";
        // 
        // lblFeature1
        // 
        lblFeature1.AutoSize = true;
        lblFeature1.BackColor = Color.Transparent;
        lblFeature1.Font = new Font("Segoe UI", 9.5F);
        lblFeature1.ForeColor = Color.FromArgb(226, 232, 240);
        lblFeature1.Location = new Point(58, 354);
        lblFeature1.Name = "lblFeature1";
        lblFeature1.Size = new Size(290, 21);
        lblFeature1.TabIndex = 4;
        lblFeature1.Text = "✓   Theo dõi bàn trống / có khách tức thì";
        // 
        // lblDesc
        // 
        lblDesc.BackColor = Color.Transparent;
        lblDesc.Font = new Font("Segoe UI", 9.5F);
        lblDesc.ForeColor = Color.FromArgb(203, 213, 225);
        lblDesc.Location = new Point(58, 262);
        lblDesc.Name = "lblDesc";
        lblDesc.Size = new Size(440, 54);
        lblDesc.TabIndex = 3;
        lblDesc.Text = "Sơ đồ bàn, gọi món, thanh toán và thống kê doanh thu\ntrong một ứng dụng duy nhất.";
        // 
        // lblSlogan
        // 
        lblSlogan.BackColor = Color.Transparent;
        lblSlogan.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        lblSlogan.ForeColor = Color.White;
        lblSlogan.Location = new Point(54, 148);
        lblSlogan.Name = "lblSlogan";
        lblSlogan.Size = new Size(480, 104);
        lblSlogan.TabIndex = 2;
        lblSlogan.Text = "Quản lý quán ăn\ngọn gàng hơn mỗi ngày";
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.BackColor = Color.Transparent;
        lblBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(112, 62);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(173, 28);
        lblBrand.TabIndex = 1;
        lblBrand.Text = "Quản Lý Quán Ăn";
        // 
        // pnlLogo
        // 
        pnlLogo.BackColor = Theme.Orange;
        pnlLogo.Controls.Add(lblLogo);
        pnlLogo.Location = new Point(58, 56);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Size = new Size(44, 44);
        pnlLogo.TabIndex = 0;
        // 
        // lblLogo
        // 
        lblLogo.Dock = DockStyle.Fill;
        lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(0, 0);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(44, 44);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "Q";
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlRight
        // 
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(pnlLogin);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(600, 0);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(520, 680);
        pnlRight.TabIndex = 1;
        // 
        // pnlLogin
        // 
        pnlLogin.Controls.Add(pnlNote);
        pnlLogin.Controls.Add(lnkDangKy);
        pnlLogin.Controls.Add(lblChuaCo);
        pnlLogin.Controls.Add(btnDangNhap);
        pnlLogin.Controls.Add(lnkQuenMatKhau);
        pnlLogin.Controls.Add(chkGhiNho);
        pnlLogin.Controls.Add(txtMatKhau);
        pnlLogin.Controls.Add(lblMatKhau);
        pnlLogin.Controls.Add(txtTen);
        pnlLogin.Controls.Add(lblTen);
        pnlLogin.Controls.Add(lblHello);
        pnlLogin.Controls.Add(lblTitle);
        pnlLogin.Location = new Point(80, 120);
        pnlLogin.Name = "pnlLogin";
        pnlLogin.Size = new Size(360, 420);
        pnlLogin.TabIndex = 0;
        // 
        // pnlNote
        // 
        pnlNote.BackColor = Color.FromArgb(248, 250, 252);
        pnlNote.Controls.Add(lblNote);
        pnlNote.Location = new Point(2, 368);
        pnlNote.Name = "pnlNote";
        pnlNote.Size = new Size(356, 44);
        pnlNote.TabIndex = 11;
        // 
        // lblNote
        // 
        lblNote.Dock = DockStyle.Fill;
        lblNote.Font = new Font("Segoe UI", 8.5F);
        lblNote.ForeColor = Theme.Muted;
        lblNote.Location = new Point(0, 0);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(356, 44);
        lblNote.TabIndex = 0;
        lblNote.Text = "Tài khoản mẫu: admin hoặc nhanvien · mật khẩu 123456";
        lblNote.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lnkDangKy
        // 
        lnkDangKy.ActiveLinkColor = Theme.OrangeDark;
        lnkDangKy.AutoSize = true;
        lnkDangKy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lnkDangKy.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkDangKy.LinkColor = Theme.Orange;
        lnkDangKy.Location = new Point(186, 324);
        lnkDangKy.Name = "lnkDangKy";
        lnkDangKy.Size = new Size(90, 20);
        lnkDangKy.TabIndex = 10;
        lnkDangKy.TabStop = true;
        lnkDangKy.Text = "Đăng ký ngay";
        lnkDangKy.LinkClicked += lnkDangKy_LinkClicked;
        // 
        // lblChuaCo
        // 
        lblChuaCo.AutoSize = true;
        lblChuaCo.Font = new Font("Segoe UI", 9F);
        lblChuaCo.ForeColor = Theme.Muted;
        lblChuaCo.Location = new Point(54, 324);
        lblChuaCo.Name = "lblChuaCo";
        lblChuaCo.Size = new Size(130, 20);
        lblChuaCo.TabIndex = 9;
        lblChuaCo.Text = "Chưa có tài khoản?";
        // 
        // btnDangNhap
        // 
        btnDangNhap.BackColor = Theme.Orange;
        btnDangNhap.Cursor = Cursors.Hand;
        btnDangNhap.FlatAppearance.BorderSize = 0;
        btnDangNhap.FlatAppearance.MouseDownBackColor = Theme.OrangeDark;
        btnDangNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnDangNhap.FlatStyle = FlatStyle.Flat;
        btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDangNhap.ForeColor = Color.White;
        btnDangNhap.Location = new Point(2, 264);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Size = new Size(356, 44);
        btnDangNhap.TabIndex = 8;
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.UseVisualStyleBackColor = false;
        btnDangNhap.Click += btnDangNhap_Click;
        // 
        // lnkQuenMatKhau
        // 
        lnkQuenMatKhau.ActiveLinkColor = Theme.OrangeDark;
        lnkQuenMatKhau.AutoSize = false;
        lnkQuenMatKhau.Font = new Font("Segoe UI", 8F);
        lnkQuenMatKhau.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkQuenMatKhau.LinkColor = Theme.Orange;
        lnkQuenMatKhau.Location = new Point(222, 220);
        lnkQuenMatKhau.Name = "lnkQuenMatKhau";
        lnkQuenMatKhau.Size = new Size(136, 22);
        lnkQuenMatKhau.TabIndex = 7;
        lnkQuenMatKhau.TabStop = true;
        lnkQuenMatKhau.Text = "Quên mật khẩu?";
        lnkQuenMatKhau.TextAlign = ContentAlignment.MiddleRight;
        lnkQuenMatKhau.LinkClicked += lnkQuenMatKhau_LinkClicked;
        // 
        // chkGhiNho
        // 
        chkGhiNho.AutoSize = true;
        chkGhiNho.Font = new Font("Segoe UI", 8.5F);
        chkGhiNho.ForeColor = Theme.Muted;
        chkGhiNho.Location = new Point(3, 220);
        chkGhiNho.Name = "chkGhiNho";
        chkGhiNho.Size = new Size(140, 23);
        chkGhiNho.TabIndex = 6;
        chkGhiNho.Text = "Ghi nhớ đăng nhập";
        chkGhiNho.UseVisualStyleBackColor = true;
        // 
        // txtMatKhau
        // 
        txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        txtMatKhau.Font = new Font("Segoe UI", 11F);
        txtMatKhau.Location = new Point(2, 176);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(356, 32);
        txtMatKhau.TabIndex = 5;
        txtMatKhau.UseSystemPasswordChar = true;
        // 
        // lblMatKhau
        // 
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMatKhau.Location = new Point(2, 152);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(70, 19);
        lblMatKhau.TabIndex = 4;
        lblMatKhau.Text = "Mật khẩu";
        // 
        // txtTen
        // 
        txtTen.BorderStyle = BorderStyle.FixedSingle;
        txtTen.Font = new Font("Segoe UI", 11F);
        txtTen.Location = new Point(2, 98);
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(356, 32);
        txtTen.TabIndex = 3;
        // 
        // lblTen
        // 
        lblTen.AutoSize = true;
        lblTen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblTen.Location = new Point(2, 74);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(103, 19);
        lblTen.TabIndex = 2;
        lblTen.Text = "Tên đăng nhập";
        // 
        // lblHello
        // 
        lblHello.AutoSize = true;
        lblHello.Font = new Font("Segoe UI", 9.5F);
        lblHello.ForeColor = Theme.Muted;
        lblHello.Location = new Point(2, 44);
        lblHello.Name = "lblHello";
        lblHello.Size = new Size(217, 21);
        lblHello.TabIndex = 1;
        lblHello.Text = "Chào mừng bạn quay lại quán ăn";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.Location = new Point(-3, -6);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(168, 50);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Đăng nhập";
        // 
        // FormDangNhap
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1120, 680);
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormDangNhap";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập – Quản Lý Quán Ăn";
        pnlLeft.ResumeLayout(false);
        pnlLeft.PerformLayout();
        pnlLogo.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        pnlLogin.ResumeLayout(false);
        pnlLogin.PerformLayout();
        pnlNote.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlLeft;
    private Label lblFooter;
    private Label lblFeature4;
    private Label lblFeature3;
    private Label lblFeature2;
    private Label lblFeature1;
    private Label lblDesc;
    private Label lblSlogan;
    private Label lblBrand;
    private Panel pnlLogo;
    private Label lblLogo;
    private Panel pnlRight;
    private Panel pnlLogin;
    private Panel pnlNote;
    private Label lblNote;
    private LinkLabel lnkDangKy;
    private Label lblChuaCo;
    private Button btnDangNhap;
    private LinkLabel lnkQuenMatKhau;
    private CheckBox chkGhiNho;
    private TextBox txtMatKhau;
    private Label lblMatKhau;
    private TextBox txtTen;
    private Label lblTen;
    private Label lblHello;
    private Label lblTitle;
}
