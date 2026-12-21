using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Views;

partial class UCBep
{
    private System.ComponentModel.IContainer components = null;

    private Panel _pnlTop;
    private Label _lblTitle;
    private Label _lblThongKe;
    private ComboBox _cboLoc;
    private Button _btnSanSang;
    private Button _btnDaPhucVu;
    private Button _btnNap;
    private DataGridView _dgv;
    private DataGridViewTextBoxColumn colBan;
    private DataGridViewTextBoxColumn colMon;
    private DataGridViewTextBoxColumn colSl;
    private DataGridViewTextBoxColumn colGhiChu;
    private DataGridViewTextBoxColumn colGio;
    private DataGridViewTextBoxColumn colTrangThai;
    private System.Windows.Forms.Timer _timer;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        _pnlTop = new Panel();
        _lblTitle = new Label();
        _lblThongKe = new Label();
        _cboLoc = new ComboBox();
        _btnSanSang = new Button();
        _btnDaPhucVu = new Button();
        _btnNap = new Button();
        _dgv = new DataGridView();
        colBan = new DataGridViewTextBoxColumn();
        colMon = new DataGridViewTextBoxColumn();
        colSl = new DataGridViewTextBoxColumn();
        colGhiChu = new DataGridViewTextBoxColumn();
        colGio = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        _timer = new System.Windows.Forms.Timer(components);
        _pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgv).BeginInit();
        SuspendLayout();

        // ===== PANEL TRÊN =====
        _pnlTop.BackColor = Color.FromArgb(241, 245, 249);
        _pnlTop.Dock = DockStyle.Top;
        _pnlTop.Height = 118;
        _pnlTop.Name = "_pnlTop";

        _lblTitle.AutoSize = true;
        _lblTitle.BackColor = Color.Transparent;
        _lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTitle.Location = new Point(2, 4);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Text = "Bếp · Món đang chế biến";

        _lblThongKe.AutoSize = true;
        _lblThongKe.BackColor = Color.Transparent;
        _lblThongKe.Font = new Font("Segoe UI", 9F);
        _lblThongKe.ForeColor = Color.FromArgb(100, 116, 139);
        _lblThongKe.Location = new Point(2, 40);
        _lblThongKe.Name = "_lblThongKe";
        _lblThongKe.Text = "";

        _cboLoc.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoc.Font = new Font("Segoe UI", 9.5F);
        _cboLoc.FormattingEnabled = true;
        _cboLoc.Items.AddRange(new object[] { "Chờ chế biến", "Tất cả món" });
        _cboLoc.Location = new Point(0, 72);
        _cboLoc.Name = "_cboLoc";
        _cboLoc.Size = new Size(180, 30);
        _cboLoc.SelectedIndex = 0;

        _btnSanSang.BackColor = Color.FromArgb(249, 115, 22);
        _btnSanSang.Cursor = Cursors.Hand;
        _btnSanSang.FlatAppearance.BorderSize = 0;
        _btnSanSang.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnSanSang.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnSanSang.FlatStyle = FlatStyle.Flat;
        _btnSanSang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSanSang.ForeColor = Color.White;
        _btnSanSang.Location = new Point(190, 68);
        _btnSanSang.Name = "_btnSanSang";
        _btnSanSang.Size = new Size(180, 38);
        _btnSanSang.Text = "Đánh dấu sẵn sàng";
        _btnSanSang.UseVisualStyleBackColor = false;

        _btnDaPhucVu.BackColor = Color.White;
        _btnDaPhucVu.Cursor = Cursors.Hand;
        _btnDaPhucVu.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnDaPhucVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnDaPhucVu.FlatStyle = FlatStyle.Flat;
        _btnDaPhucVu.Font = new Font("Segoe UI", 9.5F);
        _btnDaPhucVu.ForeColor = Color.FromArgb(30, 41, 59);
        _btnDaPhucVu.Location = new Point(380, 68);
        _btnDaPhucVu.Name = "_btnDaPhucVu";
        _btnDaPhucVu.Size = new Size(130, 38);
        _btnDaPhucVu.Text = "Đã phục vụ";

        _btnNap.BackColor = Color.White;
        _btnNap.Cursor = Cursors.Hand;
        _btnNap.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnNap.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnNap.FlatStyle = FlatStyle.Flat;
        _btnNap.Font = new Font("Segoe UI", 9.5F);
        _btnNap.ForeColor = Color.FromArgb(30, 41, 59);
        _btnNap.Location = new Point(520, 68);
        _btnNap.Name = "_btnNap";
        _btnNap.Size = new Size(100, 38);
        _btnNap.Text = "Tải lại";

        _pnlTop.Controls.Add(_lblTitle);
        _pnlTop.Controls.Add(_lblThongKe);
        _pnlTop.Controls.Add(_cboLoc);
        _pnlTop.Controls.Add(_btnSanSang);
        _pnlTop.Controls.Add(_btnDaPhucVu);
        _pnlTop.Controls.Add(_btnNap);

        // ===== LƯỚI MÓN BẾP =====
        _dgv.AllowUserToAddRows = false;
        _dgv.AllowUserToDeleteRows = false;
        _dgv.AllowUserToResizeRows = false;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.BackgroundColor = Color.White;
        _dgv.BorderStyle = BorderStyle.None;
        _dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgv.ColumnHeadersHeight = 38;
        _dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };
        _dgv.Columns.AddRange(new DataGridViewColumn[]
        {
            colBan, colMon, colSl, colGhiChu, colGio, colTrangThai
        });
        _dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = Color.FromArgb(255, 247, 237),
            SelectionForeColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(6, 0, 6, 0)
        };
        _dgv.Dock = DockStyle.Fill;
        _dgv.EnableHeadersVisualStyles = false;
        _dgv.GridColor = Color.FromArgb(226, 232, 240);
        _dgv.Location = new Point(20, 138);
        _dgv.MultiSelect = false;
        _dgv.Name = "_dgv";
        _dgv.ReadOnly = true;
        _dgv.RowHeadersVisible = false;
        _dgv.RowTemplate.Height = 38;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.Size = new Size(1160, 592);
        _dgv.TabIndex = 1;

        colBan.FillWeight = 14F;
        colBan.HeaderText = "Bàn";
        colBan.Name = "colBan";

        colMon.FillWeight = 32F;
        colMon.HeaderText = "Món";
        colMon.Name = "colMon";

        colSl.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colSl.FillWeight = 8F;
        colSl.HeaderText = "SL";
        colSl.Name = "colSl";

        colGhiChu.FillWeight = 24F;
        colGhiChu.HeaderText = "Ghi chú";
        colGhiChu.Name = "colGhiChu";

        colGio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colGio.FillWeight = 10F;
        colGio.HeaderText = "Giờ gọi";
        colGio.Name = "colGio";

        colTrangThai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colTrangThai.FillWeight = 14F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "colTrangThai";

        // ===== TIMER =====
        _timer.Interval = 10000;

        // ===== USER CONTROL =====
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        Controls.Add(_dgv);
        Controls.Add(_pnlTop);
        Dock = DockStyle.Fill;
        Name = "UCBep";
        Padding = new Padding(20);
        Size = new Size(1200, 750);

        _pnlTop.ResumeLayout(false);
        _pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_dgv).EndInit();
        ResumeLayout(false);
    }
}
