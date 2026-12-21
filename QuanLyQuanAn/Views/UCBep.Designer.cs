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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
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
        //
        // _pnlTop
        //
        _pnlTop.BackColor = Color.FromArgb(241, 245, 249);
        _pnlTop.Controls.Add(_lblTitle);
        _pnlTop.Controls.Add(_lblThongKe);
        _pnlTop.Controls.Add(_cboLoc);
        _pnlTop.Controls.Add(_btnSanSang);
        _pnlTop.Controls.Add(_btnDaPhucVu);
        _pnlTop.Controls.Add(_btnNap);
        _pnlTop.Dock = DockStyle.Top;
        _pnlTop.Location = new Point(23, 27);
        _pnlTop.Margin = new Padding(3, 4, 3, 4);
        _pnlTop.Name = "_pnlTop";
        _pnlTop.Size = new Size(1823, 157);
        _pnlTop.TabIndex = 2;
        //
        // _lblTitle
        //
        _lblTitle.AutoSize = true;
        _lblTitle.BackColor = Color.Transparent;
        _lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTitle.Location = new Point(2, 5);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(309, 35);
        _lblTitle.TabIndex = 0;
        _lblTitle.Text = "Bếp · Món đang chế biến";
        //
        // _lblThongKe
        //
        _lblThongKe.AutoSize = true;
        _lblThongKe.BackColor = Color.Transparent;
        _lblThongKe.Font = new Font("Segoe UI", 9F);
        _lblThongKe.ForeColor = Color.FromArgb(100, 116, 139);
        _lblThongKe.Location = new Point(2, 53);
        _lblThongKe.Name = "_lblThongKe";
        _lblThongKe.Size = new Size(0, 20);
        _lblThongKe.TabIndex = 1;
        //
        // _cboLoc
        //
        _cboLoc.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoc.Font = new Font("Segoe UI", 9.5F);
        _cboLoc.FormattingEnabled = true;
        _cboLoc.Items.AddRange(new object[] { "Chờ chế biến", "Tất cả món" });
        _cboLoc.Location = new Point(0, 96);
        _cboLoc.Margin = new Padding(3, 4, 3, 4);
        _cboLoc.Name = "_cboLoc";
        _cboLoc.Size = new Size(205, 29);
        _cboLoc.TabIndex = 2;
        //
        // _btnSanSang
        //
        _btnSanSang.BackColor = Color.FromArgb(249, 115, 22);
        _btnSanSang.Cursor = Cursors.Hand;
        _btnSanSang.FlatAppearance.BorderSize = 0;
        _btnSanSang.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnSanSang.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnSanSang.FlatStyle = FlatStyle.Flat;
        _btnSanSang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSanSang.ForeColor = Color.White;
        _btnSanSang.Location = new Point(217, 91);
        _btnSanSang.Margin = new Padding(3, 4, 3, 4);
        _btnSanSang.Name = "_btnSanSang";
        _btnSanSang.Size = new Size(206, 51);
        _btnSanSang.TabIndex = 3;
        _btnSanSang.Text = "Đánh dấu sẵn sàng";
        _btnSanSang.UseVisualStyleBackColor = false;
        //
        // _btnDaPhucVu
        //
        _btnDaPhucVu.BackColor = Color.White;
        _btnDaPhucVu.Cursor = Cursors.Hand;
        _btnDaPhucVu.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnDaPhucVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnDaPhucVu.FlatStyle = FlatStyle.Flat;
        _btnDaPhucVu.Font = new Font("Segoe UI", 9.5F);
        _btnDaPhucVu.ForeColor = Color.FromArgb(30, 41, 59);
        _btnDaPhucVu.Location = new Point(434, 91);
        _btnDaPhucVu.Margin = new Padding(3, 4, 3, 4);
        _btnDaPhucVu.Name = "_btnDaPhucVu";
        _btnDaPhucVu.Size = new Size(149, 51);
        _btnDaPhucVu.TabIndex = 4;
        _btnDaPhucVu.Text = "Đã phục vụ";
        _btnDaPhucVu.UseVisualStyleBackColor = false;
        //
        // _btnNap
        //
        _btnNap.BackColor = Color.White;
        _btnNap.Cursor = Cursors.Hand;
        _btnNap.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnNap.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnNap.FlatStyle = FlatStyle.Flat;
        _btnNap.Font = new Font("Segoe UI", 9.5F);
        _btnNap.ForeColor = Color.FromArgb(30, 41, 59);
        _btnNap.Location = new Point(594, 91);
        _btnNap.Margin = new Padding(3, 4, 3, 4);
        _btnNap.Name = "_btnNap";
        _btnNap.Size = new Size(114, 51);
        _btnNap.TabIndex = 5;
        _btnNap.Text = "Tải lại";
        _btnNap.UseVisualStyleBackColor = false;
        //
        // _dgv
        //
        _dgv.AllowUserToAddRows = false;
        _dgv.AllowUserToDeleteRows = false;
        _dgv.AllowUserToResizeRows = false;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.BackgroundColor = Color.White;
        _dgv.BorderStyle = BorderStyle.None;
        _dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _dgv.ColumnHeadersHeight = 38;
        _dgv.Columns.AddRange(new DataGridViewColumn[] { colBan, colMon, colSl, colGhiChu, colGio, colTrangThai });
        _dgv.Dock = DockStyle.Fill;
        _dgv.EnableHeadersVisualStyles = false;
        _dgv.GridColor = Color.FromArgb(226, 232, 240);
        _dgv.Location = new Point(23, 184);
        _dgv.Margin = new Padding(3, 4, 3, 4);
        _dgv.MultiSelect = false;
        _dgv.Name = "_dgv";
        _dgv.ReadOnly = true;
        _dgv.RowHeadersVisible = false;
        _dgv.RowHeadersWidth = 51;
        _dgv.RowTemplate.Height = 38;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.Size = new Size(1823, 280);
        _dgv.TabIndex = 1;
        //
        // colBan
        //
        colBan.FillWeight = 14F;
        colBan.HeaderText = "Bàn";
        colBan.MinimumWidth = 6;
        colBan.Name = "colBan";
        colBan.ReadOnly = true;
        //
        // colMon
        //
        colMon.FillWeight = 32F;
        colMon.HeaderText = "Món";
        colMon.MinimumWidth = 6;
        colMon.Name = "colMon";
        colMon.ReadOnly = true;
        //
        // colSl
        //
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colSl.DefaultCellStyle = dataGridViewCellStyle2;
        colSl.FillWeight = 8F;
        colSl.HeaderText = "SL";
        colSl.MinimumWidth = 6;
        colSl.Name = "colSl";
        colSl.ReadOnly = true;
        //
        // colGhiChu
        //
        colGhiChu.FillWeight = 24F;
        colGhiChu.HeaderText = "Ghi chú";
        colGhiChu.MinimumWidth = 6;
        colGhiChu.Name = "colGhiChu";
        colGhiChu.ReadOnly = true;
        //
        // colGio
        //
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colGio.DefaultCellStyle = dataGridViewCellStyle3;
        colGio.FillWeight = 10F;
        colGio.HeaderText = "Giờ gọi";
        colGio.MinimumWidth = 6;
        colGio.Name = "colGio";
        colGio.ReadOnly = true;
        //
        // colTrangThai
        //
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colTrangThai.DefaultCellStyle = dataGridViewCellStyle4;
        colTrangThai.FillWeight = 14F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 6;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        //
        // _timer
        //
        _timer.Interval = 10000;
        //
        // UCBep
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        Controls.Add(_dgv);
        Controls.Add(_pnlTop);
        Margin = new Padding(3, 4, 3, 4);
        Name = "UCBep";
        Padding = new Padding(23, 27, 23, 27);
        Size = new Size(1869, 491);
        _pnlTop.ResumeLayout(false);
        _pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_dgv).EndInit();
        ResumeLayout(false);
    }
}
