using System.ComponentModel;
using System.Globalization;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình quản trị dành cho quản lý: khuyến mãi và tài khoản nhận chuyển khoản.
/// </summary>
public partial class UCQuanTri : UserControl
{
    private readonly DataService _data = new();

    private List<MonAn> _dsMonAn = new();
    private List<(int MonAnId, int SoLuong)> _dsMonChon = new();
    private List<(int MonAnId, int SoLuong)> _dsThanhPhanCombo = new();

    private readonly UCTaiKhoan _taiKhoan = new();
    private readonly TabPage _tabTaiKhoan = new("Tài khoản nhân viên");
    private int _dangChonKmId;
    private int _dangChonComboId;
    private int _dangChonTuyChonId;

    public UCQuanTri()
    {
        InitializeComponent();
        CauHinhLuoi();
        GanSuKien();

        _tabTaiKhoan.Controls.Add(_taiKhoan);
        _tabs.TabPages.Add(_tabTaiKhoan);
        _taiKhoan.SoChoDuyetThayDoi += so => _tabTaiKhoan.Text =
            so > 0 ? $"Tài khoản nhân viên ({so} chờ duyệt)" : "Tài khoản nhân viên";

        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && !DesignMode)
            NapDuLieu();
    }

    /// <summary>Gắn sự kiện cho các control đã tạo trong Designer.</summary>
    private void GanSuKien()
    {
        // Tab Khuyến mãi
        _btnThemKm.Click += (_, _) => LamMoiFormKm();
        _btnXoaKm.Click += BtnXoaKm_Click;
        _btnBatTatKm.Click += BtnBatTatKm_Click;
        _btnNapKm.Click += (_, _) => NapDuLieu();
        _cboLoaiApDung.SelectedIndexChanged += (_, _) => CapNhatTheoLoaiApDung();
        _txtGiaTriKm.TextChanged += (_, _) => CapNhatTietKiemCombo();
        _btnChonMon.Click += BtnChonMon_Click;
        _btnLuuKm.Click += BtnLuuKm_Click;
        _dgvKhuyenMai.SelectionChanged += DgvKhuyenMai_SelectionChanged;
        _dgvKhuyenMai.CellFormatting += DgvKhuyenMai_CellFormatting;

        // Tab Combo
        _btnThemCombo.Click += (_, _) => LamMoiFormCombo();
        _btnXoaCombo.Click += BtnXoaCombo_Click;
        _btnBatTatCombo.Click += BtnBatTatCombo_Click;
        _btnNapCombo.Click += (_, _) => NapCombo();
        _txtGiaCombo.TextChanged += (_, _) => CapNhatTomTatCombo();
        _btnThanhPhanCombo.Click += BtnChonThanhPhanCombo_Click;
        _btnLuuCombo.Click += BtnLuuCombo_Click;
        _dgvCombo.SelectionChanged += DgvCombo_SelectionChanged;

        // Tab Tài khoản nhận chuyển khoản
        _btnLuuCauHinh.Click += BtnLuuCauHinh_Click;
        _btnXemQr.Click += (_, _) => CapNhatQrXemTruoc();

        // Tab Tùy chọn ghi chú
        _btnThemTuyChon.Click += (_, _) => LamMoiFormTuyChon();
        _btnXoaTuyChon.Click += BtnXoaTuyChon_Click;
        _btnNapTuyChon.Click += (_, _) => NapTuyChon();
        _btnLuuTuyChon.Click += BtnLuuTuyChon_Click;
        _dgvTuyChon.SelectionChanged += DgvTuyChon_SelectionChanged;
    }

    /// <summary>Cấu hình các lưới hiển thị (cột, màu, kiểu chọn dòng).</summary>
    private void CauHinhLuoi()
    {
        // ----- Lưới khuyến mãi -----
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

        // ----- Lưới combo -----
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

        // ----- Lưới tùy chọn ghi chú -----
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
    }

    // ------------------------------------------------------------------
    // TAB KHUYẾN MÃI
    // ------------------------------------------------------------------

    private void LamMoiFormKm()
    {
        _dgvKhuyenMai.CurrentCell = null;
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
        _txtMonDaChon.Visible = !laHoaDon;

        if (laHoaDon) _dsMonChon = new List<(int MonAnId, int SoLuong)>();

        CapNhatLblMonDaChon();
        CapNhatTietKiemCombo();
    }

    private void CapNhatLblMonDaChon()
    {
        if (_cboLoaiApDung.SelectedIndex == 0)
        {
            _txtMonDaChon.Text = "";
            return;
        }

        if (_dsMonChon.Count == 0)
        {
            _txtMonDaChon.Text = "Chưa chọn món nào.";
            return;
        }

        var dongMon = _dsMonChon.Select(m =>
        {
            var mon = _dsMonAn.FirstOrDefault(x => x.Id == m.MonAnId);
            return $"- {mon?.Ten ?? "?"} x{m.SoLuong}";
        });

        _txtMonDaChon.Text =
            $"Đã chọn {_dsMonChon.Count} món · tổng {TongGiaMonDaChon():N0}đ" +
            Environment.NewLine + string.Join(Environment.NewLine, dongMon);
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

        var giaCombo = ThuGiaTri(_txtGiaTriKm.Text, false, out var g) ? g : 0m;

        _lblTietKiem.Text =
            $"Tổng món {tong:N0}đ\nTiết kiệm {Math.Max(0, tong - giaCombo):N0}đ";
    }

    /// <summary>Đọc số tiền hoặc phần trăm người dùng nhập (chấp nhận dấu phân cách).</summary>
    private static bool ThuGiaTri(string? text, bool laPhanTram, out decimal giaTri)
    {
        var raw = (text ?? "").Replace("%", "").Trim();
        giaTri = 0m;
        if (raw.Length == 0) return false;

        raw = laPhanTram
            ? raw.Replace(",", ".")
            : raw.Replace(".", "").Replace(",", "").Replace(" ", "").Replace("đ", "");

        return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture,
            out giaTri);
    }

    private static void ThongBaoThieu(string thongBao, Control focus)
    {
        MessageBox.Show(thongBao, "Thiếu thông tin",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
        if (focus is TextBoxBase textBox) textBox.SelectAll();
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

    private void DgvKhuyenMai_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var o = _dgvKhuyenMai.Rows[e.RowIndex].Cells[e.ColumnIndex];
        o.ToolTipText = o.Value?.ToString() ?? "";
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

        var ten = _txtTenKm.Text.Trim();
        if (ten.Length == 0)
        {
            ThongBaoThieu("Vui lòng nhập tên khuyến mãi.", _txtTenKm);
            return;
        }

        if (_dtpKetThuc.Value.Date < _dtpBatDau.Value.Date)
        {
            ThongBaoThieu("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.", _dtpKetThuc);
            return;
        }

        var loaiApDung = _cboLoaiApDung.SelectedIndex switch
        {
            1 => "MonAn",
            2 => "Combo",
            _ => "HoaDon"
        };
        var laCombo = loaiApDung == "Combo";
        var laPhanTram = !laCombo && _cboLoaiGiam.SelectedIndex == 0;

        if (!ThuGiaTri(_txtGiaTriKm.Text, laPhanTram, out var giaTri) || giaTri <= 0)
        {
            ThongBaoThieu(laCombo
                ? "Vui lòng nhập giá combo lớn hơn 0."
                : laPhanTram
                    ? "Vui lòng nhập giá trị giảm (%) lớn hơn 0."
                    : "Vui lòng nhập giá trị giảm lớn hơn 0.", _txtGiaTriKm);
            return;
        }

        if (laPhanTram && giaTri > 100)
        {
            ThongBaoThieu("Giảm theo % không được vượt quá 100%.", _txtGiaTriKm);
            return;
        }

        if (loaiApDung == "MonAn" && _dsMonChon.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn ít nhất một món áp dụng cho khuyến mãi theo món.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (laCombo && _dsMonChon.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn ít nhất một món thành phần cho combo.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var km = new KhuyenMai
        {
            Id = _dangChonKmId,
            Ten = ten,
            MoTa = _txtMoTaKm.Text.Trim(),
            LoaiGiam = laCombo || _cboLoaiGiam.SelectedIndex == 1 ? "SoTien" : "PhanTram",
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
        _dgvCombo.CurrentCell = null;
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
            _txtThanhPhanCombo.Text = "Chưa chọn thành phần nào.";
            _lblComboTomTat.Text = "";
            return;
        }

        var gia = _dsMonAn.ToDictionary(m => m.Id, m => m.DonGia);
        var tongGoc = _dsThanhPhanCombo.Sum(m =>
            gia.TryGetValue(m.MonAnId, out var g) ? g * m.SoLuong : 0m);

        var dongMon = _dsThanhPhanCombo.Select(m =>
        {
            var mon = _dsMonAn.FirstOrDefault(x => x.Id == m.MonAnId);
            return $"- {mon?.Ten ?? "?"} x{m.SoLuong}";
        });

        _txtThanhPhanCombo.Text = $"{_dsThanhPhanCombo.Count} món:" +
                                 Environment.NewLine +
                                 string.Join(Environment.NewLine, dongMon);

        var giaCombo = ThuGiaTri(_txtGiaCombo.Text, false, out var g2) ? g2 : 0m;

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

        if (_txtTenCombo.Text.Trim().Length == 0)
        {
            ThongBaoThieu("Vui lòng nhập tên combo.", _txtTenCombo);
            return;
        }

        if (_dtpComboDen.Value.Date < _dtpComboTu.Value.Date)
        {
            ThongBaoThieu("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.", _dtpComboDen);
            return;
        }

        if (!ThuGiaTri(_txtGiaCombo.Text, false, out var gia) || gia <= 0)
        {
            ThongBaoThieu("Vui lòng nhập giá combo lớn hơn 0.", _txtGiaCombo);
            return;
        }

        if (_dsThanhPhanCombo.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn ít nhất một món thành phần cho combo.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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

        if (kq.Ok) NapDuLieu();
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

        if (kq.Ok) NapDuLieu();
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
        _dgvTuyChon.CurrentCell = null;
        _dangChonTuyChonId = 0;
        _lblDangChonTuyChon.Text = "Tùy chọn mới";
        _txtTuyChon.Clear();
        _numThuTu.Value = 0;
        _chkDangDung.Checked = true;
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
        _taiKhoan.NapDuLieu();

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

        MessageBox.Show("Cần kết nối cơ sở dữ liệu để dùng chức năng này.",
            "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }
}