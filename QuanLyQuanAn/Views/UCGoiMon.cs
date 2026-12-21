using System.Globalization;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCGoiMon : UserControl
{
    private sealed record Mon(int Id, string Ten, decimal Gia, string Loai,
        decimal GiaGoc = 0, string NhanKm = "", int? KhuyenMaiId = null);

    private sealed record ComboItem(int KhuyenMaiId, string Ten, decimal Gia,
        string ChiTietMon, decimal GiaGoc, decimal TietKiem);

    private sealed class DongOrder
    {
        public int MonAnId { get; init; }
        public string GhiChu { get; set; } = "";
        public string TrangThai { get; set; } = "ChoCheBien";
        public int? KhuyenMaiId { get; init; }
        public string ComboChiTiet { get; init; } = "";
        public string NhanKm { get; init; } = "";
    }

    private static readonly string[] LoaiMon =
    {
        "Tất cả", "Khai vị", "Món chính", "Món nước", "Đồ uống", "Tráng miệng", "Combo"
    };

    private const string ChipCombo = "Combo";

    private readonly DataService _data = new();
    private List<Mon> _thucDon = new();
    private List<ComboItem> _combos = new();
    private Dictionary<int, KmMonAn> _kmMonAn = new();

    private string _loaiDangChon = "Tất cả";
    private bool _ngoaiTuyen;
    private bool _dangNap;
    private int _banId;
    private string _tenBan = "";

    /// <summary>Báo cho MainForm biết dữ liệu bàn/hóa đơn đã thay đổi.</summary>
    public event EventHandler? DuLieuThayDoi;

    /// <summary>Đã thanh toán xong, cần quay về sơ đồ bàn.</summary>
    public event EventHandler? DaThanhToan;

    /// <summary>Order vừa được chuyển/gộp sang bàn khác, cần mở bàn đó.</summary>
    public event EventHandler<BanSoDo>? MoBanKhac;

    /// <summary>Bấm nút quay về sơ đồ bàn.</summary>
    public event EventHandler? QuayVe;

    public UCGoiMon()
    {
        _dangNap = true;
        InitializeComponent();
        var vi = new CultureInfo("vi-VN");
        colDonGia.DefaultCellStyle.FormatProvider = vi;
        colThanhTien.DefaultCellStyle.FormatProvider = vi;

        // Giảm giá và VAT chỉ hiển thị, không cho sửa khi gọi món.
        txtGiamGia.ReadOnly = true;
        txtVat.ReadOnly = true;
        txtGiamGia.TabStop = false;
        txtVat.TabStop = false;

        TaoChipLoai();
        _dangNap = false;

        NapThucDon();
        TaoDanhSachMon();
        NapTuyChonGhiChu();
        TinhTien();

        dgvOrder.SelectionChanged += DgvOrder_SelectionChanged;
        txtGhiChu.TextChanged += TxtGhiChu_TextChanged;
        txtGhiChu.Leave += (_, _) => LuuOrder();
    }
    public void NapBan(int banId, string tenBan, string khuVuc, int soCho, bool coKhach)
    {
        _banId = banId;
        _tenBan = tenBan;

        lblBanInfo.Text = $"{tenBan} · {khuVuc} · {soCho} chỗ";
        lblOrderTitle.Text = "Order " + tenBan.ToLowerInvariant();

        NapTuyChonGhiChu();

        _dangNap = true;
        dgvOrder.Rows.Clear();
        txtGhiChu.Clear();
        txtGiamGia.Text = "0";
        txtVat.Text = "8";
        numSoNguoi.Value = 1;
        cboGhiChuNhanh.SelectedIndex = 0;
        _dangNap = false;

        if (!_ngoaiTuyen)
        {
            try
            {
                var hoaDon = _data.LayHoaDonDangMo(banId);
                if (hoaDon != null)
                {
                    _dangNap = true;
                    txtGiamGia.Text = hoaDon.GiamGiaPhanTram.ToString("0.##");
                    txtVat.Text = hoaDon.VatphanTram.ToString("0.##");
                    numSoNguoi.Value = hoaDon.SoNguoi >= 1 ? hoaDon.SoNguoi : 1;

                    foreach (var ct in hoaDon.ChiTietHoaDons.OrderBy(c => c.Id))
                    {
                        var nhanKm = "";
                        if (!string.IsNullOrEmpty(ct.ComboChiTiet))
                            nhanKm = "Combo";
                        else if (ct.KhuyenMaiId != null &&
                                 _kmMonAn.TryGetValue(ct.MonAnId, out var km))
                            nhanKm = km.NhanNgan;

                        var dong = new DongOrder
                        {
                            MonAnId = ct.MonAnId,
                            GhiChu = ct.GhiChu,
                            TrangThai = ct.TrangThaiMon,
                            KhuyenMaiId = ct.KhuyenMaiId,
                            ComboChiTiet = ct.ComboChiTiet ?? "",
                            NhanKm = nhanKm
                        };
                        var chiSo = dgvOrder.Rows.Add(ct.TenMon, ct.SoLuong,
                            ct.DonGia, ct.DonGia * ct.SoLuong, TrangThaiText(ct.TrangThaiMon));
                        dgvOrder.Rows[chiSo].Tag = dong;
                    }

                    _dangNap = false;
                }
            }
            catch (Exception ex)
            {
                _dangNap = false;
                MessageBox.Show("Không tải được order của bàn.\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        TinhTien();
    }

    private void NapThucDon()
    {
        if (DataService.CoKetNoi())
        {
            try
            {
                _kmMonAn = _data.LayKhuyenMaiMonAnDangApDung();
                NapCombos();

                _thucDon = _data.LayThucDon(true)
                    .Select(m => _kmMonAn.TryGetValue(m.Id, out var km)
                        ? new Mon(m.Id, m.Ten, km.GiaSauGiam, m.Loai, m.DonGia, km.Nhan,
                            km.KhuyenMaiId)
                        : new Mon(m.Id, m.Ten, m.DonGia, m.Loai))
                    .ToList();
                _ngoaiTuyen = false;
                return;
            }
            catch
            {
                // Rơi xuống dùng thực đơn mẫu.
            }
        }

        _ngoaiTuyen = true;
        NapThucDonMau();
    }

    /// <summary>Tải các combo đang áp dụng, lọc theo số người của bàn.</summary>
    private void NapCombos()
    {
        if (_ngoaiTuyen)
        {
            _combos = new List<ComboItem>();
            return;
        }

        try
        {
            _combos = _data.LayComboDangApDung(null, (int)numSoNguoi.Value)
                .Select(c => new ComboItem(c.KhuyenMaiId, c.Ten, c.GiaCombo,
                    c.ChiTietMon, c.TongGiaMonAn, c.TietKiem))
                .ToList();
        }
        catch
        {
            _combos = new List<ComboItem>();
        }
    }

    private void NapThucDonMau()
    {
        _thucDon = new List<Mon>
        {
            new(1, "Chả giò chiên", 45000, "Khai vị"),
            new(2, "Gỏi cuốn tôm thịt", 40000, "Khai vị"),
            new(3, "Bánh xèo miền Tây", 55000, "Khai vị"),
            new(4, "Cơm tấm sườn bì", 65000, "Món chính"),
            new(5, "Cơm gà xối mỡ", 55000, "Món chính"),
            new(6, "Mì xào hải sản", 65000, "Món chính"),
            new(7, "Lẩu Thái hải sản", 189000, "Món chính"),
            new(8, "Phở bò tái nạm", 55000, "Món nước"),
            new(9, "Bún bò Huế", 50000, "Món nước"),
            new(10, "Hủ tiếu Nam Vang", 50000, "Món nước"),
            new(11, "Bún chả Hà Nội", 50000, "Món nước"),
            new(12, "Trà đá", 5000, "Đồ uống"),
            new(13, "Trà chanh sả", 20000, "Đồ uống"),
            new(14, "Cà phê sữa đá", 25000, "Đồ uống"),
            new(15, "Nước ngọt lon", 15000, "Đồ uống"),
            new(16, "Bia Sài Gòn", 20000, "Đồ uống"),
            new(17, "Chè ba màu", 25000, "Tráng miệng"),
            new(18, "Bánh flan caramel", 20000, "Tráng miệng")
        };
    }

    private void NapTuyChonGhiChu()
    {
        cboGhiChuNhanh.Items.Clear();
        cboGhiChuNhanh.Items.Add("Ghi chú nhanh...");

        try
        {
            foreach (var tc in _data.LayTuyChonGhiChu())
                cboGhiChuNhanh.Items.Add(tc.Ten);
        }
        catch
        {
            // Không có kết nối: vẫn cho nhập ghi chú tay.
        }

        cboGhiChuNhanh.SelectedIndex = 0;
    }

    private static string TrangThaiText(string? trangThai) => trangThai switch
    {
        "SanSang" => "Sẵn sàng",
        "DaPhucVu" => "Đã phục vụ",
        _ => "Chờ chế biến"
    };

    private void TaoChipLoai()
    {
        flpLoai.Controls.Clear();

        foreach (var loai in LoaiMon)
        {
            var chip = new Button
            {
                Text = loai,
                AutoSize = true,
                Height = 28,
                Margin = new Padding(0, 0, 4, 0),
                Padding = new Padding(8, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Font = Theme.F(8.2f, loai == _loaiDangChon ? FontStyle.Bold : FontStyle.Regular),
                BackColor = loai == _loaiDangChon ? Theme.Orange : Color.FromArgb(241, 245, 249),
                ForeColor = loai == _loaiDangChon ? Color.White : Theme.Navy3,
                Cursor = Cursors.Hand,
                Tag = loai
            };
            chip.FlatAppearance.BorderSize = 0;
            chip.Click += ChipLoai_Click;
            flpLoai.Controls.Add(chip);
        }
    }

    private void ChipLoai_Click(object? sender, EventArgs e)
    {
        if (sender is not Button chip || chip.Tag is not string loai) return;

        _loaiDangChon = loai;
        foreach (Button b in flpLoai.Controls)
        {
            var active = (string?)b.Tag == loai;
            b.BackColor = active ? Theme.Orange : Color.FromArgb(241, 245, 249);
            b.ForeColor = active ? Color.White : Theme.Navy3;
            b.Font = Theme.F(8.2f, active ? FontStyle.Bold : FontStyle.Regular);
        }

        LocMon();
    }

    private void TaoDanhSachMon()
    {
        flpMon.Controls.Clear();

        foreach (var mon in _thucDon)
            flpMon.Controls.Add(TaoTheMon(mon));

        foreach (var combo in _combos)
            flpMon.Controls.Add(TaoTheCombo(combo));

        lblSoMon.Text = _loaiDangChon == ChipCombo
            ? $"{_combos.Count} combo"
            : $"{_thucDon.Count} món";

        LocMon();
    }

    private static Label TaoNutThem(Point viTri) => new()
    {
        Text = "+",
        Size = new Size(24, 24),
        Location = viTri,
        BackColor = Theme.OrangeSoft,
        ForeColor = Theme.Orange,
        Font = Theme.F(11f, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter,
        Cursor = Cursors.Hand
    };

    /// <summary>Giá niêm yết gạch ngang, dùng cho món/combo đang có khuyến mãi.</summary>
    private static Label TaoGiaGoc(string gia)
    {
        var lbl = Theme.Label(gia + "đ", 8f, Theme.Muted);
        lbl.AutoSize = false;
        lbl.Size = new Size(56, 16);
        lbl.TextAlign = ContentAlignment.MiddleLeft;

        lbl.Paint += (_, e) =>
        {
            var chu = e.Graphics.MeasureString(lbl.Text, lbl.Font);
            using var pen = new Pen(Theme.Muted);
            var y = chu.Height / 2f;
            e.Graphics.DrawLine(pen, 0, y, chu.Width, y);
        };

        return lbl;
    }

    private Panel TaoTheMon(Mon mon)
    {
        var coKm = mon.KhuyenMaiId != null;

        var the = new Panel
        {
            Size = new Size(190, 88),
            BackColor = Theme.Card,
            Margin = new Padding(0, 0, 8, 8),
            Cursor = Cursors.Hand,
            Tag = mon
        };

        var lblTen = Theme.Label(mon.Ten, 9f, Theme.TextColor, FontStyle.Bold);
        lblTen.Location = new Point(10, 6);
        lblTen.Size = new Size(170, 32);
        lblTen.AutoSize = false;
        lblTen.AutoEllipsis = true;

        if (coKm)
        {
            var lblBadge = new Label
            {
                Text = mon.NhanKm,
                Location = new Point(10, 38),
                Size = new Size(92, 18),
                BackColor = Theme.RedSoft,
                ForeColor = Theme.Red,
                Font = Theme.F(7.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            the.Controls.Add(lblBadge);
        }

        var lblGia = Theme.Label(mon.Gia.ToString("N0") + "đ", 10f,
            Theme.OrangeDark, FontStyle.Bold);
        lblGia.Location = new Point(10, coKm ? 60 : 44);

        var lblThem = TaoNutThem(new Point(158, coKm ? 56 : 40));

        the.Controls.Add(lblThem);
        the.Controls.Add(lblGia);

        if (coKm)
        {
            var lblGiaGoc = TaoGiaGoc(mon.GiaGoc.ToString("N0"));
            lblGiaGoc.Location = new Point(100, 62);
            the.Controls.Add(lblGiaGoc);
        }

        the.Controls.Add(lblTen);

        the.Click += TheMon_Click;
        foreach (Control c in the.Controls)
            c.Click += TheMon_Click;

        return the;
    }

    private Panel TaoTheCombo(ComboItem combo)
    {
        var the = new Panel
        {
            Size = new Size(190, 112),
            BackColor = Theme.Card,
            Margin = new Padding(0, 0, 8, 8),
            Cursor = Cursors.Hand,
            Tag = combo
        };

        var lblTen = Theme.Label(combo.Ten, 9f, Theme.TextColor, FontStyle.Bold);
        lblTen.Location = new Point(10, 6);
        lblTen.Size = new Size(170, 28);
        lblTen.AutoSize = false;
        lblTen.AutoEllipsis = true;

        var lblChiTiet = Theme.Label(combo.ChiTietMon, 8f, Theme.Muted);
        lblChiTiet.Location = new Point(10, 34);
        lblChiTiet.Size = new Size(170, 28);
        lblChiTiet.AutoSize = false;
        lblChiTiet.AutoEllipsis = true;

        var lblGia = Theme.Label(combo.Gia.ToString("N0") + "đ", 10f,
            Theme.OrangeDark, FontStyle.Bold);
        lblGia.Location = new Point(10, 68);

        var lblGiaGoc = TaoGiaGoc(combo.GiaGoc.ToString("N0"));
        lblGiaGoc.Location = new Point(95, 70);

        var lblTietKiem = Theme.Label("Tiết kiệm " + combo.TietKiem.ToString("N0") + "đ",
            8f, Theme.Green, FontStyle.Bold);
        lblTietKiem.Location = new Point(10, 92);

        var lblThem = TaoNutThem(new Point(158, 64));

        the.Controls.Add(lblThem);
        the.Controls.Add(lblTietKiem);
        the.Controls.Add(lblGiaGoc);
        the.Controls.Add(lblGia);
        the.Controls.Add(lblChiTiet);
        the.Controls.Add(lblTen);

        the.Click += TheCombo_Click;
        foreach (Control c in the.Controls)
            c.Click += TheCombo_Click;

        return the;
    }

    private void TheMon_Click(object? sender, EventArgs e)
    {
        var control = sender as Control;
        var the = control as Panel ?? control?.Parent as Panel;
        if (the?.Tag is not Mon mon) return;

        foreach (DataGridViewRow row in dgvOrder.Rows)
        {
            if (row.IsNewRow) continue;

            if (row.Tag is DongOrder dong && dong.MonAnId == mon.Id)
            {
                var sl = Convert.ToInt32(row.Cells["colSL"].Value ?? 0) + 1;
                row.Cells["colSL"].Value = sl;
                TinhTien();
                LuuOrder();
                return;
            }
        }

        var chiSo = dgvOrder.Rows.Add(mon.Ten, 1, mon.Gia, mon.Gia, "Chờ chế biến");
        dgvOrder.Rows[chiSo].Tag = new DongOrder
        {
            MonAnId = mon.Id,
            KhuyenMaiId = mon.KhuyenMaiId,
            NhanKm = _kmMonAn.TryGetValue(mon.Id, out var km) ? km.NhanNgan : ""
        };
        dgvOrder.CurrentCell = dgvOrder.Rows[chiSo].Cells["colTen"];

        TinhTien();
        LuuOrder();
    }

    private void TheCombo_Click(object? sender, EventArgs e)
    {
        var control = sender as Control;
        var the = control as Panel ?? control?.Parent as Panel;
        if (the?.Tag is not ComboItem combo) return;

        foreach (DataGridViewRow row in dgvOrder.Rows)
        {
            if (row.IsNewRow) continue;

            if (row.Tag is DongOrder dong &&
                dong.ComboChiTiet.Length > 0 &&
                dong.KhuyenMaiId == combo.KhuyenMaiId)
            {
                var sl = Convert.ToInt32(row.Cells["colSL"].Value ?? 0) + 1;
                row.Cells["colSL"].Value = sl;
                TinhTien();
                LuuOrder();
                return;
            }
        }

        var chiSo = dgvOrder.Rows.Add(combo.Ten, 1, combo.Gia, combo.Gia, "Chờ chế biến");
        dgvOrder.Rows[chiSo].Tag = new DongOrder
        {
            MonAnId = 0,
            KhuyenMaiId = combo.KhuyenMaiId,
            ComboChiTiet = combo.ChiTietMon,
            NhanKm = "Combo"
        };
        dgvOrder.CurrentCell = dgvOrder.Rows[chiSo].Cells["colTen"];

        TinhTien();
        LuuOrder();
    }

    private void LocMon()
    {
        var tuKhoa = txtTimMon.Text.Trim().ToLowerInvariant();

        foreach (Panel the in flpMon.Controls)
        {
            var ten = the.Tag switch
            {
                Mon mon => mon.Ten,
                ComboItem combo => combo.Ten,
                _ => ""
            };

            var khopLoai = the.Tag switch
            {
                Mon mon => _loaiDangChon != ChipCombo &&
                           (_loaiDangChon == "Tất cả" || mon.Loai == _loaiDangChon),
                ComboItem => _loaiDangChon == ChipCombo,
                _ => false
            };

            var khopTen = string.IsNullOrEmpty(tuKhoa) ||
                          ten.ToLowerInvariant().Contains(tuKhoa);

            the.Visible = khopLoai && khopTen;
        }

        lblSoMon.Text = _loaiDangChon == ChipCombo
            ? $"{_combos.Count} combo"
            : $"{_thucDon.Count} món";
    }

    private void txtTimMon_TextChanged(object? sender, EventArgs e) => LocMon();

    private void TinhTien()
    {
        decimal tamTinh = 0;
        var soDong = 0;

        foreach (DataGridViewRow row in dgvOrder.Rows)
        {
            if (row.IsNewRow) continue;

            var soLuong = Convert.ToInt32(row.Cells["colSL"].Value ?? 0);
            var donGia = Convert.ToDecimal(row.Cells["colDonGia"].Value ?? 0m);
            var thanhTien = soLuong * donGia;

            row.Cells["colThanhTien"].Value = thanhTien;
            tamTinh += thanhTien;
            soDong++;
        }

        var giamGia = DocPhanTram(txtGiamGia.Text);
        var vat = DocPhanTram(txtVat.Text);
        var tong = tamTinh * (1 - giamGia / 100m) * (1 + vat / 100m);

        lblTamTinh.Text = tamTinh.ToString("N0") + "đ";
        lblTong.Text = Math.Round(tong, 0, MidpointRounding.AwayFromZero).ToString("N0") + "đ";
        lblMonOrder.Text = $"{soDong} món";
    }

    private static decimal DocPhanTram(string text)
    {
        return decimal.TryParse(text.Replace("%", "").Trim(), out var value)
            ? Math.Clamp(value, 0, 100)
            : 0;
    }

    private void txtGiamGia_TextChanged(object? sender, EventArgs e) => TinhTien();

    private void txtVat_TextChanged(object? sender, EventArgs e) => TinhTien();

    private void btnTang_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        var sl = Convert.ToInt32(dgvOrder.CurrentRow.Cells["colSL"].Value ?? 0) + 1;
        dgvOrder.CurrentRow.Cells["colSL"].Value = sl;
        TinhTien();
        LuuOrder();
    }

    private void btnGiam_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        var sl = Convert.ToInt32(dgvOrder.CurrentRow.Cells["colSL"].Value ?? 0);
        if (sl <= 1) return;
        dgvOrder.CurrentRow.Cells["colSL"].Value = sl - 1;
        TinhTien();
        LuuOrder();
    }

    private void btnXoaMon_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        dgvOrder.Rows.Remove(dgvOrder.CurrentRow);
        TinhTien();
        LuuOrder();
    }

    private void DgvOrder_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow)
        {
            _dangNap = true;
            txtGhiChu.Clear();
            _dangNap = false;
            return;
        }

        _dangNap = true;
        txtGhiChu.Text = dgvOrder.CurrentRow.Tag is DongOrder dong ? dong.GhiChu : "";
        _dangNap = false;
    }

    private void TxtGhiChu_TextChanged(object? sender, EventArgs e)
    {
        if (_dangNap) return;
        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow) return;
        if (dgvOrder.CurrentRow.Tag is DongOrder dong) dong.GhiChu = txtGhiChu.Text.Trim();
    }

    private void cboGhiChuNhanh_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dangNap || cboGhiChuNhanh.SelectedIndex <= 0) return;

        if (dgvOrder.CurrentRow == null || dgvOrder.CurrentRow.IsNewRow)
        {
            cboGhiChuNhanh.SelectedIndex = 0;
            return;
        }

        var ghiChu = cboGhiChuNhanh.SelectedItem?.ToString() ?? "";
        if (ghiChu.Length == 0)
        {
            cboGhiChuNhanh.SelectedIndex = 0;
            return;
        }

        var hienTai = txtGhiChu.Text.Trim();
        var ds = hienTai.Length == 0
            ? new List<string>()
            : hienTai.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        if (!ds.Contains(ghiChu)) ds.Add(ghiChu);

        txtGhiChu.Text = string.Join(", ", ds);
        cboGhiChuNhanh.SelectedIndex = 0;
        LuuOrder();
    }

    private void numSoNguoi_ValueChanged(object? sender, EventArgs e)
    {
        if (_dangNap) return;

        NapCombos();
        TaoDanhSachMon();
        TinhTien();
        LuuOrder();
    }

    private void btnQuayVe_Click(object? sender, EventArgs e)
    {
        LuuOrder();
        QuayVe?.Invoke(this, EventArgs.Empty);
    }

    private void dgvOrder_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var tenCot = dgvOrder.Columns[e.ColumnIndex].Name;

        if (tenCot == "colTen")
        {
            var dong = dgvOrder.Rows[e.RowIndex].Tag as DongOrder;
            if (dong == null || dong.NhanKm.Length == 0) return;

            e.Value = $"{dgvOrder.Rows[e.RowIndex].Cells["colTen"].Value} ({dong.NhanKm})";
            if (e.CellStyle != null) e.CellStyle.ForeColor = Theme.OrangeDark;
            return;
        }

        if (tenCot != "colTrangThai") return;

        var trangThai = (dgvOrder.Rows[e.RowIndex].Tag as DongOrder)?.TrangThai ?? "ChoCheBien";
        e.Value = TrangThaiText(trangThai);
        if (e.CellStyle == null) return;

        e.CellStyle.ForeColor = trangThai switch
        {
            "SanSang" => Theme.Green,
            "DaPhucVu" => Theme.Muted,
            _ => Theme.OrangeDark
        };
    }

    private List<ChiTietMoi> DocOrder()
    {
        var ds = new List<ChiTietMoi>();

        foreach (DataGridViewRow row in dgvOrder.Rows)
        {
            if (row.IsNewRow) continue;

            var soLuong = Convert.ToInt32(row.Cells["colSL"].Value ?? 0);
            if (soLuong <= 0) continue;

            var tenMon = row.Cells["colTen"].Value?.ToString() ?? "";
            var donGia = Convert.ToDecimal(row.Cells["colDonGia"].Value ?? 0m);
            var dong = row.Tag as DongOrder;

            ds.Add(new ChiTietMoi(
                dong?.MonAnId ?? 0,
                tenMon,
                donGia,
                soLuong,
                dong?.GhiChu ?? "",
                dong?.TrangThai ?? "ChoCheBien",
                dong?.KhuyenMaiId,
                dong?.ComboChiTiet ?? ""));
        }

        return ds;
    }

    private void LuuOrder()
    {
        if (_ngoaiTuyen || _banId <= 0) return;

        var kq = _data.LuuOrder(_banId, DocPhanTram(txtGiamGia.Text),
            DocPhanTram(txtVat.Text), DocOrder(), (int)numSoNguoi.Value);

        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không lưu được order",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DuLieuThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private HoaDonPrinter.DuLieuIn TaoDuLieuIn(string tieuDe)
    {
        return new HoaDonPrinter.DuLieuIn(
            tieuDe,
            _tenBan,
            DateTime.Now,
            string.IsNullOrWhiteSpace(Session.HoTen) ? "Nhân viên" : Session.HoTen,
            DocOrder()
                .Select(c => new HoaDonPrinter.DongIn(c.TenMon, c.SoLuong, c.DonGia,
                    c.ComboChiTiet))
                .ToList(),
            DocPhanTram(txtGiamGia.Text),
            DocPhanTram(txtVat.Text),
            "");
    }

    private void btnInTamTinh_Click(object? sender, EventArgs e)
    {
        if (dgvOrder.Rows.Count == 0)
        {
            MessageBox.Show("Bàn chưa có món nào để in tạm tính.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        HoaDonPrinter.XemTruoc(TaoDuLieuIn("Phiếu tạm tính"));
    }

    private void btnDoiBan_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        // Lưu giảm giá / VAT hiện tại trước khi chuyển.
        LuuOrder();

        var dsTrong = _data.LaySoDoBan()
            .Where(b => b.BanId != _banId && !b.CoKhach)
            .ToList();

        if (dsTrong.Count == 0)
        {
            MessageBox.Show("Không có bàn trống nào để chuyển.",
                "Không thể đổi bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new FormChonBan("Đổi bàn",
            "Chọn bàn trống để chuyển order hiện tại.", dsTrong);

        if (form.ShowDialog(this) != DialogResult.OK || form.BanChon == null) return;

        var kq = _data.ChuyenBan(_banId, form.BanChon.BanId);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không đổi được bàn",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dich = _data.LaySoDoBan().FirstOrDefault(b => b.BanId == form.BanChon.BanId);
        if (dich != null)
        {
            MoBanKhac?.Invoke(this, dich);
        }

        DuLieuThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void btnGopBan_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        LuuOrder();

        var dsKhac = _data.LaySoDoBan()
            .Where(b => b.BanId != _banId)
            .ToList();

        if (dsKhac.Count == 0)
        {
            MessageBox.Show("Không có bàn nào khác để gộp.",
                "Không thể gộp bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new FormChonBan("Gộp bàn",
            $"Gộp order của {_tenBan} vào bàn được chọn.", dsKhac);

        if (form.ShowDialog(this) != DialogResult.OK || form.BanChon == null) return;

        var kq = _data.GopBan(_banId, form.BanChon.BanId);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không gộp được bàn",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(kq.Loi, "Thành công", MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        var dich = _data.LaySoDoBan().FirstOrDefault(b => b.BanId == form.BanChon.BanId);
        if (dich != null)
        {
            MoBanKhac?.Invoke(this, dich);
        }

        DuLieuThayDoi?.Invoke(this, EventArgs.Empty);
    }

    private void btnThanhToan_Click(object? sender, EventArgs e)
    {
        if (!KiemTraKetNoi()) return;

        if (dgvOrder.Rows.Count == 0)
        {
            MessageBox.Show("Bàn chưa có món nào để thanh toán.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        LuuOrder();

        var tamTinh = DocOrder().Sum(c => c.SoLuong * c.DonGia);

        List<KhuyenMai> khuyenMais;
        CauHinhThanhToan cauHinh;

        try
        {
            khuyenMais = _data.LayKhuyenMaiDangApDung(null, (int)numSoNguoi.Value);
            cauHinh = _data.LayCauHinhThanhToan();
        }
        catch
        {
            khuyenMais = new List<KhuyenMai>();
            cauHinh = new CauHinhThanhToan();
        }

        using var form = new FormThanhToan(tamTinh, DocPhanTram(txtGiamGia.Text),
            DocPhanTram(txtVat.Text), khuyenMais, cauHinh, _tenBan);

        if (form.ShowDialog(this) != DialogResult.OK) return;

        var kq = _data.ThanhToan(_banId, form.GiamGiaPhanTram, form.VatPhanTram, "",
            form.KhuyenMaiChon?.Id, form.TienKhuyenMai, form.PhuongThuc,
            (int)numSoNguoi.Value);

        if (!kq.Ok || kq.HoaDon == null)
        {
            MessageBox.Show(kq.Loi, "Không thanh toán được",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var hoaDon = kq.HoaDon;

        MessageBox.Show(
            $"Đã thanh toán {_tenBan}.\nTổng cộng: " +
            DataService.TinhTong(hoaDon.ChiTietHoaDons, hoaDon.GiamGiaPhanTram,
                hoaDon.VatphanTram, hoaDon.TienKhuyenMai).ToString("N0") + "đ\n" +
            "Hình thức: " + hoaDon.PhuongThucThanhToan,
            "Thanh toán thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

        var hoiIn = MessageBox.Show("In hóa đơn cho khách?", "In hóa đơn",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (hoiIn == DialogResult.Yes)
        {
            var duLieu = new HoaDonPrinter.DuLieuIn(
                "Hóa đơn thanh toán",
                hoaDon.TenBan,
                hoaDon.ThoiGianThanhToan ?? DateTime.Now,
                string.IsNullOrWhiteSpace(Session.HoTen) ? "Nhân viên" : Session.HoTen,
                hoaDon.ChiTietHoaDons
                    .Select(c => new HoaDonPrinter.DongIn(c.TenMon, c.SoLuong, c.DonGia,
                        c.ComboChiTiet ?? ""))
                    .ToList(),
                hoaDon.GiamGiaPhanTram,
                hoaDon.VatphanTram,
                hoaDon.GhiChu,
                hoaDon.TienKhuyenMai,
                hoaDon.PhuongThucThanhToan);

            HoaDonPrinter.XemTruoc(duLieu);
        }

        dgvOrder.Rows.Clear();
        TinhTien();

        DuLieuThayDoi?.Invoke(this, EventArgs.Empty);
        DaThanhToan?.Invoke(this, EventArgs.Empty);
    }

    private bool KiemTraKetNoi()
    {
        if (!_ngoaiTuyen) return true;

        MessageBox.Show("Cần kết nối cơ sở dữ liệu để dùng chức năng này.",
            "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }
}