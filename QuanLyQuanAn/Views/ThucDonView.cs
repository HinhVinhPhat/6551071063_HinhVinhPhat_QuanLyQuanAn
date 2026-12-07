using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình quản lý thực đơn: xem, thêm, sửa, xóa món ăn.
/// </summary>
public class ThucDonView : UserControl
{
    private readonly DataService _data = DataService.Instance;

    private readonly DataGridView _grid;
    private readonly TextBox _txtTim;
    private readonly ComboBox _cboLocLoai;
    private readonly Label _lblTongKet;

    private readonly TextBox _txtTen;
    private readonly ComboBox _cboLoai;
    private readonly NumericUpDown _numDonGia;
    private readonly TextBox _txtDonVi;
    private readonly CheckBox _chkDangBan;
    private readonly Button _btnCapNhat;
    private readonly Button _btnXoa;

    private int? _dangChonId;
    private bool _dangNap;

    private static readonly string[] LoaiMacDinh =
    {
        "Khai vị", "Món chính", "Món nước", "Đồ uống", "Tráng miệng"
    };

    public ThucDonView()
    {
        BackColor = Theme.Background;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Background,
            Margin = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ================= DANH SÁCH MÓN =================
        var listCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 12, 0)
        };
        Theme.MakeRounded(listCard, 12);

        var listLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        var listHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        var lblTitle = Theme.CreateLabel("DANH SÁCH MÓN", Theme.FontH3, Theme.Text);
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(0, 6);

        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 460,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White
        };

        _cboLocLoai = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 150,
            Font = Theme.FontBase,
            Margin = new Padding(0, 5, 8, 0)
        };
        _cboLocLoai.SelectedIndexChanged += (_, _) => LoadGrid();

        _txtTim = new TextBox
        {
            Width = 290,
            Font = Theme.FontBase,
            PlaceholderText = "Tìm theo tên món...",
            Margin = new Padding(0, 5, 0, 0)
        };
        _txtTim.TextChanged += (_, _) => LoadGrid();

        filters.Controls.Add(_cboLocLoai);
        filters.Controls.Add(_txtTim);

        listHeader.Controls.Add(lblTitle);
        listHeader.Controls.Add(filters);

        _grid = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
        Theme.StyleGrid(_grid);
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ma", HeaderText = "Mã", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ten", HeaderText = "Tên món", FillWeight = 100 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Loai", HeaderText = "Loại", FillWeight = 26 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DonGia",
            HeaderText = "Đơn giá",
            FillWeight = 30,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonVi", HeaderText = "Đơn vị", FillWeight = 20 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TrangThai",
            HeaderText = "Trạng thái",
            FillWeight = 30,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        _grid.Columns["Ten"]!.DefaultCellStyle.Font = Theme.FontBold;
        _grid.SelectionChanged += (_, _) => ChonDong();
        _grid.CellFormatting += Grid_CellFormatting;

        _lblTongKet = Theme.CreateLabel("0 món", Theme.FontSmall, Theme.Muted, ContentAlignment.MiddleLeft);
        _lblTongKet.Dock = DockStyle.Fill;

        listLayout.Controls.Add(listHeader, 0, 0);
        listLayout.Controls.Add(_grid, 0, 2);
        listLayout.Controls.Add(_lblTongKet, 0, 3);
        listCard.Controls.Add(listLayout);

        // ================= FORM NHẬP LIỆU =================
        var editorCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(20),
            Margin = Padding.Empty
        };
        Theme.MakeRounded(editorCard, 12);

        var editor = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        var lblEditorTitle = Theme.CreateLabel("THÔNG TIN MÓN", Theme.FontH3, Theme.Text);
        lblEditorTitle.SetBounds(0, 0, 280, 30);

        var lblEditorSub = Theme.CreateLabel("Chọn một món bên trái để chỉnh sửa", Theme.FontSmall, Theme.Muted);
        lblEditorSub.SetBounds(0, 30, 300, 22);

        int y = 72;
        var lblTen = Theme.CreateLabel("Tên món *", Theme.FontBold, Theme.Text);
        lblTen.SetBounds(0, y, 260, 22);
        y += 26;

        _txtTen = new TextBox
        {
            Font = new Font("Segoe UI", 10.5F),
            Width = 320,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _txtTen.Location = new Point(0, y);
        y += 48;

        var lblLoai = Theme.CreateLabel("Loại món", Theme.FontBold, Theme.Text);
        lblLoai.SetBounds(0, y, 260, 22);
        y += 26;

        _cboLoai = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 10.5F),
            Width = 320,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _cboLoai.Location = new Point(0, y);
        y += 48;

        var lblGia = Theme.CreateLabel("Đơn giá (đ) *", Theme.FontBold, Theme.Text);
        lblGia.SetBounds(0, y, 260, 22);
        y += 26;

        _numDonGia = new NumericUpDown
        {
            Minimum = 0,
            Maximum = 10_000_000,
            Increment = 5000,
            ThousandsSeparator = true,
            Font = new Font("Segoe UI", 10.5F),
            Width = 320,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _numDonGia.Location = new Point(0, y);
        y += 48;

        var lblDonVi = Theme.CreateLabel("Đơn vị tính", Theme.FontBold, Theme.Text);
        lblDonVi.SetBounds(0, y, 260, 22);
        y += 26;

        _txtDonVi = new TextBox
        {
            Font = new Font("Segoe UI", 10.5F),
            Width = 320,
            PlaceholderText = "Phần, Tô, Ly...",
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _txtDonVi.Location = new Point(0, y);
        y += 46;

        _chkDangBan = new CheckBox
        {
            Text = "Đang bán món này",
            Font = Theme.FontBase,
            ForeColor = Theme.Text,
            Checked = true,
            AutoSize = true,
            Location = new Point(2, y)
        };
        y += 44;

        _btnCapNhat = Theme.CreateButton("Cập nhật món", Color.White, Theme.Text, 42, 8, Theme.Border);
        _btnCapNhat.SetBounds(0, y, 154, 42);
        _btnCapNhat.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _btnCapNhat.Click += (_, _) => CapNhatMon();

        _btnXoa = Theme.CreateButton("Xóa món", Color.White, Theme.Red, 42, 8, Theme.Border);
        _btnXoa.SetBounds(166, y, 154, 42);
        _btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _btnXoa.Click += (_, _) => XoaMon();
        y += 54;

        var btnThem = Theme.CreateButton("+  Thêm món mới", Theme.Accent, Color.White, 46, 8);
        btnThem.SetBounds(0, y, 320, 46);
        btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnThem.Click += (_, _) => ThemMon();
        y += 58;

        var btnNhapLai = Theme.CreateButton("Nhập lại", Color.White, Theme.Text, 38, 8, Theme.Border);
        btnNhapLai.SetBounds(0, y, 320, 38);
        btnNhapLai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnNhapLai.Click += (_, _) => ResetForm();

        var hint = Theme.CreateLabel(
            "Lưu ý: giá món được chụp lại khi gọi món,\nvì vậy sửa giá không làm thay đổi hóa đơn cũ.",
            Theme.FontSmall,
            Theme.Muted);
        hint.SetBounds(0, y + 54, 320, 46);
        hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hint.AutoSize = false;

        editor.Controls.Add(lblEditorTitle);
        editor.Controls.Add(lblEditorSub);
        editor.Controls.Add(lblTen);
        editor.Controls.Add(_txtTen);
        editor.Controls.Add(lblLoai);
        editor.Controls.Add(_cboLoai);
        editor.Controls.Add(lblGia);
        editor.Controls.Add(_numDonGia);
        editor.Controls.Add(lblDonVi);
        editor.Controls.Add(_txtDonVi);
        editor.Controls.Add(_chkDangBan);
        editor.Controls.Add(_btnCapNhat);
        editor.Controls.Add(_btnXoa);
        editor.Controls.Add(btnThem);
        editor.Controls.Add(btnNhapLai);
        editor.Controls.Add(hint);
        editorCard.Controls.Add(editor);

        root.Controls.Add(listCard, 0, 0);
        root.Controls.Add(editorCard, 1, 0);
        Controls.Add(root);

        LoadLoaiLoc();
        LoadGrid();
        ResetForm();
    }

    private void LoadLoaiLoc()
    {
        string? dangChon = _cboLocLoai.SelectedItem?.ToString();

        _cboLocLoai.Items.Clear();
        _cboLocLoai.Items.Add("Tất cả loại");

        var loai = LoaiMacDinh
            .Concat(_data.LayThucDon().Select(m => m.Loai))
            .Distinct()
            .OrderBy(x => x)
            .ToList();
        foreach (var item in loai)
        {
            _cboLocLoai.Items.Add(item);
        }

        _cboLocLoai.SelectedItem = dangChon != null && _cboLocLoai.Items.Contains(dangChon)
            ? dangChon
            : "Tất cả loại";
    }

    private void LoadGrid()
    {
        _dangNap = true;

        string loai = _cboLocLoai.SelectedItem?.ToString() ?? "Tất cả loại";
        string tuKhoa = _txtTim.Text.Trim();

        var monAns = _data.LayThucDon();
        if (loai != "Tất cả loại")
        {
            monAns = monAns.Where(m => m.Loai == loai).ToList();
        }

        if (tuKhoa.Length > 0)
        {
            monAns = monAns.Where(m => m.Ten.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        _grid.Rows.Clear();
        foreach (var mon in monAns)
        {
            int index = _grid.Rows.Add(
                mon.Id,
                mon.Ten,
                mon.Loai,
                Theme.Tien(mon.DonGia),
                mon.DonVi,
                mon.DangBan ? "Đang bán" : "Ngừng bán");
            _grid.Rows[index].Tag = mon.Id;
        }

        int tong = _data.LayThucDon().Count;
        int dangBan = _data.LayThucDon(true).Count;
        _lblTongKet.Text = $"Hiển thị {monAns.Count} / {tong} món  ·  {dangBan} món đang bán";

        _dangNap = false;

        if (_dangChonId.HasValue)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.Tag is int id && id == _dangChonId.Value)
                {
                    row.Selected = true;
                    _grid.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        if (_grid.Rows.Count == 0)
        {
            _dangChonId = null;
            UpdateEditorState();
        }
    }

    private void ChonDong()
    {
        if (_dangNap || _grid.CurrentRow?.Tag is not int id)
        {
            return;
        }

        var mon = _data.LayThucDon().FirstOrDefault(m => m.Id == id);
        if (mon == null)
        {
            return;
        }

        _dangChonId = id;
        _txtTen.Text = mon.Ten;
        _cboLoai.Text = mon.Loai;
        _numDonGia.Value = Math.Clamp(mon.DonGia, _numDonGia.Minimum, _numDonGia.Maximum);
        _txtDonVi.Text = mon.DonVi;
        _chkDangBan.Checked = mon.DangBan;
        UpdateEditorState();
    }

    private void UpdateEditorState()
    {
        bool coChon = _dangChonId.HasValue;
        _btnCapNhat.Enabled = coChon;
        _btnXoa.Enabled = coChon;
        _btnCapNhat.ForeColor = coChon ? Theme.Text : Theme.Muted;
        _btnXoa.ForeColor = coChon ? Theme.Red : Theme.Muted;
    }

    private void ResetForm()
    {
        _dangChonId = null;
        _txtTen.Text = string.Empty;
        _cboLoai.Text = "Món chính";
        _numDonGia.Value = 0;
        _txtDonVi.Text = "Phần";
        _chkDangBan.Checked = true;
        _grid.ClearSelection();
        UpdateEditorState();
        _txtTen.Focus();
    }

    private bool DocForm(out string loi)
    {
        loi = string.Empty;
        if (string.IsNullOrWhiteSpace(_txtTen.Text))
        {
            loi = "Tên món không được để trống.";
            return false;
        }

        if (_numDonGia.Value <= 0)
        {
            loi = "Đơn giá phải lớn hơn 0.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(_cboLoai.Text))
        {
            loi = "Vui lòng chọn hoặc nhập loại món.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtDonVi.Text))
        {
            loi = "Vui lòng nhập đơn vị tính.";
            return false;
        }

        bool trungTen = _data.LayThucDon().Any(m =>
            m.Id != _dangChonId &&
            string.Equals(m.Ten.Trim(), _txtTen.Text.Trim(), StringComparison.CurrentCultureIgnoreCase));
        if (trungTen)
        {
            loi = "Đã có món trùng tên trong thực đơn.";
            return false;
        }

        return true;
    }

    private void ThemMon()
    {
        if (!DocForm(out string loi))
        {
            MessageBox.Show(loi, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var mon = new MonAn
        {
            Ten = _txtTen.Text.Trim(),
            Loai = _cboLoai.Text.Trim(),
            DonGia = _numDonGia.Value,
            DonVi = _txtDonVi.Text.Trim(),
            DangBan = _chkDangBan.Checked
        };

        var daThem = _data.ThemMonAn(mon);
        _dangChonId = daThem.Id;
        LoadLoaiLoc();
        LoadGrid();
        ChonDongById(daThem.Id);
        MessageBox.Show($"Đã thêm món \"{daThem.Ten}\" vào thực đơn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CapNhatMon()
    {
        if (!_dangChonId.HasValue)
        {
            MessageBox.Show("Hãy chọn một món cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!DocForm(out string loi))
        {
            MessageBox.Show(loi, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var mon = new MonAn
        {
            Id = _dangChonId.Value,
            Ten = _txtTen.Text.Trim(),
            Loai = _cboLoai.Text.Trim(),
            DonGia = _numDonGia.Value,
            DonVi = _txtDonVi.Text.Trim(),
            DangBan = _chkDangBan.Checked
        };

        _data.CapNhatMonAn(mon);
        LoadLoaiLoc();
        LoadGrid();
        ChonDongById(mon.Id);
        MessageBox.Show("Đã cập nhật thông tin món.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void XoaMon()
    {
        if (!_dangChonId.HasValue)
        {
            return;
        }

        var mon = _data.LayThucDon().FirstOrDefault(m => m.Id == _dangChonId.Value);
        if (mon == null)
        {
            return;
        }

        if (MessageBox.Show(
                $"Xóa món \"{mon.Ten}\" khỏi thực đơn?\nHóa đơn cũ vẫn giữ nguyên thông tin món.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        _data.XoaMonAn(mon.Id);
        _dangChonId = null;
        LoadLoaiLoc();
        LoadGrid();
        ResetForm();
    }

    private void ChonDongById(int id)
    {
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.Tag is int rowId && rowId == id)
            {
                row.Selected = true;
                _grid.CurrentCell = row.Cells[0];
                break;
            }
        }
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_grid.Columns[e.ColumnIndex].Name != "TrangThai" || e.Value == null)
        {
            return;
        }

        string value = e.Value.ToString() ?? string.Empty;
        if (e.CellStyle is null)
        {
            return;
        }

        e.CellStyle.ForeColor = value == "Đang bán" ? Theme.Green : Theme.Muted;
        e.CellStyle.Font = Theme.FontBold;
    }
}
