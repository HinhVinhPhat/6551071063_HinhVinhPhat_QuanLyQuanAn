using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Forms;

partial class FormChonMonKhuyenMai
{
    private System.ComponentModel.IContainer components = null;

    private Label _lblTieuDe;
    private Label _lblMoTa;
    private TextBox _txtTim;
    private Panel _pnlMon;
    private DataGridView _dgv;
    private DataGridViewCheckBoxColumn colChon;
    private DataGridViewTextBoxColumn colTen;
    private DataGridViewTextBoxColumn colLoai;
    private DataGridViewTextBoxColumn colGia;
    private DataGridViewTextBoxColumn colSl;
    private Button _btnXacNhan;
    private Button _btnHuy;
    private Button _btnBoChon;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblTieuDe = new Label();
        _lblMoTa = new Label();
        _txtTim = new TextBox();
        _pnlMon = new Panel();
        _dgv = new DataGridView();
        colChon = new DataGridViewCheckBoxColumn();
        colTen = new DataGridViewTextBoxColumn();
        colLoai = new DataGridViewTextBoxColumn();
        colGia = new DataGridViewTextBoxColumn();
        colSl = new DataGridViewTextBoxColumn();
        _btnXacNhan = new Button();
        _btnHuy = new Button();
        _btnBoChon = new Button();
        _pnlMon.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgv).BeginInit();
        SuspendLayout();

        _lblTieuDe.AutoSize = true;
        _lblTieuDe.BackColor = Color.Transparent;
        _lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTieuDe.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTieuDe.Location = new Point(24, 18);
        _lblTieuDe.Name = "_lblTieuDe";
        _lblTieuDe.Text = "Chọn món khuyến mãi";

        _lblMoTa.AutoSize = true;
        _lblMoTa.BackColor = Color.Transparent;
        _lblMoTa.Font = new Font("Segoe UI", 9F);
        _lblMoTa.ForeColor = Color.FromArgb(100, 116, 139);
        _lblMoTa.Location = new Point(24, 46);
        _lblMoTa.Name = "_lblMoTa";
        _lblMoTa.Text = "Tick những món được áp dụng khuyến mãi.";

        _txtTim.BackColor = Color.White;
        _txtTim.BorderStyle = BorderStyle.FixedSingle;
        _txtTim.Font = new Font("Segoe UI", 10F);
        _txtTim.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTim.Location = new Point(24, 76);
        _txtTim.Name = "_txtTim";
        _txtTim.PlaceholderText = "Tìm món...";
        _txtTim.Size = new Size(320, 30);
        _txtTim.TabIndex = 2;
        _txtTim.TextChanged += TxtTim_TextChanged;

        _pnlMon.BackColor = Color.White;
        _pnlMon.Controls.Add(_dgv);
        _pnlMon.Location = new Point(24, 112);
        _pnlMon.Name = "_pnlMon";
        _pnlMon.Size = new Size(672, 392);
        _pnlMon.TabIndex = 3;

        _dgv.AllowUserToAddRows = false;
        _dgv.AllowUserToDeleteRows = false;
        _dgv.AllowUserToResizeRows = false;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.BackgroundColor = Color.White;
        _dgv.BorderStyle = BorderStyle.None;
        _dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgv.ColumnHeadersHeight = 36;
        _dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };
        _dgv.Columns.AddRange(new DataGridViewColumn[]
        {
            colChon, colTen, colLoai, colGia, colSl
        });
        _dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = Color.FromArgb(255, 247, 237),
            SelectionForeColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(4, 0, 4, 0)
        };
        _dgv.Dock = DockStyle.Fill;
        _dgv.EnableHeadersVisualStyles = false;
        _dgv.GridColor = Color.FromArgb(226, 232, 240);
        _dgv.Location = new Point(0, 0);
        _dgv.MultiSelect = false;
        _dgv.Name = "_dgv";
        _dgv.RowHeadersVisible = false;
        _dgv.RowTemplate.Height = 34;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.Size = new Size(672, 392);
        _dgv.TabIndex = 0;
        _dgv.CellEndEdit += Dgv_CellEndEdit;

        colChon.FillWeight = 10F;
        colChon.HeaderText = "Chọn";
        colChon.Name = "colChon";
        colChon.ReadOnly = false;

        colTen.FillWeight = 42F;
        colTen.HeaderText = "Món";
        colTen.Name = "colTen";
        colTen.ReadOnly = true;

        colLoai.FillWeight = 22F;
        colLoai.HeaderText = "Loại";
        colLoai.Name = "colLoai";
        colLoai.ReadOnly = true;

        colGia.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0"
        };
        colGia.FillWeight = 14F;
        colGia.HeaderText = "Giá";
        colGia.Name = "colGia";
        colGia.ReadOnly = true;

        colSl.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        };
        colSl.FillWeight = 12F;
        colSl.HeaderText = "SL";
        colSl.Name = "colSl";
        colSl.ReadOnly = true;

        _btnBoChon.BackColor = Color.White;
        _btnBoChon.Cursor = Cursors.Hand;
        _btnBoChon.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnBoChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnBoChon.FlatStyle = FlatStyle.Flat;
        _btnBoChon.Font = new Font("Segoe UI", 9.5F);
        _btnBoChon.ForeColor = Color.FromArgb(30, 41, 59);
        _btnBoChon.Location = new Point(24, 516);
        _btnBoChon.Name = "_btnBoChon";
        _btnBoChon.Size = new Size(150, 42);
        _btnBoChon.TabIndex = 4;
        _btnBoChon.Text = "Bỏ chọn tất cả";
        _btnBoChon.Click += BtnBoChon_Click;

        _btnHuy.BackColor = Color.White;
        _btnHuy.Cursor = Cursors.Hand;
        _btnHuy.DialogResult = DialogResult.Cancel;
        _btnHuy.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnHuy.FlatStyle = FlatStyle.Flat;
        _btnHuy.Font = new Font("Segoe UI", 9.5F);
        _btnHuy.ForeColor = Color.FromArgb(30, 41, 59);
        _btnHuy.Location = new Point(432, 516);
        _btnHuy.Name = "_btnHuy";
        _btnHuy.Size = new Size(110, 42);
        _btnHuy.TabIndex = 5;
        _btnHuy.Text = "Hủy";

        _btnXacNhan.BackColor = Color.FromArgb(249, 115, 22);
        _btnXacNhan.Cursor = Cursors.Hand;
        _btnXacNhan.FlatAppearance.BorderSize = 0;
        _btnXacNhan.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnXacNhan.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnXacNhan.FlatStyle = FlatStyle.Flat;
        _btnXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnXacNhan.ForeColor = Color.White;
        _btnXacNhan.Location = new Point(552, 516);
        _btnXacNhan.Name = "_btnXacNhan";
        _btnXacNhan.Size = new Size(140, 42);
        _btnXacNhan.TabIndex = 6;
        _btnXacNhan.Text = "Xác nhận";
        _btnXacNhan.UseVisualStyleBackColor = false;
        _btnXacNhan.Click += BtnXacNhan_Click;

        AcceptButton = _btnXacNhan;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = _btnHuy;
        ClientSize = new Size(720, 580);
        Controls.Add(_lblTieuDe);
        Controls.Add(_lblMoTa);
        Controls.Add(_txtTim);
        Controls.Add(_pnlMon);
        Controls.Add(_btnXacNhan);
        Controls.Add(_btnHuy);
        Controls.Add(_btnBoChon);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormChonMonKhuyenMai";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chọn món khuyến mãi";

        _pnlMon.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgv).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
