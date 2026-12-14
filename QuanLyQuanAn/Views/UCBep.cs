using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình bếp: hiển thị các món của bàn đang chờ chế biến và cho phép
/// chuyển sang trạng thái "Sẵn sàng" để nhân viên mang lên.
/// </summary>
public class UCBep : UserControl
{
    private readonly DataService _data = new();
    private readonly DataGridView _dgv = new();
    private readonly Label _lblThongKe = Theme.Label("", 9f, Theme.Muted);
    private readonly ComboBox _cboLoc = new();
    private readonly System.Windows.Forms.Timer _timer = new();
    private bool _chiChoCheBien = true;

    public UCBep()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(20);

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 118, BackColor = Theme.Background };

        var lblTitle = Theme.Label("Bếp · Món đang chế biến", 15f, Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(2, 4);

        _lblThongKe.Location = new Point(2, 40);

        _cboLoc.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoc.Font = Theme.F(9.5f);
        _cboLoc.Location = new Point(0, 72);
        _cboLoc.Size = new Size(180, 30);
        _cboLoc.Items.AddRange(new object[] { "Chờ chế biến", "Tất cả món" });
        _cboLoc.SelectedIndex = 0;
        _cboLoc.SelectedIndexChanged += (_, _) =>
        {
            _chiChoCheBien = _cboLoc.SelectedIndex == 0;
            NapDuLieu();
        };

        var btnSanSang = Theme.Primary("Đánh dấu sẵn sàng", 38);
        btnSanSang.Location = new Point(190, 68);
        btnSanSang.Size = new Size(180, 38);
        btnSanSang.Click += (_, _) => DoiTrangThai("SanSang");

        var btnDaPhucVu = Theme.Secondary("Đã phục vụ", 38);
        btnDaPhucVu.Location = new Point(380, 68);
        btnDaPhucVu.Size = new Size(130, 38);
        btnDaPhucVu.Click += (_, _) => DoiTrangThai("DaPhucVu");

        var btnNap = Theme.Secondary("Tải lại", 38);
        btnNap.Location = new Point(520, 68);
        btnNap.Size = new Size(100, 38);
        btnNap.Click += (_, _) => NapDuLieu();

        pnlTop.Controls.AddRange(new Control[]
        {
            lblTitle, _lblThongKe, _cboLoc, btnSanSang, btnDaPhucVu, btnNap
        });

        DungLuoi();

        Controls.Add(_dgv);
        Controls.Add(pnlTop);

        _timer.Interval = 10000;
        _timer.Tick += (_, _) => { if (Visible) NapDuLieu(); };
        _timer.Start();

        NapDuLieu();
    }

    private void DungLuoi()
    {
        _dgv.Dock = DockStyle.Fill;
        _dgv.AllowUserToAddRows = false;
        _dgv.AllowUserToDeleteRows = false;
        _dgv.AllowUserToResizeRows = false;
        _dgv.ReadOnly = true;
        _dgv.MultiSelect = false;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.RowHeadersVisible = false;
        _dgv.BackgroundColor = Color.White;
        _dgv.BorderStyle = BorderStyle.None;
        _dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _dgv.EnableHeadersVisualStyles = false;
        _dgv.GridColor = Theme.Line;
        _dgv.ColumnHeadersHeight = 38;
        _dgv.RowTemplate.Height = 38;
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
            Padding = new Padding(6, 0, 6, 0)
        };

        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBan", HeaderText = "Bàn", FillWeight = 14 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMon", HeaderText = "Món", FillWeight = 32 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSl", HeaderText = "SL", FillWeight = 8 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGhiChu", HeaderText = "Ghi chú", FillWeight = 24 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGio", HeaderText = "Giờ gọi", FillWeight = 10 });
        _dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTrangThai", HeaderText = "Trạng thái", FillWeight = 14 });

        _dgv.Columns["colSl"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        _dgv.Columns["colGio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        _dgv.Columns["colTrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        _dgv.CellFormatting += Dgv_CellFormatting;
        _dgv.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) DoiTrangThai("SanSang");
        };
    }

    private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _dgv.Columns[e.ColumnIndex].Name != "colTrangThai") return;

        var trangThai = (_dgv.Rows[e.RowIndex].Tag as MonBep)?.TrangThai ?? "ChoCheBien";
        e.Value = TrangThaiText(trangThai);
        if (e.CellStyle == null) return;

        e.CellStyle.ForeColor = trangThai switch
        {
            "SanSang" => Theme.Green,
            "DaPhucVu" => Theme.Muted,
            _ => Theme.OrangeDark
        };
        e.CellStyle.Font = Theme.F(9f, FontStyle.Bold);
    }

    private static string TrangThaiText(string? trangThai) => trangThai switch
    {
        "SanSang" => "Sẵn sàng",
        "DaPhucVu" => "Đã phục vụ",
        _ => "Chờ chế biến"
    };

    private void DoiTrangThai(string trangThai)
    {
        if (!DataService.CoKetNoi())
        {
            MessageBox.Show("Cần kết nối SQL Server để dùng chức năng này.",
                "Chưa kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_dgv.CurrentRow == null || _dgv.CurrentRow.IsNewRow)
        {
            MessageBox.Show("Vui lòng chọn món cần cập nhật.", "Chưa chọn",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_dgv.CurrentRow.Tag is not MonBep mon) return;

        var kq = _data.DoiTrangThaiMonCheBien(mon.ChiTietId, trangThai);
        if (!kq.Ok)
        {
            MessageBox.Show(kq.Loi, "Không cập nhật được",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NapDuLieu();
    }

    /// <summary>Tải lại danh sách món cho màn hình bếp.</summary>
    public void NapDuLieu()
    {
        if (!DataService.CoKetNoi())
        {
            _dgv.Rows.Clear();
            _lblThongKe.Text = "Chưa kết nối SQL Server.";
            _lblThongKe.ForeColor = Theme.Red;
            return;
        }

        try
        {
            var ds = _data.LayMonBep(_chiChoCheBien);

            _dgv.Rows.Clear();

            foreach (var mon in ds)
            {
                var ghiChu = mon.ComboChiTiet.Length > 0
                    ? mon.GhiChu.Length > 0
                        ? $"{mon.ComboChiTiet} · {mon.GhiChu}"
                        : mon.ComboChiTiet
                    : mon.GhiChu;

                var chiSo = _dgv.Rows.Add(mon.TenBan, mon.TenMon, mon.SoLuong,
                    ghiChu, mon.ThoiGianMo.ToString("HH:mm"),
                    TrangThaiText(mon.TrangThai));

                _dgv.Rows[chiSo].Tag = mon;
            }

            var cho = ds.Count(x => x.TrangThai == "ChoCheBien");
            var sanSang = ds.Count(x => x.TrangThai == "SanSang");

            _lblThongKe.ForeColor = Theme.Muted;
            _lblThongKe.Text = $"{cho} món đang chờ · {sanSang} món sẵn sàng · " +
                               "nhấp đúp một dòng để đánh dấu sẵn sàng";
        }
        catch (Exception ex)
        {
            _lblThongKe.Text = "Không tải được danh sách món.";
            _lblThongKe.ForeColor = Theme.Red;
            MessageBox.Show("Không tải được danh sách món cho bếp.\n" + ex.Message,
                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
        }

        base.Dispose(disposing);
    }
}
