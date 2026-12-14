using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

partial class UCGoiMon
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
        tlpMain = new TableLayoutPanel();
        pnlLeftPanel = new Panel();
        flpMon = new FlowLayoutPanel();
        flpLoai = new FlowLayoutPanel();
        txtTimMon = new TextBox();
        lblSoMon = new Label();
        lblTieuDe = new Label();
        pnlCenter = new Panel();
        txtGhiChu = new TextBox();
        cboGhiChuNhanh = new ComboBox();
        btnXoaMon = new Button();
        btnTang = new Button();
        btnGiam = new Button();
        dgvOrder = new DataGridView();
        colTen = new DataGridViewTextBoxColumn();
        colSL = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        lblMonOrder = new Label();
        lblOrderTitle = new Label();
        pnlRightPanel = new Panel();
        btnQuayVe = new Button();
        btnThanhToan = new Button();
        btnGopBan = new Button();
        btnDoiBan = new Button();
        btnInTamTinh = new Button();
        lblTong = new Label();
        lblTongLabel = new Label();
        pnlLine2 = new Panel();
        txtVat = new TextBox();
        lblVatLabel = new Label();
        txtGiamGia = new TextBox();
        lblGiamGiaLabel = new Label();
        lblTamTinh = new Label();
        lblTamTinhLabel = new Label();
        pnlLine1 = new Panel();
        numSoNguoi = new NumericUpDown();
        lblSoNguoiLabel = new Label();
        lblBanInfo = new Label();
        lblTT = new Label();
        tlpMain.SuspendLayout();
        pnlLeftPanel.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
        pnlRightPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numSoNguoi).BeginInit();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 3;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
        tlpMain.Controls.Add(pnlLeftPanel, 0, 0);
        tlpMain.Controls.Add(pnlCenter, 1, 0);
        tlpMain.Controls.Add(pnlRightPanel, 2, 0);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Location = new Point(20, 20);
        tlpMain.Name = "tlpMain";
        tlpMain.RowCount = 1;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.Size = new Size(1100, 704);
        tlpMain.TabIndex = 0;
        // 
        // pnlLeftPanel
        // 
        pnlLeftPanel.BackColor = Color.White;
        pnlLeftPanel.Controls.Add(flpMon);
        pnlLeftPanel.Controls.Add(flpLoai);
        pnlLeftPanel.Controls.Add(txtTimMon);
        pnlLeftPanel.Controls.Add(lblSoMon);
        pnlLeftPanel.Controls.Add(lblTieuDe);
        pnlLeftPanel.Dock = DockStyle.Fill;
        pnlLeftPanel.Location = new Point(0, 0);
        pnlLeftPanel.Margin = new Padding(0, 0, 12, 0);
        pnlLeftPanel.Name = "pnlLeftPanel";
        pnlLeftPanel.Size = new Size(428, 704);
        pnlLeftPanel.TabIndex = 0;
        // 
        // flpMon
        // 
        flpMon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        flpMon.AutoScroll = true;
        flpMon.BackColor = Color.White;
        flpMon.Location = new Point(16, 126);
        flpMon.Name = "flpMon";
        flpMon.Size = new Size(396, 562);
        flpMon.TabIndex = 4;
        // 
        // flpLoai
        // 
        flpLoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        flpLoai.BackColor = Color.White;
        flpLoai.Location = new Point(16, 86);
        flpLoai.Name = "flpLoai";
        flpLoai.Size = new Size(396, 30);
        flpLoai.TabIndex = 3;
        flpLoai.WrapContents = false;
        // 
        // txtTimMon
        // 
        txtTimMon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTimMon.BorderStyle = BorderStyle.FixedSingle;
        txtTimMon.Font = new Font("Segoe UI", 10F);
        txtTimMon.Location = new Point(16, 46);
        txtTimMon.Name = "txtTimMon";
        txtTimMon.PlaceholderText = "Tìm món...";
        txtTimMon.Size = new Size(396, 30);
        txtTimMon.TabIndex = 2;
        txtTimMon.TextChanged += txtTimMon_TextChanged;
        // 
        // lblSoMon
        // 
        lblSoMon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSoMon.Font = new Font("Segoe UI", 8.5F);
        lblSoMon.ForeColor = Theme.Muted;
        lblSoMon.Location = new Point(318, 18);
        lblSoMon.Name = "lblSoMon";
        lblSoMon.Size = new Size(94, 20);
        lblSoMon.TabIndex = 1;
        lblSoMon.Text = "18 món";
        lblSoMon.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTieuDe.Location = new Point(14, 14);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(92, 25);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Thực đơn";
        // 
        // pnlCenter
        // 
        pnlCenter.BackColor = Color.White;
        pnlCenter.Controls.Add(cboGhiChuNhanh);
        pnlCenter.Controls.Add(txtGhiChu);
        pnlCenter.Controls.Add(btnXoaMon);
        pnlCenter.Controls.Add(btnTang);
        pnlCenter.Controls.Add(btnGiam);
        pnlCenter.Controls.Add(dgvOrder);
        pnlCenter.Controls.Add(lblMonOrder);
        pnlCenter.Controls.Add(lblOrderTitle);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Location = new Point(440, 0);
        pnlCenter.Margin = new Padding(0, 0, 12, 0);
        pnlCenter.Name = "pnlCenter";
        pnlCenter.Size = new Size(362, 704);
        pnlCenter.TabIndex = 1;
        // 
        // cboGhiChuNhanh
        // 
        cboGhiChuNhanh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cboGhiChuNhanh.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGhiChuNhanh.FlatStyle = FlatStyle.Flat;
        cboGhiChuNhanh.Font = new Font("Segoe UI", 8.5F);
        cboGhiChuNhanh.Location = new Point(16, 586);
        cboGhiChuNhanh.Name = "cboGhiChuNhanh";
        cboGhiChuNhanh.Size = new Size(122, 27);
        cboGhiChuNhanh.TabIndex = 6;
        cboGhiChuNhanh.SelectedIndexChanged += cboGhiChuNhanh_SelectedIndexChanged;
        // 
        // txtGhiChu
        // 
        txtGhiChu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
        txtGhiChu.Font = new Font("Segoe UI", 9F);
        txtGhiChu.Location = new Point(144, 586);
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.PlaceholderText = "Ghi chú món...";
        txtGhiChu.Size = new Size(202, 27);
        txtGhiChu.TabIndex = 7;
        // 
        // btnXoaMon
        // 
        btnXoaMon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnXoaMon.BackColor = Color.White;
        btnXoaMon.Cursor = Cursors.Hand;
        btnXoaMon.FlatAppearance.BorderColor = Theme.Line;
        btnXoaMon.FlatStyle = FlatStyle.Flat;
        btnXoaMon.Font = new Font("Segoe UI", 8.5F);
        btnXoaMon.ForeColor = Theme.Red;
        btnXoaMon.Location = new Point(102, 620);
        btnXoaMon.Name = "btnXoaMon";
        btnXoaMon.Size = new Size(92, 30);
        btnXoaMon.TabIndex = 5;
        btnXoaMon.Text = "Xóa món";
        btnXoaMon.UseVisualStyleBackColor = false;
        btnXoaMon.Click += btnXoaMon_Click;
        // 
        // btnTang
        // 
        btnTang.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnTang.BackColor = Color.White;
        btnTang.Cursor = Cursors.Hand;
        btnTang.FlatAppearance.BorderColor = Theme.Line;
        btnTang.FlatStyle = FlatStyle.Flat;
        btnTang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTang.ForeColor = Theme.Navy2;
        btnTang.Location = new Point(58, 620);
        btnTang.Name = "btnTang";
        btnTang.Size = new Size(36, 30);
        btnTang.TabIndex = 4;
        btnTang.Text = "+";
        btnTang.UseVisualStyleBackColor = false;
        btnTang.Click += btnTang_Click;
        // 
        // btnGiam
        // 
        btnGiam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnGiam.BackColor = Color.White;
        btnGiam.Cursor = Cursors.Hand;
        btnGiam.FlatAppearance.BorderColor = Theme.Line;
        btnGiam.FlatStyle = FlatStyle.Flat;
        btnGiam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGiam.ForeColor = Theme.Navy2;
        btnGiam.Location = new Point(16, 620);
        btnGiam.Name = "btnGiam";
        btnGiam.Size = new Size(36, 30);
        btnGiam.TabIndex = 3;
        btnGiam.Text = "−";
        btnGiam.UseVisualStyleBackColor = false;
        btnGiam.Click += btnGiam_Click;
        // 
        // dgvOrder
        // 
        dgvOrder.AllowUserToAddRows = false;
        dgvOrder.AllowUserToDeleteRows = false;
        dgvOrder.AllowUserToResizeRows = false;
        dgvOrder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOrder.BackgroundColor = Color.White;
        dgvOrder.BorderStyle = BorderStyle.None;
        dgvOrder.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvOrder.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvOrder.ColumnHeadersHeight = 34;
        dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvOrder.Columns.AddRange(new DataGridViewColumn[] { colTen, colSL, colDonGia, colThanhTien, colTrangThai });
        dgvOrder.EnableHeadersVisualStyles = false;
        dgvOrder.GridColor = Theme.Line;
        dgvOrder.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            SelectionForeColor = Theme.Muted
        };
        dgvOrder.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 9F),
            ForeColor = Theme.TextColor,
            SelectionBackColor = Theme.OrangeSoft,
            SelectionForeColor = Theme.TextColor,
            Padding = new Padding(4, 0, 4, 0)
        };
        dgvOrder.Location = new Point(16, 46);
        dgvOrder.MultiSelect = false;
        dgvOrder.Name = "dgvOrder";
        dgvOrder.ReadOnly = true;
        dgvOrder.RowHeadersVisible = false;
        dgvOrder.RowTemplate.Height = 34;
        dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrder.Size = new Size(330, 524);
        dgvOrder.TabIndex = 2;
        dgvOrder.CellFormatting += dgvOrder_CellFormatting;
        // 
        // colTen
        // 
        colTen.FillWeight = 42F;
        colTen.HeaderText = "Món";
        colTen.Name = "colTen";
        colTen.ReadOnly = true;
        // 
        // colSL
        // 
        colSL.FillWeight = 13F;
        colSL.HeaderText = "SL";
        colSL.Name = "colSL";
        colSL.ReadOnly = true;
        colSL.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        // 
        // colDonGia
        // 
        colDonGia.FillWeight = 22F;
        colDonGia.HeaderText = "Đơn giá";
        colDonGia.Name = "colDonGia";
        colDonGia.ReadOnly = true;
        colDonGia.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0"
        };
        // 
        // colThanhTien
        // 
        colThanhTien.FillWeight = 23F;
        colThanhTien.HeaderText = "T.Tiền";
        colThanhTien.Name = "colThanhTien";
        colThanhTien.ReadOnly = true;
        colThanhTien.DefaultCellStyle = new DataGridViewCellStyle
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
        colTrangThai.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 8F)
        };
        // 
        // lblMonOrder
        // 
        lblMonOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblMonOrder.Font = new Font("Segoe UI", 8.5F);
        lblMonOrder.ForeColor = Theme.Muted;
        lblMonOrder.Location = new Point(252, 18);
        lblMonOrder.Name = "lblMonOrder";
        lblMonOrder.Size = new Size(94, 20);
        lblMonOrder.TabIndex = 1;
        lblMonOrder.Text = "0 món";
        lblMonOrder.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblOrderTitle
        // 
        lblOrderTitle.AutoSize = true;
        lblOrderTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblOrderTitle.Location = new Point(14, 14);
        lblOrderTitle.Name = "lblOrderTitle";
        lblOrderTitle.Size = new Size(100, 25);
        lblOrderTitle.TabIndex = 0;
        lblOrderTitle.Text = "Order bàn";
        // 
        // pnlRightPanel
        // 
        pnlRightPanel.BackColor = Color.White;
        pnlRightPanel.Controls.Add(btnThanhToan);
        pnlRightPanel.Controls.Add(btnGopBan);
        pnlRightPanel.Controls.Add(btnDoiBan);
        pnlRightPanel.Controls.Add(btnInTamTinh);
        pnlRightPanel.Controls.Add(lblTong);
        pnlRightPanel.Controls.Add(lblTongLabel);
        pnlRightPanel.Controls.Add(pnlLine2);
        pnlRightPanel.Controls.Add(txtVat);
        pnlRightPanel.Controls.Add(lblVatLabel);
        pnlRightPanel.Controls.Add(txtGiamGia);
        pnlRightPanel.Controls.Add(lblGiamGiaLabel);
        pnlRightPanel.Controls.Add(lblTamTinh);
        pnlRightPanel.Controls.Add(lblTamTinhLabel);
        pnlRightPanel.Controls.Add(pnlLine1);
        pnlRightPanel.Controls.Add(numSoNguoi);
        pnlRightPanel.Controls.Add(lblSoNguoiLabel);
        pnlRightPanel.Controls.Add(lblBanInfo);
        pnlRightPanel.Controls.Add(btnQuayVe);
        pnlRightPanel.Controls.Add(lblTT);
        pnlRightPanel.Dock = DockStyle.Fill;
        pnlRightPanel.Location = new Point(814, 0);
        pnlRightPanel.Margin = new Padding(0);
        pnlRightPanel.Name = "pnlRightPanel";
        pnlRightPanel.Size = new Size(286, 704);
        pnlRightPanel.TabIndex = 2;
        // 
        // btnQuayVe
        // 
        btnQuayVe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnQuayVe.BackColor = Color.White;
        btnQuayVe.Cursor = Cursors.Hand;
        btnQuayVe.FlatAppearance.BorderColor = Theme.Line;
        btnQuayVe.FlatStyle = FlatStyle.Flat;
        btnQuayVe.Font = new Font("Segoe UI", 8.5F);
        btnQuayVe.ForeColor = Theme.Navy2;
        btnQuayVe.Location = new Point(180, 12);
        btnQuayVe.Name = "btnQuayVe";
        btnQuayVe.Size = new Size(86, 30);
        btnQuayVe.TabIndex = 16;
        btnQuayVe.Text = "← Về sơ đồ";
        btnQuayVe.UseVisualStyleBackColor = false;
        btnQuayVe.Click += btnQuayVe_Click;
        // 
        // lblSoNguoiLabel
        // 
        lblSoNguoiLabel.AutoSize = true;
        lblSoNguoiLabel.Font = new Font("Segoe UI", 9.5F);
        lblSoNguoiLabel.ForeColor = Theme.Navy3;
        lblSoNguoiLabel.Location = new Point(16, 74);
        lblSoNguoiLabel.Name = "lblSoNguoiLabel";
        lblSoNguoiLabel.Size = new Size(68, 21);
        lblSoNguoiLabel.TabIndex = 17;
        lblSoNguoiLabel.Text = "Số người";
        // 
        // numSoNguoi
        // 
        numSoNguoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numSoNguoi.Font = new Font("Segoe UI", 9.5F);
        numSoNguoi.Location = new Point(196, 70);
        numSoNguoi.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        numSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numSoNguoi.Name = "numSoNguoi";
        numSoNguoi.Size = new Size(70, 29);
        numSoNguoi.TabIndex = 18;
        numSoNguoi.TextAlign = HorizontalAlignment.Right;
        numSoNguoi.Value = new decimal(new int[] { 1, 0, 0, 0 });
        numSoNguoi.ValueChanged += numSoNguoi_ValueChanged;
        // 
        // lblBanInfo
        // 
        lblBanInfo.Font = new Font("Segoe UI", 8.5F);
        lblBanInfo.ForeColor = Theme.Muted;
        lblBanInfo.Location = new Point(16, 44);
        lblBanInfo.Name = "lblBanInfo";
        lblBanInfo.Size = new Size(250, 20);
        lblBanInfo.TabIndex = 1;
        lblBanInfo.Text = "Bàn 05 · Tầng 1 · 4 chỗ";
        // 
        // lblTT
        // 
        lblTT.AutoSize = true;
        lblTT.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTT.Location = new Point(14, 14);
        lblTT.Name = "lblTT";
        lblTT.Size = new Size(123, 25);
        lblTT.TabIndex = 0;
        lblTT.Text = "Thanh toán";
        // 
        // pnlLine1
        // 
        pnlLine1.BackColor = Theme.Line;
        pnlLine1.Location = new Point(16, 110);
        pnlLine1.Name = "pnlLine1";
        pnlLine1.Size = new Size(250, 1);
        pnlLine1.TabIndex = 2;
        // 
        // lblTamTinhLabel
        // 
        lblTamTinhLabel.AutoSize = true;
        lblTamTinhLabel.Font = new Font("Segoe UI", 9.5F);
        lblTamTinhLabel.ForeColor = Theme.Navy3;
        lblTamTinhLabel.Location = new Point(16, 122);
        lblTamTinhLabel.Name = "lblTamTinhLabel";
        lblTamTinhLabel.Size = new Size(70, 21);
        lblTamTinhLabel.TabIndex = 3;
        lblTamTinhLabel.Text = "Tạm tính";
        // 
        // lblTamTinh
        // 
        lblTamTinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTamTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTamTinh.Location = new Point(146, 122);
        lblTamTinh.Name = "lblTamTinh";
        lblTamTinh.Size = new Size(120, 22);
        lblTamTinh.TabIndex = 4;
        lblTamTinh.Text = "0đ";
        lblTamTinh.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblGiamGiaLabel
        // 
        lblGiamGiaLabel.AutoSize = true;
        lblGiamGiaLabel.Font = new Font("Segoe UI", 9.5F);
        lblGiamGiaLabel.ForeColor = Theme.Navy3;
        lblGiamGiaLabel.Location = new Point(16, 156);
        lblGiamGiaLabel.Name = "lblGiamGiaLabel";
        lblGiamGiaLabel.Size = new Size(100, 21);
        lblGiamGiaLabel.TabIndex = 5;
        lblGiamGiaLabel.Text = "Giảm giá (%)";
        // 
        // txtGiamGia
        // 
        txtGiamGia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtGiamGia.BorderStyle = BorderStyle.FixedSingle;
        txtGiamGia.Font = new Font("Segoe UI", 9.5F);
        txtGiamGia.Location = new Point(196, 152);
        txtGiamGia.Name = "txtGiamGia";
        txtGiamGia.Size = new Size(70, 29);
        txtGiamGia.TabIndex = 6;
        txtGiamGia.Text = "0";
        txtGiamGia.TextAlign = HorizontalAlignment.Right;
        txtGiamGia.TextChanged += txtGiamGia_TextChanged;
        // 
        // lblVatLabel
        // 
        lblVatLabel.AutoSize = true;
        lblVatLabel.Font = new Font("Segoe UI", 9.5F);
        lblVatLabel.ForeColor = Theme.Navy3;
        lblVatLabel.Location = new Point(16, 192);
        lblVatLabel.Name = "lblVatLabel";
        lblVatLabel.Size = new Size(80, 21);
        lblVatLabel.TabIndex = 7;
        lblVatLabel.Text = "VAT (%)";
        // 
        // txtVat
        // 
        txtVat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtVat.BorderStyle = BorderStyle.FixedSingle;
        txtVat.Font = new Font("Segoe UI", 9.5F);
        txtVat.Location = new Point(196, 188);
        txtVat.Name = "txtVat";
        txtVat.Size = new Size(70, 29);
        txtVat.TabIndex = 8;
        txtVat.Text = "8";
        txtVat.TextAlign = HorizontalAlignment.Right;
        txtVat.TextChanged += txtVat_TextChanged;
        // 
        // pnlLine2
        // 
        pnlLine2.BackColor = Theme.Line;
        pnlLine2.Location = new Point(16, 228);
        pnlLine2.Name = "pnlLine2";
        pnlLine2.Size = new Size(250, 1);
        pnlLine2.TabIndex = 9;
        // 
        // lblTongLabel
        // 
        lblTongLabel.AutoSize = true;
        lblTongLabel.Font = new Font("Segoe UI", 9F);
        lblTongLabel.ForeColor = Theme.Muted;
        lblTongLabel.Location = new Point(16, 240);
        lblTongLabel.Name = "lblTongLabel";
        lblTongLabel.Size = new Size(112, 20);
        lblTongLabel.TabIndex = 10;
        lblTongLabel.Text = "Tổng thanh toán";
        // 
        // lblTong
        // 
        lblTong.AutoSize = true;
        lblTong.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTong.ForeColor = Theme.OrangeDark;
        lblTong.Location = new Point(14, 262);
        lblTong.Name = "lblTong";
        lblTong.Size = new Size(78, 40);
        lblTong.TabIndex = 11;
        lblTong.Text = "0đ";
        // 
        // btnInTamTinh
        // 
        btnInTamTinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnInTamTinh.BackColor = Color.White;
        btnInTamTinh.Cursor = Cursors.Hand;
        btnInTamTinh.FlatAppearance.BorderColor = Theme.Line;
        btnInTamTinh.FlatStyle = FlatStyle.Flat;
        btnInTamTinh.Font = new Font("Segoe UI", 9F);
        btnInTamTinh.ForeColor = Theme.Navy2;
        btnInTamTinh.Location = new Point(16, 326);
        btnInTamTinh.Name = "btnInTamTinh";
        btnInTamTinh.Size = new Size(250, 36);
        btnInTamTinh.TabIndex = 12;
        btnInTamTinh.Text = "In tạm tính";
        btnInTamTinh.UseVisualStyleBackColor = false;
        btnInTamTinh.Click += btnInTamTinh_Click;
        // 
        // btnDoiBan
        // 
        btnDoiBan.BackColor = Color.White;
        btnDoiBan.Cursor = Cursors.Hand;
        btnDoiBan.FlatAppearance.BorderColor = Theme.Line;
        btnDoiBan.FlatStyle = FlatStyle.Flat;
        btnDoiBan.Font = new Font("Segoe UI", 9F);
        btnDoiBan.ForeColor = Theme.Navy2;
        btnDoiBan.Location = new Point(16, 374);
        btnDoiBan.Name = "btnDoiBan";
        btnDoiBan.Size = new Size(118, 38);
        btnDoiBan.TabIndex = 13;
        btnDoiBan.Text = "Đổi bàn";
        btnDoiBan.UseVisualStyleBackColor = false;
        btnDoiBan.Click += btnDoiBan_Click;
        // 
        // btnGopBan
        // 
        btnGopBan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGopBan.BackColor = Color.White;
        btnGopBan.Cursor = Cursors.Hand;
        btnGopBan.FlatAppearance.BorderColor = Theme.Line;
        btnGopBan.FlatStyle = FlatStyle.Flat;
        btnGopBan.Font = new Font("Segoe UI", 9F);
        btnGopBan.ForeColor = Theme.Navy2;
        btnGopBan.Location = new Point(142, 374);
        btnGopBan.Name = "btnGopBan";
        btnGopBan.Size = new Size(124, 38);
        btnGopBan.TabIndex = 14;
        btnGopBan.Text = "Gộp bàn";
        btnGopBan.UseVisualStyleBackColor = false;
        btnGopBan.Click += btnGopBan_Click;
        // 
        // btnThanhToan
        // 
        btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnThanhToan.BackColor = Theme.Orange;
        btnThanhToan.Cursor = Cursors.Hand;
        btnThanhToan.FlatAppearance.BorderSize = 0;
        btnThanhToan.FlatAppearance.MouseDownBackColor = Theme.OrangeDark;
        btnThanhToan.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnThanhToan.FlatStyle = FlatStyle.Flat;
        btnThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnThanhToan.ForeColor = Color.White;
        btnThanhToan.Location = new Point(16, 426);
        btnThanhToan.Name = "btnThanhToan";
        btnThanhToan.Size = new Size(250, 46);
        btnThanhToan.TabIndex = 15;
        btnThanhToan.Text = "Thanh toán";
        btnThanhToan.UseVisualStyleBackColor = false;
        btnThanhToan.Click += btnThanhToan_Click;
        // 
        // UCGoiMon
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Theme.Background;
        Controls.Add(tlpMain);
        Font = new Font("Segoe UI", 9F);
        Name = "UCGoiMon";
        Padding = new Padding(20);
        Size = new Size(1140, 744);
        tlpMain.ResumeLayout(false);
        pnlLeftPanel.ResumeLayout(false);
        pnlLeftPanel.PerformLayout();
        pnlCenter.ResumeLayout(false);
        pnlCenter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSoNguoi).EndInit();
        pnlRightPanel.ResumeLayout(false);
        pnlRightPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tlpMain;
    private Panel pnlLeftPanel;
    private FlowLayoutPanel flpMon;
    private FlowLayoutPanel flpLoai;
    private TextBox txtTimMon;
    private Label lblSoMon;
    private Label lblTieuDe;
    private Panel pnlCenter;
    private TextBox txtGhiChu;
    private Button btnXoaMon;
    private Button btnTang;
    private Button btnGiam;
    private DataGridView dgvOrder;
    private DataGridViewTextBoxColumn colTen;
    private DataGridViewTextBoxColumn colSL;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colThanhTien;
    private DataGridViewTextBoxColumn colTrangThai;
    private ComboBox cboGhiChuNhanh;
    private NumericUpDown numSoNguoi;
    private Label lblSoNguoiLabel;
    private Button btnQuayVe;
    private Label lblMonOrder;
    private Label lblOrderTitle;
    private Panel pnlRightPanel;
    private Button btnThanhToan;
    private Button btnGopBan;
    private Button btnDoiBan;
    private Button btnInTamTinh;
    private Label lblTong;
    private Label lblTongLabel;
    private Panel pnlLine2;
    private TextBox txtVat;
    private Label lblVatLabel;
    private TextBox txtGiamGia;
    private Label lblGiamGiaLabel;
    private Label lblTamTinh;
    private Label lblTamTinhLabel;
    private Panel pnlLine1;
    private Label lblBanInfo;
    private Label lblTT;
}
