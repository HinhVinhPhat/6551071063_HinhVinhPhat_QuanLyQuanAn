using QuanLyQuanAn.Controls;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Forms;

/// <summary>
/// Màn hình gọi món của một bàn: chọn món, chỉnh số lượng, chuyển/gộp bàn,
/// in tạm tính và thanh toán.
/// </summary>
public class GoiMonForm : Form
{
    private readonly DataService _data = DataService.Instance;
    private readonly BanAn _ban;
    private readonly HoaDon _hoaDon;

    private readonly Label _lblBan;
    private readonly Label _lblThongTin;
    private readonly Label _lblOrder;
    private readonly Label _lblSoMon;

    private readonly FlowLayoutPanel _flowMenu;
    private readonly TextBox _txtTim;
    private readonly ComboBox _cboLoai;
    private readonly NumericUpDown _numSoLuong;

    private readonly DataGridView _grid;
    private readonly Label _lblTamTinh;
    private readonly Label _lblGiamGia;
    private readonly Label _lblVAT;
    private readonly Label _lblTong;
    private readonly NumericUpDown _numGiamGia;
    private readonly NumericUpDown _numVAT;

    private bool _dangCapNhat;
    private bool _daThanhToan;
    private bool _daChuyenBan;

    public GoiMonForm(BanAn ban, HoaDon hoaDon)
    {
        _ban = ban;
        _hoaDon = hoaDon;

        Text = $"Gọi món · {ban.Ten}";
        Size = new Size(1300, 830);
        MinimumSize = new Size(1140, 740);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Theme.Background;
        Font = Theme.FontBase;
        DoubleBuffered = true;
        KeyPreview = true;

        // ---------- Header ----------
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 82,
            BackColor = Theme.Navy
        };

        _lblBan = Theme.CreateLabel(ban.Ten.ToUpperInvariant(), new Font("Segoe UI", 19F, FontStyle.Bold), Color.White);
        _lblBan.SetBounds(24, 10, 520, 34);

        _lblThongTin = Theme.CreateLabel(
            $"{ban.KhuVuc}  ·  {ban.SoCho} chỗ  ·  Mở lúc {hoaDon.ThoiGianMo:HH:mm}  ·  Order #{hoaDon.Id:0000}",
            Theme.FontSmall,
            Color.FromArgb(170, 184, 198));
        _lblThongTin.SetBounds(26, 47, 700, 22);

        _lblOrder = Theme.CreateLabel("ĐANG PHỤC VỤ", Theme.FontBold, Theme.Accent, ContentAlignment.MiddleRight);
        _lblOrder.SetBounds(1060, 26, 210, 26);
        _lblOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        header.Controls.Add(_lblBan);
        header.Controls.Add(_lblThongTin);
        header.Controls.Add(_lblOrder);

        // ---------- Body ----------
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Background,
            Padding = new Padding(18),
            Margin = Padding.Empty
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var leftCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 12, 0)
        };
        Theme.MakeRounded(leftCard, 12);

        var leftLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        leftLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var menuHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        var lblThucDon = Theme.CreateLabel("THỰC ĐƠN", Theme.FontH3, Theme.Text);
        lblThucDon.AutoSize = true;
        lblThucDon.Location = new Point(0, 6);

        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 520,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.White
        };

        var lblSl = Theme.CreateLabel("SL", Theme.FontSmall, Theme.Muted);
        lblSl.AutoSize = true;
        lblSl.Margin = new Padding(0, 8, 4, 0);

        _numSoLuong = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 99,
            Value = 1,
            Width = 52,
            Font = Theme.FontBase,
            Margin = new Padding(0, 5, 10, 0),
            TextAlign = HorizontalAlignment.Center
        };

        _cboLoai = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 148,
            Font = Theme.FontBase,
            Margin = new Padding(0, 5, 8, 0)
        };
        _cboLoai.SelectedIndexChanged += (_, _) => BuildMenu();

        _txtTim = new TextBox
        {
            Width = 214,
            Font = Theme.FontBase,
            PlaceholderText = "Tìm món...",
            Margin = new Padding(0, 5, 0, 0)
        };
        _txtTim.TextChanged += (_, _) => BuildMenu();

        filters.Controls.Add(lblSl);
        filters.Controls.Add(_numSoLuong);
        filters.Controls.Add(_cboLoai);
        filters.Controls.Add(_txtTim);

        menuHeader.Controls.Add(lblThucDon);
        menuHeader.Controls.Add(filters);

        _flowMenu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(0, 6, 0, 0),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true
        };

        leftLayout.Controls.Add(menuHeader, 0, 0);
        leftLayout.Controls.Add(_flowMenu, 0, 2);
        leftCard.Controls.Add(leftLayout);

        // ---------- Card order ----------
        var rightCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = Padding.Empty
        };
        Theme.MakeRounded(rightCard, 12);

        var rightLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));  // header
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));   // spacer
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // grid
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));   // spacer
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));  // edit actions
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));  // spacer
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142)); // totals
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));  // spacer
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));  // payment actions

        var orderHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        var lblOrderTitle = Theme.CreateLabel("ORDER CỦA BÀN", Theme.FontH3, Theme.Text);
        lblOrderTitle.AutoSize = true;
        lblOrderTitle.Location = new Point(0, 5);

        _lblSoMon = Theme.CreateLabel("0 món", Theme.FontSmall, Theme.Muted, ContentAlignment.MiddleRight);
        _lblSoMon.SetBounds(300, 8, 160, 22);
        _lblSoMon.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        orderHeader.Controls.Add(lblOrderTitle);
        orderHeader.Controls.Add(_lblSoMon);

        _grid = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
        Theme.StyleGrid(_grid);
        _grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenMon", HeaderText = "Món", FillWeight = 100, MinimumWidth = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "SoLuong",
            HeaderText = "SL",
            FillWeight = 22,
            MinimumWidth = 42,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DonGia",
            HeaderText = "Đơn giá",
            FillWeight = 45,
            MinimumWidth = 88,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ThanhTien",
            HeaderText = "Thành tiền",
            FillWeight = 55,
            MinimumWidth = 115,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú", FillWeight = 40, MinimumWidth = 82 });
        _grid.Columns["TenMon"]!.DefaultCellStyle.Font = Theme.FontBold;
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                SuaGhiChu();
            }
        };

        // Nút thao tác trên từng dòng món.
        var rowActions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        for (int i = 0; i < 4; i++)
        {
            rowActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        var btnTang = Theme.CreateButton("+ Số lượng", Color.White, Theme.Text, 36, 7, Theme.Border);
        btnTang.Dock = DockStyle.Fill;
        btnTang.Margin = new Padding(0, 0, 6, 0);
        btnTang.Click += (_, _) => DoiSoLuong(1);

        var btnGiam = Theme.CreateButton("− Số lượng", Color.White, Theme.Text, 36, 7, Theme.Border);
        btnGiam.Dock = DockStyle.Fill;
        btnGiam.Margin = new Padding(0, 0, 6, 0);
        btnGiam.Click += (_, _) => DoiSoLuong(-1);

        var btnGhiChu = Theme.CreateButton("Ghi chú", Color.White, Theme.Text, 36, 7, Theme.Border);
        btnGhiChu.Dock = DockStyle.Fill;
        btnGhiChu.Margin = new Padding(0, 0, 6, 0);
        btnGhiChu.Click += (_, _) => SuaGhiChu();

        var btnXoa = Theme.CreateButton("Xóa món", Color.White, Theme.Red, 36, 7, Theme.Border);
        btnXoa.Dock = DockStyle.Fill;
        btnXoa.Margin = Padding.Empty;
        btnXoa.Click += (_, _) => XoaMon();

        rowActions.Controls.Add(btnTang, 0, 0);
        rowActions.Controls.Add(btnGiam, 1, 0);
        rowActions.Controls.Add(btnGhiChu, 2, 0);
        rowActions.Controls.Add(btnXoa, 3, 0);

        // Khối tổng tiền.
        var totals = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(250, 251, 252),
            Padding = new Padding(12, 8, 12, 8),
            Margin = Padding.Empty
        };
        Theme.MakeRounded(totals, 9);

        var totalsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };
        totalsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        totalsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        totalsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        totalsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        totalsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        totalsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
        totalsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        var lblTamTinhTitle = Theme.CreateLabel("Tạm tính", Theme.FontBase, Theme.Muted);
        lblTamTinhTitle.Dock = DockStyle.Fill;
        _lblTamTinh = Theme.CreateLabel("0 đ", Theme.FontBold, Theme.Text, ContentAlignment.MiddleRight);
        _lblTamTinh.Dock = DockStyle.Fill;

        var lblGiamTitle = Theme.CreateLabel("Giảm giá (%)", Theme.FontBase, Theme.Muted);
        lblGiamTitle.Dock = DockStyle.Fill;

        var giamPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        _numGiamGia = new NumericUpDown
        {
            Minimum = 0,
            Maximum = 100,
            DecimalPlaces = 0,
            Width = 58,
            Font = Theme.FontBase,
            Location = new Point(0, 3),
            TextAlign = HorizontalAlignment.Center
        };
        _numGiamGia.ValueChanged += (_, _) => ApDungChietKhau();
        _lblGiamGia = Theme.CreateLabel("-0 đ", Theme.FontBold, Theme.Text, ContentAlignment.MiddleRight);
        _lblGiamGia.SetBounds(70, 3, 130, 24);
        _lblGiamGia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        giamPanel.Controls.Add(_numGiamGia);
        giamPanel.Controls.Add(_lblGiamGia);
        giamPanel.Resize += (_, _) => _lblGiamGia.Left = Math.Max(70, giamPanel.Width - _lblGiamGia.Width);

        var lblVatTitle = Theme.CreateLabel("VAT (%)", Theme.FontBase, Theme.Muted);
        lblVatTitle.Dock = DockStyle.Fill;

        var vatPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        _numVAT = new NumericUpDown
        {
            Minimum = 0,
            Maximum = 100,
            DecimalPlaces = 0,
            Width = 58,
            Font = Theme.FontBase,
            Location = new Point(0, 3),
            TextAlign = HorizontalAlignment.Center
        };
        _numVAT.ValueChanged += (_, _) => ApDungChietKhau();
        _lblVAT = Theme.CreateLabel("+0 đ", Theme.FontBold, Theme.Text, ContentAlignment.MiddleRight);
        _lblVAT.SetBounds(70, 3, 130, 24);
        _lblVAT.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        vatPanel.Controls.Add(_numVAT);
        vatPanel.Controls.Add(_lblVAT);
        vatPanel.Resize += (_, _) => _lblVAT.Left = Math.Max(70, vatPanel.Width - _lblVAT.Width);

        var divider = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Border, Margin = new Padding(0, 3, 0, 3) };

        var lblTongTitle = Theme.CreateLabel("TỔNG CỘNG", new Font("Segoe UI", 11F, FontStyle.Bold), Theme.Text);
        lblTongTitle.Dock = DockStyle.Fill;
        _lblTong = Theme.CreateLabel("0 đ", new Font("Segoe UI", 15F, FontStyle.Bold), Theme.Accent, ContentAlignment.MiddleRight);
        _lblTong.Dock = DockStyle.Fill;

        totalsLayout.Controls.Add(lblTamTinhTitle, 0, 0);
        totalsLayout.Controls.Add(_lblTamTinh, 1, 0);
        totalsLayout.Controls.Add(lblGiamTitle, 0, 1);
        totalsLayout.Controls.Add(giamPanel, 1, 1);
        totalsLayout.Controls.Add(lblVatTitle, 0, 2);
        totalsLayout.Controls.Add(vatPanel, 1, 2);
        totalsLayout.Controls.Add(divider, 0, 3);
        totalsLayout.Controls.Add(lblTongTitle, 0, 4);
        totalsLayout.Controls.Add(_lblTong, 1, 4);
        totals.Controls.Add(totalsLayout);

        // Nút hành động cuối.
        var paymentActions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.White,
            Margin = Padding.Empty
        };
        paymentActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23));
        paymentActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23));
        paymentActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
        paymentActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));

        var btnChuyenBan = Theme.CreateButton("Đổi bàn", Color.White, Theme.Text, 44, 8, Theme.Border);
        btnChuyenBan.Dock = DockStyle.Fill;
        btnChuyenBan.Margin = new Padding(0, 0, 6, 0);
        btnChuyenBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnChuyenBan.Click += (_, _) => ChuyenBan();

        var btnGopBan = Theme.CreateButton("Gộp bàn", Color.White, Theme.Text, 44, 8, Theme.Border);
        btnGopBan.Dock = DockStyle.Fill;
        btnGopBan.Margin = new Padding(0, 0, 6, 0);
        btnGopBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnGopBan.Click += (_, _) => GopBan();

        var btnTamTinh = Theme.CreateButton("In tạm tính", Color.White, Theme.Text, 44, 8, Theme.Border);
        btnTamTinh.Dock = DockStyle.Fill;
        btnTamTinh.Margin = new Padding(0, 0, 6, 0);
        btnTamTinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnTamTinh.Click += (_, _) => InTamTinh();

        var btnThanhToan = Theme.CreateButton("THANH TOÁN", Theme.Accent, Color.White, 44, 8);
        btnThanhToan.Dock = DockStyle.Fill;
        btnThanhToan.Margin = Padding.Empty;
        btnThanhToan.Click += (_, _) => ThanhToan();

        paymentActions.Controls.Add(btnChuyenBan, 0, 0);
        paymentActions.Controls.Add(btnGopBan, 1, 0);
        paymentActions.Controls.Add(btnTamTinh, 2, 0);
        paymentActions.Controls.Add(btnThanhToan, 3, 0);

        rightLayout.Controls.Add(orderHeader, 0, 0);
        rightLayout.Controls.Add(_grid, 0, 2);
        rightLayout.Controls.Add(rowActions, 0, 4);
        rightLayout.Controls.Add(totals, 0, 6);
        rightLayout.Controls.Add(paymentActions, 0, 8);
        rightCard.Controls.Add(rightLayout);

        body.Controls.Add(leftCard, 0, 0);
        body.Controls.Add(rightCard, 1, 0);

        Controls.Add(body);
        Controls.Add(header);

        LoadDanhMuc();
        BuildMenu();
        RefreshOrder();

        FormClosing += GoiMonForm_FormClosing;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        };
    }

    private void LoadDanhMuc()
    {
        _cboLoai.Items.Clear();
        _cboLoai.Items.Add("Tất cả loại");
        foreach (var loai in _data.LayThucDon(true).Select(m => m.Loai).Distinct())
        {
            _cboLoai.Items.Add(loai);
        }

        _cboLoai.SelectedIndex = 0;
    }

    private void BuildMenu()
    {
        _flowMenu.SuspendLayout();
        foreach (Control control in _flowMenu.Controls)
        {
            control.Dispose();
        }

        _flowMenu.Controls.Clear();

        string loai = _cboLoai.SelectedItem?.ToString() ?? "Tất cả loại";
        string tuKhoa = _txtTim.Text.Trim();

        var monAns = _data.LayThucDon(true);
        if (loai != "Tất cả loại")
        {
            monAns = monAns.Where(m => m.Loai == loai).ToList();
        }

        if (tuKhoa.Length > 0)
        {
            monAns = monAns.Where(m => m.Ten.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        foreach (var mon in monAns)
        {
            var card = new MonAnCard(mon);
            card.Click += (_, _) => ThemMon(mon);
            _flowMenu.Controls.Add(card);
        }

        if (monAns.Count == 0)
        {
            var empty = Theme.CreateLabel("Không tìm thấy món phù hợp.", Theme.FontBase, Theme.Muted, ContentAlignment.MiddleCenter);
            empty.Size = new Size(440, 80);
            empty.Margin = new Padding(4, 20, 0, 0);
            _flowMenu.Controls.Add(empty);
        }

        _flowMenu.ResumeLayout();
    }

    private void ThemMon(MonAn mon)
    {
        int soLuong = (int)_numSoLuong.Value;
        _data.ThemMon(_hoaDon, mon, soLuong);
        _numSoLuong.Value = 1;
        RefreshOrder();
    }

    private void RefreshOrder()
    {
        int? dangChon = _grid.CurrentRow?.Tag as int?;

        _grid.Rows.Clear();
        foreach (var dong in _hoaDon.ChiTiet)
        {
            int index = _grid.Rows.Add(
                dong.TenMon,
                dong.SoLuong,
                Theme.Tien(dong.DonGia),
                Theme.Tien(dong.ThanhTien),
                dong.GhiChu);
            _grid.Rows[index].Tag = dong.Id;
        }

        if (dangChon.HasValue)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.Tag is int id && id == dangChon.Value)
                {
                    row.Selected = true;
                    _grid.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        RefreshTotals();
    }

    private void RefreshTotals()
    {
        _lblTamTinh.Text = Theme.Tien(_hoaDon.TamTinh);
        _lblGiamGia.Text = "-" + Theme.Tien(_hoaDon.TienGiam);
        _lblVAT.Text = "+" + Theme.Tien(_hoaDon.TienVAT);
        _lblTong.Text = Theme.Tien(_hoaDon.TongThanhToan);
        _lblSoMon.Text = $"{_hoaDon.TongSoMon} món  ·  {_hoaDon.ChiTiet.Count} dòng";

        _dangCapNhat = true;
        _numGiamGia.Value = Math.Clamp(_hoaDon.GiamGiaPhanTram, 0, 100);
        _numVAT.Value = Math.Clamp(_hoaDon.VATPhanTram, 0, 100);
        _dangCapNhat = false;
    }

    private void ApDungChietKhau()
    {
        if (_dangCapNhat)
        {
            return;
        }

        _data.CapNhatChietKhau(_hoaDon, _numGiamGia.Value, _numVAT.Value);
        RefreshTotals();
    }

    private ChiTietHoaDon? LayDongDangChon()
    {
        if (_grid.CurrentRow?.Tag is not int id)
        {
            return null;
        }

        return _hoaDon.ChiTiet.FirstOrDefault(c => c.Id == id);
    }

    private void DoiSoLuong(int delta)
    {
        var dong = LayDongDangChon();
        if (dong == null)
        {
            MessageBox.Show("Hãy chọn một món trong order trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _data.CapNhatSoLuong(_hoaDon, dong.Id, dong.SoLuong + delta);
        RefreshOrder();
    }

    private void SuaGhiChu()
    {
        var dong = LayDongDangChon();
        if (dong == null)
        {
            MessageBox.Show("Hãy chọn một món trong order trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var ghiChu = PromptDialog.Show(this, "Ghi chú món", $"Ghi chú cho \"{dong.TenMon}\":", dong.GhiChu);
        if (ghiChu != null)
        {
            _data.CapNhatGhiChu(_hoaDon, dong.Id, ghiChu);
            RefreshOrder();
        }
    }

    private void XoaMon()
    {
        var dong = LayDongDangChon();
        if (dong == null)
        {
            MessageBox.Show("Hãy chọn một món trong order trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Xóa \"{dong.TenMon}\" khỏi order?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _data.XoaChiTiet(_hoaDon, dong.Id);
            RefreshOrder();
        }
    }

    private void ChuyenBan()
    {
        var danhSach = _data.LayBanTrong(_ban.Id);
        if (danhSach.Count == 0)
        {
            MessageBox.Show("Hiện không còn bàn trống để chuyển đến.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new ChonBanDialog(
            danhSach,
            "Chuyển bàn",
            $"Chọn bàn trống để chuyển order của {_ban.Ten} sang.");
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.BanDuocChon == null)
        {
            return;
        }

        try
        {
            var dich = dialog.BanDuocChon;
            _data.ChuyenBan(_ban.Id, dich.Id, false);
            _daChuyenBan = true;
            MessageBox.Show($"Đã chuyển order sang {dich.Ten}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void GopBan()
    {
        var danhSach = _data.LayBanCoKhach(_ban.Id);
        if (danhSach.Count == 0)
        {
            MessageBox.Show("Không có bàn nào khác đang có khách để gộp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new ChonBanDialog(
            danhSach,
            "Gộp bàn",
            $"Order của {_ban.Ten} sẽ được gộp vào bàn được chọn.");
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.BanDuocChon == null)
        {
            return;
        }

        try
        {
            var dich = dialog.BanDuocChon;
            _data.ChuyenBan(_ban.Id, dich.Id, true);
            _daChuyenBan = true;
            MessageBox.Show($"Đã gộp order vào {dich.Ten}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể gộp bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void InTamTinh()
    {
        if (_hoaDon.ChiTiet.Count == 0)
        {
            MessageBox.Show("Bàn chưa gọi món nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new InvoiceForm(_hoaDon, tamTinh: true);
        form.ShowDialog(this);
    }

    private void ThanhToan()
    {
        if (_hoaDon.ChiTiet.Count == 0)
        {
            MessageBox.Show("Bàn chưa gọi món nào nên chưa thể thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string noiDung =
            $"Bàn: {_ban.Ten}\n" +
            $"Số món: {_hoaDon.TongSoMon}\n" +
            $"Tạm tính: {Theme.Tien(_hoaDon.TamTinh)}\n" +
            $"Giảm giá: -{Theme.Tien(_hoaDon.TienGiam)}\n" +
            $"VAT: +{Theme.Tien(_hoaDon.TienVAT)}\n\n" +
            $"TỔNG THANH TOÁN: {Theme.Tien(_hoaDon.TongThanhToan)}\n\n" +
            "Xác nhận khách đã thanh toán?";

        if (MessageBox.Show(noiDung, "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _data.ThanhToan(_hoaDon, _numGiamGia.Value, _numVAT.Value);
            _daThanhToan = true;

            using var form = new InvoiceForm(_hoaDon, tamTinh: false);
            form.ShowDialog(this);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Thanh toán thất bại.\n\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GoiMonForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_daThanhToan && !_daChuyenBan)
        {
            try
            {
                _data.HuyHoaDonNeuRong(_hoaDon.Id);
            }
            catch
            {
                // Không chặn việc đóng form nếu lỗi lưu dữ liệu.
            }
        }
    }
}
