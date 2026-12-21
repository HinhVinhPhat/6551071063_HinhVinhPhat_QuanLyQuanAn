using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Forms;

/// <summary>Hộp thoại thêm / sửa bàn ăn.</summary>
public partial class FormBan : Form
{
    public FormBan() : this(null, Array.Empty<string>())
    {
    }

    public FormBan(BanAn? ban, IEnumerable<string> khuVuc)
    {
        InitializeComponent();

        Text = ban == null ? "Thêm bàn" : "Sửa bàn";
        _lblTitle.Text = Text;
        _cboKhuVuc.Items.AddRange(khuVuc.Cast<object>().ToArray());

        if (ban != null)
        {
            _txtTen.Text = ban.Ten;
            _cboKhuVuc.Text = ban.KhuVuc;
            _numSoCho.Value = Math.Clamp(ban.SoCho, 1, 50);
        }
        else if (_cboKhuVuc.Items.Count > 0)
        {
            _cboKhuVuc.SelectedIndex = 0;
        }
        else
        {
            _cboKhuVuc.Text = "Tầng trệt";
        }

        ActiveControl = _txtTen;
    }

    public string TenBan => _txtTen.Text.Trim();
    public string KhuVuc => (_cboKhuVuc.Text ?? "").Trim();
    public int SoCho => (int)_numSoCho.Value;

    private void BtnLuu_Click(object? sender, EventArgs e)
    {
        if (TenBan.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập tên bàn.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTen.Focus();
            return;
        }

        if (KhuVuc.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập khu vực.", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cboKhuVuc.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
