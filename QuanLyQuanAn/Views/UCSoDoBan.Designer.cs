using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

partial class UCSoDoBan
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
        tlpStats = new TableLayoutPanel();
        pnlToolbar = new Panel();
        tlpToolbar = new TableLayoutPanel();
        txtTim = new TextBox();
        cboKhuVuc = new ComboBox();
        btnLamMoi = new Button();
        btnThemBan = new Button();
        flpBan = new FlowLayoutPanel();
        pnlToolbar.SuspendLayout();
        tlpToolbar.SuspendLayout();
        SuspendLayout();
        // 
        // tlpStats
        // 
        tlpStats.BackColor = Color.FromArgb(241, 245, 249);
        tlpStats.ColumnCount = 4;
        tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpStats.Dock = DockStyle.Top;
        tlpStats.Location = new Point(24, 24);
        tlpStats.Name = "tlpStats";
        tlpStats.RowCount = 1;
        tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpStats.Size = new Size(1072, 92);
        tlpStats.TabIndex = 0;
        // 
        // pnlToolbar
        // 
        pnlToolbar.Controls.Add(tlpToolbar);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(24, 116);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new Padding(0, 10, 0, 0);
        pnlToolbar.Size = new Size(1072, 52);
        pnlToolbar.TabIndex = 1;
        // 
        // tlpToolbar
        // 
        tlpToolbar.ColumnCount = 4;
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpToolbar.Controls.Add(txtTim, 0, 0);
        tlpToolbar.Controls.Add(cboKhuVuc, 1, 0);
        tlpToolbar.Controls.Add(btnLamMoi, 2, 0);
        tlpToolbar.Controls.Add(btnThemBan, 3, 0);
        tlpToolbar.Dock = DockStyle.Fill;
        tlpToolbar.Location = new Point(0, 10);
        tlpToolbar.Name = "tlpToolbar";
        tlpToolbar.RowCount = 1;
        tlpToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpToolbar.Size = new Size(1072, 42);
        tlpToolbar.TabIndex = 0;
        // 
        // txtTim
        // 
        txtTim.BorderStyle = BorderStyle.FixedSingle;
        txtTim.Dock = DockStyle.Fill;
        txtTim.Font = new Font("Segoe UI", 10F);
        txtTim.Location = new Point(0, 6);
        txtTim.Margin = new Padding(0, 6, 10, 6);
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Tìm bàn...";
        txtTim.Size = new Size(461, 30);
        txtTim.TabIndex = 0;
        txtTim.TextChanged += txtTim_TextChanged;
        // 
        // cboKhuVuc
        // 
        cboKhuVuc.Dock = DockStyle.Fill;
        cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhuVuc.FlatStyle = FlatStyle.Flat;
        cboKhuVuc.Font = new Font("Segoe UI", 10F);
        cboKhuVuc.Location = new Point(471, 5);
        cboKhuVuc.Margin = new Padding(0, 5, 10, 5);
        cboKhuVuc.Name = "cboKhuVuc";
        cboKhuVuc.Size = new Size(225, 31);
        cboKhuVuc.TabIndex = 1;
        cboKhuVuc.SelectedIndexChanged += cboKhuVuc_SelectedIndexChanged;
        // 
        // btnLamMoi
        // 
        btnLamMoi.BackColor = Color.White;
        btnLamMoi.Cursor = Cursors.Hand;
        btnLamMoi.Dock = DockStyle.Fill;
        btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.Font = new Font("Segoe UI", 9.5F);
        btnLamMoi.ForeColor = Color.FromArgb(30, 41, 59);
        btnLamMoi.Location = new Point(706, 0);
        btnLamMoi.Margin = new Padding(0, 0, 10, 0);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(140, 42);
        btnLamMoi.TabIndex = 2;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // btnThemBan
        // 
        btnThemBan.BackColor = Color.FromArgb(249, 115, 22);
        btnThemBan.Cursor = Cursors.Hand;
        btnThemBan.Dock = DockStyle.Fill;
        btnThemBan.FlatAppearance.BorderSize = 0;
        btnThemBan.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        btnThemBan.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        btnThemBan.FlatStyle = FlatStyle.Flat;
        btnThemBan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThemBan.ForeColor = Color.White;
        btnThemBan.Location = new Point(856, 0);
        btnThemBan.Margin = new Padding(0);
        btnThemBan.Name = "btnThemBan";
        btnThemBan.Size = new Size(216, 42);
        btnThemBan.TabIndex = 3;
        btnThemBan.Text = "+ Thêm bàn";
        btnThemBan.UseVisualStyleBackColor = false;
        btnThemBan.Click += btnThemBan_Click;
        // 
        // flpBan
        // 
        flpBan.AutoScroll = true;
        flpBan.BackColor = Color.FromArgb(241, 245, 249);
        flpBan.Dock = DockStyle.Fill;
        flpBan.Location = new Point(24, 168);
        flpBan.Name = "flpBan";
        flpBan.Padding = new Padding(0, 12, 0, 0);
        flpBan.Size = new Size(1072, 528);
        flpBan.TabIndex = 2;
        // 
        // UCSoDoBan
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        Controls.Add(flpBan);
        Controls.Add(pnlToolbar);
        Controls.Add(tlpStats);
        Font = new Font("Segoe UI", 9F);
        Name = "UCSoDoBan";
        Padding = new Padding(24);
        Size = new Size(1120, 720);
        pnlToolbar.ResumeLayout(false);
        tlpToolbar.ResumeLayout(false);
        tlpToolbar.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tlpStats;
    private Panel pnlToolbar;
    private TableLayoutPanel tlpToolbar;
    private TextBox txtTim;
    private ComboBox cboKhuVuc;
    private Button btnLamMoi;
    private Button btnThemBan;
    private FlowLayoutPanel flpBan;
}
