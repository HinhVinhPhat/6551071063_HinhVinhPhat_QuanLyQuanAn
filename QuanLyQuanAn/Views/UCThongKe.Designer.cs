using QuanLyQuanAn.Controls;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

partial class UCThongKe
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        pnlFilter = new Panel();
        tlpFilter = new TableLayoutPanel();
        lblTu = new Label();
        dtpTu = new DateTimePicker();
        lblDen = new Label();
        dtpDen = new DateTimePicker();
        btnHomNay = new Button();
        btn7Ngay = new Button();
        btnThangNay = new Button();
        btnInBaoCao = new Button();
        pnlKpi = new Panel();
        tlpKpi = new TableLayoutPanel();
        pnlChart = new Panel();
        pnlChartBody = new Panel();
        bieuDo = new BieuDoCot();
        lblChartSub = new Label();
        lblChartTitle = new Label();
        pnlBottom = new Panel();
        tlpBottom = new TableLayoutPanel();
        pnlTopMon = new Panel();
        dgvTop = new DataGridView();
        colMon = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colDoanhThu = new DataGridViewTextBoxColumn();
        lblTopTitle = new Label();
        pnlNote = new Panel();
        flpNote = new FlowLayoutPanel();
        lblNoteTitle = new Label();
        lblNote1 = new Label();
        lblNote2 = new Label();
        lblNote3 = new Label();
        lblNote4 = new Label();
        pnlFilter.SuspendLayout();
        tlpFilter.SuspendLayout();
        pnlKpi.SuspendLayout();
        pnlChart.SuspendLayout();
        pnlChartBody.SuspendLayout();
        pnlBottom.SuspendLayout();
        tlpBottom.SuspendLayout();
        pnlTopMon.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTop).BeginInit();
        pnlNote.SuspendLayout();
        flpNote.SuspendLayout();
        SuspendLayout();
        // 
        // pnlFilter
        // 
        pnlFilter.Controls.Add(tlpFilter);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Location = new Point(23, 27);
        pnlFilter.Margin = new Padding(3, 4, 3, 4);
        pnlFilter.Name = "pnlFilter";
        pnlFilter.Size = new Size(1257, 59);
        pnlFilter.TabIndex = 0;
        // 
        // tlpFilter
        // 
        tlpFilter.ColumnCount = 8;
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.5F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.5F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        tlpFilter.Controls.Add(lblTu, 0, 0);
        tlpFilter.Controls.Add(dtpTu, 1, 0);
        tlpFilter.Controls.Add(lblDen, 2, 0);
        tlpFilter.Controls.Add(dtpDen, 3, 0);
        tlpFilter.Controls.Add(btnHomNay, 4, 0);
        tlpFilter.Controls.Add(btn7Ngay, 5, 0);
        tlpFilter.Controls.Add(btnThangNay, 6, 0);
        tlpFilter.Controls.Add(btnInBaoCao, 7, 0);
        tlpFilter.Dock = DockStyle.Fill;
        tlpFilter.Location = new Point(0, 0);
        tlpFilter.Margin = new Padding(3, 4, 3, 4);
        tlpFilter.Name = "tlpFilter";
        tlpFilter.RowCount = 1;
        tlpFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilter.Size = new Size(1257, 59);
        tlpFilter.TabIndex = 0;
        // 
        // lblTu
        // 
        lblTu.Dock = DockStyle.Fill;
        lblTu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblTu.Location = new Point(3, 0);
        lblTu.Name = "lblTu";
        lblTu.Size = new Size(88, 59);
        lblTu.TabIndex = 0;
        lblTu.Text = "Từ ngày";
        lblTu.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpTu
        // 
        dtpTu.CustomFormat = "dd/MM/yyyy";
        dtpTu.Dock = DockStyle.Fill;
        dtpTu.Font = new Font("Segoe UI", 9.5F);
        dtpTu.Format = DateTimePickerFormat.Custom;
        dtpTu.Location = new Point(94, 9);
        dtpTu.Margin = new Padding(0, 9, 11, 9);
        dtpTu.Name = "dtpTu";
        dtpTu.Size = new Size(190, 29);
        dtpTu.TabIndex = 1;
        // 
        // lblDen
        // 
        lblDen.Dock = DockStyle.Fill;
        lblDen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDen.Location = new Point(298, 0);
        lblDen.Name = "lblDen";
        lblDen.Size = new Size(100, 59);
        lblDen.TabIndex = 2;
        lblDen.Text = "Đến ngày";
        lblDen.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpDen
        // 
        dtpDen.CustomFormat = "dd/MM/yyyy";
        dtpDen.Dock = DockStyle.Fill;
        dtpDen.Font = new Font("Segoe UI", 9.5F);
        dtpDen.Format = DateTimePickerFormat.Custom;
        dtpDen.Location = new Point(401, 9);
        dtpDen.Margin = new Padding(0, 9, 11, 9);
        dtpDen.Name = "dtpDen";
        dtpDen.Size = new Size(190, 29);
        dtpDen.TabIndex = 3;
        // 
        // btnHomNay
        // 
        btnHomNay.BackColor = Color.FromArgb(249, 115, 22);
        btnHomNay.Cursor = Cursors.Hand;
        btnHomNay.Dock = DockStyle.Fill;
        btnHomNay.FlatAppearance.BorderSize = 0;
        btnHomNay.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        btnHomNay.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnHomNay.FlatStyle = FlatStyle.Flat;
        btnHomNay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnHomNay.ForeColor = Color.White;
        btnHomNay.Location = new Point(602, 0);
        btnHomNay.Margin = new Padding(0, 0, 9, 0);
        btnHomNay.Name = "btnHomNay";
        btnHomNay.Size = new Size(154, 59);
        btnHomNay.TabIndex = 4;
        btnHomNay.Text = "Hôm nay";
        btnHomNay.UseVisualStyleBackColor = false;
        btnHomNay.Click += btnHomNay_Click;
        // 
        // btn7Ngay
        // 
        btn7Ngay.BackColor = Color.White;
        btn7Ngay.Cursor = Cursors.Hand;
        btn7Ngay.Dock = DockStyle.Fill;
        btn7Ngay.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btn7Ngay.FlatStyle = FlatStyle.Flat;
        btn7Ngay.Font = new Font("Segoe UI", 9F);
        btn7Ngay.ForeColor = Color.FromArgb(30, 41, 59);
        btn7Ngay.Location = new Point(765, 0);
        btn7Ngay.Margin = new Padding(0, 0, 9, 0);
        btn7Ngay.Name = "btn7Ngay";
        btn7Ngay.Size = new Size(154, 59);
        btn7Ngay.TabIndex = 5;
        btn7Ngay.Text = "7 ngày";
        btn7Ngay.UseVisualStyleBackColor = false;
        btn7Ngay.Click += btn7Ngay_Click;
        // 
        // btnThangNay
        // 
        btnThangNay.BackColor = Color.White;
        btnThangNay.Cursor = Cursors.Hand;
        btnThangNay.Dock = DockStyle.Fill;
        btnThangNay.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnThangNay.FlatStyle = FlatStyle.Flat;
        btnThangNay.Font = new Font("Segoe UI", 9F);
        btnThangNay.ForeColor = Color.FromArgb(30, 41, 59);
        btnThangNay.Location = new Point(928, 0);
        btnThangNay.Margin = new Padding(0, 0, 9, 0);
        btnThangNay.Name = "btnThangNay";
        btnThangNay.Size = new Size(154, 59);
        btnThangNay.TabIndex = 6;
        btnThangNay.Text = "Tháng này";
        btnThangNay.UseVisualStyleBackColor = false;
        btnThangNay.Click += btnThangNay_Click;
        // 
        // btnInBaoCao
        // 
        btnInBaoCao.BackColor = Color.White;
        btnInBaoCao.Cursor = Cursors.Hand;
        btnInBaoCao.Dock = DockStyle.Fill;
        btnInBaoCao.FlatAppearance.BorderColor = Color.FromArgb(249, 115, 22);
        btnInBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 247, 237);
        btnInBaoCao.FlatStyle = FlatStyle.Flat;
        btnInBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnInBaoCao.ForeColor = Color.FromArgb(194, 65, 12);
        btnInBaoCao.Location = new Point(1091, 0);
        btnInBaoCao.Margin = new Padding(0);
        btnInBaoCao.Name = "btnInBaoCao";
        btnInBaoCao.Size = new Size(166, 59);
        btnInBaoCao.TabIndex = 7;
        btnInBaoCao.Text = "In báo cáo";
        btnInBaoCao.UseVisualStyleBackColor = false;
        btnInBaoCao.Click += btnInBaoCao_Click;
        // 
        // pnlKpi
        // 
        pnlKpi.Controls.Add(tlpKpi);
        pnlKpi.Dock = DockStyle.Top;
        pnlKpi.Location = new Point(23, 86);
        pnlKpi.Margin = new Padding(3, 4, 3, 4);
        pnlKpi.Name = "pnlKpi";
        pnlKpi.Padding = new Padding(0, 13, 0, 0);
        pnlKpi.Size = new Size(1257, 136);
        pnlKpi.TabIndex = 1;
        // 
        // tlpKpi
        // 
        tlpKpi.ColumnCount = 4;
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.Dock = DockStyle.Fill;
        tlpKpi.Location = new Point(0, 13);
        tlpKpi.Margin = new Padding(3, 4, 3, 4);
        tlpKpi.Name = "tlpKpi";
        tlpKpi.RowCount = 1;
        tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKpi.Size = new Size(1257, 123);
        tlpKpi.TabIndex = 0;
        // 
        // pnlChart
        // 
        pnlChart.Controls.Add(pnlChartBody);
        pnlChart.Dock = DockStyle.Top;
        pnlChart.Location = new Point(23, 222);
        pnlChart.Margin = new Padding(3, 4, 3, 4);
        pnlChart.Name = "pnlChart";
        pnlChart.Padding = new Padding(0, 16, 0, 0);
        pnlChart.Size = new Size(1257, 389);
        pnlChart.TabIndex = 2;
        // 
        // pnlChartBody
        // 
        pnlChartBody.BackColor = Color.White;
        pnlChartBody.Controls.Add(bieuDo);
        pnlChartBody.Controls.Add(lblChartSub);
        pnlChartBody.Controls.Add(lblChartTitle);
        pnlChartBody.Dock = DockStyle.Fill;
        pnlChartBody.Location = new Point(0, 16);
        pnlChartBody.Margin = new Padding(3, 4, 3, 4);
        pnlChartBody.Name = "pnlChartBody";
        pnlChartBody.Size = new Size(1257, 373);
        pnlChartBody.TabIndex = 0;
        // 
        // bieuDo
        // 
        bieuDo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        bieuDo.BackColor = Color.White;
        bieuDo.Font = new Font("Segoe UI", 8F);
        bieuDo.Location = new Point(18, 64);
        bieuDo.Margin = new Padding(3, 4, 3, 4);
        bieuDo.Name = "bieuDo";
        bieuDo.Size = new Size(1221, 291);
        bieuDo.TabIndex = 2;
        bieuDo.Text = "bieuDo";
        // 
        // lblChartSub
        // 
        lblChartSub.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblChartSub.Font = new Font("Segoe UI", 8.5F);
        lblChartSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblChartSub.Location = new Point(983, 21);
        lblChartSub.Name = "lblChartSub";
        lblChartSub.Size = new Size(256, 27);
        lblChartSub.TabIndex = 1;
        lblChartSub.Text = "7 ngày gần nhất";
        lblChartSub.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblChartTitle
        // 
        lblChartTitle.AutoSize = true;
        lblChartTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblChartTitle.Location = new Point(16, 19);
        lblChartTitle.Name = "lblChartTitle";
        lblChartTitle.Size = new Size(200, 25);
        lblChartTitle.TabIndex = 0;
        lblChartTitle.Text = "Doanh thu theo ngày";
        // 
        // pnlBottom
        // 
        pnlBottom.Controls.Add(tlpBottom);
        pnlBottom.Dock = DockStyle.Fill;
        pnlBottom.Location = new Point(23, 611);
        pnlBottom.Margin = new Padding(3, 4, 3, 4);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Padding = new Padding(0, 16, 0, 0);
        pnlBottom.Size = new Size(1257, 354);
        pnlBottom.TabIndex = 3;
        // 
        // tlpBottom
        // 
        tlpBottom.ColumnCount = 2;
        tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tlpBottom.Controls.Add(pnlTopMon, 0, 0);
        tlpBottom.Controls.Add(pnlNote, 1, 0);
        tlpBottom.Dock = DockStyle.Fill;
        tlpBottom.Location = new Point(0, 16);
        tlpBottom.Margin = new Padding(3, 4, 3, 4);
        tlpBottom.Name = "tlpBottom";
        tlpBottom.RowCount = 1;
        tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBottom.Size = new Size(1257, 338);
        tlpBottom.TabIndex = 0;
        // 
        // pnlTopMon
        // 
        pnlTopMon.BackColor = Color.White;
        pnlTopMon.Controls.Add(dgvTop);
        pnlTopMon.Controls.Add(lblTopTitle);
        pnlTopMon.Dock = DockStyle.Fill;
        pnlTopMon.Location = new Point(0, 0);
        pnlTopMon.Margin = new Padding(0, 0, 14, 0);
        pnlTopMon.Name = "pnlTopMon";
        pnlTopMon.Size = new Size(740, 338);
        pnlTopMon.TabIndex = 0;
        // 
        // dgvTop
        // 
        dgvTop.AllowUserToAddRows = false;
        dgvTop.AllowUserToDeleteRows = false;
        dgvTop.AllowUserToResizeRows = false;
        dgvTop.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTop.BackgroundColor = Color.White;
        dgvTop.BorderStyle = BorderStyle.None;
        dgvTop.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvTop.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvTop.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvTop.ColumnHeadersHeight = 34;
        dgvTop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvTop.Columns.AddRange(new DataGridViewColumn[] { colMon, colSoLuong, colDoanhThu });
        dgvTop.EnableHeadersVisualStyles = false;
        dgvTop.GridColor = Color.FromArgb(226, 232, 240);
        dgvTop.Location = new Point(18, 59);
        dgvTop.Margin = new Padding(3, 4, 3, 4);
        dgvTop.MultiSelect = false;
        dgvTop.Name = "dgvTop";
        dgvTop.ReadOnly = true;
        dgvTop.RowHeadersVisible = false;
        dgvTop.RowHeadersWidth = 51;
        dgvTop.RowTemplate.Height = 32;
        dgvTop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTop.Size = new Size(703, 258);
        dgvTop.TabIndex = 1;
        // 
        // colMon
        // 
        colMon.FillWeight = 52F;
        colMon.HeaderText = "Món";
        colMon.MinimumWidth = 6;
        colMon.Name = "colMon";
        colMon.ReadOnly = true;
        // 
        // colSoLuong
        // 
        colSoLuong.FillWeight = 22F;
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.MinimumWidth = 6;
        colSoLuong.Name = "colSoLuong";
        colSoLuong.ReadOnly = true;
        // 
        // colDoanhThu
        // 
        colDoanhThu.FillWeight = 26F;
        colDoanhThu.HeaderText = "Doanh thu";
        colDoanhThu.MinimumWidth = 6;
        colDoanhThu.Name = "colDoanhThu";
        colDoanhThu.ReadOnly = true;
        // 
        // lblTopTitle
        // 
        lblTopTitle.AutoSize = true;
        lblTopTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTopTitle.Location = new Point(16, 16);
        lblTopTitle.Name = "lblTopTitle";
        lblTopTitle.Size = new Size(156, 23);
        lblTopTitle.TabIndex = 0;
        lblTopTitle.Text = "Top món bán chạy";
        // 
        // pnlNote
        // 
        pnlNote.BackColor = Color.White;
        pnlNote.Controls.Add(flpNote);
        pnlNote.Dock = DockStyle.Fill;
        pnlNote.Location = new Point(754, 0);
        pnlNote.Margin = new Padding(0);
        pnlNote.Name = "pnlNote";
        pnlNote.Size = new Size(503, 338);
        pnlNote.TabIndex = 1;
        // 
        // flpNote
        // 
        flpNote.AutoScroll = true;
        flpNote.BackColor = Color.White;
        flpNote.Controls.Add(lblNoteTitle);
        flpNote.Controls.Add(lblNote1);
        flpNote.Controls.Add(lblNote2);
        flpNote.Controls.Add(lblNote3);
        flpNote.Controls.Add(lblNote4);
        flpNote.Dock = DockStyle.Fill;
        flpNote.FlowDirection = FlowDirection.TopDown;
        flpNote.Location = new Point(0, 0);
        flpNote.Margin = new Padding(3, 4, 3, 4);
        flpNote.Name = "flpNote";
        flpNote.Padding = new Padding(16);
        flpNote.Size = new Size(503, 338);
        flpNote.TabIndex = 0;
        flpNote.WrapContents = false;
        // 
        // lblNoteTitle
        // 
        lblNoteTitle.AutoSize = true;
        lblNoteTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNoteTitle.Location = new Point(16, 16);
        lblNoteTitle.Margin = new Padding(0, 0, 0, 13);
        lblNoteTitle.Name = "lblNoteTitle";
        lblNoteTitle.Size = new Size(70, 23);
        lblNoteTitle.TabIndex = 0;
        lblNoteTitle.Text = "Ghi chú";
        // 
        // lblNote1
        // 
        lblNote1.AutoSize = true;
        lblNote1.Font = new Font("Segoe UI", 8.5F);
        lblNote1.ForeColor = Color.FromArgb(100, 116, 139);
        lblNote1.Location = new Point(16, 52);
        lblNote1.Margin = new Padding(0, 0, 0, 8);
        lblNote1.MaximumSize = new Size(437, 0);
        lblNote1.Name = "lblNote1";
        lblNote1.Size = new Size(394, 20);
        lblNote1.TabIndex = 1;
        lblNote1.Text = "• Biểu đồ và top món cập nhật theo khoảng ngày đã chọn.";
        // 
        // lblNote2
        // 
        lblNote2.AutoSize = true;
        lblNote2.Font = new Font("Segoe UI", 8.5F);
        lblNote2.ForeColor = Color.FromArgb(100, 116, 139);
        lblNote2.Location = new Point(16, 80);
        lblNote2.Margin = new Padding(0, 0, 0, 8);
        lblNote2.MaximumSize = new Size(437, 0);
        lblNote2.Name = "lblNote2";
        lblNote2.Size = new Size(383, 20);
        lblNote2.TabIndex = 2;
        lblNote2.Text = "• Doanh thu = Tạm tính − Giảm giá − Khuyến mãi + VAT.";
        // 
        // lblNote3
        // 
        lblNote3.AutoSize = true;
        lblNote3.Font = new Font("Segoe UI", 8.5F);
        lblNote3.ForeColor = Color.FromArgb(100, 116, 139);
        lblNote3.Location = new Point(16, 108);
        lblNote3.Margin = new Padding(0, 0, 0, 8);
        lblNote3.MaximumSize = new Size(437, 0);
        lblNote3.Name = "lblNote3";
        lblNote3.Size = new Size(378, 20);
        lblNote3.TabIndex = 3;
        lblNote3.Text = "• Số món bán ra = tổng số lượng trong chi tiết hóa đơn.";
        // 
        // lblNote4
        // 
        lblNote4.AutoSize = true;
        lblNote4.Font = new Font("Segoe UI", 8.5F);
        lblNote4.ForeColor = Color.FromArgb(100, 116, 139);
        lblNote4.Location = new Point(16, 136);
        lblNote4.Margin = new Padding(0, 0, 0, 8);
        lblNote4.MaximumSize = new Size(437, 0);
        lblNote4.Name = "lblNote4";
        lblNote4.Size = new Size(437, 40);
        lblNote4.TabIndex = 4;
        lblNote4.Text = "• Chỉ thống kê các hóa đơn đã thanh toán trong khoảng ngày đã chọn.";
        // 
        // UCThongKe
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        Controls.Add(pnlBottom);
        Controls.Add(pnlChart);
        Controls.Add(pnlKpi);
        Controls.Add(pnlFilter);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        Name = "UCThongKe";
        Padding = new Padding(23, 27, 23, 27);
        Size = new Size(1303, 992);
        pnlFilter.ResumeLayout(false);
        tlpFilter.ResumeLayout(false);
        pnlKpi.ResumeLayout(false);
        pnlChart.ResumeLayout(false);
        pnlChartBody.ResumeLayout(false);
        pnlChartBody.PerformLayout();
        pnlBottom.ResumeLayout(false);
        tlpBottom.ResumeLayout(false);
        pnlTopMon.ResumeLayout(false);
        pnlTopMon.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTop).EndInit();
        pnlNote.ResumeLayout(false);
        flpNote.ResumeLayout(false);
        flpNote.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlFilter;
    private TableLayoutPanel tlpFilter;
    private Label lblTu;
    private DateTimePicker dtpTu;
    private Label lblDen;
    private DateTimePicker dtpDen;
    private Button btnHomNay;
    private Button btn7Ngay;
    private Button btnThangNay;
    private Button btnInBaoCao;
    private Panel pnlKpi;
    private TableLayoutPanel tlpKpi;
    private Panel pnlChart;
    private Panel pnlChartBody;
    private BieuDoCot bieuDo;
    private Label lblChartSub;
    private Label lblChartTitle;
    private Panel pnlBottom;
    private TableLayoutPanel tlpBottom;
    private Panel pnlTopMon;
    private DataGridView dgvTop;
    private DataGridViewTextBoxColumn colMon;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colDoanhThu;
    private Label lblTopTitle;
    private Panel pnlNote;
    private FlowLayoutPanel flpNote;
    private Label lblNote4;
    private Label lblNote3;
    private Label lblNote2;
    private Label lblNote1;
    private Label lblNoteTitle;
}
