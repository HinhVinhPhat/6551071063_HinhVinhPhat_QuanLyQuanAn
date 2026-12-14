using System.Globalization;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình quản trị dành cho quản lý: khuyến mãi và tài khoản nhận chuyển khoản.
/// </summary>
public class UCQuanTri : UserControl
{
    private readonly DataService _data = new();

    private readonly DataGridView _dgvKhuyenMai = new();
    private readonly TextBox _txtTenKm = Theme.Input();
    private readonly TextBox _txtMoTaKm = Theme.Input();
    private readonly ComboBox _cboLoaiApDung = new();
    private readonly ComboBox _cboLoaiGiam = new();
    private readonly TextBox _txtGiaTriKm = Theme.Input();
    private readonly DateTimePicker _dtpBatDau = new();
    private readonly DateTimePicker _dtpKetThuc = new();
    private readonly NumericUpDown _numSoNguoiToiThieu = new();
    private readonly CheckBox _chkHoatDong = new();
    private readonly Label _lblDangChonKm = Theme.Label("Khuyến mãi mới", 8.5f, Theme.Muted);
    private readonly Label _lblGiaTri = Theme.Label("Giá trị giảm", 8.5f, Theme.Navy3, FontStyle.Bold);
    private readonly Label _lblTietKiem = Theme.Label("", 8.5f, Theme.Muted);
    private readonly Label _lblMonApDung = Theme.Label("Món áp dụng / thành phần combo",
        8.5f, Theme.Navy3, FontStyle.Bold);
    private readonly Button _btnChonMon = Theme.Secondary("Chọn món áp dụng", 36);
    private readonly Label _lblMonDaChon = Theme.Label("", 8.5f, Theme.Muted);

    private List<MonAn> _dsMonAn = new();
    private List<(int MonAnId, int SoLuong)> _dsMonChon = new();

    // ----- Tab Combo -----
    private readonly DataGridView _dgvCombo = new();
    private readonly TextBox _txtTenCombo = Theme.Input();
    private readonly TextBox _txtMoTaCombo = Theme.Input();
    private readonly TextBox _txtGiaCombo = Theme.Input();
    private readonly NumericUpDown _numSoNguoiCombo = new();
    private readonly DateTimePicker _dtpComboTu = new();
    private readonly DateTimePicker _dtpComboDen = new();
    private readonly CheckBox _chkComboHoatDong = new();
    private readonly Button _btnThanhPhanCombo = Theme.Secondary("Chọn thành phần combo", 36);
    private readonly Label _lblThanhPhanCombo = Theme.Label("", 8.5f, Theme.Muted);
    private readonly Label _lblComboTomTat = Theme.Label("", 8.5f, Theme.Muted);
    private readonly Label _lblDangChonCombo = Theme.Label("Combo mới", 8.5f, Theme.Muted);
    private List<(int MonAnId, int SoLuong)> _dsThanhPhanCombo = new();

    private readonly DataGridView _dgvTuyChon = new();
    private readonly TextBox _txtTuyChon = Theme.Input();
    private readonly NumericUpDown _numThuTu = new();
    private readonly CheckBox _chkDangDung = new();
    private readonly Label _lblDangChonTuyChon = Theme.Label("Tùy chọn mới", 8.5f, Theme.Muted);

    private readonly TextBox _txtTenNganHang = Theme.Input();
    private readonly TextBox _txtMaNganHang = Theme.Input();
    private readonly TextBox _txtSoTaiKhoan = Theme.Input();
    private readonly TextBox _txtChuTaiKhoan = Theme.Input();
    private readonly PictureBox _picQr = new();
    private readonly Label _lblQrTrangThai = Theme.Label("", 8.5f, Theme.Muted);

    private int _dangChonKmId;
    private int _dangChonComboId;
    private int _dangChonTuyChonId;

    public UCQuanTri()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(20);
        Font = Theme.F(9f);

        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = Theme.F(10f),
            Padding = new Point(16, 6)
        };

        var tabKm = new TabPage("Khuyến mãi") { BackColor = Theme.Background, Padding = new Padding(12) };
        var tabCombo = new TabPage("Combo") { BackColor = Theme.Background, Padding = new Padding(12) };
        var tabTt = new TabPage("Tài khoản nhận chuyển khoản") { BackColor = Theme.Background, Padding = new Padding(12) };
        var tabGhiChu = new TabPage("Tùy chọn ghi chú") { BackColor = Theme.Background, Padding = new Padding(12) };

        DungTabKhuyenMai(tabKm);
        DungTabCombo(tabCombo);
        DungTabThanhToan(tabTt);
        DungTabGhiChu(tabGhiChu);

        tabs.TabPages.Add(tabKm);
        tabs.TabPages.Add(tabCombo);
        tabs.TabPages.Add(tabTt);
        tabs.TabPages.Add(tabGhiChu);

        Controls.Add(tabs);

        NapDuLieu();
    }

    // ------------------------------------------------------------------
    // TAB KHUYẾN MÃI
    // ------------------------------------------------------------------

    private void DungTabKhuyenMai(TabPage tab)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 46 };

        var btnThem = Theme.Primary("+ Thêm khuyến mãi", 38);
        btnThem.Location = new Point(0, 0);
        btnThem.Size = new Size(175, 38);
        btnThem.Click += (_, _) => LamMoiFormKm();

        var btnXoa = Theme.Danger("Xóa", 38);
        btnXoa.Location = new Point(185, 0);
        btnXoa.Size = new Size(90, 38);
        btnXoa.Click += BtnXoaKm_Click;

        var btnBatTat = Theme.Secondary("Bật / tắt", 38);
        btnBatTat.Location = new Point(285, 0);
        btnBatTat.Size = new Size(110, 38);
        btnBatTat.Click += BtnBatTatKm_Click;

        var btnNap = Theme.Secondary("Tải lại", 38);
        btnNap.Location = new Point(405, 0);
        btnNap.Size = new Size(100, 38);
        btnNap.Click += (_, _) => NapDuLieu();

        toolbar.Controls.AddRange(new Control[] { btnThem, btnXoa, btnBatTat, btnNap });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(1100, 640),
            SplitterDistance = 700,
            SplitterWidth = 10,
            BackColor = Theme.Background,
            Panel1MinSize = 500,
            Panel2MinSize = 390,
            FixedPanel = FixedPanel.Panel2
        };

        var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var pnlGridTitle = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
        var lblTitle = Theme.Label("Danh sách khuyến mãi", 11f, Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(14, 12);
        pnlGridTitle.Controls.Add(lblTitle);

        _dgvKhuyenMai.Dock = DockStyle.Fill;
        _dgvKhuyenMai.AllowUserToAddRows = false;
        _dgvKhuyenMai.AllowUserToDeleteRows = false;
        _dgvKhuyenMai.AllowUserToResizeRows = false;
        _dgvKhuyenMai.ReadOnly = true;
        _dgvKhuyenMai.MultiSelect = false;
        _dgvKhuyenMai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvKhuyenMai.RowHeadersVisible = false;
        _dgvKhuyenMai.BackgroundColor = Color.White;
        _dgvKhuyenMai.BorderStyle = BorderStyle.None;
        _dgvKhuyenMai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgvKhuyenMai.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgvKhuyenMai.EnableHeadersVisualStyles = false;
        _dgvKhuyenMai.GridColor = Theme.Line;
        _dgvKhuyenMai.ColumnHeadersHeight = 36;
        _dgvKhuyenMai.RowTemplate.Height = 34;
        _dgvKhuyenMai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvKhuyenMai.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = Theme.F(8.5f, FontStyle.Bold)
        };
        _dgvKhuyenMai.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = Theme.F(9f),
            ForeColor = Theme.TextColor,
            SelectionBackColor = Theme.OrangeSoft,
            SelectionForeColor = Theme.TextColor,
            Padding = new Padding(4, 0, 4, 0)
        };

        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmTen", HeaderText = "Tên khuyến mãi", FillWeight = 23 });
        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmApDung", HeaderText = "Áp dụng", FillWeight = 13 });
        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmGiaTri", HeaderText = "Giá trị", FillWeight = 12 });
        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmSoNguoi", HeaderText = "Số người", FillWeight = 12 });
        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmTu", HeaderText = "Từ ngày", FillWeight = 13 });
        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmDen", HeaderText = "Đến ngày", FillWeight = 13 });
        _dgvKhuyenMai.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKmTrangThai", HeaderText = "Trạng thái", FillWeight = 14 });

        _dgvKhuyenMai.Padding = new Padding(0);
        _dgvKhuyenMai.SelectionChanged += DgvKhuyenMai_SelectionChanged;
        _dgvKhuyenMai.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;

            var o = _dgvKhuyenMai.Rows[e.RowIndex].Cells[e.ColumnIndex];
            o.ToolTipText = o.Value?.ToString() ?? "";
        };

        pnlGrid.Controls.Add(_dgvKhuyenMai);
        pnlGrid.Controls.Add(pnlGridTitle);

        var pnlForm = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            AutoScroll = true
        };

        var lblFormTitle = Theme.Label("Thông tin khuyến mãi", 11f, Theme.TextColor, FontStyle.Bold);
        lblFormTitle.Location = new Point(16, 12);

        _lblDangChonKm.Location = new Point(16, 38);

        var lblTen = Theme.Label("Tên khuyến mãi", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblTen.Location = new Point(16, 64);
        _txtTenKm.Location = new Point(16, 82);
        _txtTenKm.Size = new Size(360, 28);
        _txtTenKm.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        var lblMoTa = Theme.Label("Mô tả", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblMoTa.Location = new Point(16, 118);
        _txtMoTaKm.Location = new Point(16, 136);
        _txtMoTaKm.Size = new Size(360, 28);
        _txtMoTaKm.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        var lblLoaiApDung = Theme.Label("Loại áp dụng", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblLoaiApDung.Location = new Point(16, 172);
        _cboLoaiApDung.Location = new Point(16, 190);
        _cboLoaiApDung.Size = new Size(170, 30);
        _cboLoaiApDung.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoaiApDung.Font = Theme.F(9.5f);
        _cboLoaiApDung.Items.AddRange(new object[] { "Toàn hóa đơn", "Theo món", "Theo combo" });
        _cboLoaiApDung.SelectedIndexChanged += (_, _) => CapNhatTheoLoaiApDung();

        var lblLoai = Theme.Label("Loại giảm", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblLoai.Location = new Point(206, 172);
        _cboLoaiGiam.Location = new Point(206, 190);
        _cboLoaiGiam.Size = new Size(170, 30);
        _cboLoaiGiam.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoaiGiam.Font = Theme.F(9.5f);
        _cboLoaiGiam.Items.AddRange(new object[] { "Giảm theo %", "Giảm số tiền" });

        _lblGiaTri.Location = new Point(16, 228);
        _txtGiaTriKm.Location = new Point(16, 246);
        _txtGiaTriKm.Size = new Size(170, 28);
        _txtGiaTriKm.TextAlign = HorizontalAlignment.Right;
        _txtGiaTriKm.TextChanged += (_, _) => CapNhatTietKiemCombo();

        _lblTietKiem.Location = new Point(196, 248);
        _lblTietKiem.MaximumSize = new Size(180, 44);

        var lblTu = Theme.Label("Từ ngày", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblTu.Location = new Point(16, 284);
        _dtpBatDau.Location = new Point(16, 302);
        _dtpBatDau.Size = new Size(170, 28);
        _dtpBatDau.Format = DateTimePickerFormat.Custom;
        _dtpBatDau.CustomFormat = "dd/MM/yyyy";

        var lblDen = Theme.Label("Đến ngày", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblDen.Location = new Point(206, 284);
        _dtpKetThuc.Location = new Point(206, 302);
        _dtpKetThuc.Size = new Size(170, 28);
        _dtpKetThuc.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _dtpKetThuc.Format = DateTimePickerFormat.Custom;
        _dtpKetThuc.CustomFormat = "dd/MM/yyyy";

        var lblSoNguoi = Theme.Label("Số người tối thiểu (0 = không giới hạn)",
            8.5f, Theme.Navy3, FontStyle.Bold);
        lblSoNguoi.Location = new Point(16, 340);

        _numSoNguoiToiThieu.Location = new Point(16, 358);
        _numSoNguoiToiThieu.Size = new Size(120, 28);
        _numSoNguoiToiThieu.Minimum = 0;
        _numSoNguoiToiThieu.Maximum = 99;
        _numSoNguoiToiThieu.Font = Theme.F(9.5f);

        _chkHoatDong.Text = "Đang hoạt động";
        _chkHoatDong.Location = new Point(206, 360);
        _chkHoatDong.AutoSize = true;
        _chkHoatDong.Font = Theme.F(9.5f);

        var lblMonApDung = _lblMonApDung;
        lblMonApDung.Location = new Point(16, 398);

        _btnChonMon.Location = new Point(16, 416);
        _btnChonMon.Size = new Size(210, 34);
        _btnChonMon.Click += BtnChonMon_Click;

        _lblMonDaChon.Location = new Point(16, 456);
        _lblMonDaChon.MaximumSize = new Size(360, 36);

        var btnLuu = Theme.Primary("Lưu khuyến mãi", 42);
        btnLuu.Location = new Point(16, 500);
        btnLuu.Size = new Size(360, 42);
        btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnLuu.Click += BtnLuuKm_Click;

        var lblNote = Theme.Label(
            "Khuyến mãi toàn hóa đơn hiện trong hộp thoại thanh toán. " +
            "Khuyến mãi theo món hiện badge trên thẻ món khi gọi món. " +
            "Combo hiện thành mục riêng ở màn hình gọi món. " +
            "Khuyến mãi đã dùng trong hóa đơn không thể xóa, chỉ có thể tắt.",
            8.5f, Theme.Muted);
        lblNote.Location = new Point(16, 552);
        lblNote.MaximumSize = new Size(360, 100);

        pnlForm.Controls.AddRange(new Control[]
        {
            lblFormTitle, _lblDangChonKm, lblTen, _txtTenKm, lblMoTa, _txtMoTaKm,
            lblLoaiApDung, _cboLoaiApDung, lblLoai, _cboLoaiGiam,
            _lblGiaTri, _txtGiaTriKm, lblTu, _dtpBatDau,
            lblDen, _dtpKetThuc, lblSoNguoi, _numSoNguoiToiThieu,
            _chkHoatDong, lblMonApDung, _btnChonMon, _lblMonDaChon,
            _lblTietKiem, btnLuu, lblNote
        });

        split.Panel1.Controls.Add(pnlGrid);
        split.Panel2.Controls.Add(pnlForm);

        tab.Controls.Add(split);
        tab.Controls.Add(toolbar);
    }

    private void LamMoiFormKm()
    {
        _dangChonKmId = 0;
        _lblDangChonKm.Text = "Khuyến mãi mới";
        _txtTenKm.Clear();
        _txtMoTaKm.Clear();
        _cboLoaiApDung.SelectedIndex = 0;
        _cboLoaiGiam.SelectedIndex = 0;
        _txtGiaTriKm.Clear();
        _dtpBatDau.Value = DateTime.Today;
        _dtpKetThuc.Value = DateTime.Today.AddDays(30);
        _chkHoatDong.Checked = true;
        _numSoNguoiToiThieu.Value = 0;
        _dsMonChon = new List<(int MonAnId, int SoLuong)>();
        CapNhatTheoLoaiApDung();
        _dgvKhuyenMai.ClearSelection();
        _txtTenKm.Focus();
    }

    private void CapNhatTheoLoaiApDung()
    {
        var laCombo = _cboLoaiApDung.SelectedIndex == 2;
        var laHoaDon = _cboLoaiApDung.SelectedIndex == 0;

        _lblGiaTri.Text = laCombo ? "Giá combo" : "Giá trị giảm";
        _cboLoaiGiam.Enabled = !laCombo;
        _lblMonApDung.Visible = !laHoaDon;
        _btnChonMon.Visible = !laHoaDon;
        _btnChonMon.Text = laCombo ? "Chọn thành phần combo" : "Chọn món áp dụng";
        _lblMonDaChon.Visible = !laHoaDon;

        if (laHoaDon) _dsMonChon = new List<(int MonAnId, int SoLuong)>();

        CapNhatLblMonDaChon();
        CapNhatTietKiemCombo();
    }

    private void CapNhatLblMonDaChon()
    {
        if (_cboLoaiApDung.SelectedIndex == 0)
        {
            _lblMonDaChon.Text = "";
            return;
        }

        if (_dsMonChon.Count == 0)
        {
            _lblMonDaChon.Text = "Chưa chọn món nào.";
            return;
        }

        var ten = string.Join(", ", _dsMonChon.Select(m =>
        {
            var mon = _dsMonAn.FirstOrDefault(x => x.Id == m.MonAnId);
            return $"{mon?.Ten ?? "?"} x{m.SoLuong}";
        }));

        if (ten.Length > 40) ten = ten.Substring(0, 37) + "...";

        _lblMonDaChon.Text = $"Đã chọn {_dsMonChon.Count} món · tổng {TongGiaMonDaChon():N0}đ\n{ten}";
    }

    private decimal TongGiaMonDaChon()
    {
        var gia = _dsMonAn.ToDictionary(m => m.Id, m => m.DonGia);

        return _dsMonChon.Sum(m =>
            gia.TryGetValue(m.MonAnId, out var g) ? g * m.SoLuong : 0m);
    }

    private void CapNhatTietKiemCombo()
    {
        if (_cboLoaiApDung.SelectedIndex != 2)
        {
            _lblTietKiem.Text = "";
            return;
        }

        var tong = TongGiaMonDaChon();
        if (tong <= 0)
        {
            _lblTietKiem.Text = "";
            return;
        }

        var giaCombo = decimal.TryParse(
            _txtGiaTriKm.Text.Replace(",", ".").Trim(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out var g) ? g : 0m;

        _lblTietKiem.Text =
            $"Tổng món {tong:N0}đ\nTiết kiệm {Math.Max(0, tong - giaCombo):N0}đ";
    }

    private void BtnChonMon_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        var laCombo = _cboLoaiApDung.SelectedIndex == 2;

        using var form = new FormChonMonKhuyenMai(
            laCombo ? "Thành phần combo" : "Món áp dụng khuyến mãi",
            laCombo, _dsMonAn, _dsMonChon);

        if (form.ShowDialog(this) != DialogResult.OK) return;

        _dsMonChon = form.MonDaChon;
        CapNhatLblMonDaChon();
        CapNhatTietKiemCombo();
    }

    private void DgvKhuyenMai_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvKhuyenMai.CurrentRow == null || _dgvKhuyenMai.CurrentRow.IsNewRow) return;

        var row = _dgvKhuyenMai.CurrentRow;
        var km = row.Tag as KhuyenMai;
        _dangChonKmId = km?.Id ?? 0;
        _lblDangChonKm.Text = "Đang chọn #" + _dangChonKmId;

        _txtTenKm.Text = row.Cells["colKmTen"].Value?.ToString();
        _txtMoTaKm.Text = km?.MoTa ?? "";

        _cboLoaiApDung.SelectedIndex = km?.LoaiApDung switch
        {
            "MonAn" => 1,
            "Combo" => 2,
            _ => 0
        };

        var laPhanTram = km?.LoaiGiam != "SoTien";
        _cboLoaiGiam.SelectedIndex = laPhanTram ? 0 : 1;

        var giaTri = km?.GiaTri ?? 0m;
        _txtGiaTriKm.Text = giaTri.ToString("0.##", CultureInfo.CurrentCulture);
        _dtpBatDau.Value = km?.NgayBatDau ?? DateTime.Today;
        _dtpKetThuc.Value = km?.NgayKetThuc ?? DateTime.Today;
        _chkHoatDong.Checked = km?.DangHoatDong ?? true;
        _numSoNguoiToiThieu.Value = Math.Clamp(km?.SoNguoiToiThieu ?? 0, 0, 99);

        _dsMonChon = new List<(int MonAnId, int SoLuong)>();

        if (_cboLoaiApDung.SelectedIndex > 0 && _dangChonKmId > 0)
        {
            try
            {
                _dsMonChon = _data.LayMonAnCuaKhuyenMai(_dangChonKmId)
                    .Select(c => (c.MonAnId, c.SoLuong))
                    .ToList();
            }
            catch
            {
                _dsMonChon = new List<(int MonAnId, int SoLuong)>();
            }
        }

        CapNhatLblMonDaChon();
        CapNhatTietKiemCombo();
    }

    private void BtnLuuKm_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        var giaTri = decimal.TryParse(
            _txtGiaTriKm.Text.Replace("%", "").Replace(",", ".").Trim(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out var g)
            ? g
            : 0m;

        var loaiApDung = _cboLoaiApDung.SelectedIndex switch
        {
            1 => "MonAn",
            2 => "Combo",
            _ => "HoaDon"
        };

        var km = new KhuyenMai
        {
            Id = _dangChonKmId,
            Ten = _txtTenKm.Text.Trim(),
            MoTa = _txtMoTaKm.Text.Trim(),
            LoaiGiam = _cboLoaiGiam.SelectedIndex == 1 ? "SoTien" : "PhanTram",
            GiaTri = giaTri,
            NgayBatDau = _dtpBatDau.Value.Date,
            NgayKetThuc = _dtpKetThuc.Value.Date,
            DangHoatDong = _chkHoatDong.Checked,
            SoNguoiToiThieu = (int)_numSoNguoiToiThieu.Value,
            LoaiApDung = loaiApDung
        };

        var monAns = _dsMonChon
            .Select(m => new KhuyenMaiMonAn { MonAnId = m.MonAnId, SoLuong = m.SoLuong })
            .ToList();

        var kq = _data.LuuKhuyenMai(km, monAns);
        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không lưu được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapDuLieu();
    }

    private void BtnXoaKm_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        if (_dangChonKmId <= 0)
        {
            MessageBox.Show("Vui lòng chọn khuyến mãi cần xóa.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Xóa khuyến mãi \"{_txtTenKm.Text}\"?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        var kq = _data.XoaKhuyenMai(_dangChonKmId);
        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không xóa được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapDuLieu();
    }

    private void BtnBatTatKm_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        if (_dangChonKmId <= 0)
        {
            MessageBox.Show("Vui lòng chọn khuyến mãi cần bật/tắt.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var kq = _data.DoiTrangThaiKhuyenMai(_dangChonKmId, !_chkHoatDong.Checked);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không đổi được trạng thái",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    // ------------------------------------------------------------------
    // TAB COMBO
    // ------------------------------------------------------------------

    private void DungTabCombo(TabPage tab)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 46 };

        var btnThem = Theme.Primary("+ Thêm combo", 38);
        btnThem.Location = new Point(0, 0);
        btnThem.Size = new Size(150, 38);
        btnThem.Click += (_, _) => LamMoiFormCombo();

        var btnXoa = Theme.Danger("Xóa", 38);
        btnXoa.Location = new Point(160, 0);
        btnXoa.Size = new Size(90, 38);
        btnXoa.Click += BtnXoaCombo_Click;

        var btnBatTat = Theme.Secondary("Bật / tắt", 38);
        btnBatTat.Location = new Point(260, 0);
        btnBatTat.Size = new Size(110, 38);
        btnBatTat.Click += BtnBatTatCombo_Click;

        var btnNap = Theme.Secondary("Tải lại", 38);
        btnNap.Location = new Point(380, 0);
        btnNap.Size = new Size(100, 38);
        btnNap.Click += (_, _) => NapCombo();

        toolbar.Controls.AddRange(new Control[] { btnThem, btnXoa, btnBatTat, btnNap });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(1100, 640),
            SplitterDistance = 700,
            SplitterWidth = 10,
            BackColor = Theme.Background,
            Panel1MinSize = 400,
            Panel2MinSize = 300
        };

        var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var pnlGridTitle = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
        var lblTitle = Theme.Label("Danh sách combo", 11f, Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(14, 12);
        pnlGridTitle.Controls.Add(lblTitle);

        DungLuoiCombo();

        pnlGrid.Controls.Add(_dgvCombo);
        pnlGrid.Controls.Add(pnlGridTitle);

        var pnlForm = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            AutoScroll = true
        };

        var lblFormTitle = Theme.Label("Thông tin combo", 11f, Theme.TextColor, FontStyle.Bold);
        lblFormTitle.Location = new Point(16, 12);

        _lblDangChonCombo.Location = new Point(16, 38);

        var lblTen = Theme.Label("Tên combo", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblTen.Location = new Point(16, 64);
        _txtTenCombo.Location = new Point(16, 82);
        _txtTenCombo.Size = new Size(360, 28);
        _txtTenCombo.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        var lblMoTa = Theme.Label("Mô tả", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblMoTa.Location = new Point(16, 118);
        _txtMoTaCombo.Location = new Point(16, 136);
        _txtMoTaCombo.Size = new Size(360, 28);
        _txtMoTaCombo.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        var lblGia = Theme.Label("Giá combo (VNĐ)", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblGia.Location = new Point(16, 172);
        _txtGiaCombo.Location = new Point(16, 190);
        _txtGiaCombo.Size = new Size(170, 28);
        _txtGiaCombo.TextAlign = HorizontalAlignment.Right;
        _txtGiaCombo.TextChanged += (_, _) => CapNhatTomTatCombo();

        var lblSoNguoi = Theme.Label("Số người tối thiểu", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblSoNguoi.Location = new Point(206, 172);
        _numSoNguoiCombo.Location = new Point(206, 190);
        _numSoNguoiCombo.Size = new Size(120, 28);
        _numSoNguoiCombo.Minimum = 0;
        _numSoNguoiCombo.Maximum = 99;
        _numSoNguoiCombo.Font = Theme.F(9.5f);

        var lblTu = Theme.Label("Từ ngày", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblTu.Location = new Point(16, 228);
        _dtpComboTu.Location = new Point(16, 246);
        _dtpComboTu.Size = new Size(170, 28);
        _dtpComboTu.Format = DateTimePickerFormat.Custom;
        _dtpComboTu.CustomFormat = "dd/MM/yyyy";

        var lblDen = Theme.Label("Đến ngày", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblDen.Location = new Point(206, 228);
        _dtpComboDen.Location = new Point(206, 246);
        _dtpComboDen.Size = new Size(170, 28);
        _dtpComboDen.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _dtpComboDen.Format = DateTimePickerFormat.Custom;
        _dtpComboDen.CustomFormat = "dd/MM/yyyy";

        _chkComboHoatDong.Text = "Đang bán";
        _chkComboHoatDong.Location = new Point(16, 286);
        _chkComboHoatDong.AutoSize = true;
        _chkComboHoatDong.Font = Theme.F(9.5f);

        var lblThanhPhan = Theme.Label("Thành phần combo", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblThanhPhan.Location = new Point(16, 324);

        _btnThanhPhanCombo.Location = new Point(16, 344);
        _btnThanhPhanCombo.Size = new Size(360, 34);
        _btnThanhPhanCombo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _btnThanhPhanCombo.Click += BtnChonThanhPhanCombo_Click;

        _lblThanhPhanCombo.Location = new Point(16, 386);
        _lblThanhPhanCombo.MaximumSize = new Size(360, 90);

        _lblComboTomTat.Location = new Point(16, 478);
        _lblComboTomTat.MaximumSize = new Size(360, 44);

        var btnLuu = Theme.Primary("Lưu combo", 42);
        btnLuu.Location = new Point(16, 530);
        btnLuu.Size = new Size(360, 42);
        btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnLuu.Click += BtnLuuCombo_Click;

        var lblNote = Theme.Label(
            "Combo đang bán sẽ hiện thành mục riêng ở màn hình gọi món. " +
            "Khi khách gọi combo, các món thành phần được thêm vào order để bếp chế biến, " +
            "giá combo được chia theo từng món. Combo đã dùng trong hóa đơn chỉ có thể tắt.",
            8.5f, Theme.Muted);
        lblNote.Location = new Point(16, 584);
        lblNote.MaximumSize = new Size(360, 100);

        pnlForm.Controls.AddRange(new Control[]
        {
            lblFormTitle, _lblDangChonCombo, lblTen, _txtTenCombo, lblMoTa, _txtMoTaCombo,
            lblGia, _txtGiaCombo, lblSoNguoi, _numSoNguoiCombo, lblTu, _dtpComboTu,
            lblDen, _dtpComboDen, _chkComboHoatDong, lblThanhPhan, _btnThanhPhanCombo,
            _lblThanhPhanCombo, _lblComboTomTat, btnLuu, lblNote
        });

        split.Panel1.Controls.Add(pnlGrid);
        split.Panel2.Controls.Add(pnlForm);

        tab.Controls.Add(split);
        tab.Controls.Add(toolbar);
    }

    private void DungLuoiCombo()
    {
        _dgvCombo.Dock = DockStyle.Fill;
        _dgvCombo.AllowUserToAddRows = false;
        _dgvCombo.AllowUserToDeleteRows = false;
        _dgvCombo.AllowUserToResizeRows = false;
        _dgvCombo.ReadOnly = true;
        _dgvCombo.MultiSelect = false;
        _dgvCombo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvCombo.RowHeadersVisible = false;
        _dgvCombo.BackgroundColor = Color.White;
        _dgvCombo.BorderStyle = BorderStyle.None;
        _dgvCombo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgvCombo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgvCombo.EnableHeadersVisualStyles = false;
        _dgvCombo.GridColor = Theme.Line;
        _dgvCombo.ColumnHeadersHeight = 36;
        _dgvCombo.RowTemplate.Height = 34;
        _dgvCombo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvCombo.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = Theme.F(8.5f, FontStyle.Bold)
        };
        _dgvCombo.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = Theme.F(9f),
            ForeColor = Theme.TextColor,
            SelectionBackColor = Theme.OrangeSoft,
            SelectionForeColor = Theme.TextColor,
            Padding = new Padding(4, 0, 4, 0)
        };

        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboMa", HeaderText = "Mã", FillWeight = 6 });
        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboTen", HeaderText = "Tên combo", FillWeight = 24 });
        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboThanhPhan", HeaderText = "Thành phần", FillWeight = 30 });
        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboGia", HeaderText = "Giá combo", FillWeight = 12 });
        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboGiaGoc", HeaderText = "Giá gốc", FillWeight = 11 });
        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboTietKiem", HeaderText = "Tiết kiệm", FillWeight = 11 });
        _dgvCombo.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComboTrangThai", HeaderText = "Trạng thái", FillWeight = 12 });

        _dgvCombo.SelectionChanged += DgvCombo_SelectionChanged;
    }

    private void NapCombo()
    {
        if (!DataService.CoKetNoi())
        {
            _dgvCombo.Rows.Clear();
            return;
        }

        try
        {
            var ds = _data.LayKhuyenMai()
                .Where(k => k.LoaiApDung == "Combo")
                .ToList();

            _dgvCombo.Rows.Clear();

            foreach (var combo in ds)
            {
                var thanhPhan = _data.LayMonAnCuaKhuyenMai(combo.Id);
                var tongGoc = thanhPhan.Sum(c => (c.MonAn?.DonGia ?? 0) * c.SoLuong);
                var tenTp = string.Join(", ",
                    thanhPhan.Select(c => $"{c.MonAn?.Ten ?? "?"} x{c.SoLuong}"));

                var trangThai = !combo.DangHoatDong
                    ? "Tạm tắt"
                    : DateTime.Now < combo.NgayBatDau
                        ? "Chưa bắt đầu"
                        : DateTime.Now > combo.NgayKetThuc
                            ? "Hết hạn"
                            : "Đang bán";

                var chiSo = _dgvCombo.Rows.Add(
                    combo.Id,
                    combo.Ten,
                    tenTp,
                    combo.GiaTri.ToString("N0") + "đ",
                    tongGoc.ToString("N0") + "đ",
                    Math.Max(0, tongGoc - combo.GiaTri).ToString("N0") + "đ",
                    trangThai);

                _dgvCombo.Rows[chiSo].Tag = combo;
            }

            LamMoiFormCombo();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được danh sách combo.\n" + ex.Message,
                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LamMoiFormCombo()
    {
        _dangChonComboId = 0;
        _lblDangChonCombo.Text = "Combo mới";
        _txtTenCombo.Clear();
        _txtMoTaCombo.Clear();
        _txtGiaCombo.Clear();
        _numSoNguoiCombo.Value = 0;
        _dtpComboTu.Value = DateTime.Today;
        _dtpComboDen.Value = DateTime.Today.AddDays(30);
        _chkComboHoatDong.Checked = true;
        _dsThanhPhanCombo = new List<(int MonAnId, int SoLuong)>();
        CapNhatTomTatCombo();
        _dgvCombo.ClearSelection();
        _txtTenCombo.Focus();
    }

    private void DgvCombo_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvCombo.CurrentRow == null || _dgvCombo.CurrentRow.IsNewRow) return;

        var row = _dgvCombo.CurrentRow;
        var combo = row.Tag as KhuyenMai;

        _dangChonComboId = Convert.ToInt32(row.Cells["colComboMa"].Value ?? 0);
        _lblDangChonCombo.Text = "Đang chọn #" + _dangChonComboId;

        _txtTenCombo.Text = row.Cells["colComboTen"].Value?.ToString();
        _txtMoTaCombo.Text = combo?.MoTa ?? "";
        _txtGiaCombo.Text = (combo?.GiaTri ?? 0).ToString("0.##", CultureInfo.CurrentCulture);
        _numSoNguoiCombo.Value = Math.Clamp(combo?.SoNguoiToiThieu ?? 0, 0, 99);
        _dtpComboTu.Value = combo?.NgayBatDau ?? DateTime.Today;
        _dtpComboDen.Value = combo?.NgayKetThuc ?? DateTime.Today;
        _chkComboHoatDong.Checked = combo?.DangHoatDong ?? true;

        _dsThanhPhanCombo = _dangChonComboId > 0
            ? _data.LayMonAnCuaKhuyenMai(_dangChonComboId)
                .Select(c => (c.MonAnId, c.SoLuong))
                .ToList()
            : new List<(int MonAnId, int SoLuong)>();

        CapNhatTomTatCombo();
    }

    private void CapNhatTomTatCombo()
    {
        if (_dsThanhPhanCombo.Count == 0)
        {
            _lblThanhPhanCombo.Text = "Chưa chọn thành phần nào.";
            _lblComboTomTat.Text = "";
            return;
        }

        var gia = _dsMonAn.ToDictionary(m => m.Id, m => m.DonGia);
        var tongGoc = _dsThanhPhanCombo.Sum(m =>
            gia.TryGetValue(m.MonAnId, out var g) ? g * m.SoLuong : 0m);

        var ten = string.Join(", ", _dsThanhPhanCombo.Select(m =>
        {
            var mon = _dsMonAn.FirstOrDefault(x => x.Id == m.MonAnId);
            return $"{mon?.Ten ?? "?"} x{m.SoLuong}";
        }));

        _lblThanhPhanCombo.Text = $"{_dsThanhPhanCombo.Count} món: {ten}";

        var giaCombo = decimal.TryParse(_txtGiaCombo.Text.Replace(",", ".").Trim(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out var g2) ? g2 : 0m;

        _lblComboTomTat.Text = tongGoc > 0 && giaCombo > 0
            ? $"Giá gốc {tongGoc:N0}đ · Combo {giaCombo:N0}đ · Tiết kiệm {Math.Max(0, tongGoc - giaCombo):N0}đ"
            : $"Giá gốc các món: {tongGoc:N0}đ";
    }

    private void BtnChonThanhPhanCombo_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        using var form = new Forms.FormChonMonKhuyenMai(
            "Chọn thành phần combo", true, _dsMonAn, _dsThanhPhanCombo);

        if (form.ShowDialog(this) != DialogResult.OK) return;

        _dsThanhPhanCombo = form.MonDaChon;
        CapNhatTomTatCombo();
    }

    private void BtnLuuCombo_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        var gia = decimal.TryParse(
            _txtGiaCombo.Text.Replace(".", "").Replace(",", ".").Trim(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out var g) ? g : 0m;

        var combo = new KhuyenMai
        {
            Id = _dangChonComboId,
            Ten = _txtTenCombo.Text.Trim(),
            MoTa = _txtMoTaCombo.Text.Trim(),
            LoaiGiam = "SoTien",
            LoaiApDung = "Combo",
            GiaTri = gia,
            NgayBatDau = _dtpComboTu.Value.Date,
            NgayKetThuc = _dtpComboDen.Value.Date,
            DangHoatDong = _chkComboHoatDong.Checked,
            SoNguoiToiThieu = (int)_numSoNguoiCombo.Value
        };

        var thanhPhan = _dsThanhPhanCombo
            .Select(m => new KhuyenMaiMonAn { MonAnId = m.MonAnId, SoLuong = m.SoLuong })
            .ToList();

        var kq = _data.LuuKhuyenMai(combo, thanhPhan);

        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không lưu được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapCombo();
    }

    private void BtnXoaCombo_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        if (_dangChonComboId <= 0)
        {
            MessageBox.Show("Vui lòng chọn combo cần xóa.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Xóa combo \"{_txtTenCombo.Text}\"?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        var kq = _data.XoaKhuyenMai(_dangChonComboId);
        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không xóa được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapCombo();
    }

    private void BtnBatTatCombo_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        if (_dangChonComboId <= 0)
        {
            MessageBox.Show("Vui lòng chọn combo cần bật/tắt.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var kq = _data.DoiTrangThaiKhuyenMai(_dangChonComboId, !_chkComboHoatDong.Checked);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không đổi được trạng thái",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NapCombo();
    }

    // ------------------------------------------------------------------
    // TAB TÀI KHOẢN NHẬN CHUYỂN KHOẢN
    // ------------------------------------------------------------------

    private void DungTabThanhToan(TabPage tab)
    {
        var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };

        var lblTitle = Theme.Label("Tài khoản ngân hàng nhận chuyển khoản", 12f,
            Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(20, 18);

        var lblSub = Theme.Label(
            "Thông tin này dùng để tạo mã QR VietQR khi thu tiền bằng chuyển khoản. " +
            "Chỉ quản lý cài đặt.",
            8.5f, Theme.Muted);
        lblSub.Location = new Point(20, 48);
        lblSub.MaximumSize = new Size(560, 44);

        var lblNganHang = Theme.Label("Tên ngân hàng", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblNganHang.Location = new Point(20, 96);
        _txtTenNganHang.Location = new Point(20, 116);
        _txtTenNganHang.Size = new Size(360, 28);

        var lblMa = Theme.Label("Mã BIN ngân hàng", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblMa.Location = new Point(20, 154);
        _txtMaNganHang.Location = new Point(20, 174);
        _txtMaNganHang.Size = new Size(360, 28);

        var lblSoTk = Theme.Label("Số tài khoản", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblSoTk.Location = new Point(20, 212);
        _txtSoTaiKhoan.Location = new Point(20, 232);
        _txtSoTaiKhoan.Size = new Size(360, 28);

        var lblChuTk = Theme.Label("Chủ tài khoản", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblChuTk.Location = new Point(20, 270);
        _txtChuTaiKhoan.Location = new Point(20, 290);
        _txtChuTaiKhoan.Size = new Size(360, 28);

        var btnLuu = Theme.Primary("Lưu cấu hình", 42);
        btnLuu.Location = new Point(20, 338);
        btnLuu.Size = new Size(360, 42);
        btnLuu.Click += BtnLuuCauHinh_Click;

        var lblGoiY = Theme.Label(
            "Gợi ý mã BIN: Vietcombank 970436 · BIDV 970418 · Techcombank 970407 · " +
            "MB Bank 970422 · ACB 970416 · Sacombank 970403.",
            8.5f, Theme.Muted);
        lblGoiY.Location = new Point(20, 394);
        lblGoiY.MaximumSize = new Size(520, 60);

        var pnlQr = new Panel
        {
            BackColor = Color.FromArgb(248, 250, 252),
            Location = new Point(420, 96),
            Size = new Size(300, 340)
        };

        var lblQrTitle = Theme.Label("Xem trước mã QR", 9.5f, Theme.Navy3, FontStyle.Bold);
        lblQrTitle.Location = new Point(16, 14);

        _picQr.Location = new Point(50, 44);
        _picQr.Size = new Size(200, 200);
        _picQr.SizeMode = PictureBoxSizeMode.Zoom;
        _picQr.BackColor = Color.White;

        _lblQrTrangThai.Location = new Point(16, 254);
        _lblQrTrangThai.MaximumSize = new Size(268, 70);

        var btnXemQr = Theme.Secondary("Cập nhật QR", 34);
        btnXemQr.Location = new Point(16, 292);
        btnXemQr.Size = new Size(130, 34);
        btnXemQr.Click += (_, _) => CapNhatQrXemTruoc();

        pnlQr.Controls.AddRange(new Control[]
        {
            lblQrTitle, _picQr, _lblQrTrangThai, btnXemQr
        });

        pnl.Controls.AddRange(new Control[]
        {
            lblTitle, lblSub, lblNganHang, _txtTenNganHang, lblMa, _txtMaNganHang,
            lblSoTk, _txtSoTaiKhoan, lblChuTk, _txtChuTaiKhoan, btnLuu, lblGoiY, pnlQr
        });

        tab.Controls.Add(pnl);
    }

    private void BtnLuuCauHinh_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        var cauHinh = new CauHinhThanhToan
        {
            Id = 1,
            TenNganHang = _txtTenNganHang.Text.Trim(),
            MaNganHang = _txtMaNganHang.Text.Trim(),
            SoTaiKhoan = _txtSoTaiKhoan.Text.Trim(),
            ChuTaiKhoan = _txtChuTaiKhoan.Text.Trim()
        };

        if (cauHinh.MaNganHang.Length == 0 || cauHinh.SoTaiKhoan.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập mã BIN ngân hàng và số tài khoản.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var kq = _data.LuuCauHinhThanhToan(cauHinh);
        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không lưu được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) CapNhatQrXemTruoc();
    }

    private void CapNhatQrXemTruoc()
    {
        var cauHinh = new CauHinhThanhToan
        {
            TenNganHang = _txtTenNganHang.Text.Trim(),
            MaNganHang = _txtMaNganHang.Text.Trim(),
            SoTaiKhoan = _txtSoTaiKhoan.Text.Trim(),
            ChuTaiKhoan = _txtChuTaiKhoan.Text.Trim()
        };

        var anhCu = _picQr.Image;
        _picQr.Image = null;
        if (anhCu != null) anhCu.Dispose();

        if (!VietQrHelper.CoTheTaoQr(cauHinh))
        {
            _lblQrTrangThai.Text = "Chưa đủ thông tin để tạo mã QR.";
            _lblQrTrangThai.ForeColor = Theme.Red;
            return;
        }

        _picQr.Image = VietQrHelper.TaoAnhQr(cauHinh, 0, "KIEM TRA QR");
        _lblQrTrangThai.Text = $"{cauHinh.TenNganHang} · STK {cauHinh.SoTaiKhoan}\n" +
                              $"Chủ TK: {cauHinh.ChuTaiKhoan}";
        _lblQrTrangThai.ForeColor = Theme.Muted;
    }

    // ------------------------------------------------------------------
    // TAB TÙY CHỌN GHI CHÚ
    // ------------------------------------------------------------------

    private void DungTabGhiChu(TabPage tab)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 46 };

        var btnThem = Theme.Primary("+ Thêm tùy chọn", 38);
        btnThem.Location = new Point(0, 0);
        btnThem.Size = new Size(160, 38);
        btnThem.Click += (_, _) => LamMoiFormTuyChon();

        var btnXoa = Theme.Danger("Xóa", 38);
        btnXoa.Location = new Point(170, 0);
        btnXoa.Size = new Size(90, 38);
        btnXoa.Click += BtnXoaTuyChon_Click;

        var btnNap = Theme.Secondary("Tải lại", 38);
        btnNap.Location = new Point(270, 0);
        btnNap.Size = new Size(100, 38);
        btnNap.Click += (_, _) => NapTuyChon();

        toolbar.Controls.AddRange(new Control[] { btnThem, btnXoa, btnNap });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(1100, 640),
            SplitterDistance = 700,
            SplitterWidth = 10,
            BackColor = Theme.Background,
            Panel1MinSize = 500,
            Panel2MinSize = 390,
            FixedPanel = FixedPanel.Panel2
        };

        var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var pnlGridTitle = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
        var lblTitle = Theme.Label("Tùy chọn ghi chú nhanh", 11f, Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(14, 12);
        pnlGridTitle.Controls.Add(lblTitle);

        _dgvTuyChon.Dock = DockStyle.Fill;
        _dgvTuyChon.AllowUserToAddRows = false;
        _dgvTuyChon.AllowUserToDeleteRows = false;
        _dgvTuyChon.AllowUserToResizeRows = false;
        _dgvTuyChon.ReadOnly = true;
        _dgvTuyChon.MultiSelect = false;
        _dgvTuyChon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvTuyChon.RowHeadersVisible = false;
        _dgvTuyChon.BackgroundColor = Color.White;
        _dgvTuyChon.BorderStyle = BorderStyle.None;
        _dgvTuyChon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgvTuyChon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgvTuyChon.EnableHeadersVisualStyles = false;
        _dgvTuyChon.GridColor = Theme.Line;
        _dgvTuyChon.ColumnHeadersHeight = 36;
        _dgvTuyChon.RowTemplate.Height = 34;
        _dgvTuyChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvTuyChon.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = Theme.F(8.5f, FontStyle.Bold)
        };
        _dgvTuyChon.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = Theme.F(9f),
            ForeColor = Theme.TextColor,
            SelectionBackColor = Theme.OrangeSoft,
            SelectionForeColor = Theme.TextColor,
            Padding = new Padding(4, 0, 4, 0)
        };

        _dgvTuyChon.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTuyChonMa", HeaderText = "Mã", FillWeight = 10 });
        _dgvTuyChon.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTuyChonTen", HeaderText = "Nội dung ghi chú", FillWeight = 55 });
        _dgvTuyChon.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTuyChonThuTu", HeaderText = "Thứ tự", FillWeight = 15 });
        _dgvTuyChon.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTuyChonDangDung", HeaderText = "Trạng thái", FillWeight = 20 });

        _dgvTuyChon.SelectionChanged += DgvTuyChon_SelectionChanged;

        pnlGrid.Controls.Add(_dgvTuyChon);
        pnlGrid.Controls.Add(pnlGridTitle);

        var pnlForm = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };

        var lblFormTitle = Theme.Label("Thông tin tùy chọn", 11f, Theme.TextColor, FontStyle.Bold);
        lblFormTitle.Location = new Point(16, 12);

        _lblDangChonTuyChon.Location = new Point(16, 38);

        var lblTen = Theme.Label("Nội dung ghi chú", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblTen.Location = new Point(16, 70);
        _txtTuyChon.Location = new Point(16, 90);
        _txtTuyChon.Size = new Size(360, 28);
        _txtTuyChon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var lblThuTu = Theme.Label("Thứ tự hiển thị", 8.5f, Theme.Navy3, FontStyle.Bold);
        lblThuTu.Location = new Point(16, 130);
        _numThuTu.Location = new Point(16, 150);
        _numThuTu.Size = new Size(120, 28);
        _numThuTu.Minimum = 0;
        _numThuTu.Maximum = 999;
        _numThuTu.Font = Theme.F(9.5f);

        _chkDangDung.Text = "Đang sử dụng";
        _chkDangDung.Location = new Point(16, 192);
        _chkDangDung.AutoSize = true;
        _chkDangDung.Font = Theme.F(9.5f);

        var btnLuu = Theme.Primary("Lưu tùy chọn", 42);
        btnLuu.Location = new Point(16, 228);
        btnLuu.Size = new Size(360, 42);
        btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnLuu.Click += BtnLuuTuyChon_Click;

        var lblNote = Theme.Label(
            "Các tùy chọn này hiện trong ô \"Ghi chú nhanh\" khi gọi món. " +
            "Nhân viên vẫn có thể nhập ghi chú bằng tay cho các trường hợp khác.",
            8.5f, Theme.Muted);
        lblNote.Location = new Point(16, 284);
        lblNote.MaximumSize = new Size(360, 90);

        pnlForm.Controls.AddRange(new Control[]
        {
            lblFormTitle, _lblDangChonTuyChon, lblTen, _txtTuyChon,
            lblThuTu, _numThuTu, _chkDangDung, btnLuu, lblNote
        });

        split.Panel1.Controls.Add(pnlGrid);
        split.Panel2.Controls.Add(pnlForm);

        tab.Controls.Add(split);
        tab.Controls.Add(toolbar);
    }

    private void NapTuyChon()
    {
        if (!DataService.CoKetNoi())
        {
            _dgvTuyChon.Rows.Clear();
            return;
        }

        try
        {
            var ds = _data.LayTuyChonGhiChu(false);

            _dgvTuyChon.Rows.Clear();

            foreach (var tc in ds)
            {
                var chiSo = _dgvTuyChon.Rows.Add(tc.Id, tc.Ten, tc.ThuTu,
                    tc.DangDung ? "Đang dùng" : "Tạm ẩn");
                _dgvTuyChon.Rows[chiSo].Tag = tc;
            }

            LamMoiFormTuyChon();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được tùy chọn ghi chú.\n" + ex.Message,
                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LamMoiFormTuyChon()
    {
        _dangChonTuyChonId = 0;
        _lblDangChonTuyChon.Text = "Tùy chọn mới";
        _txtTuyChon.Clear();
        _numThuTu.Value = 0;
        _chkDangDung.Checked = true;
        _dgvTuyChon.ClearSelection();
        _txtTuyChon.Focus();
    }

    private void DgvTuyChon_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvTuyChon.CurrentRow == null || _dgvTuyChon.CurrentRow.IsNewRow) return;

        var row = _dgvTuyChon.CurrentRow;
        var tc = row.Tag as TuyChonGhiChu;

        _dangChonTuyChonId = Convert.ToInt32(row.Cells["colTuyChonMa"].Value ?? 0);
        _lblDangChonTuyChon.Text = "Đang chọn #" + _dangChonTuyChonId;

        _txtTuyChon.Text = tc?.Ten ?? row.Cells["colTuyChonTen"].Value?.ToString();
        _numThuTu.Value = Math.Clamp(tc?.ThuTu ?? 0, 0, 999);
        _chkDangDung.Checked = tc?.DangDung ?? true;
    }

    private void BtnLuuTuyChon_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        var tc = new TuyChonGhiChu
        {
            Id = _dangChonTuyChonId,
            Ten = _txtTuyChon.Text.Trim(),
            ThuTu = (int)_numThuTu.Value,
            DangDung = _chkDangDung.Checked
        };

        var kq = _data.LuuTuyChonGhiChu(tc);
        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không lưu được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapTuyChon();
    }

    private void BtnXoaTuyChon_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        if (_dangChonTuyChonId <= 0)
        {
            MessageBox.Show("Vui lòng chọn tùy chọn cần xóa.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Xóa tùy chọn \"{_txtTuyChon.Text}\"?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        var kq = _data.XoaTuyChonGhiChu(_dangChonTuyChonId);
        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không xóa được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapTuyChon();
    }

    // ------------------------------------------------------------------
    // DỮ LIỆU
    // ------------------------------------------------------------------

    /// <summary>Tải lại danh sách khuyến mãi và cấu hình thanh toán.</summary>
    public void NapDuLieu()
    {
        if (!DataService.CoKetNoi())
        {
            _dgvKhuyenMai.Rows.Clear();
            return;
        }

        try
        {
            var ds = _data.LayKhuyenMai();
            _dsMonAn = _data.LayThucDon();

            _dgvKhuyenMai.Rows.Clear();

            foreach (var km in ds)
            {
                var loaiApDung = km.LoaiApDung switch
                {
                    "MonAn" => "Món",
                    "Combo" => "Combo",
                    _ => "Hóa đơn"
                };

                var giaTri = km.LoaiApDung == "Combo"
                    ? km.GiaTri.ToString("N0") + "đ"
                    : km.LoaiGiam == "SoTien"
                        ? km.GiaTri.ToString("N0") + "đ"
                        : km.GiaTri.ToString("0.##") + "%";

                var trangThai = !km.DangHoatDong
                    ? "Tạm tắt"
                    : DateTime.Now < km.NgayBatDau
                        ? "Sắp chạy"
                        : DateTime.Now > km.NgayKetThuc
                            ? "Hết hạn"
                            : "Đang chạy";

                var chiSo = _dgvKhuyenMai.Rows.Add(km.Ten, loaiApDung, giaTri,
                    km.SoNguoiToiThieu <= 0 ? "Tất cả" : $"Từ {km.SoNguoiToiThieu}",
                    km.NgayBatDau.ToString("dd/MM/yy"),
                    km.NgayKetThuc.ToString("dd/MM/yy"), trangThai);

                _dgvKhuyenMai.Rows[chiSo].Tag = km;
            }

            LamMoiFormKm();

            var cauHinh = _data.LayCauHinhThanhToan();
            _txtTenNganHang.Text = cauHinh.TenNganHang;
            _txtMaNganHang.Text = cauHinh.MaNganHang;
            _txtSoTaiKhoan.Text = cauHinh.SoTaiKhoan;
            _txtChuTaiKhoan.Text = cauHinh.ChuTaiKhoan;

            CapNhatQrXemTruoc();
            NapTuyChon();
            NapCombo();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được dữ liệu quản trị.\n" + ex.Message,
                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static bool KiemTraKetNoi()
    {
        if (DataService.CoKetNoi()) return true;

        MessageBox.Show("Cần kết nối SQL Server để dùng chức năng này.",
            "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }
}
