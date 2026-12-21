using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

partial class MainForm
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
        pnlMain = new Panel();
        pnlContent = new Panel();
        pnlHeader = new Panel();
        lblAvatar = new Label();
        lblNgay = new Label();
        lblSub = new Label();
        lblTitle = new Label();
        pnlSidebar = new Panel();
        pnlBrand = new Panel();
        pnlLogo = new Panel();
        lblLogo = new Label();
        lblAppSub = new Label();
        lblBrand = new Label();
        pnlNav = new Panel();
        btnQuanTri = new Button();
        btnThongKe = new Button();
        btnBep = new Button();
        btnThucDon = new Button();
        btnSoDo = new Button();
        lblNav = new Label();
        pnlFooter = new Panel();
        pnlFooterLine = new Panel();
        btnDangXuat = new Button();
        lblMssv = new Label();
        lblVaiTro = new Label();
        lblTenUser = new Label();
        pnlMain.SuspendLayout();
        pnlHeader.SuspendLayout();
        pnlSidebar.SuspendLayout();
        pnlBrand.SuspendLayout();
        pnlLogo.SuspendLayout();
        pnlNav.SuspendLayout();
        pnlFooter.SuspendLayout();
        SuspendLayout();
        // 
        // pnlMain
        // 
        pnlMain.BackColor = Theme.Background;
        pnlMain.Controls.Add(pnlContent);
        pnlMain.Controls.Add(pnlHeader);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(240, 0);
        pnlMain.Name = "pnlMain";
        pnlMain.Size = new Size(1140, 820);
        pnlMain.TabIndex = 1;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Theme.Background;
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 76);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1140, 744);
        pnlContent.TabIndex = 1;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblAvatar);
        pnlHeader.Controls.Add(lblNgay);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1140, 76);
        pnlHeader.TabIndex = 0;
        // 
        // lblAvatar
        // 
        lblAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblAvatar.BackColor = Theme.Line;
        lblAvatar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAvatar.ForeColor = Theme.Navy3;
        lblAvatar.Location = new Point(1076, 19);
        lblAvatar.Name = "lblAvatar";
        lblAvatar.Size = new Size(38, 38);
        lblAvatar.TabIndex = 3;
        lblAvatar.Text = "HP";
        lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblNgay
        // 
        lblNgay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblNgay.Font = new Font("Segoe UI", 9F);
        lblNgay.ForeColor = Theme.Muted;
        lblNgay.Location = new Point(880, 28);
        lblNgay.Name = "lblNgay";
        lblNgay.Size = new Size(180, 20);
        lblNgay.TabIndex = 2;
        lblNgay.Text = "Thứ Hai, 07/12/2026";
        lblNgay.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 8.5F);
        lblSub.ForeColor = Theme.Muted;
        lblSub.Location = new Point(26, 46);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(220, 19);
        lblSub.TabIndex = 1;
        lblSub.Text = "Theo dõi bàn trống và bàn có khách";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 13);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(136, 35);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Sơ đồ bàn";
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Theme.Navy;
        pnlSidebar.Controls.Add(pnlFooter);
        pnlSidebar.Controls.Add(pnlNav);
        pnlSidebar.Controls.Add(pnlBrand);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(240, 820);
        pnlSidebar.TabIndex = 0;
        // 
        // pnlBrand
        // 
        pnlBrand.Controls.Add(pnlLogo);
        pnlBrand.Controls.Add(lblAppSub);
        pnlBrand.Controls.Add(lblBrand);
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(240, 100);
        pnlBrand.TabIndex = 0;
        // 
        // pnlLogo
        // 
        pnlLogo.BackColor = Theme.Orange;
        pnlLogo.Controls.Add(lblLogo);
        pnlLogo.Location = new Point(20, 26);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Size = new Size(40, 40);
        pnlLogo.TabIndex = 0;
        // 
        // lblLogo
        // 
        lblLogo.Dock = DockStyle.Fill;
        lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(0, 0);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(40, 40);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "Q";
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblAppSub
        // 
        lblAppSub.AutoSize = true;
        lblAppSub.Font = new Font("Segoe UI", 7.5F);
        lblAppSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblAppSub.Location = new Point(70, 54);
        lblAppSub.Name = "lblAppSub";
        lblAppSub.Size = new Size(118, 17);
        lblAppSub.TabIndex = 2;
        lblAppSub.Text = "SQL Server · EF Core";
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(68, 28);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(154, 25);
        lblBrand.TabIndex = 1;
        lblBrand.Text = "Quản Lý Quán Ăn";
        // 
        // pnlNav
        // 
        pnlNav.Controls.Add(btnQuanTri);
        pnlNav.Controls.Add(btnThongKe);
        pnlNav.Controls.Add(btnBep);
        pnlNav.Controls.Add(btnThucDon);
        pnlNav.Controls.Add(btnSoDo);
        pnlNav.Controls.Add(lblNav);
        pnlNav.Location = new Point(0, 108);
        pnlNav.Name = "pnlNav";
        pnlNav.Size = new Size(240, 282);
        pnlNav.TabIndex = 1;
        // 
        // btnQuanTri
        // 
        btnQuanTri.BackColor = Theme.Navy;
        btnQuanTri.Cursor = Cursors.Hand;
        btnQuanTri.FlatAppearance.BorderSize = 0;
        btnQuanTri.FlatAppearance.MouseOverBackColor = Theme.Navy2;
        btnQuanTri.FlatStyle = FlatStyle.Flat;
        btnQuanTri.Font = new Font("Segoe UI", 10F);
        btnQuanTri.ForeColor = Theme.SidebarText;
        btnQuanTri.Location = new Point(12, 216);
        btnQuanTri.Name = "btnQuanTri";
        btnQuanTri.Padding = new Padding(10, 0, 0, 0);
        btnQuanTri.Size = new Size(216, 40);
        btnQuanTri.TabIndex = 4;
        btnQuanTri.Text = "Quản trị";
        btnQuanTri.TextAlign = ContentAlignment.MiddleLeft;
        btnQuanTri.UseVisualStyleBackColor = false;
        btnQuanTri.Click += btnQuanTri_Click;
        // 
        // btnBep
        // 
        btnBep.BackColor = Theme.Navy;
        btnBep.Cursor = Cursors.Hand;
        btnBep.FlatAppearance.BorderSize = 0;
        btnBep.FlatAppearance.MouseOverBackColor = Theme.Navy2;
        btnBep.FlatStyle = FlatStyle.Flat;
        btnBep.Font = new Font("Segoe UI", 10F);
        btnBep.ForeColor = Theme.SidebarText;
        btnBep.Location = new Point(12, 124);
        btnBep.Name = "btnBep";
        btnBep.Padding = new Padding(10, 0, 0, 0);
        btnBep.Size = new Size(216, 40);
        btnBep.TabIndex = 6;
        btnBep.Text = "Bếp";
        btnBep.TextAlign = ContentAlignment.MiddleLeft;
        btnBep.UseVisualStyleBackColor = false;
        btnBep.Click += btnBep_Click;
        // 
        // btnThongKe
        // 
        btnThongKe.BackColor = Theme.Navy;
        btnThongKe.Cursor = Cursors.Hand;
        btnThongKe.FlatAppearance.BorderSize = 0;
        btnThongKe.FlatAppearance.MouseOverBackColor = Theme.Navy2;
        btnThongKe.FlatStyle = FlatStyle.Flat;
        btnThongKe.Font = new Font("Segoe UI", 10F);
        btnThongKe.ForeColor = Theme.SidebarText;
        btnThongKe.Location = new Point(12, 170);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Padding = new Padding(10, 0, 0, 0);
        btnThongKe.Size = new Size(216, 40);
        btnThongKe.TabIndex = 3;
        btnThongKe.Text = "Thống kê";
        btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
        btnThongKe.UseVisualStyleBackColor = false;
        btnThongKe.Click += btnThongKe_Click;
        // 
        // btnThucDon
        // 
        btnThucDon.BackColor = Theme.Navy;
        btnThucDon.Cursor = Cursors.Hand;
        btnThucDon.FlatAppearance.BorderSize = 0;
        btnThucDon.FlatAppearance.MouseOverBackColor = Theme.Navy2;
        btnThucDon.FlatStyle = FlatStyle.Flat;
        btnThucDon.Font = new Font("Segoe UI", 10F);
        btnThucDon.ForeColor = Theme.SidebarText;
        btnThucDon.Location = new Point(12, 78);
        btnThucDon.Name = "btnThucDon";
        btnThucDon.Padding = new Padding(10, 0, 0, 0);
        btnThucDon.Size = new Size(216, 40);
        btnThucDon.TabIndex = 2;
        btnThucDon.Text = "Thực đơn";
        btnThucDon.TextAlign = ContentAlignment.MiddleLeft;
        btnThucDon.UseVisualStyleBackColor = false;
        btnThucDon.Click += btnThucDon_Click;
        // 
        // btnSoDo
        // 
        btnSoDo.BackColor = Theme.Orange;
        btnSoDo.Cursor = Cursors.Hand;
        btnSoDo.FlatAppearance.BorderSize = 0;
        btnSoDo.FlatStyle = FlatStyle.Flat;
        btnSoDo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSoDo.ForeColor = Color.White;
        btnSoDo.Location = new Point(12, 32);
        btnSoDo.Name = "btnSoDo";
        btnSoDo.Padding = new Padding(10, 0, 0, 0);
        btnSoDo.Size = new Size(216, 40);
        btnSoDo.TabIndex = 1;
        btnSoDo.Text = "Sơ đồ bàn";
        btnSoDo.TextAlign = ContentAlignment.MiddleLeft;
        btnSoDo.UseVisualStyleBackColor = false;
        btnSoDo.Click += btnSoDo_Click;
        // 
        // lblNav
        // 
        lblNav.AutoSize = true;
        lblNav.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblNav.ForeColor = Color.FromArgb(100, 116, 139);
        lblNav.Location = new Point(20, 8);
        lblNav.Name = "lblNav";
        lblNav.Size = new Size(88, 17);
        lblNav.TabIndex = 0;
        lblNav.Text = "ĐIỀU HƯỚNG";
        // 
        // pnlFooter
        // 
        pnlFooter.Controls.Add(pnlFooterLine);
        pnlFooter.Controls.Add(btnDangXuat);
        pnlFooter.Controls.Add(lblMssv);
        pnlFooter.Controls.Add(lblVaiTro);
        pnlFooter.Controls.Add(lblTenUser);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 664);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(240, 156);
        pnlFooter.TabIndex = 2;
        // 
        // pnlFooterLine
        // 
        pnlFooterLine.BackColor = Theme.Navy2;
        pnlFooterLine.Dock = DockStyle.Top;
        pnlFooterLine.Location = new Point(0, 0);
        pnlFooterLine.Name = "pnlFooterLine";
        pnlFooterLine.Size = new Size(240, 1);
        pnlFooterLine.TabIndex = 0;
        // 
        // btnDangXuat
        // 
        btnDangXuat.BackColor = Color.FromArgb(41, 27, 27);
        btnDangXuat.Cursor = Cursors.Hand;
        btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(127, 29, 29);
        btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 26, 3);
        btnDangXuat.FlatStyle = FlatStyle.Flat;
        btnDangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDangXuat.ForeColor = Color.FromArgb(252, 165, 165);
        btnDangXuat.Location = new Point(16, 104);
        btnDangXuat.Name = "btnDangXuat";
        btnDangXuat.Size = new Size(208, 36);
        btnDangXuat.TabIndex = 4;
        btnDangXuat.Text = "Đăng xuất";
        btnDangXuat.UseVisualStyleBackColor = false;
        btnDangXuat.Click += btnDangXuat_Click;
        // 
        // lblMssv
        // 
        lblMssv.AutoSize = true;
        lblMssv.Font = new Font("Segoe UI", 7.5F);
        lblMssv.ForeColor = Color.FromArgb(148, 163, 184);
        lblMssv.Location = new Point(18, 72);
        lblMssv.Name = "lblMssv";
        lblMssv.Size = new Size(140, 17);
        lblMssv.TabIndex = 3;
        lblMssv.Text = "6551071063 · CQ.65.CNTT";
        // 
        // lblVaiTro
        // 
        lblVaiTro.AutoSize = true;
        lblVaiTro.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblVaiTro.ForeColor = Color.FromArgb(253, 186, 116);
        lblVaiTro.Location = new Point(18, 48);
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Size = new Size(58, 17);
        lblVaiTro.TabIndex = 2;
        lblVaiTro.Text = "● Quản lý";
        // 
        // lblTenUser
        // 
        lblTenUser.AutoSize = true;
        lblTenUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTenUser.ForeColor = Color.FromArgb(226, 232, 240);
        lblTenUser.Location = new Point(16, 20);
        lblTenUser.Name = "lblTenUser";
        lblTenUser.Size = new Size(119, 23);
        lblTenUser.TabIndex = 1;
        lblTenUser.Text = "Hình Vĩnh Phát";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Theme.Background;
        ClientSize = new Size(1380, 820);
        Controls.Add(pnlMain);
        Controls.Add(pnlSidebar);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1180, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản Lý Quán Ăn";
        WindowState = FormWindowState.Maximized;
        pnlMain.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        pnlLogo.ResumeLayout(false);
        pnlNav.ResumeLayout(false);
        pnlNav.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlMain;
    private Panel pnlContent;
    private Panel pnlHeader;
    private Label lblAvatar;
    private Label lblNgay;
    private Label lblSub;
    private Label lblTitle;
    private Panel pnlSidebar;
    private Panel pnlBrand;
    private Panel pnlLogo;
    private Label lblLogo;
    private Label lblAppSub;
    private Label lblBrand;
    private Panel pnlNav;
    private Button btnQuanTri;
    private Button btnThongKe;
    private Button btnBep;
    private Button btnThucDon;
    private Button btnSoDo;
    private Label lblNav;
    private Panel pnlFooter;
    private Panel pnlFooterLine;
    private Button btnDangXuat;
    private Label lblMssv;
    private Label lblVaiTro;
    private Label lblTenUser;
}
