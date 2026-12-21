using System.Globalization;
using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

public partial class UCThucDon : UserControl
{
    private static readonly string[] LoaiMon =
    {
        "Khai vị", "Món chính", "Món nước", "Đồ uống", "Tráng miệng"
    };

    private readonly DataService _data = new();
    private bool _ngoaiTuyen;
    private int _dangChonId;
    private List<MonAn> _dsMon = new();
    private Dictionary<int, decimal> _doanhThu = new();

    private const string SapXepMa = "Mã tăng dần";
    private const string SapXepDoanhThuCao = "Doanh thu cao nhất";
    private const string SapXepDoanhThuThap = "Doanh thu thấp nhất";
    private const string SapXepTen = "Tên A → Z";

    public UCThucDon()
    {
        InitializeComponent();

        colDonGia.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");
        colDoanhThu.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");

        cboLoai.Items.AddRange(LoaiMon);
        cboLoai.SelectedIndex = 0;

        cboLocLoai.Items.Add("Tất cả loại");
        cboLocLoai.Items.AddRange(LoaiMon);
        cboLocLoai.SelectedIndex = 0;

        cboSapXep.Items.AddRange(new object[]
        {
            SapXepMa, SapXepDoanhThuCao, SapXepDoanhThuThap, SapXepTen
        });
        cboSapXep.SelectedIndex = 0;

        NapDuLieu();
    }

    /// <summary>Tải lại thực đơn từ cơ sở dữ liệu.</summary>
    public void NapDuLieu()
    {
        dgvMon.Rows.Clear();
        _doanhThu = new Dictionary<int, decimal>();

        if (DataService.CoKetNoi())
        {
            try
            {
                _dsMon = _data.LayThucDon();
                _doanhThu = _data.LayDoanhThuTheoMon();
                _ngoaiTuyen = false;
            }
            catch
            {
                _ngoaiTuyen = true;
                _dsMon = TaoDuLieuMau();
            }
        }
        else
        {
            _ngoaiTuyen = true;
            _dsMon = TaoDuLieuMau();
        }

        VeLuoi();
    }

    /// <summary>Đổ danh sách món lên lưới theo kiểu sắp xếp đang chọn.</summary>
    private void VeLuoi()
    {
        var sapXep = cboSapXep.SelectedItem?.ToString() ?? SapXepMa;

        IEnumerable<MonAn> ds = sapXep switch
        {
            SapXepDoanhThuCao => _dsMon
                .OrderByDescending(m => DoanhThuCua(m.Id))
                .ThenBy(m => m.Id),
            SapXepDoanhThuThap => _dsMon
                .OrderBy(m => DoanhThuCua(m.Id))
                .ThenBy(m => m.Id),
            SapXepTen => _dsMon
                .OrderBy(m => m.Ten, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(m => m.Id),
            _ => _dsMon.OrderBy(m => m.Id)
        };

        dgvMon.Rows.Clear();

        foreach (var mon in ds)
        {
            dgvMon.Rows.Add(mon.Id, mon.Ten, mon.Loai, mon.DonGia, mon.DonVi,
                DoanhThuCua(mon.Id), mon.DangBan ? "Đang bán" : "Ngừng bán");
        }

        txtTimMon_TextChanged(this, EventArgs.Empty);

        dgvMon.ClearSelection();

        DataGridViewRow? dongDau = null;
        foreach (DataGridViewRow row in dgvMon.Rows)
        {
            if (row.IsNewRow || !row.Visible) continue;
            dongDau = row;
            break;
        }

        if (dongDau != null)
        {
            dongDau.Selected = true;
            dgvMon.CurrentCell = dongDau.Cells["colMa"];
        }
        else
        {
            _dangChonId = 0;
            lblDangChon.Text = "Chưa chọn món";
        }
    }

    private decimal DoanhThuCua(int monId)
        => _doanhThu.TryGetValue(monId, out var tien) ? tien : 0;

    private static List<MonAn> TaoDuLieuMau()
    {
        return new List<MonAn>
        {
            new() { Id = 1, Ten = "Chả giò chiên", Loai = "Khai vị", DonGia = 45000, DonVi = "Phần", DangBan = true },
            new() { Id = 2, Ten = "Gỏi cuốn tôm thịt", Loai = "Khai vị", DonGia = 40000, DonVi = "Phần", DangBan = true },
            new() { Id = 3, Ten = "Bánh xèo miền Tây", Loai = "Khai vị", DonGia = 55000, DonVi = "Cái", DangBan = true },
            new() { Id = 4, Ten = "Cơm tấm sườn bì", Loai = "Món chính", DonGia = 65000, DonVi = "Phần", DangBan = true },
            new() { Id = 5, Ten = "Cơm gà xối mỡ", Loai = "Món chính", DonGia = 55000, DonVi = "Phần", DangBan = true },
            new() { Id = 6, Ten = "Mì xào hải sản", Loai = "Món chính", DonGia = 65000, DonVi = "Phần", DangBan = true },
            new() { Id = 7, Ten = "Lẩu Thái hải sản", Loai = "Món chính", DonGia = 189000, DonVi = "Nồi", DangBan = true },
            new() { Id = 8, Ten = "Phở bò tái nạm", Loai = "Món nước", DonGia = 55000, DonVi = "Tô", DangBan = true },
            new() { Id = 9, Ten = "Bún bò Huế", Loai = "Món nước", DonGia = 50000, DonVi = "Tô", DangBan = true },
            new() { Id = 10, Ten = "Hủ tiếu Nam Vang", Loai = "Món nước", DonGia = 50000, DonVi = "Tô", DangBan = true },
            new() { Id = 11, Ten = "Bún chả Hà Nội", Loai = "Món nước", DonGia = 50000, DonVi = "Phần", DangBan = true },
            new() { Id = 12, Ten = "Trà đá", Loai = "Đồ uống", DonGia = 5000, DonVi = "Ly", DangBan = false },
            new() { Id = 13, Ten = "Trà chanh sả", Loai = "Đồ uống", DonGia = 20000, DonVi = "Ly", DangBan = true },
            new() { Id = 14, Ten = "Cà phê sữa đá", Loai = "Đồ uống", DonGia = 25000, DonVi = "Ly", DangBan = true },
            new() { Id = 15, Ten = "Nước ngọt lon", Loai = "Đồ uống", DonGia = 15000, DonVi = "Lon", DangBan = true },
            new() { Id = 16, Ten = "Bia Sài Gòn", Loai = "Đồ uống", DonGia = 20000, DonVi = "Chai", DangBan = true },
            new() { Id = 17, Ten = "Chè ba màu", Loai = "Tráng miệng", DonGia = 25000, DonVi = "Ly", DangBan = true },
            new() { Id = 18, Ten = "Bánh flan caramel", Loai = "Tráng miệng", DonGia = 20000, DonVi = "Cái", DangBan = true }
        };
    }

    private void dgvMon_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvMon.CurrentRow == null)
        {
            _dangChonId = 0;
            lblDangChon.Text = "Chưa chọn món";
            return;
        }

        var row = dgvMon.CurrentRow;
        _dangChonId = Convert.ToInt32(row.Cells["colMa"].Value ?? 0);

        lblDangChon.Text = "Đang chọn #" + _dangChonId;
        txtTenMon.Text = row.Cells["colTen"].Value?.ToString();
        cboLoai.SelectedItem = row.Cells["colLoai"].Value?.ToString();
        txtDonGia.Text = row.Cells["colDonGia"].Value is decimal gia
            ? gia.ToString("N0")
            : row.Cells["colDonGia"].Value?.ToString();
        txtDonVi.Text = row.Cells["colDonVi"].Value?.ToString();
        chkDangBan.Checked = row.Cells["colTrangThai"].Value?.ToString() == "Đang bán";
    }

    private void btnThemMon_Click(object? sender, EventArgs e)
    {
        dgvMon.ClearSelection();
        _dangChonId = 0;
        lblDangChon.Text = "Món mới";
        txtTenMon.Clear();
        txtDonGia.Clear();
        txtDonVi.Clear();
        cboLoai.SelectedIndex = 0;
        chkDangBan.Checked = true;
        txtTenMon.Focus();
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenMon.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
        {
            MessageBox.Show("Vui lòng nhập tên món và đơn giá.",
                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_ngoaiTuyen)
        {
            MessageBox.Show("Cần kết nối cơ sở dữ liệu để lưu món.",
                "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var mon = new MonAn
        {
            Id = _dangChonId,
            Ten = txtTenMon.Text.Trim(),
            Loai = cboLoai.SelectedItem?.ToString() ?? "Món chính",
            DonGia = DocTien(txtDonGia.Text),
            DonVi = txtDonVi.Text.Trim(),
            DangBan = chkDangBan.Checked
        };

        if (mon.DonVi.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập đơn vị tính.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDonVi.Focus();
            return;
        }

        var kq = _data.LuuMon(mon);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không lưu được món",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(kq.Loi, "Thành công", MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        NapDuLieu();
    }

    private static decimal DocTien(string text)
    {
        var chuSo = new string(text.Where(char.IsDigit).ToArray());
        return decimal.TryParse(chuSo, out var gia) ? gia : 0;
    }

    private void btnXoaMon_Click(object? sender, EventArgs e)
    {
        if (_dangChonId <= 0)
        {
            MessageBox.Show("Vui lòng chọn món cần xóa.",
                "Chưa chọn món", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_ngoaiTuyen)
        {
            MessageBox.Show("Cần kết nối cơ sở dữ liệu để xóa món.",
                "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var traLoi = MessageBox.Show($"Xóa món \"{txtTenMon.Text}\"?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (traLoi != DialogResult.Yes) return;

        var kq = _data.XoaMon(_dangChonId);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không xóa được món",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    private void btnNgungBan_Click(object? sender, EventArgs e)
    {
        if (_dangChonId <= 0)
        {
            MessageBox.Show("Vui lòng chọn món cần đổi trạng thái.",
                "Chưa chọn món", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_ngoaiTuyen)
        {
            MessageBox.Show("Cần kết nối cơ sở dữ liệu để đổi trạng thái món.",
                "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = dgvMon.CurrentRow;
        if (row == null) return;

        var dangBan = row.Cells["colTrangThai"].Value?.ToString() == "Đang bán";

        var kq = _data.DoiTrangThaiMon(_dangChonId, !dangBan);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không đổi được trạng thái",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    private void txtTimMon_TextChanged(object? sender, EventArgs e)
    {
        var tuKhoa = txtTimMon.Text.Trim().ToLowerInvariant();
        dgvMon.CurrentCell = null;

        foreach (DataGridViewRow row in dgvMon.Rows)
        {
            if (row.IsNewRow) continue;

            var ten = row.Cells["colTen"].Value?.ToString()?.ToLowerInvariant() ?? "";
            var loai = row.Cells["colLoai"].Value?.ToString();
            var khopLoai = cboLocLoai.SelectedIndex <= 0 || loai == cboLocLoai.SelectedItem?.ToString();
            row.Visible = khopLoai && (string.IsNullOrEmpty(tuKhoa) || ten.Contains(tuKhoa));
        }
    }

    private void cboLocLoai_SelectedIndexChanged(object? sender, EventArgs e) => txtTimMon_TextChanged(sender, e);

    private void cboSapXep_SelectedIndexChanged(object? sender, EventArgs e) => VeLuoi();

    private void dgvMon_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvMon.Columns[e.ColumnIndex].Name != "colTrangThai" || e.Value == null || e.CellStyle == null) return;

        var dangBan = e.Value.ToString() == "Đang bán";
        e.CellStyle.ForeColor = dangBan ? Color.FromArgb(4, 120, 87) : Theme.Red;
        e.CellStyle.Font = Theme.F(8.5f, FontStyle.Bold);
    }

    public void ApDungPhanQuyen()
    {
        var laQuanLy = Session.LaQuanLy;

        btnThemMon.Visible = laQuanLy;
        btnXoaMon.Visible = laQuanLy;
        btnNgungBan.Visible = laQuanLy;
        pnlForm.Visible = laQuanLy;

        tlpBody.ColumnStyles[0].Width = laQuanLy ? 64F : 100F;
        tlpBody.ColumnStyles[1].Width = laQuanLy ? 36F : 0F;
    }
}
