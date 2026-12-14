using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

/// <summary>Hộp thoại chọn một bàn trống để chuyển / gộp order.</summary>
public class FormChonBan : Form
{
    private sealed record LuaChon(BanSoDo Ban)
    {
        public override string ToString()
            => $"{Ban.TenBan} · {Ban.KhuVuc} · {Ban.SoCho} chỗ";
    }

    private readonly ComboBox _cbo;

    public BanSoDo? BanChon { get; private set; }

    public FormChonBan(string tieuDe, string moTa, IEnumerable<BanSoDo> danhSach)
    {
        Text = tieuDe;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(420, 230);
        BackColor = Color.White;
        Font = Theme.F(9.5f);

        var lblTitle = Theme.Label(tieuDe, 15f, Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);

        var lblMoTa = Theme.Label(moTa, 9f, Theme.Muted);
        lblMoTa.Location = new Point(24, 56);
        lblMoTa.MaximumSize = new Size(372, 40);

        _cbo = new ComboBox
        {
            Location = new Point(24, 96),
            Size = new Size(372, 31),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Theme.F(10f)
        };
        _cbo.Items.AddRange(danhSach.Select(b => (object)new LuaChon(b)).ToArray());
        if (_cbo.Items.Count > 0) _cbo.SelectedIndex = 0;

        var btnHuy = Theme.Secondary("Hủy", 40);
        btnHuy.Location = new Point(210, 168);
        btnHuy.Size = new Size(90, 40);
        btnHuy.DialogResult = DialogResult.Cancel;

        var btnDongY = Theme.Primary("Đồng ý", 40);
        btnDongY.Location = new Point(306, 168);
        btnDongY.Size = new Size(90, 40);
        btnDongY.Click += BtnDongY_Click;

        Controls.AddRange(new Control[]
        {
            lblTitle, lblMoTa, _cbo, btnHuy, btnDongY
        });

        AcceptButton = btnDongY;
        CancelButton = btnHuy;
    }

    private void BtnDongY_Click(object? sender, EventArgs e)
    {
        if (_cbo.SelectedItem is not LuaChon luaChon)
        {
            MessageBox.Show("Vui lòng chọn bàn.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        BanChon = luaChon.Ban;
        DialogResult = DialogResult.OK;
        Close();
    }
}
