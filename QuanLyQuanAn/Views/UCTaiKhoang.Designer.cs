#nullable disable
namespace QuanLyQuanAn.Views;

partial class UCTaiKhoan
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
        _btnThem = new Button();
        _btnXacNhan = new Button();
        _btnKhoa = new Button();
        _btnXoa = new Button();
        _btnTaiLai = new Button();
        _pnlThanhNut = new Panel();
        _colHoTen = new DataGridViewTextBoxColumn();
        _colTen = new DataGridViewTextBoxColumn();
        _colVaiTro = new DataGridViewTextBoxColumn();
        _colTrangThai = new DataGridViewTextBoxColumn();
        _colNgayTao = new DataGridViewTextBoxColumn();
        _luoi = new DataGridView();
        _lblTieuDeLuoi = new Label();
        _pnlTieuDeLuoi = new Panel();
        _pnlLuoi = new Panel();
        _pnlKhoangCach = new Panel();
        _lblTieuDeForm = new Label();
        _lblDangChon = new Label();
        _lblHoTen = new Label();
        _txtHoTen = new TextBox();
        _lblTen = new Label();
        _txtTen = new TextBox();
        _lblMatKhau = new Label();
        _txtMatKhau = new TextBox();
        _lblVaiTro = new Label();
        _cboVaiTro = new ComboBox();
        _btnLuu = new Button();
        _lblGhiChu = new Label();
        _pnlForm = new Panel();
        _pnlThanhNut.SuspendLayout();
        _pnlTieuDeLuoi.SuspendLayout();
        _pnlLuoi.SuspendLayout();
        _pnlForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_luoi).BeginInit();
        SuspendLayout();
        // 
        // _btnThem
        // 
        _btnThem.BackColor = Color.FromArgb(249, 115, 22);
        _btnThem.Cursor = Cursors.Hand;
        _btnThem.FlatStyle = FlatStyle.Flat;
        _btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnThem.ForeColor = Color.White;
        _btnThem.Location = new Point(0, 0);
        _btnThem.Name = "_btnThem";
        _btnThem.Size = new Size(183, 51);
        _btnThem.Text = "+ Thêm tài khoản";
        _btnThem.UseVisualStyleBackColor = false;
        // 
        // _btnXacNhan
        // 
        _btnXacNhan.BackColor = Color.White;
        _btnXacNhan.Cursor = Cursors.Hand;
        _btnXacNhan.FlatStyle = FlatStyle.Flat;
        _btnXacNhan.Font = new Font("Segoe UI", 9.5F);
        _btnXacNhan.ForeColor = Color.FromArgb(30, 41, 59);
        _btnXacNhan.Location = new Point(194, 0);
        _btnXacNhan.Name = "_btnXacNhan";
        _btnXacNhan.Size = new Size(190, 51);
        _btnXacNhan.Text = "Xác nhận / Mở khóa";
        _btnXacNhan.UseVisualStyleBackColor = false;
        // 
        // _btnKhoa
        // 
        _btnKhoa.BackColor = Color.White;
        _btnKhoa.Cursor = Cursors.Hand;
        _btnKhoa.FlatStyle = FlatStyle.Flat;
        _btnKhoa.Font = new Font("Segoe UI", 9.5F);
        _btnKhoa.ForeColor = Color.FromArgb(30, 41, 59);
        _btnKhoa.Location = new Point(395, 0);
        _btnKhoa.Name = "_btnKhoa";
        _btnKhoa.Size = new Size(103, 51);
        _btnKhoa.Text = "Khóa";
        _btnKhoa.UseVisualStyleBackColor = false;
        // 
        // _btnXoa
        // 
        _btnXoa.BackColor = Color.White;
        _btnXoa.Cursor = Cursors.Hand;
        _btnXoa.FlatStyle = FlatStyle.Flat;
        _btnXoa.Font = new Font("Segoe UI", 9.5F);
        _btnXoa.ForeColor = Color.FromArgb(239, 68, 68);
        _btnXoa.Location = new Point(509, 0);
        _btnXoa.Name = "_btnXoa";
        _btnXoa.Size = new Size(140, 51);
        _btnXoa.Text = "Xóa / Từ chối";
        _btnXoa.UseVisualStyleBackColor = false;
        // 
        // _btnTaiLai
        // 
        _btnTaiLai.BackColor = Color.White;
        _btnTaiLai.Cursor = Cursors.Hand;
        _btnTaiLai.FlatStyle = FlatStyle.Flat;
        _btnTaiLai.Font = new Font("Segoe UI", 9.5F);
        _btnTaiLai.ForeColor = Color.FromArgb(30, 41, 59);
        _btnTaiLai.Location = new Point(660, 0);
        _btnTaiLai.Name = "_btnTaiLai";
        _btnTaiLai.Size = new Size(114, 51);
        _btnTaiLai.Text = "Tải lại";
        _btnTaiLai.UseVisualStyleBackColor = false;
        // 
        // _pnlThanhNut
        // 
        _pnlThanhNut.Dock = DockStyle.Top;
        _pnlThanhNut.Location = new Point(14, 16);
        _pnlThanhNut.Name = "_pnlThanhNut";
        _pnlThanhNut.Size = new Size(1294, 61);
        // 
        // _colHoTen
        // 
        _colHoTen.HeaderText = "Họ tên";
        _colHoTen.MinimumWidth = 6;
        _colHoTen.Name = "hoTen";
        _colHoTen.ReadOnly = true;
        // 
        // _colTen
        // 
        _colTen.HeaderText = "Tên đăng nhập";
        _colTen.MinimumWidth = 6;
        _colTen.Name = "ten";
        _colTen.ReadOnly = true;
        // 
        // _colVaiTro
        // 
        _colVaiTro.HeaderText = "Vai trò";
        _colVaiTro.MinimumWidth = 6;
        _colVaiTro.Name = "vaiTro";
        _colVaiTro.ReadOnly = true;
        // 
        // _colTrangThai
        // 
        _colTrangThai.HeaderText = "Trạng thái";
        _colTrangThai.MinimumWidth = 6;
        _colTrangThai.Name = "trangThai";
        _colTrangThai.ReadOnly = true;
        // 
        // _colNgayTao
        // 
        _colNgayTao.HeaderText = "Ngày tạo";
        _colNgayTao.MinimumWidth = 6;
        _colNgayTao.Name = "ngayTao";
        _colNgayTao.ReadOnly = true;
        // 
        // _luoi
        // 
        _luoi.AllowUserToAddRows = false;
        _luoi.AllowUserToDeleteRows = false;
        _luoi.AllowUserToResizeRows = false;
        _luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _luoi.BackgroundColor = Color.White;
        _luoi.BorderStyle = BorderStyle.None;
        _luoi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _luoi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _luoi.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252), ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
        _luoi.ColumnHeadersHeight = 36;
        _luoi.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(15, 23, 42), BackColor = Color.White, SelectionBackColor = Color.FromArgb(255, 247, 237), SelectionForeColor = Color.FromArgb(15, 23, 42), Padding = new Padding(4, 0, 4, 0) };
        _luoi.Dock = DockStyle.Fill;
        _luoi.EnableHeadersVisualStyles = false;
        _luoi.GridColor = Color.FromArgb(226, 232, 240);
        _luoi.Location = new Point(0, 59);
        _luoi.MultiSelect = false;
        _luoi.Name = "_luoi";
        _luoi.ReadOnly = true;
        _luoi.RowHeadersVisible = false;
        _luoi.RowHeadersWidth = 51;
        _luoi.RowTemplate.Height = 34;
        _luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _luoi.Size = new Size(830, 544);
        // 
        // _lblTieuDeLuoi
        // 
        _lblTieuDeLuoi.AutoSize = true;
        _lblTieuDeLuoi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTieuDeLuoi.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTieuDeLuoi.Location = new Point(16, 16);
        _lblTieuDeLuoi.Name = "_lblTieuDeLuoi";
        _lblTieuDeLuoi.Text = "Danh sách tài khoản";
        // 
        // _pnlTieuDeLuoi
        // 
        _pnlTieuDeLuoi.Dock = DockStyle.Top;
        _pnlTieuDeLuoi.Name = "_pnlTieuDeLuoi";
        _pnlTieuDeLuoi.Size = new Size(830, 59);
        // 
        // _pnlLuoi
        // 
        _pnlLuoi.BackColor = Color.White;
        _pnlLuoi.Dock = DockStyle.Fill;
        _pnlLuoi.Location = new Point(14, 77);
        _pnlLuoi.Name = "_pnlLuoi";
        _pnlLuoi.Size = new Size(830, 603);
        // 
        // _pnlKhoangCach
        // 
        _pnlKhoangCach.Dock = DockStyle.Right;
        _pnlKhoangCach.Location = new Point(844, 77);
        _pnlKhoangCach.Name = "_pnlKhoangCach";
        _pnlKhoangCach.Size = new Size(11, 603);
        // 
        // _lblTieuDeForm
        // 
        _lblTieuDeForm.AutoSize = true;
        _lblTieuDeForm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTieuDeForm.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTieuDeForm.Location = new Point(18, 21);
        _lblTieuDeForm.Name = "_lblTieuDeForm";
        _lblTieuDeForm.Text = "Thông tin tài khoản";
        // 
        // _lblDangChon
        // 
        _lblDangChon.AutoSize = true;
        _lblDangChon.Font = new Font("Segoe UI", 8.5F);
        _lblDangChon.ForeColor = Color.FromArgb(100, 116, 139);
        _lblDangChon.Location = new Point(18, 51);
        _lblDangChon.Name = "_lblDangChon";
        _lblDangChon.Text = "Tài khoản mới";
        // 
        // _lblHoTen
        // 
        _lblHoTen.AutoSize = true;
        _lblHoTen.Font = new Font("Segoe UI", 9.5F);
        _lblHoTen.ForeColor = Color.FromArgb(15, 23, 42);
        _lblHoTen.Location = new Point(18, 90);
        _lblHoTen.Name = "_lblHoTen";
        _lblHoTen.Text = "Họ tên";
        // 
        // _txtHoTen
        // 
        _txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtHoTen.BorderStyle = BorderStyle.FixedSingle;
        _txtHoTen.Font = new Font("Segoe UI", 10F);
        _txtHoTen.Location = new Point(18, 116);
        _txtHoTen.Name = "_txtHoTen";
        _txtHoTen.Size = new Size(417, 30);
        // 
        // _lblTen
        // 
        _lblTen.AutoSize = true;
        _lblTen.Font = new Font("Segoe UI", 9.5F);
        _lblTen.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTen.Location = new Point(18, 160);
        _lblTen.Name = "_lblTen";
        _lblTen.Text = "Tên đăng nhập";
        // 
        // _txtTen
        // 
        _txtTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtTen.BorderStyle = BorderStyle.FixedSingle;
        _txtTen.Font = new Font("Segoe UI", 10F);
        _txtTen.Location = new Point(18, 186);
        _txtTen.Name = "_txtTen";
        _txtTen.Size = new Size(417, 30);
        // 
        // _lblMatKhau
        // 
        _lblMatKhau.AutoSize = true;
        _lblMatKhau.Font = new Font("Segoe UI", 9.5F);
        _lblMatKhau.ForeColor = Color.FromArgb(15, 23, 42);
        _lblMatKhau.Location = new Point(18, 230);
        _lblMatKhau.Name = "_lblMatKhau";
        _lblMatKhau.Text = "Mật khẩu";
        // 
        // _txtMatKhau
        // 
        _txtMatKhau.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        _txtMatKhau.Font = new Font("Segoe UI", 10F);
        _txtMatKhau.Location = new Point(18, 256);
        _txtMatKhau.Name = "_txtMatKhau";
        _txtMatKhau.Size = new Size(417, 30);
        _txtMatKhau.UseSystemPasswordChar = true;
        // 
        // _lblVaiTro
        // 
        _lblVaiTro.AutoSize = true;
        _lblVaiTro.Font = new Font("Segoe UI", 9.5F);
        _lblVaiTro.ForeColor = Color.FromArgb(15, 23, 42);
        _lblVaiTro.Location = new Point(18, 300);
        _lblVaiTro.Name = "_lblVaiTro";
        _lblVaiTro.Text = "Vai trò";
        // 
        // _cboVaiTro
        // 
        _cboVaiTro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboVaiTro.Font = new Font("Segoe UI", 10F);
        _cboVaiTro.Location = new Point(18, 326);
        _cboVaiTro.Name = "_cboVaiTro";
        _cboVaiTro.Size = new Size(417, 31);
        _cboVaiTro.Items.AddRange(new object[] { "Nhân viên", "Quản lý" });
        // 
        // _btnLuu
        // 
        _btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _btnLuu.BackColor = Color.FromArgb(249, 115, 22);
        _btnLuu.Cursor = Cursors.Hand;
        _btnLuu.FlatStyle = FlatStyle.Flat;
        _btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLuu.ForeColor = Color.White;
        _btnLuu.Location = new Point(18, 380);
        _btnLuu.Name = "_btnLuu";
        _btnLuu.Size = new Size(417, 56);
        _btnLuu.Text = "Lưu tài khoản";
        _btnLuu.UseVisualStyleBackColor = false;
        // 
        // _lblGhiChu
        // 
        _lblGhiChu.AutoSize = true;
        _lblGhiChu.Font = new Font("Segoe UI", 8.5F);
        _lblGhiChu.ForeColor = Color.FromArgb(100, 116, 139);
        _lblGhiChu.Location = new Point(18, 448);
        _lblGhiChu.Name = "_lblGhiChu";
        _lblGhiChu.Text = "Khi sửa, để trống mật khẩu nếu không đổi.";
        // 
        // _pnlForm
        // 
        _pnlForm.BackColor = Color.White;
        _pnlForm.Dock = DockStyle.Right;
        _pnlForm.Location = new Point(855, 77);
        _pnlForm.Name = "_pnlForm";
        _pnlForm.Size = new Size(453, 603);
        _pnlThanhNut.Controls.Add(_btnThem);
        _pnlThanhNut.Controls.Add(_btnXacNhan);
        _pnlThanhNut.Controls.Add(_btnKhoa);
        _pnlThanhNut.Controls.Add(_btnXoa);
        _pnlThanhNut.Controls.Add(_btnTaiLai);
        _luoi.Columns.AddRange(new DataGridViewColumn[] { _colHoTen, _colTen, _colVaiTro, _colTrangThai, _colNgayTao });
        _pnlTieuDeLuoi.Controls.Add(_lblTieuDeLuoi);
        _pnlLuoi.Controls.Add(_luoi);
        _pnlLuoi.Controls.Add(_pnlTieuDeLuoi);
        _pnlForm.Controls.Add(_lblTieuDeForm);
        _pnlForm.Controls.Add(_lblDangChon);
        _pnlForm.Controls.Add(_lblHoTen);
        _pnlForm.Controls.Add(_txtHoTen);
        _pnlForm.Controls.Add(_lblTen);
        _pnlForm.Controls.Add(_txtTen);
        _pnlForm.Controls.Add(_lblMatKhau);
        _pnlForm.Controls.Add(_txtMatKhau);
        _pnlForm.Controls.Add(_lblVaiTro);
        _pnlForm.Controls.Add(_cboVaiTro);
        _pnlForm.Controls.Add(_btnLuu);
        _pnlForm.Controls.Add(_lblGhiChu);
        // 
        // UCTaiKhoan
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        Controls.Add(_pnlLuoi);
        Controls.Add(_pnlKhoangCach);
        Controls.Add(_pnlForm);
        Controls.Add(_pnlThanhNut);
        Name = "UCTaiKhoan";
        Padding = new Padding(14, 16, 14, 16);
        Size = new Size(1322, 696);
        _pnlThanhNut.ResumeLayout(false);
        _pnlThanhNut.PerformLayout();
        _pnlTieuDeLuoi.ResumeLayout(false);
        _pnlTieuDeLuoi.PerformLayout();
        _pnlLuoi.ResumeLayout(false);
        _pnlLuoi.PerformLayout();
        _pnlForm.ResumeLayout(false);
        _pnlForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_luoi).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Button _btnThem;
    private Button _btnXacNhan;
    private Button _btnKhoa;
    private Button _btnXoa;
    private Button _btnTaiLai;
    private Panel _pnlThanhNut;
    private DataGridViewTextBoxColumn _colHoTen;
    private DataGridViewTextBoxColumn _colTen;
    private DataGridViewTextBoxColumn _colVaiTro;
    private DataGridViewTextBoxColumn _colTrangThai;
    private DataGridViewTextBoxColumn _colNgayTao;
    private DataGridView _luoi;
    private Label _lblTieuDeLuoi;
    private Panel _pnlTieuDeLuoi;
    private Panel _pnlLuoi;
    private Panel _pnlKhoangCach;
    private Label _lblTieuDeForm;
    private Label _lblDangChon;
    private Label _lblHoTen;
    private TextBox _txtHoTen;
    private Label _lblTen;
    private TextBox _txtTen;
    private Label _lblMatKhau;
    private TextBox _txtMatKhau;
    private Label _lblVaiTro;
    private ComboBox _cboVaiTro;
    private Button _btnLuu;
    private Label _lblGhiChu;
    private Panel _pnlForm;
}