using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Views;

partial class UCQuanTri
{
    private System.ComponentModel.IContainer components = null;

    private TabControl _tabs;
    private TabPage _tabKm;
    private TabPage _tabCombo;
    private TabPage _tabThanhToan;
    private TabPage _tabGhiChu;

    private Panel _pnlKmToolbar;
    private Button _btnThemKm;
    private Button _btnXoaKm;
    private Button _btnBatTatKm;
    private Button _btnNapKm;
    private SplitContainer _splitKm;
    private Panel _pnlKmGrid;
    private Panel _pnlKmGridTitle;
    private Panel _pnlKmForm;
    private Label _lblKmGridTitle;
    private Label _lblKmFormTitle;
    private DataGridView _dgvKhuyenMai;
    private TextBox _txtTenKm;
    private Label _lblTenKm;
    private TextBox _txtMoTaKm;
    private Label _lblMoTaKm;
    private ComboBox _cboLoaiApDung;
    private Label _lblLoaiApDung;
    private ComboBox _cboLoaiGiam;
    private Label _lblLoaiGiam;
    private TextBox _txtGiaTriKm;
    private Label _lblGiaTri;
    private DateTimePicker _dtpBatDau;
    private Label _lblTuKm;
    private DateTimePicker _dtpKetThuc;
    private Label _lblDenKm;
    private NumericUpDown _numSoNguoiToiThieu;
    private Label _lblSoNguoiToiThieu;
    private CheckBox _chkHoatDong;
    private Label _lblMonApDung;
    private Button _btnChonMon;
    private TextBox _txtMonDaChon;
    private Label _lblTietKiem;
    private Button _btnLuuKm;
    private Label _lblGhiChuKm;
    private Label _lblDangChonKm;

    private Panel _pnlComboToolbar;
    private Button _btnThemCombo;
    private Button _btnXoaCombo;
    private Button _btnBatTatCombo;
    private Button _btnNapCombo;
    private SplitContainer _splitCombo;
    private Panel _pnlComboGrid;
    private Panel _pnlComboGridTitle;
    private Panel _pnlComboForm;
    private Label _lblComboGridTitle;
    private Label _lblComboFormTitle;
    private DataGridView _dgvCombo;
    private TextBox _txtTenCombo;
    private Label _lblTenCombo;
    private TextBox _txtMoTaCombo;
    private Label _lblMoTaCombo;
    private TextBox _txtGiaCombo;
    private Label _lblGiaCombo;
    private NumericUpDown _numSoNguoiCombo;
    private Label _lblSoNguoiCombo;
    private DateTimePicker _dtpComboTu;
    private Label _lblTuCombo;
    private DateTimePicker _dtpComboDen;
    private Label _lblDenCombo;
    private CheckBox _chkComboHoatDong;
    private Button _btnThanhPhanCombo;
    private Label _lblThanhPhan;
    private TextBox _txtThanhPhanCombo;
    private Label _lblComboTomTat;
    private Button _btnLuuCombo;
    private Label _lblGhiChuCombo;
    private Label _lblDangChonCombo;

    private Panel _pnlThanhToan;
    private Label _lblTtTitle;
    private Label _lblTtSub;
    private Label _lblTenNganHang;
    private TextBox _txtTenNganHang;
    private Label _lblMaNganHang;
    private TextBox _txtMaNganHang;
    private Label _lblSoTaiKhoan;
    private TextBox _txtSoTaiKhoan;
    private Label _lblChuTaiKhoan;
    private TextBox _txtChuTaiKhoan;
    private Button _btnLuuCauHinh;
    private Label _lblGoiYBin;
    private Panel _pnlQr;
    private Label _lblQrTitle;
    private PictureBox _picQr;
    private Label _lblQrTrangThai;
    private Button _btnXemQr;

    private Panel _pnlTuyChonToolbar;
    private Button _btnThemTuyChon;
    private Button _btnXoaTuyChon;
    private Button _btnNapTuyChon;
    private SplitContainer _splitTuyChon;
    private Panel _pnlTuyChonGrid;
    private Panel _pnlTuyChonGridTitle;
    private Panel _pnlTuyChonForm;
    private Label _lblTuyChonGridTitle;
    private Label _lblTuyChonFormTitle;
    private DataGridView _dgvTuyChon;
    private TextBox _txtTuyChon;
    private Label _lblNoiDungTuyChon;
    private NumericUpDown _numThuTu;
    private Label _lblThuTu;
    private CheckBox _chkDangDung;
    private Button _btnLuuTuyChon;
    private Label _lblGhiChuTuyChon;
    private Label _lblDangChonTuyChon;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCQuanTri));
        _tabs = new TabControl();
        _tabKm = new TabPage();
        _splitKm = new SplitContainer();
        _pnlKmGrid = new Panel();
        _dgvKhuyenMai = new DataGridView();
        _pnlKmGridTitle = new Panel();
        _lblKmGridTitle = new Label();
        _pnlKmForm = new Panel();
        _lblKmFormTitle = new Label();
        _lblDangChonKm = new Label();
        _lblTenKm = new Label();
        _txtTenKm = new TextBox();
        _lblMoTaKm = new Label();
        _txtMoTaKm = new TextBox();
        _lblLoaiApDung = new Label();
        _cboLoaiApDung = new ComboBox();
        _lblLoaiGiam = new Label();
        _cboLoaiGiam = new ComboBox();
        _lblGiaTri = new Label();
        _txtGiaTriKm = new TextBox();
        _lblTuKm = new Label();
        _dtpBatDau = new DateTimePicker();
        _lblDenKm = new Label();
        _dtpKetThuc = new DateTimePicker();
        _lblSoNguoiToiThieu = new Label();
        _numSoNguoiToiThieu = new NumericUpDown();
        _chkHoatDong = new CheckBox();
        _lblMonApDung = new Label();
        _btnChonMon = new Button();
        _txtMonDaChon = new TextBox();
        _lblTietKiem = new Label();
        _btnLuuKm = new Button();
        _lblGhiChuKm = new Label();
        _pnlKmToolbar = new Panel();
        _btnThemKm = new Button();
        _btnXoaKm = new Button();
        _btnBatTatKm = new Button();
        _btnNapKm = new Button();
        _tabCombo = new TabPage();
        _splitCombo = new SplitContainer();
        _pnlComboGrid = new Panel();
        _dgvCombo = new DataGridView();
        _pnlComboGridTitle = new Panel();
        _lblComboGridTitle = new Label();
        _pnlComboForm = new Panel();
        _lblComboFormTitle = new Label();
        _lblDangChonCombo = new Label();
        _lblTenCombo = new Label();
        _txtTenCombo = new TextBox();
        _lblMoTaCombo = new Label();
        _txtMoTaCombo = new TextBox();
        _lblGiaCombo = new Label();
        _txtGiaCombo = new TextBox();
        _lblSoNguoiCombo = new Label();
        _numSoNguoiCombo = new NumericUpDown();
        _lblTuCombo = new Label();
        _dtpComboTu = new DateTimePicker();
        _lblDenCombo = new Label();
        _dtpComboDen = new DateTimePicker();
        _chkComboHoatDong = new CheckBox();
        _lblThanhPhan = new Label();
        _btnThanhPhanCombo = new Button();
        _txtThanhPhanCombo = new TextBox();
        _lblComboTomTat = new Label();
        _btnLuuCombo = new Button();
        _lblGhiChuCombo = new Label();
        _pnlComboToolbar = new Panel();
        _btnThemCombo = new Button();
        _btnXoaCombo = new Button();
        _btnBatTatCombo = new Button();
        _btnNapCombo = new Button();
        _tabThanhToan = new TabPage();
        _pnlThanhToan = new Panel();
        _lblTtTitle = new Label();
        _lblTtSub = new Label();
        _lblTenNganHang = new Label();
        _txtTenNganHang = new TextBox();
        _lblMaNganHang = new Label();
        _txtMaNganHang = new TextBox();
        _lblSoTaiKhoan = new Label();
        _txtSoTaiKhoan = new TextBox();
        _lblChuTaiKhoan = new Label();
        _txtChuTaiKhoan = new TextBox();
        _btnLuuCauHinh = new Button();
        _lblGoiYBin = new Label();
        _pnlQr = new Panel();
        _lblQrTitle = new Label();
        _picQr = new PictureBox();
        _lblQrTrangThai = new Label();
        _btnXemQr = new Button();
        _tabGhiChu = new TabPage();
        _splitTuyChon = new SplitContainer();
        _pnlTuyChonGrid = new Panel();
        _dgvTuyChon = new DataGridView();
        _pnlTuyChonGridTitle = new Panel();
        _lblTuyChonGridTitle = new Label();
        _pnlTuyChonForm = new Panel();
        _lblTuyChonFormTitle = new Label();
        _lblDangChonTuyChon = new Label();
        _lblNoiDungTuyChon = new Label();
        _txtTuyChon = new TextBox();
        _lblThuTu = new Label();
        _numThuTu = new NumericUpDown();
        _chkDangDung = new CheckBox();
        _btnLuuTuyChon = new Button();
        _lblGhiChuTuyChon = new Label();
        _pnlTuyChonToolbar = new Panel();
        _btnThemTuyChon = new Button();
        _btnXoaTuyChon = new Button();
        _btnNapTuyChon = new Button();
        _tabs.SuspendLayout();
        _tabKm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_splitKm).BeginInit();
        _splitKm.Panel1.SuspendLayout();
        _splitKm.Panel2.SuspendLayout();
        _splitKm.SuspendLayout();
        _pnlKmGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvKhuyenMai).BeginInit();
        _pnlKmGridTitle.SuspendLayout();
        _pnlKmForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numSoNguoiToiThieu).BeginInit();
        _pnlKmToolbar.SuspendLayout();
        _tabCombo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_splitCombo).BeginInit();
        _splitCombo.Panel1.SuspendLayout();
        _splitCombo.Panel2.SuspendLayout();
        _splitCombo.SuspendLayout();
        _pnlComboGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvCombo).BeginInit();
        _pnlComboGridTitle.SuspendLayout();
        _pnlComboForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numSoNguoiCombo).BeginInit();
        _pnlComboToolbar.SuspendLayout();
        _tabThanhToan.SuspendLayout();
        _pnlThanhToan.SuspendLayout();
        _pnlQr.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_picQr).BeginInit();
        _tabGhiChu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_splitTuyChon).BeginInit();
        _splitTuyChon.Panel1.SuspendLayout();
        _splitTuyChon.Panel2.SuspendLayout();
        _splitTuyChon.SuspendLayout();
        _pnlTuyChonGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvTuyChon).BeginInit();
        _pnlTuyChonGridTitle.SuspendLayout();
        _pnlTuyChonForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numThuTu).BeginInit();
        _pnlTuyChonToolbar.SuspendLayout();
        SuspendLayout();
        // 
        // _tabs
        // 
        _tabs.Controls.Add(_tabKm);
        _tabs.Controls.Add(_tabCombo);
        _tabs.Controls.Add(_tabThanhToan);
        _tabs.Controls.Add(_tabGhiChu);
        _tabs.Dock = DockStyle.Fill;
        _tabs.Font = new Font("Segoe UI", 10F);
        _tabs.Location = new Point(23, 27);
        _tabs.Margin = new Padding(3, 4, 3, 4);
        _tabs.Name = "_tabs";
        _tabs.Padding = new Point(16, 6);
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(1380, 495);
        _tabs.TabIndex = 0;
        // 
        // _tabKm
        // 
        _tabKm.BackColor = Color.FromArgb(241, 245, 249);
        _tabKm.Controls.Add(_splitKm);
        _tabKm.Controls.Add(_pnlKmToolbar);
        _tabKm.Location = new Point(4, 38);
        _tabKm.Margin = new Padding(3, 4, 3, 4);
        _tabKm.Name = "_tabKm";
        _tabKm.Padding = new Padding(14, 16, 14, 16);
        _tabKm.Size = new Size(1372, 453);
        _tabKm.TabIndex = 0;
        _tabKm.Text = "Khuyến mãi";
        // 
        // _splitKm
        // 
        _splitKm.BackColor = Color.FromArgb(241, 245, 249);
        _splitKm.Dock = DockStyle.Fill;
        _splitKm.FixedPanel = FixedPanel.Panel2;
        _splitKm.Location = new Point(14, 77);
        _splitKm.Margin = new Padding(3, 4, 3, 4);
        _splitKm.Name = "_splitKm";
        // 
        // _splitKm.Panel1
        // 
        _splitKm.Panel1.Controls.Add(_pnlKmGrid);
        _splitKm.Panel1MinSize = 500;
        // 
        // _splitKm.Panel2
        // 
        _splitKm.Panel2.Controls.Add(_pnlKmForm);
        _splitKm.Panel2MinSize = 390;
        _splitKm.Size = new Size(1344, 360);
        _splitKm.SplitterDistance = 880;
        _splitKm.SplitterWidth = 11;
        _splitKm.TabIndex = 1;
        // 
        // _pnlKmGrid
        // 
        _pnlKmGrid.BackColor = Color.White;
        _pnlKmGrid.Controls.Add(_dgvKhuyenMai);
        _pnlKmGrid.Controls.Add(_pnlKmGridTitle);
        _pnlKmGrid.Dock = DockStyle.Fill;
        _pnlKmGrid.Location = new Point(0, 0);
        _pnlKmGrid.Margin = new Padding(3, 4, 3, 4);
        _pnlKmGrid.Name = "_pnlKmGrid";
        _pnlKmGrid.Size = new Size(880, 360);
        _pnlKmGrid.TabIndex = 0;
        // 
        // _dgvKhuyenMai
        // 
        _dgvKhuyenMai.ColumnHeadersHeight = 29;
        _dgvKhuyenMai.Dock = DockStyle.Fill;
        _dgvKhuyenMai.Location = new Point(0, 59);
        _dgvKhuyenMai.Margin = new Padding(3, 4, 3, 4);
        _dgvKhuyenMai.Name = "_dgvKhuyenMai";
        _dgvKhuyenMai.RowHeadersWidth = 51;
        _dgvKhuyenMai.Size = new Size(880, 301);
        _dgvKhuyenMai.TabIndex = 0;
        // 
        // _pnlKmGridTitle
        // 
        _pnlKmGridTitle.BackColor = Color.White;
        _pnlKmGridTitle.Controls.Add(_lblKmGridTitle);
        _pnlKmGridTitle.Dock = DockStyle.Top;
        _pnlKmGridTitle.Location = new Point(0, 0);
        _pnlKmGridTitle.Margin = new Padding(3, 4, 3, 4);
        _pnlKmGridTitle.Name = "_pnlKmGridTitle";
        _pnlKmGridTitle.Size = new Size(880, 59);
        _pnlKmGridTitle.TabIndex = 1;
        // 
        // _lblKmGridTitle
        // 
        _lblKmGridTitle.AutoSize = true;
        _lblKmGridTitle.BackColor = Color.Transparent;
        _lblKmGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblKmGridTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblKmGridTitle.Location = new Point(16, 16);
        _lblKmGridTitle.Name = "_lblKmGridTitle";
        _lblKmGridTitle.Size = new Size(210, 25);
        _lblKmGridTitle.TabIndex = 0;
        _lblKmGridTitle.Text = "Danh sách khuyến mãi";
        // 
        // _pnlKmForm
        // 
        _pnlKmForm.AutoScroll = true;
        _pnlKmForm.BackColor = Color.White;
        _pnlKmForm.Controls.Add(_lblKmFormTitle);
        _pnlKmForm.Controls.Add(_lblDangChonKm);
        _pnlKmForm.Controls.Add(_lblTenKm);
        _pnlKmForm.Controls.Add(_txtTenKm);
        _pnlKmForm.Controls.Add(_lblMoTaKm);
        _pnlKmForm.Controls.Add(_txtMoTaKm);
        _pnlKmForm.Controls.Add(_lblLoaiApDung);
        _pnlKmForm.Controls.Add(_cboLoaiApDung);
        _pnlKmForm.Controls.Add(_lblLoaiGiam);
        _pnlKmForm.Controls.Add(_cboLoaiGiam);
        _pnlKmForm.Controls.Add(_lblGiaTri);
        _pnlKmForm.Controls.Add(_txtGiaTriKm);
        _pnlKmForm.Controls.Add(_lblTuKm);
        _pnlKmForm.Controls.Add(_dtpBatDau);
        _pnlKmForm.Controls.Add(_lblDenKm);
        _pnlKmForm.Controls.Add(_dtpKetThuc);
        _pnlKmForm.Controls.Add(_lblSoNguoiToiThieu);
        _pnlKmForm.Controls.Add(_numSoNguoiToiThieu);
        _pnlKmForm.Controls.Add(_chkHoatDong);
        _pnlKmForm.Controls.Add(_lblMonApDung);
        _pnlKmForm.Controls.Add(_btnChonMon);
        _pnlKmForm.Controls.Add(_txtMonDaChon);
        _pnlKmForm.Controls.Add(_lblTietKiem);
        _pnlKmForm.Controls.Add(_btnLuuKm);
        _pnlKmForm.Controls.Add(_lblGhiChuKm);
        _pnlKmForm.Dock = DockStyle.Fill;
        _pnlKmForm.Location = new Point(0, 0);
        _pnlKmForm.Margin = new Padding(3, 4, 3, 4);
        _pnlKmForm.Name = "_pnlKmForm";
        _pnlKmForm.Padding = new Padding(18, 21, 18, 21);
        _pnlKmForm.Size = new Size(453, 360);
        _pnlKmForm.TabIndex = 0;
        // 
        // _lblKmFormTitle
        // 
        _lblKmFormTitle.AutoSize = true;
        _lblKmFormTitle.BackColor = Color.Transparent;
        _lblKmFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblKmFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblKmFormTitle.Location = new Point(18, 16);
        _lblKmFormTitle.Name = "_lblKmFormTitle";
        _lblKmFormTitle.Size = new Size(207, 25);
        _lblKmFormTitle.TabIndex = 0;
        _lblKmFormTitle.Text = "Thông tin khuyến mãi";
        // 
        // _lblDangChonKm
        // 
        _lblDangChonKm.AutoSize = true;
        _lblDangChonKm.BackColor = Color.Transparent;
        _lblDangChonKm.Font = new Font("Segoe UI", 8.5F);
        _lblDangChonKm.ForeColor = Color.FromArgb(100, 116, 139);
        _lblDangChonKm.Location = new Point(18, 51);
        _lblDangChonKm.Name = "_lblDangChonKm";
        _lblDangChonKm.Size = new Size(116, 20);
        _lblDangChonKm.TabIndex = 1;
        _lblDangChonKm.Text = "Khuyến mãi mới";
        // 
        // _lblTenKm
        // 
        _lblTenKm.AutoSize = true;
        _lblTenKm.BackColor = Color.Transparent;
        _lblTenKm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblTenKm.ForeColor = Color.FromArgb(51, 65, 85);
        _lblTenKm.Location = new Point(18, 85);
        _lblTenKm.Name = "_lblTenKm";
        _lblTenKm.Size = new Size(119, 20);
        _lblTenKm.TabIndex = 2;
        _lblTenKm.Text = "Tên khuyến mãi";
        // 
        // _txtTenKm
        // 
        _txtTenKm.BackColor = Color.White;
        _txtTenKm.BorderStyle = BorderStyle.FixedSingle;
        _txtTenKm.Font = new Font("Segoe UI", 10F);
        _txtTenKm.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTenKm.Location = new Point(18, 109);
        _txtTenKm.Margin = new Padding(3, 4, 3, 4);
        _txtTenKm.Name = "_txtTenKm";
        _txtTenKm.Size = new Size(411, 30);
        _txtTenKm.TabIndex = 3;
        // 
        // _lblMoTaKm
        // 
        _lblMoTaKm.AutoSize = true;
        _lblMoTaKm.BackColor = Color.Transparent;
        _lblMoTaKm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblMoTaKm.ForeColor = Color.FromArgb(51, 65, 85);
        _lblMoTaKm.Location = new Point(18, 157);
        _lblMoTaKm.Name = "_lblMoTaKm";
        _lblMoTaKm.Size = new Size(50, 20);
        _lblMoTaKm.TabIndex = 4;
        _lblMoTaKm.Text = "Mô tả";
        // 
        // _txtMoTaKm
        // 
        _txtMoTaKm.BackColor = Color.White;
        _txtMoTaKm.BorderStyle = BorderStyle.FixedSingle;
        _txtMoTaKm.Font = new Font("Segoe UI", 10F);
        _txtMoTaKm.ForeColor = Color.FromArgb(15, 23, 42);
        _txtMoTaKm.Location = new Point(18, 181);
        _txtMoTaKm.Margin = new Padding(3, 4, 3, 4);
        _txtMoTaKm.Name = "_txtMoTaKm";
        _txtMoTaKm.Size = new Size(411, 30);
        _txtMoTaKm.TabIndex = 5;
        // 
        // _lblLoaiApDung
        // 
        _lblLoaiApDung.AutoSize = true;
        _lblLoaiApDung.BackColor = Color.Transparent;
        _lblLoaiApDung.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblLoaiApDung.ForeColor = Color.FromArgb(51, 65, 85);
        _lblLoaiApDung.Location = new Point(18, 229);
        _lblLoaiApDung.Name = "_lblLoaiApDung";
        _lblLoaiApDung.Size = new Size(99, 20);
        _lblLoaiApDung.TabIndex = 6;
        _lblLoaiApDung.Text = "Loại áp dụng";
        // 
        // _cboLoaiApDung
        // 
        _cboLoaiApDung.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoaiApDung.Font = new Font("Segoe UI", 9.5F);
        _cboLoaiApDung.Items.AddRange(new object[] { "Toàn hóa đơn", "Theo món", "Theo combo" });
        _cboLoaiApDung.Location = new Point(18, 253);
        _cboLoaiApDung.Margin = new Padding(3, 4, 3, 4);
        _cboLoaiApDung.Name = "_cboLoaiApDung";
        _cboLoaiApDung.Size = new Size(194, 29);
        _cboLoaiApDung.TabIndex = 7;
        // 
        // _lblLoaiGiam
        // 
        _lblLoaiGiam.AutoSize = true;
        _lblLoaiGiam.BackColor = Color.Transparent;
        _lblLoaiGiam.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblLoaiGiam.ForeColor = Color.FromArgb(51, 65, 85);
        _lblLoaiGiam.Location = new Point(235, 229);
        _lblLoaiGiam.Name = "_lblLoaiGiam";
        _lblLoaiGiam.Size = new Size(77, 20);
        _lblLoaiGiam.TabIndex = 8;
        _lblLoaiGiam.Text = "Loại giảm";
        // 
        // _cboLoaiGiam
        // 
        _cboLoaiGiam.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoaiGiam.Font = new Font("Segoe UI", 9.5F);
        _cboLoaiGiam.Items.AddRange(new object[] { "Giảm theo %", "Giảm số tiền" });
        _cboLoaiGiam.Location = new Point(235, 253);
        _cboLoaiGiam.Margin = new Padding(3, 4, 3, 4);
        _cboLoaiGiam.Name = "_cboLoaiGiam";
        _cboLoaiGiam.Size = new Size(194, 29);
        _cboLoaiGiam.TabIndex = 9;
        // 
        // _lblGiaTri
        // 
        _lblGiaTri.AutoSize = true;
        _lblGiaTri.BackColor = Color.Transparent;
        _lblGiaTri.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblGiaTri.ForeColor = Color.FromArgb(51, 65, 85);
        _lblGiaTri.Location = new Point(18, 304);
        _lblGiaTri.Name = "_lblGiaTri";
        _lblGiaTri.Size = new Size(91, 20);
        _lblGiaTri.TabIndex = 10;
        _lblGiaTri.Text = "Giá trị giảm";
        // 
        // _txtGiaTriKm
        // 
        _txtGiaTriKm.BackColor = Color.White;
        _txtGiaTriKm.BorderStyle = BorderStyle.FixedSingle;
        _txtGiaTriKm.Font = new Font("Segoe UI", 10F);
        _txtGiaTriKm.ForeColor = Color.FromArgb(15, 23, 42);
        _txtGiaTriKm.Location = new Point(18, 328);
        _txtGiaTriKm.Margin = new Padding(3, 4, 3, 4);
        _txtGiaTriKm.Name = "_txtGiaTriKm";
        _txtGiaTriKm.Size = new Size(194, 30);
        _txtGiaTriKm.TabIndex = 11;
        _txtGiaTriKm.TextAlign = HorizontalAlignment.Right;
        // 
        // _lblTuKm
        // 
        _lblTuKm.AutoSize = true;
        _lblTuKm.BackColor = Color.Transparent;
        _lblTuKm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblTuKm.ForeColor = Color.FromArgb(51, 65, 85);
        _lblTuKm.Location = new Point(18, 379);
        _lblTuKm.Name = "_lblTuKm";
        _lblTuKm.Size = new Size(66, 20);
        _lblTuKm.TabIndex = 12;
        _lblTuKm.Text = "Từ ngày";
        // 
        // _dtpBatDau
        // 
        _dtpBatDau.CustomFormat = "dd/MM/yyyy";
        _dtpBatDau.Format = DateTimePickerFormat.Custom;
        _dtpBatDau.Location = new Point(18, 403);
        _dtpBatDau.Margin = new Padding(3, 4, 3, 4);
        _dtpBatDau.Name = "_dtpBatDau";
        _dtpBatDau.Size = new Size(194, 30);
        _dtpBatDau.TabIndex = 13;
        // 
        // _lblDenKm
        // 
        _lblDenKm.AutoSize = true;
        _lblDenKm.BackColor = Color.Transparent;
        _lblDenKm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblDenKm.ForeColor = Color.FromArgb(51, 65, 85);
        _lblDenKm.Location = new Point(235, 379);
        _lblDenKm.Name = "_lblDenKm";
        _lblDenKm.Size = new Size(75, 20);
        _lblDenKm.TabIndex = 14;
        _lblDenKm.Text = "Đến ngày";
        // 
        // _dtpKetThuc
        // 
        _dtpKetThuc.CustomFormat = "dd/MM/yyyy";
        _dtpKetThuc.Format = DateTimePickerFormat.Custom;
        _dtpKetThuc.Location = new Point(235, 403);
        _dtpKetThuc.Margin = new Padding(3, 4, 3, 4);
        _dtpKetThuc.Name = "_dtpKetThuc";
        _dtpKetThuc.Size = new Size(194, 30);
        _dtpKetThuc.TabIndex = 15;
        // 
        // _lblSoNguoiToiThieu
        // 
        _lblSoNguoiToiThieu.AutoSize = true;
        _lblSoNguoiToiThieu.BackColor = Color.Transparent;
        _lblSoNguoiToiThieu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblSoNguoiToiThieu.ForeColor = Color.FromArgb(51, 65, 85);
        _lblSoNguoiToiThieu.Location = new Point(18, 453);
        _lblSoNguoiToiThieu.Name = "_lblSoNguoiToiThieu";
        _lblSoNguoiToiThieu.Size = new Size(282, 20);
        _lblSoNguoiToiThieu.TabIndex = 16;
        _lblSoNguoiToiThieu.Text = "Số người tối thiểu (0 = không giới hạn)";
        // 
        // _numSoNguoiToiThieu
        // 
        _numSoNguoiToiThieu.Font = new Font("Segoe UI", 9.5F);
        _numSoNguoiToiThieu.Location = new Point(18, 477);
        _numSoNguoiToiThieu.Margin = new Padding(3, 4, 3, 4);
        _numSoNguoiToiThieu.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        _numSoNguoiToiThieu.Name = "_numSoNguoiToiThieu";
        _numSoNguoiToiThieu.Size = new Size(137, 29);
        _numSoNguoiToiThieu.TabIndex = 17;
        // 
        // _chkHoatDong
        // 
        _chkHoatDong.AutoSize = true;
        _chkHoatDong.Font = new Font("Segoe UI", 9.5F);
        _chkHoatDong.Location = new Point(235, 480);
        _chkHoatDong.Margin = new Padding(3, 4, 3, 4);
        _chkHoatDong.Name = "_chkHoatDong";
        _chkHoatDong.Size = new Size(144, 25);
        _chkHoatDong.TabIndex = 18;
        _chkHoatDong.Text = "Đang hoạt động";
        // 
        // _lblMonApDung
        // 
        _lblMonApDung.AutoSize = true;
        _lblMonApDung.BackColor = Color.Transparent;
        _lblMonApDung.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblMonApDung.ForeColor = Color.FromArgb(51, 65, 85);
        _lblMonApDung.Location = new Point(18, 531);
        _lblMonApDung.Name = "_lblMonApDung";
        _lblMonApDung.Size = new Size(249, 20);
        _lblMonApDung.TabIndex = 19;
        _lblMonApDung.Text = "Món áp dụng / thành phần combo";
        // 
        // _btnChonMon
        // 
        _btnChonMon.BackColor = Color.White;
        _btnChonMon.Cursor = Cursors.Hand;
        _btnChonMon.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnChonMon.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnChonMon.FlatStyle = FlatStyle.Flat;
        _btnChonMon.Font = new Font("Segoe UI", 9.5F);
        _btnChonMon.ForeColor = Color.FromArgb(30, 41, 59);
        _btnChonMon.Location = new Point(18, 555);
        _btnChonMon.Margin = new Padding(3, 4, 3, 4);
        _btnChonMon.Name = "_btnChonMon";
        _btnChonMon.Size = new Size(240, 45);
        _btnChonMon.TabIndex = 20;
        _btnChonMon.Text = "Chọn món áp dụng";
        _btnChonMon.UseVisualStyleBackColor = false;
        // 
        // _txtMonDaChon
        // 
        _txtMonDaChon.BackColor = Color.FromArgb(248, 250, 252);
        _txtMonDaChon.BorderStyle = BorderStyle.FixedSingle;
        _txtMonDaChon.Font = new Font("Segoe UI", 9F);
        _txtMonDaChon.ForeColor = Color.FromArgb(51, 65, 85);
        _txtMonDaChon.Location = new Point(18, 608);
        _txtMonDaChon.Margin = new Padding(3, 4, 3, 4);
        _txtMonDaChon.Multiline = true;
        _txtMonDaChon.Name = "_txtMonDaChon";
        _txtMonDaChon.ReadOnly = true;
        _txtMonDaChon.ScrollBars = ScrollBars.Vertical;
        _txtMonDaChon.Size = new Size(411, 85);
        _txtMonDaChon.TabIndex = 21;
        _txtMonDaChon.TabStop = false;
        _txtMonDaChon.Text = "Chưa chọn món nào.";
        // 
        // _lblTietKiem
        // 
        _lblTietKiem.AutoSize = true;
        _lblTietKiem.BackColor = Color.Transparent;
        _lblTietKiem.Font = new Font("Segoe UI", 8.5F);
        _lblTietKiem.ForeColor = Color.FromArgb(100, 116, 139);
        _lblTietKiem.Location = new Point(224, 331);
        _lblTietKiem.MaximumSize = new Size(206, 59);
        _lblTietKiem.Name = "_lblTietKiem";
        _lblTietKiem.Size = new Size(0, 20);
        _lblTietKiem.TabIndex = 22;
        // 
        // _btnLuuKm
        // 
        _btnLuuKm.BackColor = Color.FromArgb(249, 115, 22);
        _btnLuuKm.Cursor = Cursors.Hand;
        _btnLuuKm.FlatAppearance.BorderSize = 0;
        _btnLuuKm.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnLuuKm.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnLuuKm.FlatStyle = FlatStyle.Flat;
        _btnLuuKm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLuuKm.ForeColor = Color.White;
        _btnLuuKm.Location = new Point(18, 709);
        _btnLuuKm.Margin = new Padding(3, 4, 3, 4);
        _btnLuuKm.Name = "_btnLuuKm";
        _btnLuuKm.Size = new Size(411, 56);
        _btnLuuKm.TabIndex = 23;
        _btnLuuKm.Text = "Lưu khuyến mãi";
        _btnLuuKm.UseVisualStyleBackColor = false;
        // 
        // _lblGhiChuKm
        // 
        _lblGhiChuKm.AutoSize = true;
        _lblGhiChuKm.BackColor = Color.Transparent;
        _lblGhiChuKm.Font = new Font("Segoe UI", 8.5F);
        _lblGhiChuKm.ForeColor = Color.FromArgb(100, 116, 139);
        _lblGhiChuKm.Location = new Point(18, 779);
        _lblGhiChuKm.MaximumSize = new Size(411, 133);
        _lblGhiChuKm.Name = "_lblGhiChuKm";
        _lblGhiChuKm.Size = new Size(408, 100);
        _lblGhiChuKm.TabIndex = 24;
        _lblGhiChuKm.Text = resources.GetString("_lblGhiChuKm.Text");
        // 
        // _pnlKmToolbar
        // 
        _pnlKmToolbar.Controls.Add(_btnThemKm);
        _pnlKmToolbar.Controls.Add(_btnXoaKm);
        _pnlKmToolbar.Controls.Add(_btnBatTatKm);
        _pnlKmToolbar.Controls.Add(_btnNapKm);
        _pnlKmToolbar.Dock = DockStyle.Top;
        _pnlKmToolbar.Location = new Point(14, 16);
        _pnlKmToolbar.Margin = new Padding(3, 4, 3, 4);
        _pnlKmToolbar.Name = "_pnlKmToolbar";
        _pnlKmToolbar.Size = new Size(1344, 61);
        _pnlKmToolbar.TabIndex = 2;
        // 
        // _btnThemKm
        // 
        _btnThemKm.BackColor = Color.FromArgb(249, 115, 22);
        _btnThemKm.Cursor = Cursors.Hand;
        _btnThemKm.FlatAppearance.BorderSize = 0;
        _btnThemKm.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnThemKm.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnThemKm.FlatStyle = FlatStyle.Flat;
        _btnThemKm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnThemKm.ForeColor = Color.White;
        _btnThemKm.Location = new Point(0, 0);
        _btnThemKm.Margin = new Padding(3, 4, 3, 4);
        _btnThemKm.Name = "_btnThemKm";
        _btnThemKm.Size = new Size(200, 51);
        _btnThemKm.TabIndex = 0;
        _btnThemKm.Text = "+ Thêm khuyến mãi";
        _btnThemKm.UseVisualStyleBackColor = false;
        // 
        // _btnXoaKm
        // 
        _btnXoaKm.BackColor = Color.White;
        _btnXoaKm.Cursor = Cursors.Hand;
        _btnXoaKm.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        _btnXoaKm.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
        _btnXoaKm.FlatStyle = FlatStyle.Flat;
        _btnXoaKm.Font = new Font("Segoe UI", 9.5F);
        _btnXoaKm.ForeColor = Color.FromArgb(239, 68, 68);
        _btnXoaKm.Location = new Point(211, 0);
        _btnXoaKm.Margin = new Padding(3, 4, 3, 4);
        _btnXoaKm.Name = "_btnXoaKm";
        _btnXoaKm.Size = new Size(103, 51);
        _btnXoaKm.TabIndex = 1;
        _btnXoaKm.Text = "Xóa";
        _btnXoaKm.UseVisualStyleBackColor = false;
        // 
        // _btnBatTatKm
        // 
        _btnBatTatKm.BackColor = Color.White;
        _btnBatTatKm.Cursor = Cursors.Hand;
        _btnBatTatKm.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnBatTatKm.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnBatTatKm.FlatStyle = FlatStyle.Flat;
        _btnBatTatKm.Font = new Font("Segoe UI", 9.5F);
        _btnBatTatKm.ForeColor = Color.FromArgb(30, 41, 59);
        _btnBatTatKm.Location = new Point(326, 0);
        _btnBatTatKm.Margin = new Padding(3, 4, 3, 4);
        _btnBatTatKm.Name = "_btnBatTatKm";
        _btnBatTatKm.Size = new Size(126, 51);
        _btnBatTatKm.TabIndex = 2;
        _btnBatTatKm.Text = "Bật / tắt";
        _btnBatTatKm.UseVisualStyleBackColor = false;
        // 
        // _btnNapKm
        // 
        _btnNapKm.BackColor = Color.White;
        _btnNapKm.Cursor = Cursors.Hand;
        _btnNapKm.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnNapKm.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnNapKm.FlatStyle = FlatStyle.Flat;
        _btnNapKm.Font = new Font("Segoe UI", 9.5F);
        _btnNapKm.ForeColor = Color.FromArgb(30, 41, 59);
        _btnNapKm.Location = new Point(463, 0);
        _btnNapKm.Margin = new Padding(3, 4, 3, 4);
        _btnNapKm.Name = "_btnNapKm";
        _btnNapKm.Size = new Size(114, 51);
        _btnNapKm.TabIndex = 3;
        _btnNapKm.Text = "Tải lại";
        _btnNapKm.UseVisualStyleBackColor = false;
        // 
        // _tabCombo
        // 
        _tabCombo.BackColor = Color.FromArgb(241, 245, 249);
        _tabCombo.Controls.Add(_splitCombo);
        _tabCombo.Controls.Add(_pnlComboToolbar);
        _tabCombo.Location = new Point(4, 38);
        _tabCombo.Margin = new Padding(3, 4, 3, 4);
        _tabCombo.Name = "_tabCombo";
        _tabCombo.Padding = new Padding(14, 16, 14, 16);
        _tabCombo.Size = new Size(1322, 958);
        _tabCombo.TabIndex = 1;
        _tabCombo.Text = "Combo";
        // 
        // _splitCombo
        // 
        _splitCombo.BackColor = Color.FromArgb(241, 245, 249);
        _splitCombo.Dock = DockStyle.Fill;
        _splitCombo.Location = new Point(14, 77);
        _splitCombo.Margin = new Padding(3, 4, 3, 4);
        _splitCombo.Name = "_splitCombo";
        // 
        // _splitCombo.Panel1
        // 
        _splitCombo.Panel1.Controls.Add(_pnlComboGrid);
        _splitCombo.Panel1MinSize = 400;
        // 
        // _splitCombo.Panel2
        // 
        _splitCombo.Panel2.Controls.Add(_pnlComboForm);
        _splitCombo.Panel2MinSize = 300;
        _splitCombo.Size = new Size(1294, 865);
        _splitCombo.SplitterDistance = 823;
        _splitCombo.SplitterWidth = 11;
        _splitCombo.TabIndex = 1;
        // 
        // _pnlComboGrid
        // 
        _pnlComboGrid.BackColor = Color.White;
        _pnlComboGrid.Controls.Add(_dgvCombo);
        _pnlComboGrid.Controls.Add(_pnlComboGridTitle);
        _pnlComboGrid.Dock = DockStyle.Fill;
        _pnlComboGrid.Location = new Point(0, 0);
        _pnlComboGrid.Margin = new Padding(3, 4, 3, 4);
        _pnlComboGrid.Name = "_pnlComboGrid";
        _pnlComboGrid.Size = new Size(823, 865);
        _pnlComboGrid.TabIndex = 0;
        // 
        // _dgvCombo
        // 
        _dgvCombo.ColumnHeadersHeight = 29;
        _dgvCombo.Dock = DockStyle.Fill;
        _dgvCombo.Location = new Point(0, 59);
        _dgvCombo.Margin = new Padding(3, 4, 3, 4);
        _dgvCombo.Name = "_dgvCombo";
        _dgvCombo.RowHeadersWidth = 51;
        _dgvCombo.Size = new Size(823, 806);
        _dgvCombo.TabIndex = 0;
        // 
        // _pnlComboGridTitle
        // 
        _pnlComboGridTitle.BackColor = Color.White;
        _pnlComboGridTitle.Controls.Add(_lblComboGridTitle);
        _pnlComboGridTitle.Dock = DockStyle.Top;
        _pnlComboGridTitle.Location = new Point(0, 0);
        _pnlComboGridTitle.Margin = new Padding(3, 4, 3, 4);
        _pnlComboGridTitle.Name = "_pnlComboGridTitle";
        _pnlComboGridTitle.Size = new Size(823, 59);
        _pnlComboGridTitle.TabIndex = 1;
        // 
        // _lblComboGridTitle
        // 
        _lblComboGridTitle.AutoSize = true;
        _lblComboGridTitle.BackColor = Color.Transparent;
        _lblComboGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblComboGridTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblComboGridTitle.Location = new Point(16, 16);
        _lblComboGridTitle.Name = "_lblComboGridTitle";
        _lblComboGridTitle.Size = new Size(169, 25);
        _lblComboGridTitle.TabIndex = 0;
        _lblComboGridTitle.Text = "Danh sách combo";
        // 
        // _pnlComboForm
        // 
        _pnlComboForm.AutoScroll = true;
        _pnlComboForm.BackColor = Color.White;
        _pnlComboForm.Controls.Add(_lblComboFormTitle);
        _pnlComboForm.Controls.Add(_lblDangChonCombo);
        _pnlComboForm.Controls.Add(_lblTenCombo);
        _pnlComboForm.Controls.Add(_txtTenCombo);
        _pnlComboForm.Controls.Add(_lblMoTaCombo);
        _pnlComboForm.Controls.Add(_txtMoTaCombo);
        _pnlComboForm.Controls.Add(_lblGiaCombo);
        _pnlComboForm.Controls.Add(_txtGiaCombo);
        _pnlComboForm.Controls.Add(_lblSoNguoiCombo);
        _pnlComboForm.Controls.Add(_numSoNguoiCombo);
        _pnlComboForm.Controls.Add(_lblTuCombo);
        _pnlComboForm.Controls.Add(_dtpComboTu);
        _pnlComboForm.Controls.Add(_lblDenCombo);
        _pnlComboForm.Controls.Add(_dtpComboDen);
        _pnlComboForm.Controls.Add(_chkComboHoatDong);
        _pnlComboForm.Controls.Add(_lblThanhPhan);
        _pnlComboForm.Controls.Add(_btnThanhPhanCombo);
        _pnlComboForm.Controls.Add(_txtThanhPhanCombo);
        _pnlComboForm.Controls.Add(_lblComboTomTat);
        _pnlComboForm.Controls.Add(_btnLuuCombo);
        _pnlComboForm.Controls.Add(_lblGhiChuCombo);
        _pnlComboForm.Dock = DockStyle.Fill;
        _pnlComboForm.Location = new Point(0, 0);
        _pnlComboForm.Margin = new Padding(3, 4, 3, 4);
        _pnlComboForm.Name = "_pnlComboForm";
        _pnlComboForm.Padding = new Padding(18, 21, 18, 21);
        _pnlComboForm.Size = new Size(460, 865);
        _pnlComboForm.TabIndex = 0;
        // 
        // _lblComboFormTitle
        // 
        _lblComboFormTitle.AutoSize = true;
        _lblComboFormTitle.BackColor = Color.Transparent;
        _lblComboFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblComboFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblComboFormTitle.Location = new Point(18, 16);
        _lblComboFormTitle.Name = "_lblComboFormTitle";
        _lblComboFormTitle.Size = new Size(166, 25);
        _lblComboFormTitle.TabIndex = 0;
        _lblComboFormTitle.Text = "Thông tin combo";
        // 
        // _lblDangChonCombo
        // 
        _lblDangChonCombo.AutoSize = true;
        _lblDangChonCombo.BackColor = Color.Transparent;
        _lblDangChonCombo.Font = new Font("Segoe UI", 8.5F);
        _lblDangChonCombo.ForeColor = Color.FromArgb(100, 116, 139);
        _lblDangChonCombo.Location = new Point(18, 51);
        _lblDangChonCombo.Name = "_lblDangChonCombo";
        _lblDangChonCombo.Size = new Size(88, 20);
        _lblDangChonCombo.TabIndex = 1;
        _lblDangChonCombo.Text = "Combo mới";
        // 
        // _lblTenCombo
        // 
        _lblTenCombo.AutoSize = true;
        _lblTenCombo.BackColor = Color.Transparent;
        _lblTenCombo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblTenCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _lblTenCombo.Location = new Point(18, 85);
        _lblTenCombo.Name = "_lblTenCombo";
        _lblTenCombo.Size = new Size(86, 20);
        _lblTenCombo.TabIndex = 2;
        _lblTenCombo.Text = "Tên combo";
        // 
        // _txtTenCombo
        // 
        _txtTenCombo.BackColor = Color.White;
        _txtTenCombo.BorderStyle = BorderStyle.FixedSingle;
        _txtTenCombo.Font = new Font("Segoe UI", 10F);
        _txtTenCombo.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTenCombo.Location = new Point(18, 109);
        _txtTenCombo.Margin = new Padding(3, 4, 3, 4);
        _txtTenCombo.Name = "_txtTenCombo";
        _txtTenCombo.Size = new Size(411, 30);
        _txtTenCombo.TabIndex = 3;
        // 
        // _lblMoTaCombo
        // 
        _lblMoTaCombo.AutoSize = true;
        _lblMoTaCombo.BackColor = Color.Transparent;
        _lblMoTaCombo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblMoTaCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _lblMoTaCombo.Location = new Point(18, 157);
        _lblMoTaCombo.Name = "_lblMoTaCombo";
        _lblMoTaCombo.Size = new Size(50, 20);
        _lblMoTaCombo.TabIndex = 4;
        _lblMoTaCombo.Text = "Mô tả";
        // 
        // _txtMoTaCombo
        // 
        _txtMoTaCombo.BackColor = Color.White;
        _txtMoTaCombo.BorderStyle = BorderStyle.FixedSingle;
        _txtMoTaCombo.Font = new Font("Segoe UI", 10F);
        _txtMoTaCombo.ForeColor = Color.FromArgb(15, 23, 42);
        _txtMoTaCombo.Location = new Point(18, 181);
        _txtMoTaCombo.Margin = new Padding(3, 4, 3, 4);
        _txtMoTaCombo.Name = "_txtMoTaCombo";
        _txtMoTaCombo.Size = new Size(411, 30);
        _txtMoTaCombo.TabIndex = 5;
        // 
        // _lblGiaCombo
        // 
        _lblGiaCombo.AutoSize = true;
        _lblGiaCombo.BackColor = Color.Transparent;
        _lblGiaCombo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblGiaCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _lblGiaCombo.Location = new Point(18, 229);
        _lblGiaCombo.Name = "_lblGiaCombo";
        _lblGiaCombo.Size = new Size(133, 20);
        _lblGiaCombo.TabIndex = 6;
        _lblGiaCombo.Text = "Giá combo (VNĐ)";
        // 
        // _txtGiaCombo
        // 
        _txtGiaCombo.BackColor = Color.White;
        _txtGiaCombo.BorderStyle = BorderStyle.FixedSingle;
        _txtGiaCombo.Font = new Font("Segoe UI", 10F);
        _txtGiaCombo.ForeColor = Color.FromArgb(15, 23, 42);
        _txtGiaCombo.Location = new Point(18, 253);
        _txtGiaCombo.Margin = new Padding(3, 4, 3, 4);
        _txtGiaCombo.Name = "_txtGiaCombo";
        _txtGiaCombo.Size = new Size(194, 30);
        _txtGiaCombo.TabIndex = 7;
        _txtGiaCombo.TextAlign = HorizontalAlignment.Right;
        // 
        // _lblSoNguoiCombo
        // 
        _lblSoNguoiCombo.AutoSize = true;
        _lblSoNguoiCombo.BackColor = Color.Transparent;
        _lblSoNguoiCombo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblSoNguoiCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _lblSoNguoiCombo.Location = new Point(235, 229);
        _lblSoNguoiCombo.Name = "_lblSoNguoiCombo";
        _lblSoNguoiCombo.Size = new Size(134, 20);
        _lblSoNguoiCombo.TabIndex = 8;
        _lblSoNguoiCombo.Text = "Số người tối thiểu";
        // 
        // _numSoNguoiCombo
        // 
        _numSoNguoiCombo.Font = new Font("Segoe UI", 9.5F);
        _numSoNguoiCombo.Location = new Point(235, 253);
        _numSoNguoiCombo.Margin = new Padding(3, 4, 3, 4);
        _numSoNguoiCombo.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        _numSoNguoiCombo.Name = "_numSoNguoiCombo";
        _numSoNguoiCombo.Size = new Size(137, 29);
        _numSoNguoiCombo.TabIndex = 9;
        // 
        // _lblTuCombo
        // 
        _lblTuCombo.AutoSize = true;
        _lblTuCombo.BackColor = Color.Transparent;
        _lblTuCombo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblTuCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _lblTuCombo.Location = new Point(18, 304);
        _lblTuCombo.Name = "_lblTuCombo";
        _lblTuCombo.Size = new Size(66, 20);
        _lblTuCombo.TabIndex = 10;
        _lblTuCombo.Text = "Từ ngày";
        // 
        // _dtpComboTu
        // 
        _dtpComboTu.CustomFormat = "dd/MM/yyyy";
        _dtpComboTu.Format = DateTimePickerFormat.Custom;
        _dtpComboTu.Location = new Point(18, 328);
        _dtpComboTu.Margin = new Padding(3, 4, 3, 4);
        _dtpComboTu.Name = "_dtpComboTu";
        _dtpComboTu.Size = new Size(194, 30);
        _dtpComboTu.TabIndex = 11;
        // 
        // _lblDenCombo
        // 
        _lblDenCombo.AutoSize = true;
        _lblDenCombo.BackColor = Color.Transparent;
        _lblDenCombo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblDenCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _lblDenCombo.Location = new Point(235, 304);
        _lblDenCombo.Name = "_lblDenCombo";
        _lblDenCombo.Size = new Size(75, 20);
        _lblDenCombo.TabIndex = 12;
        _lblDenCombo.Text = "Đến ngày";
        // 
        // _dtpComboDen
        // 
        _dtpComboDen.CustomFormat = "dd/MM/yyyy";
        _dtpComboDen.Format = DateTimePickerFormat.Custom;
        _dtpComboDen.Location = new Point(235, 328);
        _dtpComboDen.Margin = new Padding(3, 4, 3, 4);
        _dtpComboDen.Name = "_dtpComboDen";
        _dtpComboDen.Size = new Size(194, 30);
        _dtpComboDen.TabIndex = 13;
        // 
        // _chkComboHoatDong
        // 
        _chkComboHoatDong.AutoSize = true;
        _chkComboHoatDong.Font = new Font("Segoe UI", 9.5F);
        _chkComboHoatDong.Location = new Point(18, 381);
        _chkComboHoatDong.Margin = new Padding(3, 4, 3, 4);
        _chkComboHoatDong.Name = "_chkComboHoatDong";
        _chkComboHoatDong.Size = new Size(99, 25);
        _chkComboHoatDong.TabIndex = 14;
        _chkComboHoatDong.Text = "Đang bán";
        // 
        // _lblThanhPhan
        // 
        _lblThanhPhan.AutoSize = true;
        _lblThanhPhan.BackColor = Color.Transparent;
        _lblThanhPhan.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblThanhPhan.ForeColor = Color.FromArgb(51, 65, 85);
        _lblThanhPhan.Location = new Point(18, 432);
        _lblThanhPhan.Name = "_lblThanhPhan";
        _lblThanhPhan.Size = new Size(144, 20);
        _lblThanhPhan.TabIndex = 15;
        _lblThanhPhan.Text = "Thành phần combo";
        // 
        // _btnThanhPhanCombo
        // 
        _btnThanhPhanCombo.BackColor = Color.White;
        _btnThanhPhanCombo.Cursor = Cursors.Hand;
        _btnThanhPhanCombo.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnThanhPhanCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnThanhPhanCombo.FlatStyle = FlatStyle.Flat;
        _btnThanhPhanCombo.Font = new Font("Segoe UI", 9.5F);
        _btnThanhPhanCombo.ForeColor = Color.FromArgb(30, 41, 59);
        _btnThanhPhanCombo.Location = new Point(18, 459);
        _btnThanhPhanCombo.Margin = new Padding(3, 4, 3, 4);
        _btnThanhPhanCombo.Name = "_btnThanhPhanCombo";
        _btnThanhPhanCombo.Size = new Size(411, 45);
        _btnThanhPhanCombo.TabIndex = 16;
        _btnThanhPhanCombo.Text = "Chọn thành phần combo";
        _btnThanhPhanCombo.UseVisualStyleBackColor = false;
        // 
        // _txtThanhPhanCombo
        // 
        _txtThanhPhanCombo.BackColor = Color.FromArgb(248, 250, 252);
        _txtThanhPhanCombo.BorderStyle = BorderStyle.FixedSingle;
        _txtThanhPhanCombo.Font = new Font("Segoe UI", 9F);
        _txtThanhPhanCombo.ForeColor = Color.FromArgb(51, 65, 85);
        _txtThanhPhanCombo.Location = new Point(18, 515);
        _txtThanhPhanCombo.Margin = new Padding(3, 4, 3, 4);
        _txtThanhPhanCombo.Multiline = true;
        _txtThanhPhanCombo.Name = "_txtThanhPhanCombo";
        _txtThanhPhanCombo.ReadOnly = true;
        _txtThanhPhanCombo.ScrollBars = ScrollBars.Vertical;
        _txtThanhPhanCombo.Size = new Size(411, 117);
        _txtThanhPhanCombo.TabIndex = 17;
        _txtThanhPhanCombo.TabStop = false;
        _txtThanhPhanCombo.Text = "Chưa chọn thành phần nào.";
        // 
        // _lblComboTomTat
        // 
        _lblComboTomTat.AutoSize = true;
        _lblComboTomTat.BackColor = Color.Transparent;
        _lblComboTomTat.Font = new Font("Segoe UI", 8.5F);
        _lblComboTomTat.ForeColor = Color.FromArgb(100, 116, 139);
        _lblComboTomTat.Location = new Point(18, 637);
        _lblComboTomTat.MaximumSize = new Size(411, 59);
        _lblComboTomTat.Name = "_lblComboTomTat";
        _lblComboTomTat.Size = new Size(0, 20);
        _lblComboTomTat.TabIndex = 18;
        // 
        // _btnLuuCombo
        // 
        _btnLuuCombo.BackColor = Color.FromArgb(249, 115, 22);
        _btnLuuCombo.Cursor = Cursors.Hand;
        _btnLuuCombo.FlatAppearance.BorderSize = 0;
        _btnLuuCombo.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnLuuCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnLuuCombo.FlatStyle = FlatStyle.Flat;
        _btnLuuCombo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLuuCombo.ForeColor = Color.White;
        _btnLuuCombo.Location = new Point(18, 707);
        _btnLuuCombo.Margin = new Padding(3, 4, 3, 4);
        _btnLuuCombo.Name = "_btnLuuCombo";
        _btnLuuCombo.Size = new Size(411, 56);
        _btnLuuCombo.TabIndex = 19;
        _btnLuuCombo.Text = "Lưu combo";
        _btnLuuCombo.UseVisualStyleBackColor = false;
        // 
        // _lblGhiChuCombo
        // 
        _lblGhiChuCombo.AutoSize = true;
        _lblGhiChuCombo.BackColor = Color.Transparent;
        _lblGhiChuCombo.Font = new Font("Segoe UI", 8.5F);
        _lblGhiChuCombo.ForeColor = Color.FromArgb(100, 116, 139);
        _lblGhiChuCombo.Location = new Point(18, 779);
        _lblGhiChuCombo.MaximumSize = new Size(411, 133);
        _lblGhiChuCombo.Name = "_lblGhiChuCombo";
        _lblGhiChuCombo.Size = new Size(407, 100);
        _lblGhiChuCombo.TabIndex = 20;
        _lblGhiChuCombo.Text = resources.GetString("_lblGhiChuCombo.Text");
        // 
        // _pnlComboToolbar
        // 
        _pnlComboToolbar.Controls.Add(_btnThemCombo);
        _pnlComboToolbar.Controls.Add(_btnXoaCombo);
        _pnlComboToolbar.Controls.Add(_btnBatTatCombo);
        _pnlComboToolbar.Controls.Add(_btnNapCombo);
        _pnlComboToolbar.Dock = DockStyle.Top;
        _pnlComboToolbar.Location = new Point(14, 16);
        _pnlComboToolbar.Margin = new Padding(3, 4, 3, 4);
        _pnlComboToolbar.Name = "_pnlComboToolbar";
        _pnlComboToolbar.Size = new Size(1294, 61);
        _pnlComboToolbar.TabIndex = 2;
        // 
        // _btnThemCombo
        // 
        _btnThemCombo.BackColor = Color.FromArgb(249, 115, 22);
        _btnThemCombo.Cursor = Cursors.Hand;
        _btnThemCombo.FlatAppearance.BorderSize = 0;
        _btnThemCombo.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnThemCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnThemCombo.FlatStyle = FlatStyle.Flat;
        _btnThemCombo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnThemCombo.ForeColor = Color.White;
        _btnThemCombo.Location = new Point(0, 0);
        _btnThemCombo.Margin = new Padding(3, 4, 3, 4);
        _btnThemCombo.Name = "_btnThemCombo";
        _btnThemCombo.Size = new Size(171, 51);
        _btnThemCombo.TabIndex = 0;
        _btnThemCombo.Text = "+ Thêm combo";
        _btnThemCombo.UseVisualStyleBackColor = false;
        // 
        // _btnXoaCombo
        // 
        _btnXoaCombo.BackColor = Color.White;
        _btnXoaCombo.Cursor = Cursors.Hand;
        _btnXoaCombo.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        _btnXoaCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
        _btnXoaCombo.FlatStyle = FlatStyle.Flat;
        _btnXoaCombo.Font = new Font("Segoe UI", 9.5F);
        _btnXoaCombo.ForeColor = Color.FromArgb(239, 68, 68);
        _btnXoaCombo.Location = new Point(183, 0);
        _btnXoaCombo.Margin = new Padding(3, 4, 3, 4);
        _btnXoaCombo.Name = "_btnXoaCombo";
        _btnXoaCombo.Size = new Size(103, 51);
        _btnXoaCombo.TabIndex = 1;
        _btnXoaCombo.Text = "Xóa";
        _btnXoaCombo.UseVisualStyleBackColor = false;
        // 
        // _btnBatTatCombo
        // 
        _btnBatTatCombo.BackColor = Color.White;
        _btnBatTatCombo.Cursor = Cursors.Hand;
        _btnBatTatCombo.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnBatTatCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnBatTatCombo.FlatStyle = FlatStyle.Flat;
        _btnBatTatCombo.Font = new Font("Segoe UI", 9.5F);
        _btnBatTatCombo.ForeColor = Color.FromArgb(30, 41, 59);
        _btnBatTatCombo.Location = new Point(297, 0);
        _btnBatTatCombo.Margin = new Padding(3, 4, 3, 4);
        _btnBatTatCombo.Name = "_btnBatTatCombo";
        _btnBatTatCombo.Size = new Size(126, 51);
        _btnBatTatCombo.TabIndex = 2;
        _btnBatTatCombo.Text = "Bật / tắt";
        _btnBatTatCombo.UseVisualStyleBackColor = false;
        // 
        // _btnNapCombo
        // 
        _btnNapCombo.BackColor = Color.White;
        _btnNapCombo.Cursor = Cursors.Hand;
        _btnNapCombo.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnNapCombo.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnNapCombo.FlatStyle = FlatStyle.Flat;
        _btnNapCombo.Font = new Font("Segoe UI", 9.5F);
        _btnNapCombo.ForeColor = Color.FromArgb(30, 41, 59);
        _btnNapCombo.Location = new Point(434, 0);
        _btnNapCombo.Margin = new Padding(3, 4, 3, 4);
        _btnNapCombo.Name = "_btnNapCombo";
        _btnNapCombo.Size = new Size(114, 51);
        _btnNapCombo.TabIndex = 3;
        _btnNapCombo.Text = "Tải lại";
        _btnNapCombo.UseVisualStyleBackColor = false;
        // 
        // _tabThanhToan
        // 
        _tabThanhToan.BackColor = Color.FromArgb(241, 245, 249);
        _tabThanhToan.Controls.Add(_pnlThanhToan);
        _tabThanhToan.Location = new Point(4, 38);
        _tabThanhToan.Margin = new Padding(3, 4, 3, 4);
        _tabThanhToan.Name = "_tabThanhToan";
        _tabThanhToan.Padding = new Padding(14, 16, 14, 16);
        _tabThanhToan.Size = new Size(1322, 958);
        _tabThanhToan.TabIndex = 2;
        _tabThanhToan.Text = "Tài khoản nhận chuyển khoản";
        // 
        // _pnlThanhToan
        // 
        _pnlThanhToan.BackColor = Color.White;
        _pnlThanhToan.Controls.Add(_lblTtTitle);
        _pnlThanhToan.Controls.Add(_lblTtSub);
        _pnlThanhToan.Controls.Add(_lblTenNganHang);
        _pnlThanhToan.Controls.Add(_txtTenNganHang);
        _pnlThanhToan.Controls.Add(_lblMaNganHang);
        _pnlThanhToan.Controls.Add(_txtMaNganHang);
        _pnlThanhToan.Controls.Add(_lblSoTaiKhoan);
        _pnlThanhToan.Controls.Add(_txtSoTaiKhoan);
        _pnlThanhToan.Controls.Add(_lblChuTaiKhoan);
        _pnlThanhToan.Controls.Add(_txtChuTaiKhoan);
        _pnlThanhToan.Controls.Add(_btnLuuCauHinh);
        _pnlThanhToan.Controls.Add(_lblGoiYBin);
        _pnlThanhToan.Controls.Add(_pnlQr);
        _pnlThanhToan.Dock = DockStyle.Fill;
        _pnlThanhToan.Location = new Point(14, 16);
        _pnlThanhToan.Margin = new Padding(3, 4, 3, 4);
        _pnlThanhToan.Name = "_pnlThanhToan";
        _pnlThanhToan.Padding = new Padding(18, 21, 18, 21);
        _pnlThanhToan.Size = new Size(1294, 926);
        _pnlThanhToan.TabIndex = 0;
        // 
        // _lblTtTitle
        // 
        _lblTtTitle.AutoSize = true;
        _lblTtTitle.BackColor = Color.Transparent;
        _lblTtTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblTtTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTtTitle.Location = new Point(23, 24);
        _lblTtTitle.Name = "_lblTtTitle";
        _lblTtTitle.Size = new Size(400, 28);
        _lblTtTitle.TabIndex = 0;
        _lblTtTitle.Text = "Tài khoản ngân hàng nhận chuyển khoản";
        // 
        // _lblTtSub
        // 
        _lblTtSub.AutoSize = true;
        _lblTtSub.BackColor = Color.Transparent;
        _lblTtSub.Font = new Font("Segoe UI", 8.5F);
        _lblTtSub.ForeColor = Color.FromArgb(100, 116, 139);
        _lblTtSub.Location = new Point(23, 64);
        _lblTtSub.MaximumSize = new Size(640, 59);
        _lblTtSub.Name = "_lblTtSub";
        _lblTtSub.Size = new Size(624, 20);
        _lblTtSub.TabIndex = 1;
        _lblTtSub.Text = "Thông tin này dùng để tạo mã QR VietQR khi thu tiền bằng chuyển khoản. Chỉ quản lý cài đặt.";
        // 
        // _lblTenNganHang
        // 
        _lblTenNganHang.AutoSize = true;
        _lblTenNganHang.BackColor = Color.Transparent;
        _lblTenNganHang.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblTenNganHang.ForeColor = Color.FromArgb(51, 65, 85);
        _lblTenNganHang.Location = new Point(23, 128);
        _lblTenNganHang.Name = "_lblTenNganHang";
        _lblTenNganHang.Size = new Size(112, 20);
        _lblTenNganHang.TabIndex = 2;
        _lblTenNganHang.Text = "Tên ngân hàng";
        // 
        // _txtTenNganHang
        // 
        _txtTenNganHang.BackColor = Color.White;
        _txtTenNganHang.BorderStyle = BorderStyle.FixedSingle;
        _txtTenNganHang.Font = new Font("Segoe UI", 10F);
        _txtTenNganHang.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTenNganHang.Location = new Point(23, 155);
        _txtTenNganHang.Margin = new Padding(3, 4, 3, 4);
        _txtTenNganHang.Name = "_txtTenNganHang";
        _txtTenNganHang.Size = new Size(411, 30);
        _txtTenNganHang.TabIndex = 3;
        // 
        // _lblMaNganHang
        // 
        _lblMaNganHang.AutoSize = true;
        _lblMaNganHang.BackColor = Color.Transparent;
        _lblMaNganHang.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblMaNganHang.ForeColor = Color.FromArgb(51, 65, 85);
        _lblMaNganHang.Location = new Point(23, 205);
        _lblMaNganHang.Name = "_lblMaNganHang";
        _lblMaNganHang.Size = new Size(140, 20);
        _lblMaNganHang.TabIndex = 4;
        _lblMaNganHang.Text = "Mã BIN ngân hàng";
        // 
        // _txtMaNganHang
        // 
        _txtMaNganHang.BackColor = Color.White;
        _txtMaNganHang.BorderStyle = BorderStyle.FixedSingle;
        _txtMaNganHang.Font = new Font("Segoe UI", 10F);
        _txtMaNganHang.ForeColor = Color.FromArgb(15, 23, 42);
        _txtMaNganHang.Location = new Point(23, 232);
        _txtMaNganHang.Margin = new Padding(3, 4, 3, 4);
        _txtMaNganHang.Name = "_txtMaNganHang";
        _txtMaNganHang.Size = new Size(411, 30);
        _txtMaNganHang.TabIndex = 5;
        // 
        // _lblSoTaiKhoan
        // 
        _lblSoTaiKhoan.AutoSize = true;
        _lblSoTaiKhoan.BackColor = Color.Transparent;
        _lblSoTaiKhoan.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblSoTaiKhoan.ForeColor = Color.FromArgb(51, 65, 85);
        _lblSoTaiKhoan.Location = new Point(23, 283);
        _lblSoTaiKhoan.Name = "_lblSoTaiKhoan";
        _lblSoTaiKhoan.Size = new Size(95, 20);
        _lblSoTaiKhoan.TabIndex = 6;
        _lblSoTaiKhoan.Text = "Số tài khoản";
        // 
        // _txtSoTaiKhoan
        // 
        _txtSoTaiKhoan.BackColor = Color.White;
        _txtSoTaiKhoan.BorderStyle = BorderStyle.FixedSingle;
        _txtSoTaiKhoan.Font = new Font("Segoe UI", 10F);
        _txtSoTaiKhoan.ForeColor = Color.FromArgb(15, 23, 42);
        _txtSoTaiKhoan.Location = new Point(23, 309);
        _txtSoTaiKhoan.Margin = new Padding(3, 4, 3, 4);
        _txtSoTaiKhoan.Name = "_txtSoTaiKhoan";
        _txtSoTaiKhoan.Size = new Size(411, 30);
        _txtSoTaiKhoan.TabIndex = 7;
        // 
        // _lblChuTaiKhoan
        // 
        _lblChuTaiKhoan.AutoSize = true;
        _lblChuTaiKhoan.BackColor = Color.Transparent;
        _lblChuTaiKhoan.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblChuTaiKhoan.ForeColor = Color.FromArgb(51, 65, 85);
        _lblChuTaiKhoan.Location = new Point(23, 360);
        _lblChuTaiKhoan.Name = "_lblChuTaiKhoan";
        _lblChuTaiKhoan.Size = new Size(105, 20);
        _lblChuTaiKhoan.TabIndex = 8;
        _lblChuTaiKhoan.Text = "Chủ tài khoản";
        // 
        // _txtChuTaiKhoan
        // 
        _txtChuTaiKhoan.BackColor = Color.White;
        _txtChuTaiKhoan.BorderStyle = BorderStyle.FixedSingle;
        _txtChuTaiKhoan.Font = new Font("Segoe UI", 10F);
        _txtChuTaiKhoan.ForeColor = Color.FromArgb(15, 23, 42);
        _txtChuTaiKhoan.Location = new Point(23, 387);
        _txtChuTaiKhoan.Margin = new Padding(3, 4, 3, 4);
        _txtChuTaiKhoan.Name = "_txtChuTaiKhoan";
        _txtChuTaiKhoan.Size = new Size(411, 30);
        _txtChuTaiKhoan.TabIndex = 9;
        // 
        // _btnLuuCauHinh
        // 
        _btnLuuCauHinh.BackColor = Color.FromArgb(249, 115, 22);
        _btnLuuCauHinh.Cursor = Cursors.Hand;
        _btnLuuCauHinh.FlatAppearance.BorderSize = 0;
        _btnLuuCauHinh.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnLuuCauHinh.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnLuuCauHinh.FlatStyle = FlatStyle.Flat;
        _btnLuuCauHinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLuuCauHinh.ForeColor = Color.White;
        _btnLuuCauHinh.Location = new Point(23, 451);
        _btnLuuCauHinh.Margin = new Padding(3, 4, 3, 4);
        _btnLuuCauHinh.Name = "_btnLuuCauHinh";
        _btnLuuCauHinh.Size = new Size(411, 56);
        _btnLuuCauHinh.TabIndex = 10;
        _btnLuuCauHinh.Text = "Lưu cấu hình";
        _btnLuuCauHinh.UseVisualStyleBackColor = false;
        // 
        // _lblGoiYBin
        // 
        _lblGoiYBin.AutoSize = true;
        _lblGoiYBin.BackColor = Color.Transparent;
        _lblGoiYBin.Font = new Font("Segoe UI", 8.5F);
        _lblGoiYBin.ForeColor = Color.FromArgb(100, 116, 139);
        _lblGoiYBin.Location = new Point(23, 525);
        _lblGoiYBin.MaximumSize = new Size(411, 107);
        _lblGoiYBin.Name = "_lblGoiYBin";
        _lblGoiYBin.Size = new Size(375, 60);
        _lblGoiYBin.TabIndex = 11;
        _lblGoiYBin.Text = "Gợi ý mã BIN: Vietcombank 970436 · BIDV 970418 · Techcombank 970407 · MB Bank 970422 · ACB 970416 · Sacombank 970403.";
        // 
        // _pnlQr
        // 
        _pnlQr.BackColor = Color.FromArgb(248, 250, 252);
        _pnlQr.Controls.Add(_lblQrTitle);
        _pnlQr.Controls.Add(_picQr);
        _pnlQr.Controls.Add(_lblQrTrangThai);
        _pnlQr.Controls.Add(_btnXemQr);
        _pnlQr.Location = new Point(480, 128);
        _pnlQr.Margin = new Padding(3, 4, 3, 4);
        _pnlQr.Name = "_pnlQr";
        _pnlQr.Size = new Size(343, 512);
        _pnlQr.TabIndex = 12;
        // 
        // _lblQrTitle
        // 
        _lblQrTitle.AutoSize = true;
        _lblQrTitle.BackColor = Color.Transparent;
        _lblQrTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblQrTitle.ForeColor = Color.FromArgb(51, 65, 85);
        _lblQrTitle.Location = new Point(18, 19);
        _lblQrTitle.Name = "_lblQrTitle";
        _lblQrTitle.Size = new Size(143, 21);
        _lblQrTitle.TabIndex = 0;
        _lblQrTitle.Text = "Xem trước mã QR";
        // 
        // _picQr
        // 
        _picQr.BackColor = Color.White;
        _picQr.Location = new Point(57, 59);
        _picQr.Margin = new Padding(3, 4, 3, 4);
        _picQr.Name = "_picQr";
        _picQr.Size = new Size(229, 267);
        _picQr.SizeMode = PictureBoxSizeMode.Zoom;
        _picQr.TabIndex = 1;
        _picQr.TabStop = false;
        // 
        // _lblQrTrangThai
        // 
        _lblQrTrangThai.BackColor = Color.Transparent;
        _lblQrTrangThai.Font = new Font("Segoe UI", 8.5F);
        _lblQrTrangThai.ForeColor = Color.FromArgb(100, 116, 139);
        _lblQrTrangThai.Location = new Point(18, 339);
        _lblQrTrangThai.Name = "_lblQrTrangThai";
        _lblQrTrangThai.Size = new Size(306, 99);
        _lblQrTrangThai.TabIndex = 1;
        // 
        // _btnXemQr
        // 
        _btnXemQr.BackColor = Color.White;
        _btnXemQr.Cursor = Cursors.Hand;
        _btnXemQr.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnXemQr.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnXemQr.FlatStyle = FlatStyle.Flat;
        _btnXemQr.Font = new Font("Segoe UI", 9.5F);
        _btnXemQr.ForeColor = Color.FromArgb(30, 41, 59);
        _btnXemQr.Location = new Point(18, 451);
        _btnXemQr.Margin = new Padding(3, 4, 3, 4);
        _btnXemQr.Name = "_btnXemQr";
        _btnXemQr.Size = new Size(306, 45);
        _btnXemQr.TabIndex = 2;
        _btnXemQr.Text = "Cập nhật QR";
        _btnXemQr.UseVisualStyleBackColor = false;
        // 
        // _tabGhiChu
        // 
        _tabGhiChu.BackColor = Color.FromArgb(241, 245, 249);
        _tabGhiChu.Controls.Add(_splitTuyChon);
        _tabGhiChu.Controls.Add(_pnlTuyChonToolbar);
        _tabGhiChu.Location = new Point(4, 38);
        _tabGhiChu.Margin = new Padding(3, 4, 3, 4);
        _tabGhiChu.Name = "_tabGhiChu";
        _tabGhiChu.Padding = new Padding(14, 16, 14, 16);
        _tabGhiChu.Size = new Size(1322, 958);
        _tabGhiChu.TabIndex = 3;
        _tabGhiChu.Text = "Tùy chọn ghi chú";
        // 
        // _splitTuyChon
        // 
        _splitTuyChon.BackColor = Color.FromArgb(241, 245, 249);
        _splitTuyChon.Dock = DockStyle.Fill;
        _splitTuyChon.FixedPanel = FixedPanel.Panel2;
        _splitTuyChon.Location = new Point(14, 77);
        _splitTuyChon.Margin = new Padding(3, 4, 3, 4);
        _splitTuyChon.Name = "_splitTuyChon";
        // 
        // _splitTuyChon.Panel1
        // 
        _splitTuyChon.Panel1.Controls.Add(_pnlTuyChonGrid);
        _splitTuyChon.Panel1MinSize = 500;
        // 
        // _splitTuyChon.Panel2
        // 
        _splitTuyChon.Panel2.Controls.Add(_pnlTuyChonForm);
        _splitTuyChon.Panel2MinSize = 390;
        _splitTuyChon.Size = new Size(1294, 865);
        _splitTuyChon.SplitterDistance = 830;
        _splitTuyChon.SplitterWidth = 11;
        _splitTuyChon.TabIndex = 1;
        // 
        // _pnlTuyChonGrid
        // 
        _pnlTuyChonGrid.BackColor = Color.White;
        _pnlTuyChonGrid.Controls.Add(_dgvTuyChon);
        _pnlTuyChonGrid.Controls.Add(_pnlTuyChonGridTitle);
        _pnlTuyChonGrid.Dock = DockStyle.Fill;
        _pnlTuyChonGrid.Location = new Point(0, 0);
        _pnlTuyChonGrid.Margin = new Padding(3, 4, 3, 4);
        _pnlTuyChonGrid.Name = "_pnlTuyChonGrid";
        _pnlTuyChonGrid.Size = new Size(830, 865);
        _pnlTuyChonGrid.TabIndex = 0;
        // 
        // _dgvTuyChon
        // 
        _dgvTuyChon.ColumnHeadersHeight = 29;
        _dgvTuyChon.Dock = DockStyle.Fill;
        _dgvTuyChon.Location = new Point(0, 59);
        _dgvTuyChon.Margin = new Padding(3, 4, 3, 4);
        _dgvTuyChon.Name = "_dgvTuyChon";
        _dgvTuyChon.RowHeadersWidth = 51;
        _dgvTuyChon.Size = new Size(830, 806);
        _dgvTuyChon.TabIndex = 0;
        // 
        // _pnlTuyChonGridTitle
        // 
        _pnlTuyChonGridTitle.BackColor = Color.White;
        _pnlTuyChonGridTitle.Controls.Add(_lblTuyChonGridTitle);
        _pnlTuyChonGridTitle.Dock = DockStyle.Top;
        _pnlTuyChonGridTitle.Location = new Point(0, 0);
        _pnlTuyChonGridTitle.Margin = new Padding(3, 4, 3, 4);
        _pnlTuyChonGridTitle.Name = "_pnlTuyChonGridTitle";
        _pnlTuyChonGridTitle.Size = new Size(830, 59);
        _pnlTuyChonGridTitle.TabIndex = 1;
        // 
        // _lblTuyChonGridTitle
        // 
        _lblTuyChonGridTitle.AutoSize = true;
        _lblTuyChonGridTitle.BackColor = Color.Transparent;
        _lblTuyChonGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTuyChonGridTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTuyChonGridTitle.Location = new Point(16, 16);
        _lblTuyChonGridTitle.Name = "_lblTuyChonGridTitle";
        _lblTuyChonGridTitle.Size = new Size(224, 25);
        _lblTuyChonGridTitle.TabIndex = 0;
        _lblTuyChonGridTitle.Text = "Tùy chọn ghi chú nhanh";
        // 
        // _pnlTuyChonForm
        // 
        _pnlTuyChonForm.BackColor = Color.White;
        _pnlTuyChonForm.Controls.Add(_lblTuyChonFormTitle);
        _pnlTuyChonForm.Controls.Add(_lblDangChonTuyChon);
        _pnlTuyChonForm.Controls.Add(_lblNoiDungTuyChon);
        _pnlTuyChonForm.Controls.Add(_txtTuyChon);
        _pnlTuyChonForm.Controls.Add(_lblThuTu);
        _pnlTuyChonForm.Controls.Add(_numThuTu);
        _pnlTuyChonForm.Controls.Add(_chkDangDung);
        _pnlTuyChonForm.Controls.Add(_btnLuuTuyChon);
        _pnlTuyChonForm.Controls.Add(_lblGhiChuTuyChon);
        _pnlTuyChonForm.Dock = DockStyle.Fill;
        _pnlTuyChonForm.Location = new Point(0, 0);
        _pnlTuyChonForm.Margin = new Padding(3, 4, 3, 4);
        _pnlTuyChonForm.Name = "_pnlTuyChonForm";
        _pnlTuyChonForm.Padding = new Padding(18, 21, 18, 21);
        _pnlTuyChonForm.Size = new Size(453, 865);
        _pnlTuyChonForm.TabIndex = 0;
        // 
        // _lblTuyChonFormTitle
        // 
        _lblTuyChonFormTitle.AutoSize = true;
        _lblTuyChonFormTitle.BackColor = Color.Transparent;
        _lblTuyChonFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTuyChonFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTuyChonFormTitle.Location = new Point(18, 16);
        _lblTuyChonFormTitle.Name = "_lblTuyChonFormTitle";
        _lblTuyChonFormTitle.Size = new Size(182, 25);
        _lblTuyChonFormTitle.TabIndex = 0;
        _lblTuyChonFormTitle.Text = "Thông tin tùy chọn";
        // 
        // _lblDangChonTuyChon
        // 
        _lblDangChonTuyChon.AutoSize = true;
        _lblDangChonTuyChon.BackColor = Color.Transparent;
        _lblDangChonTuyChon.Font = new Font("Segoe UI", 8.5F);
        _lblDangChonTuyChon.ForeColor = Color.FromArgb(100, 116, 139);
        _lblDangChonTuyChon.Location = new Point(18, 51);
        _lblDangChonTuyChon.Name = "_lblDangChonTuyChon";
        _lblDangChonTuyChon.Size = new Size(98, 20);
        _lblDangChonTuyChon.TabIndex = 1;
        _lblDangChonTuyChon.Text = "Tùy chọn mới";
        // 
        // _lblNoiDungTuyChon
        // 
        _lblNoiDungTuyChon.AutoSize = true;
        _lblNoiDungTuyChon.BackColor = Color.Transparent;
        _lblNoiDungTuyChon.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblNoiDungTuyChon.ForeColor = Color.FromArgb(51, 65, 85);
        _lblNoiDungTuyChon.Location = new Point(18, 93);
        _lblNoiDungTuyChon.Name = "_lblNoiDungTuyChon";
        _lblNoiDungTuyChon.Size = new Size(129, 20);
        _lblNoiDungTuyChon.TabIndex = 2;
        _lblNoiDungTuyChon.Text = "Nội dung ghi chú";
        // 
        // _txtTuyChon
        // 
        _txtTuyChon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtTuyChon.BackColor = Color.White;
        _txtTuyChon.BorderStyle = BorderStyle.FixedSingle;
        _txtTuyChon.Font = new Font("Segoe UI", 10F);
        _txtTuyChon.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTuyChon.Location = new Point(18, 120);
        _txtTuyChon.Margin = new Padding(3, 4, 3, 4);
        _txtTuyChon.Name = "_txtTuyChon";
        _txtTuyChon.Size = new Size(411, 30);
        _txtTuyChon.TabIndex = 3;
        // 
        // _lblThuTu
        // 
        _lblThuTu.AutoSize = true;
        _lblThuTu.BackColor = Color.Transparent;
        _lblThuTu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblThuTu.ForeColor = Color.FromArgb(51, 65, 85);
        _lblThuTu.Location = new Point(18, 173);
        _lblThuTu.Name = "_lblThuTu";
        _lblThuTu.Size = new Size(114, 20);
        _lblThuTu.TabIndex = 4;
        _lblThuTu.Text = "Thứ tự hiển thị";
        // 
        // _numThuTu
        // 
        _numThuTu.Font = new Font("Segoe UI", 9.5F);
        _numThuTu.Location = new Point(18, 200);
        _numThuTu.Margin = new Padding(3, 4, 3, 4);
        _numThuTu.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
        _numThuTu.Name = "_numThuTu";
        _numThuTu.Size = new Size(137, 29);
        _numThuTu.TabIndex = 5;
        // 
        // _chkDangDung
        // 
        _chkDangDung.AutoSize = true;
        _chkDangDung.Font = new Font("Segoe UI", 9.5F);
        _chkDangDung.Location = new Point(18, 256);
        _chkDangDung.Margin = new Padding(3, 4, 3, 4);
        _chkDangDung.Name = "_chkDangDung";
        _chkDangDung.Size = new Size(129, 25);
        _chkDangDung.TabIndex = 6;
        _chkDangDung.Text = "Đang sử dụng";
        // 
        // _btnLuuTuyChon
        // 
        _btnLuuTuyChon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _btnLuuTuyChon.BackColor = Color.FromArgb(249, 115, 22);
        _btnLuuTuyChon.Cursor = Cursors.Hand;
        _btnLuuTuyChon.FlatAppearance.BorderSize = 0;
        _btnLuuTuyChon.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnLuuTuyChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnLuuTuyChon.FlatStyle = FlatStyle.Flat;
        _btnLuuTuyChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLuuTuyChon.ForeColor = Color.White;
        _btnLuuTuyChon.Location = new Point(18, 304);
        _btnLuuTuyChon.Margin = new Padding(3, 4, 3, 4);
        _btnLuuTuyChon.Name = "_btnLuuTuyChon";
        _btnLuuTuyChon.Size = new Size(411, 56);
        _btnLuuTuyChon.TabIndex = 7;
        _btnLuuTuyChon.Text = "Lưu tùy chọn";
        _btnLuuTuyChon.UseVisualStyleBackColor = false;
        // 
        // _lblGhiChuTuyChon
        // 
        _lblGhiChuTuyChon.AutoSize = true;
        _lblGhiChuTuyChon.BackColor = Color.Transparent;
        _lblGhiChuTuyChon.Font = new Font("Segoe UI", 8.5F);
        _lblGhiChuTuyChon.ForeColor = Color.FromArgb(100, 116, 139);
        _lblGhiChuTuyChon.Location = new Point(18, 379);
        _lblGhiChuTuyChon.MaximumSize = new Size(411, 120);
        _lblGhiChuTuyChon.Name = "_lblGhiChuTuyChon";
        _lblGhiChuTuyChon.Size = new Size(405, 60);
        _lblGhiChuTuyChon.TabIndex = 8;
        _lblGhiChuTuyChon.Text = "Các tùy chọn này hiện trong ô \"Ghi chú nhanh\" khi gọi món. Nhân viên vẫn có thể nhập ghi chú bằng tay cho các trường hợp khác.";
        // 
        // _pnlTuyChonToolbar
        // 
        _pnlTuyChonToolbar.Controls.Add(_btnThemTuyChon);
        _pnlTuyChonToolbar.Controls.Add(_btnXoaTuyChon);
        _pnlTuyChonToolbar.Controls.Add(_btnNapTuyChon);
        _pnlTuyChonToolbar.Dock = DockStyle.Top;
        _pnlTuyChonToolbar.Location = new Point(14, 16);
        _pnlTuyChonToolbar.Margin = new Padding(3, 4, 3, 4);
        _pnlTuyChonToolbar.Name = "_pnlTuyChonToolbar";
        _pnlTuyChonToolbar.Size = new Size(1294, 61);
        _pnlTuyChonToolbar.TabIndex = 2;
        // 
        // _btnThemTuyChon
        // 
        _btnThemTuyChon.BackColor = Color.FromArgb(249, 115, 22);
        _btnThemTuyChon.Cursor = Cursors.Hand;
        _btnThemTuyChon.FlatAppearance.BorderSize = 0;
        _btnThemTuyChon.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnThemTuyChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnThemTuyChon.FlatStyle = FlatStyle.Flat;
        _btnThemTuyChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnThemTuyChon.ForeColor = Color.White;
        _btnThemTuyChon.Location = new Point(0, 0);
        _btnThemTuyChon.Margin = new Padding(3, 4, 3, 4);
        _btnThemTuyChon.Name = "_btnThemTuyChon";
        _btnThemTuyChon.Size = new Size(183, 51);
        _btnThemTuyChon.TabIndex = 0;
        _btnThemTuyChon.Text = "+ Thêm tùy chọn";
        _btnThemTuyChon.UseVisualStyleBackColor = false;
        // 
        // _btnXoaTuyChon
        // 
        _btnXoaTuyChon.BackColor = Color.White;
        _btnXoaTuyChon.Cursor = Cursors.Hand;
        _btnXoaTuyChon.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        _btnXoaTuyChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
        _btnXoaTuyChon.FlatStyle = FlatStyle.Flat;
        _btnXoaTuyChon.Font = new Font("Segoe UI", 9.5F);
        _btnXoaTuyChon.ForeColor = Color.FromArgb(239, 68, 68);
        _btnXoaTuyChon.Location = new Point(194, 0);
        _btnXoaTuyChon.Margin = new Padding(3, 4, 3, 4);
        _btnXoaTuyChon.Name = "_btnXoaTuyChon";
        _btnXoaTuyChon.Size = new Size(103, 51);
        _btnXoaTuyChon.TabIndex = 1;
        _btnXoaTuyChon.Text = "Xóa";
        _btnXoaTuyChon.UseVisualStyleBackColor = false;
        // 
        // _btnNapTuyChon
        // 
        _btnNapTuyChon.BackColor = Color.White;
        _btnNapTuyChon.Cursor = Cursors.Hand;
        _btnNapTuyChon.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnNapTuyChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnNapTuyChon.FlatStyle = FlatStyle.Flat;
        _btnNapTuyChon.Font = new Font("Segoe UI", 9.5F);
        _btnNapTuyChon.ForeColor = Color.FromArgb(30, 41, 59);
        _btnNapTuyChon.Location = new Point(309, 0);
        _btnNapTuyChon.Margin = new Padding(3, 4, 3, 4);
        _btnNapTuyChon.Name = "_btnNapTuyChon";
        _btnNapTuyChon.Size = new Size(114, 51);
        _btnNapTuyChon.TabIndex = 2;
        _btnNapTuyChon.Text = "Tải lại";
        _btnNapTuyChon.UseVisualStyleBackColor = false;
        // 
        // UCQuanTri
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        Controls.Add(_tabs);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        Name = "UCQuanTri";
        Padding = new Padding(23, 27, 23, 27);
        Size = new Size(1426, 549);
        _tabs.ResumeLayout(false);
        _tabKm.ResumeLayout(false);
        _splitKm.Panel1.ResumeLayout(false);
        _splitKm.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_splitKm).EndInit();
        _splitKm.ResumeLayout(false);
        _pnlKmGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvKhuyenMai).EndInit();
        _pnlKmGridTitle.ResumeLayout(false);
        _pnlKmGridTitle.PerformLayout();
        _pnlKmForm.ResumeLayout(false);
        _pnlKmForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numSoNguoiToiThieu).EndInit();
        _pnlKmToolbar.ResumeLayout(false);
        _tabCombo.ResumeLayout(false);
        _splitCombo.Panel1.ResumeLayout(false);
        _splitCombo.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_splitCombo).EndInit();
        _splitCombo.ResumeLayout(false);
        _pnlComboGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvCombo).EndInit();
        _pnlComboGridTitle.ResumeLayout(false);
        _pnlComboGridTitle.PerformLayout();
        _pnlComboForm.ResumeLayout(false);
        _pnlComboForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numSoNguoiCombo).EndInit();
        _pnlComboToolbar.ResumeLayout(false);
        _tabThanhToan.ResumeLayout(false);
        _pnlThanhToan.ResumeLayout(false);
        _pnlThanhToan.PerformLayout();
        _pnlQr.ResumeLayout(false);
        _pnlQr.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_picQr).EndInit();
        _tabGhiChu.ResumeLayout(false);
        _splitTuyChon.Panel1.ResumeLayout(false);
        _splitTuyChon.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_splitTuyChon).EndInit();
        _splitTuyChon.ResumeLayout(false);
        _pnlTuyChonGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvTuyChon).EndInit();
        _pnlTuyChonGridTitle.ResumeLayout(false);
        _pnlTuyChonGridTitle.PerformLayout();
        _pnlTuyChonForm.ResumeLayout(false);
        _pnlTuyChonForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numThuTu).EndInit();
        _pnlTuyChonToolbar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
