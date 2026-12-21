using System.ComponentModel;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

/// <summary>
/// Màn hình bếp: hiển thị các món của bàn đang chờ chế biến và cho phép
/// chuyển sang trạng thái "Sẵn sàng" để nhân viên mang lên.
/// </summary>
public partial class UCBep : UserControl
{
    private readonly DataService _data = new();
    private bool _chiChoCheBien = true;

    public UCBep()
    {
        InitializeComponent();
        GanSuKien();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            return;

        _timer.Start();
        NapDuLieu();
    }

    /// <summary>Gắn sự kiện cho các control đã tạo trong Designer.</summary>
    private void GanSuKien()
    {
        _cboLoc.SelectedIndexChanged += (_, _) =>
        {
            _chiChoCheBien = _cboLoc.SelectedIndex == 0;
            NapDuLieu();
        };

        _btnSanSang.Click += (_, _) => DoiTrangThai("SanSang");
        _btnDaPhucVu.Click += (_, _) => DoiTrangThai("DaPhucVu");
        _btnNap.Click += (_, _) => NapDuLieu();

        _dgv.CellFormatting += Dgv_CellFormatting;
        _dgv.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) DoiTrangThai("SanSang");
        };

        _timer.Tick += (_, _) => { if (Visible) NapDuLieu(); };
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
            MessageBox.Show("Cần kết nối cơ sở dữ liệu để dùng chức năng này.",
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
            _lblThongKe.Text = "Chưa kết nối cơ sở dữ liệu.";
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
}
