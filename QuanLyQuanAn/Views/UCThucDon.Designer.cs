using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

partial class UCThucDon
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

    #region Component Designer generated code

    private void InitializeComponent()
    {
        pnlToolbar = new Panel();
        tlpToolbar = new TableLayoutPanel();
        txtTimMon = new TextBox();
        cboLocLoai = new ComboBox();
        cboSapXep = new ComboBox();
        btnThemMon = new Button();
        btnXoaMon = new Button();
        btnNgungBan = new Button();
        pnlBody = new Panel();
        tlpBody = new TableLayoutPanel();
        dgvMon = new DataGridView();
        colMa = new DataGridViewTextBoxColumn();
        colTen = new DataGridViewTextBoxColumn();
        colLoai = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colDonVi = new DataGridViewTextBoxColumn();
        colDoanhThu = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        pnlForm = new Panel();
        lblNote = new Label();
        btnLuu = new Button();
        chkDangBan = new CheckBox();
        lblTrangThai = new Label();
        txtDonVi = new TextBox();
        lblDonVi = new Label();
        txtDonGia = new TextBox();
        lblDonGia = new Label();
        cboLoai = new ComboBox();
        lblLoai = new Label();
        txtTenMon = new TextBox();
        lblTenMon = new Label();
        lblDangChon = new Label();
        lblFormTitle = new Label();
        pnlToolbar.SuspendLayout();
        tlpToolbar.SuspendLayout();
        pnlBody.SuspendLayout();
        tlpBody.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMon).BeginInit();
        pnlForm.SuspendLayout();
        SuspendLayout();
        // 
        // pnlToolbar
        // 
        pnlToolbar.Controls.Add(tlpToolbar);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(20, 20);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1100, 44);
        pnlToolbar.TabIndex = 0;
        // 
        // tlpToolbar
        // 
        tlpToolbar.ColumnCount = 6;
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        tlpToolbar.Controls.Add(txtTimMon, 0, 0);
        tlpToolbar.Controls.Add(cboLocLoai, 1, 0);
        tlpToolbar.Controls.Add(cboSapXep, 2, 0);
        tlpToolbar.Controls.Add(btnThemMon, 3, 0);
        tlpToolbar.Controls.Add(btnXoaMon, 4, 0);
        tlpToolbar.Controls.Add(btnNgungBan, 5, 0);
        tlpToolbar.Dock = DockStyle.Fill;
        tlpToolbar.Location = new Point(0, 0);
        tlpToolbar.Name = "tlpToolbar";
        tlpToolbar.RowCount = 1;
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpToolbar.Size = new Size(1100, 44);
        tlpToolbar.TabIndex = 0;
        // 
        // txtTimMon
        // 
        txtTimMon.BorderStyle = BorderStyle.FixedSingle;
        txtTimMon.Dock = DockStyle.Fill;
        txtTimMon.Font = new Font("Segoe UI", 10F);
        txtTimMon.Location = new Point(0, 0);
        txtTimMon.Margin = new Padding(0, 7, 10, 7);
        txtTimMon.Name = "txtTimMon";
        txtTimMon.PlaceholderText = "Tìm món...";
        txtTimMon.Size = new Size(364, 30);
        txtTimMon.TabIndex = 0;
        txtTimMon.TextChanged += txtTimMon_TextChanged;
        // 
        // cboLocLoai
        // 
        cboLocLoai.Dock = DockStyle.Fill;
        cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocLoai.FlatStyle = FlatStyle.Flat;
        cboLocLoai.Font = new Font("Segoe UI", 10F);
        cboLocLoai.Location = new Point(374, 0);
        cboLocLoai.Margin = new Padding(0, 6, 10, 6);
        cboLocLoai.Name = "cboLocLoai";
        cboLocLoai.Size = new Size(177, 31);
        cboLocLoai.TabIndex = 1;
        cboLocLoai.SelectedIndexChanged += cboLocLoai_SelectedIndexChanged;
        // 
        // cboSapXep
        // 
        cboSapXep.Dock = DockStyle.Fill;
        cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSapXep.FlatStyle = FlatStyle.Flat;
        cboSapXep.Font = new Font("Segoe UI", 9.5F);
        cboSapXep.Location = new Point(539, 6);
        cboSapXep.Margin = new Padding(0, 6, 10, 6);
        cboSapXep.Name = "cboSapXep";
        cboSapXep.Size = new Size(199, 31);
        cboSapXep.TabIndex = 2;
        cboSapXep.SelectedIndexChanged += cboSapXep_SelectedIndexChanged;
        // 
        // btnThemMon
        // 
        btnThemMon.BackColor = Theme.Orange;
        btnThemMon.Cursor = Cursors.Hand;
        btnThemMon.Dock = DockStyle.Fill;
        btnThemMon.FlatAppearance.BorderSize = 0;
        btnThemMon.FlatAppearance.MouseDownBackColor = Theme.OrangeDark;
        btnThemMon.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnThemMon.FlatStyle = FlatStyle.Flat;
        btnThemMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThemMon.ForeColor = Color.White;
        btnThemMon.Location = new Point(561, 0);
        btnThemMon.Margin = new Padding(0, 0, 10, 0);
        btnThemMon.Name = "btnThemMon";
        btnThemMon.Size = new Size(177, 44);
        btnThemMon.TabIndex = 2;
        btnThemMon.Text = "+ Thêm món";
        btnThemMon.UseVisualStyleBackColor = false;
        btnThemMon.Click += btnThemMon_Click;
        // 
        // btnXoaMon
        // 
        btnXoaMon.BackColor = Color.White;
        btnXoaMon.Cursor = Cursors.Hand;
        btnXoaMon.Dock = DockStyle.Fill;
        btnXoaMon.FlatAppearance.BorderColor = Theme.Line;
        btnXoaMon.FlatStyle = FlatStyle.Flat;
        btnXoaMon.Font = new Font("Segoe UI", 9.5F);
        btnXoaMon.ForeColor = Theme.Red;
        btnXoaMon.Location = new Point(748, 0);
        btnXoaMon.Margin = new Padding(0, 0, 10, 0);
        btnXoaMon.Name = "btnXoaMon";
        btnXoaMon.Size = new Size(166, 44);
        btnXoaMon.TabIndex = 3;
        btnXoaMon.Text = "Xóa";
        btnXoaMon.UseVisualStyleBackColor = false;
        btnXoaMon.Click += btnXoaMon_Click;
        // 
        // btnNgungBan
        // 
        btnNgungBan.BackColor = Color.White;
        btnNgungBan.Cursor = Cursors.Hand;
        btnNgungBan.Dock = DockStyle.Fill;
        btnNgungBan.FlatAppearance.BorderColor = Theme.Line;
        btnNgungBan.FlatStyle = FlatStyle.Flat;
        btnNgungBan.Font = new Font("Segoe UI", 9.5F);
        btnNgungBan.ForeColor = Theme.Navy2;
        btnNgungBan.Location = new Point(924, 0);
        btnNgungBan.Margin = new Padding(0);
        btnNgungBan.Name = "btnNgungBan";
        btnNgungBan.Size = new Size(176, 44);
        btnNgungBan.TabIndex = 4;
        btnNgungBan.Text = "Ngừng bán";
        btnNgungBan.UseVisualStyleBackColor = false;
        btnNgungBan.Click += btnNgungBan_Click;
        // 
        // pnlBody
        // 
        pnlBody.Controls.Add(tlpBody);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(20, 64);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new Padding(0, 12, 0, 0);
        pnlBody.Size = new Size(1100, 660);
        pnlBody.TabIndex = 1;
        // 
        // tlpBody
        // 
        tlpBody.ColumnCount = 2;
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpBody.Controls.Add(dgvMon, 0, 0);
        tlpBody.Controls.Add(pnlForm, 1, 0);
        tlpBody.Dock = DockStyle.Fill;
        tlpBody.Location = new Point(0, 12);
        tlpBody.Name = "tlpBody";
        tlpBody.RowCount = 1;
        tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBody.Size = new Size(1100, 648);
        tlpBody.TabIndex = 0;
        // 
        // dgvMon
        // 
        dgvMon.AllowUserToAddRows = false;
        dgvMon.AllowUserToDeleteRows = false;
        dgvMon.AllowUserToResizeRows = false;
        dgvMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMon.BackgroundColor = Color.White;
        dgvMon.BorderStyle = BorderStyle.None;
        dgvMon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvMon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvMon.ColumnHeadersHeight = 38;
        dgvMon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvMon.Columns.AddRange(new DataGridViewColumn[] { colMa, colTen, colLoai, colDonGia, colDonVi, colDoanhThu, colTrangThai });
        dgvMon.Dock = DockStyle.Fill;
        dgvMon.EnableHeadersVisualStyles = false;
        dgvMon.GridColor = Theme.Line;
        dgvMon.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            SelectionForeColor = Theme.Muted
        };
        dgvMon.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 9F),
            ForeColor = Theme.TextColor,
            SelectionBackColor = Theme.OrangeSoft,
            SelectionForeColor = Theme.TextColor,
            Padding = new Padding(4, 0, 4, 0)
        };
        dgvMon.Location = new Point(0, 0);
        dgvMon.Margin = new Padding(0, 0, 12, 0);
        dgvMon.MultiSelect = false;
        dgvMon.Name = "dgvMon";
        dgvMon.ReadOnly = true;
        dgvMon.RowHeadersVisible = false;
        dgvMon.RowTemplate.Height = 36;
        dgvMon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMon.Size = new Size(692, 648);
        dgvMon.TabIndex = 0;
        dgvMon.SelectionChanged += dgvMon_SelectionChanged;
        dgvMon.CellFormatting += dgvMon_CellFormatting;
        // 
        // colMa
        // 
        colMa.FillWeight = 8F;
        colMa.HeaderText = "Mã";
        colMa.Name = "colMa";
        colMa.ReadOnly = true;
        // 
        // colTen
        // 
        colTen.FillWeight = 32F;
        colTen.HeaderText = "Tên món";
        colTen.Name = "colTen";
        colTen.ReadOnly = true;
        // 
        // colLoai
        // 
        colLoai.FillWeight = 19F;
        colLoai.HeaderText = "Loại";
        colLoai.Name = "colLoai";
        colLoai.ReadOnly = true;
        // 
        // colDonGia
        // 
        colDonGia.FillWeight = 15F;
        colDonGia.HeaderText = "Đơn giá";
        colDonGia.Name = "colDonGia";
        colDonGia.ReadOnly = true;
        colDonGia.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0"
        };
        // 
        // colDonVi
        // 
        colDonVi.FillWeight = 10F;
        colDonVi.HeaderText = "ĐVT";
        colDonVi.Name = "colDonVi";
        colDonVi.ReadOnly = true;
        // 
        // colDoanhThu
        // 
        colDoanhThu.FillWeight = 14F;
        colDoanhThu.HeaderText = "Doanh thu";
        colDoanhThu.Name = "colDoanhThu";
        colDoanhThu.ReadOnly = true;
        colDoanhThu.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0"
        };
        // 
        // colTrangThai
        // 
        colTrangThai.FillWeight = 16F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // pnlForm
        // 
        pnlForm.BackColor = Color.White;
        pnlForm.Controls.Add(lblNote);
        pnlForm.Controls.Add(btnLuu);
        pnlForm.Controls.Add(chkDangBan);
        pnlForm.Controls.Add(lblTrangThai);
        pnlForm.Controls.Add(txtDonVi);
        pnlForm.Controls.Add(lblDonVi);
        pnlForm.Controls.Add(txtDonGia);
        pnlForm.Controls.Add(lblDonGia);
        pnlForm.Controls.Add(cboLoai);
        pnlForm.Controls.Add(lblLoai);
        pnlForm.Controls.Add(txtTenMon);
        pnlForm.Controls.Add(lblTenMon);
        pnlForm.Controls.Add(lblDangChon);
        pnlForm.Controls.Add(lblFormTitle);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Location = new Point(704, 0);
        pnlForm.Margin = new Padding(0);
        pnlForm.Name = "pnlForm";
        pnlForm.Size = new Size(396, 648);
        pnlForm.TabIndex = 1;
        // 
        // lblNote
        // 
        lblNote.Font = new Font("Segoe UI", 8.5F);
        lblNote.ForeColor = Theme.Muted;
        lblNote.Location = new Point(16, 414);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(360, 60);
        lblNote.TabIndex = 13;
        lblNote.Text = "Món ngừng bán vẫn giữ trong thực đơn nhưng không hiện khi gọi món.";
        // 
        // btnLuu
        // 
        btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnLuu.BackColor = Theme.Orange;
        btnLuu.Cursor = Cursors.Hand;
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatAppearance.MouseDownBackColor = Theme.OrangeDark;
        btnLuu.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(16, 360);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(360, 42);
        btnLuu.TabIndex = 12;
        btnLuu.Text = "Lưu thay đổi";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += btnLuu_Click;
        // 
        // chkDangBan
        // 
        chkDangBan.AutoSize = true;
        chkDangBan.Font = new Font("Segoe UI", 9.5F);
        chkDangBan.Location = new Point(18, 314);
        chkDangBan.Name = "chkDangBan";
        chkDangBan.Size = new Size(120, 25);
        chkDangBan.TabIndex = 11;
        chkDangBan.Text = "Đang bán";
        chkDangBan.UseVisualStyleBackColor = true;
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblTrangThai.Location = new Point(16, 292);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(73, 19);
        lblTrangThai.TabIndex = 10;
        lblTrangThai.Text = "Trạng thái";
        // 
        // txtDonVi
        // 
        txtDonVi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtDonVi.BorderStyle = BorderStyle.FixedSingle;
        txtDonVi.Font = new Font("Segoe UI", 10F);
        txtDonVi.Location = new Point(16, 254);
        txtDonVi.Name = "txtDonVi";
        txtDonVi.Size = new Size(360, 30);
        txtDonVi.TabIndex = 9;
        // 
        // lblDonVi
        // 
        lblDonVi.AutoSize = true;
        lblDonVi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDonVi.Location = new Point(16, 232);
        lblDonVi.Name = "lblDonVi";
        lblDonVi.Size = new Size(82, 19);
        lblDonVi.TabIndex = 8;
        lblDonVi.Text = "Đơn vị tính";
        // 
        // txtDonGia
        // 
        txtDonGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtDonGia.BorderStyle = BorderStyle.FixedSingle;
        txtDonGia.Font = new Font("Segoe UI", 10F);
        txtDonGia.Location = new Point(16, 194);
        txtDonGia.Name = "txtDonGia";
        txtDonGia.Size = new Size(360, 30);
        txtDonGia.TabIndex = 7;
        // 
        // lblDonGia
        // 
        lblDonGia.AutoSize = true;
        lblDonGia.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDonGia.Location = new Point(16, 172);
        lblDonGia.Name = "lblDonGia";
        lblDonGia.Size = new Size(61, 19);
        lblDonGia.TabIndex = 6;
        lblDonGia.Text = "Đơn giá";
        // 
        // cboLoai
        // 
        cboLoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoai.FlatStyle = FlatStyle.Flat;
        cboLoai.Font = new Font("Segoe UI", 10F);
        cboLoai.Location = new Point(16, 134);
        cboLoai.Name = "cboLoai";
        cboLoai.Size = new Size(360, 31);
        cboLoai.TabIndex = 5;
        // 
        // lblLoai
        // 
        lblLoai.AutoSize = true;
        lblLoai.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblLoai.Location = new Point(16, 112);
        lblLoai.Name = "lblLoai";
        lblLoai.Size = new Size(73, 19);
        lblLoai.TabIndex = 4;
        lblLoai.Text = "Loại món";
        // 
        // txtTenMon
        // 
        txtTenMon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTenMon.BorderStyle = BorderStyle.FixedSingle;
        txtTenMon.Font = new Font("Segoe UI", 10F);
        txtTenMon.Location = new Point(16, 74);
        txtTenMon.Name = "txtTenMon";
        txtTenMon.Size = new Size(360, 30);
        txtTenMon.TabIndex = 3;
        // 
        // lblTenMon
        // 
        lblTenMon.AutoSize = true;
        lblTenMon.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblTenMon.Location = new Point(16, 52);
        lblTenMon.Name = "lblTenMon";
        lblTenMon.Size = new Size(70, 19);
        lblTenMon.TabIndex = 2;
        lblTenMon.Text = "Tên món";
        // 
        // lblDangChon
        // 
        lblDangChon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDangChon.Font = new Font("Segoe UI", 8.5F);
        lblDangChon.ForeColor = Theme.Muted;
        lblDangChon.Location = new Point(240, 18);
        lblDangChon.Name = "lblDangChon";
        lblDangChon.Size = new Size(136, 20);
        lblDangChon.TabIndex = 1;
        lblDangChon.Text = "Đang chọn #1";
        lblDangChon.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFormTitle.Location = new Point(14, 14);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(125, 25);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Thông tin món";
        // 
        // UCThucDon
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Theme.Background;
        Controls.Add(pnlBody);
        Controls.Add(pnlToolbar);
        Font = new Font("Segoe UI", 9F);
        Name = "UCThucDon";
        Padding = new Padding(20);
        Size = new Size(1140, 744);
        pnlToolbar.ResumeLayout(false);
        tlpToolbar.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        tlpBody.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMon).EndInit();
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlToolbar;
    private TableLayoutPanel tlpToolbar;
    private TextBox txtTimMon;
    private ComboBox cboLocLoai;
    private ComboBox cboSapXep;
    private Button btnThemMon;
    private Button btnXoaMon;
    private Button btnNgungBan;
    private Panel pnlBody;
    private TableLayoutPanel tlpBody;
    private DataGridView dgvMon;
    private DataGridViewTextBoxColumn colMa;
    private DataGridViewTextBoxColumn colTen;
    private DataGridViewTextBoxColumn colLoai;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colDonVi;
    private DataGridViewTextBoxColumn colDoanhThu;
    private DataGridViewTextBoxColumn colTrangThai;
    private Panel pnlForm;
    private Label lblNote;
    private Button btnLuu;
    private CheckBox chkDangBan;
    private Label lblTrangThai;
    private TextBox txtDonVi;
    private Label lblDonVi;
    private TextBox txtDonGia;
    private Label lblDonGia;
    private ComboBox cboLoai;
    private Label lblLoai;
    private TextBox txtTenMon;
    private Label lblTenMon;
    private Label lblDangChon;
    private Label lblFormTitle;
}
