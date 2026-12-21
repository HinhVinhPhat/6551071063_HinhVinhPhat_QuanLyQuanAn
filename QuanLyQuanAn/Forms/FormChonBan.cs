using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Forms;

/// <summary>Hộp thoại chọn một bàn trống để chuyển / gộp order.</summary>
public partial class FormChonBan : Form
{
    private sealed record LuaChon(BanSoDo Ban)
    {
        public override string ToString()
            => $"{Ban.TenBan} · {Ban.KhuVuc} · {Ban.SoCho} chỗ";
    }

    public BanSoDo? BanChon { get; private set; }

    public FormChonBan() : this("Chọn bàn", "", Array.Empty<BanSoDo>())
    {
    }

    public FormChonBan(string tieuDe, string moTa, IEnumerable<BanSoDo> danhSach)
    {
        InitializeComponent();

        Text = tieuDe;
        _lblTitle.Text = tieuDe;
        _lblMoTa.Text = moTa;

        _cbo.Items.AddRange(danhSach.Select(b => (object)new LuaChon(b)).ToArray());
        if (_cbo.Items.Count > 0) _cbo.SelectedIndex = 0;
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
