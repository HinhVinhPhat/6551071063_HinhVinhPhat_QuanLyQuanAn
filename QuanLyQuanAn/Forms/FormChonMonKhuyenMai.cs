using QuanLyQuanAn.Models;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

/// <summary>
/// Hộp thoại chọn món áp dụng cho khuyến mãi theo món hoặc chọn thành phần của combo.
/// </summary>
public class FormChonMonKhuyenMai : Form
{
    private readonly DataGridView _dgv = new();
    private readonly TextBox _txtTim = Theme.Input();
    private readonly bool _choPhepSoLuong;

    /// <summary>Các món đã chọn (mã món, số lượng).</summary>
    public List<(int MonAnId, int SoLuong)> MonDaChon { get; private set; } = new();

    public FormChonMonKhuyenMai(string tieuDe, bool choPhepSoLuong,
        IEnumerable<MonAn> monAns, IEnumerable<(int MonAnId, int SoLuong)> daChon)
    {
        _choPhepSoLuong = choPhepSoLuong;

        Text = tieuDe;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(720, 580);
        BackColor = Color.White;
        Font = Theme.F(9.5f);

        var lblTieuDe = Theme.Label(tieuDe, 14f, Theme.TextColor, FontStyle.Bold);
        lblTieuDe.Location = new Point(24, 18);

        var lblMoTa = Theme.Label(
            _choPhepSoLuong
                ? "Tick món thành phần và nhập số lượng của từng món trong combo."
                : "Tick những món được áp dụng khuyến mãi.",
            9f, Theme.Muted);
        lblMoTa.Location = new Point(24, 46);

        _txtTim.Location = new Point(24, 76);
        _txtTim.Size = new Size(320, 30);
        _txtTim.PlaceholderText = "Tìm món...";
        _txtTim.TextChanged += (_, _) => LocMon();

        DungLuoi();

        var pnlMon = new Panel
        {
            Location = new Point(24, 112),
            Size = new Size(672, 392),
            BackColor = Color.White
        };
        pnlMon.Controls.Add(_dgv);

        var btnXacNhan = Theme.Primary("Xác nhận", 42);
        btnXacNhan.Size = new Size(140, 42);
        btnXacNhan.Location = new Point(552, 516);
        btnXacNhan.Click += BtnXacNhan_Click;

        var btnHuy = Theme.Secondary("Hủy", 42);
        btnHuy.Size = new Size(110, 42);
        btnHuy.Location = new Point(432, 516);
        btnHuy.DialogResult = DialogResult.Cancel;

        var btnBoChon = Theme.Secondary("Bỏ chọn tất cả", 42);
        btnBoChon.Size = new Size(150, 42);
        btnBoChon.Location = new Point(24, 516);
        btnBoChon.Click += (_, _) =>
        {
            foreach (DataGridViewRow row in _dgv.Rows)
                row.Cells["colChon"].Value = false;
        };

        Controls.AddRange(new Control[]
        {
            lblTieuDe, lblMoTa, _txtTim, pnlMon, btnXacNhan, btnHuy, btnBoChon
        });

        AcceptButton = btnXacNhan;
        CancelButton = btnHuy;

        NapMon(monAns, daChon);
    }

    private void DungLuoi()
    {
        _dgv.Dock = DockStyle.Fill;
        _dgv.AllowUserToAddRows = false;
        _dgv.AllowUserToDeleteRows = false;
        _dgv.AllowUserToResizeRows = false;
        _dgv.ReadOnly = false;
        _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.RowHeadersVisible = false;
        _dgv.BackgroundColor = Color.White;
        _dgv.BorderStyle = BorderStyle.None;
        _dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgv.EnableHeadersVisualStyles = false;
        _dgv.GridColor = Theme.Line;
        _dgv.ColumnHeadersHeight = 36;
        _dgv.RowTemplate.Height = 34;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Theme.Muted,
            Font = Theme.F(8.5f, FontStyle.Bold)
        };
        _dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = Theme.F(9.5f),
            ForeColor = Theme.TextColor,
            SelectionBackColor = Theme.OrangeSoft,
            SelectionForeColor = Theme.TextColor,
            Padding = new Padding(4, 0, 4, 0)
        };

        _dgv.Columns.Add(new DataGridViewCheckBoxColumn
        {
            Name = "colChon",
            HeaderText = "Chọn",
            FillWeight = 10,
            ReadOnly = false
        });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colTen",
            HeaderText = "Món",
            FillWeight = 42,
            ReadOnly = true
        });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colLoai",
            HeaderText = "Loại",
            FillWeight = 22,
            ReadOnly = true
        });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colGia",
            HeaderText = "Giá",
            FillWeight = 14,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0"
            }
        });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSl",
            HeaderText = "SL",
            FillWeight = 12,
            ReadOnly = !_choPhepSoLuong,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });

        _dgv.CellEndEdit += (_, e) =>
        {
            if (e.RowIndex < 0 || _dgv.Columns[e.ColumnIndex].Name != "colSl") return;

            var cell = _dgv.Rows[e.RowIndex].Cells["colSl"];
            var value = Convert.ToInt32(cell.Value ?? 0);
            cell.Value = Math.Max(1, value);
        };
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
