using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Forms;

/// <summary>
/// Hộp thoại chọn bàn đích khi chuyển bàn / gộp bàn.
/// </summary>
public class ChonBanDialog : Form
{
    private readonly DataGridView _grid;
    private readonly Button _btnXacNhan;

    public BanAn? BanDuocChon { get; private set; }

    public ChonBanDialog(IEnumerable<BanAn> danhSach, string tieuDe, string moTa)
    {
        Text = tieuDe;
        Size = new Size(660, 470);
        MinimumSize = new Size(560, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Theme.Background;
        Font = Theme.FontBase;

        var lblTieuDe = Theme.CreateLabel(tieuDe, Theme.FontH2, Theme.Text);
        lblTieuDe.SetBounds(22, 18, 600, 30);

        var lblMoTa = Theme.CreateLabel(moTa, Theme.FontSmall, Theme.Muted);
        lblMoTa.SetBounds(24, 50, 600, 22);

        _grid = new DataGridView
        {
            Location = new Point(22, 82),
            Size = new Size(600, 286),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        Theme.StyleGrid(_grid);
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ten", HeaderText = "Bàn", FillWeight = 30 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "KhuVuc", HeaderText = "Khu vực", FillWeight = 30 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoCho", HeaderText = "Số chỗ", FillWeight = 18 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TamTinh", HeaderText = "Tạm tính", FillWeight = 32 });
        _grid.Columns["Ten"]!.DefaultCellStyle.Font = Theme.FontBold;
        _grid.Columns["TamTinh"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        _grid.Columns["SoCho"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        foreach (var ban in danhSach)
        {
            var hoaDon = DataService.Instance.LayHoaDonDangMo(ban.Id);
            int rowIndex = _grid.Rows.Add(
                ban.Ten,
                ban.KhuVuc,
                ban.SoCho,
                hoaDon == null ? "—" : Theme.Tien(hoaDon.TamTinh));
            _grid.Rows[rowIndex].Tag = ban;
        }

        if (_grid.Rows.Count > 0)
        {
            _grid.Rows[0].Selected = true;
            _grid.CurrentCell = _grid.Rows[0].Cells[0];
        }

        var hint = Theme.CreateLabel("Mẹo: nhấn đúp chuột để chọn nhanh.", Theme.FontSmall, Theme.Muted);
        hint.SetBounds(22, 378, 300, 22);
        hint.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

        _btnXacNhan = Theme.CreateButton("Xác nhận", Theme.Accent, Color.White, 38, 8);
        _btnXacNhan.SetBounds(468, 372, 112, 38);
        _btnXacNhan.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        _btnXacNhan.Enabled = _grid.Rows.Count > 0;
        _btnXacNhan.Click += (_, _) => Chon();

        var btnHuy = Theme.CreateButton("Hủy", Color.White, Theme.Text, 38, 8, Theme.Border);
        btnHuy.SetBounds(366, 372, 92, 38);
        btnHuy.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        btnHuy.DialogResult = DialogResult.Cancel;

        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                Chon();
            }
        };

        Controls.Add(lblTieuDe);
        Controls.Add(lblMoTa);
        Controls.Add(_grid);
        Controls.Add(hint);
        Controls.Add(_btnXacNhan);
        Controls.Add(btnHuy);
        AcceptButton = _btnXacNhan;
        CancelButton = btnHuy;
    }

    private void Chon()
    {
        if (_grid.CurrentRow?.Tag is not BanAn ban)
        {
            return;
        }

        BanDuocChon = ban;
        DialogResult = DialogResult.OK;
        Close();
    }
}
