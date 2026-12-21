using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Forms;

/// <summary>
/// Hộp thoại chọn món áp dụng cho khuyến mãi theo món hoặc chọn thành phần của combo.
/// </summary>
public partial class FormChonMonKhuyenMai : Form
{
    private bool _choPhepSoLuong;

    /// <summary>Các món đã chọn (mã món, số lượng).</summary>
    public List<(int MonAnId, int SoLuong)> MonDaChon { get; private set; } = new();

    public FormChonMonKhuyenMai()
        : this("Chọn món khuyến mãi", false, Array.Empty<MonAn>(),
            Array.Empty<(int MonAnId, int SoLuong)>())
    {
    }

    public FormChonMonKhuyenMai(string tieuDe, bool choPhepSoLuong,
        IEnumerable<MonAn> monAns, IEnumerable<(int MonAnId, int SoLuong)> daChon)
    {
        _choPhepSoLuong = choPhepSoLuong;
        InitializeComponent();

        Text = tieuDe;
        _lblTieuDe.Text = tieuDe;
        _lblMoTa.Text = _choPhepSoLuong
            ? "Tick món thành phần và nhập số lượng của từng món trong combo."
            : "Tick những món được áp dụng khuyến mãi.";
        _dgv.Columns["colSl"].ReadOnly = !_choPhepSoLuong;

        NapMon(monAns, daChon);
    }

    private void TxtTim_TextChanged(object? sender, EventArgs e)
    {
        LocMon();
    }

    private void Dgv_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _dgv.Columns[e.ColumnIndex].Name != "colSl") return;

        var cell = _dgv.Rows[e.RowIndex].Cells["colSl"];
        var value = Convert.ToInt32(cell.Value ?? 0);
        cell.Value = Math.Max(1, value);
    }

    private void BtnBoChon_Click(object? sender, EventArgs e)
    {
        foreach (DataGridViewRow row in _dgv.Rows)
            row.Cells["colChon"].Value = false;
    }

    private void NapMon(IEnumerable<MonAn> monAns, IEnumerable<(int MonAnId, int SoLuong)> daChon)
    {
        var daChonMap = daChon.ToDictionary(x => x.MonAnId, x => x.SoLuong);

        _dgv.Rows.Clear();

        foreach (var mon in monAns.OrderBy(m => m.Loai).ThenBy(m => m.Ten))
        {
            var chon = daChonMap.ContainsKey(mon.Id);
            var soLuong = daChonMap.TryGetValue(mon.Id, out var sl) ? sl : 1;

            var chiSo = _dgv.Rows.Add(chon, mon.Ten, mon.Loai, mon.DonGia, soLuong);
            _dgv.Rows[chiSo].Tag = mon.Id;
        }
    }

    private void LocMon()
    {
        var tuKhoa = _txtTim.Text.Trim().ToLowerInvariant();

        foreach (DataGridViewRow row in _dgv.Rows)
        {
            var ten = row.Cells["colTen"].Value?.ToString() ?? "";
            row.Visible = tuKhoa.Length == 0 || ten.ToLowerInvariant().Contains(tuKhoa);
        }
    }

    private void BtnXacNhan_Click(object? sender, EventArgs e)
    {
        var ds = new List<(int MonAnId, int SoLuong)>();

        foreach (DataGridViewRow row in _dgv.Rows)
        {
            if (row.Cells["colChon"].Value is not true) continue;
            if (row.Tag is not int monAnId) continue;

            var soLuong = 1;
            if (_choPhepSoLuong)
                soLuong = Math.Max(1, Convert.ToInt32(row.Cells["colSl"].Value ?? 1));

            ds.Add((monAnId, soLuong));
        }

        MonDaChon = ds;
        DialogResult = DialogResult.OK;
        Close();
    }
}
