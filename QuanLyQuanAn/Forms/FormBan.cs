using QuanLyQuanAn.Models;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

/// <summary>Hộp thoại thêm / sửa bàn ăn.</summary>
public class FormBan : Form
{
    private readonly TextBox _txtTen;
    private readonly ComboBox _cboKhuVuc;
    private readonly NumericUpDown _numSoCho;

    public string TenBan => _txtTen.Text.Trim();
    public string KhuVuc => (_cboKhuVuc.Text ?? "").Trim();
    public int SoCho => (int)_numSoCho.Value;

    public FormBan(BanAn? ban, IEnumerable<string> khuVuc)
    {
        Text = ban == null ? "Thêm bàn" : "Sửa bàn";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(420, 310);
        BackColor = Color.White;
        Font = Theme.F(9.5f);

        var lblTitle = Theme.Label(Text, 15f, Theme.TextColor, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);

        var lblTen = Theme.Label("Tên bàn", 8.5f, Theme.Muted, FontStyle.Bold);
        lblTen.Location = new Point(24, 62);

        _txtTen = Theme.Input();
        _txtTen.Location = new Point(24, 84);
        _txtTen.Size = new Size(372, 30);

        var lblKhuVuc = Theme.Label("Khu vực", 8.5f, Theme.Muted, FontStyle.Bold);
        lblKhuVuc.Location = new Point(24, 126);

        _cboKhuVuc = new ComboBox
        {
            Location = new Point(24, 148),
            Size = new Size(372, 31),
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = Theme.F(10f)
        };
        _cboKhuVuc.Items.AddRange(khuVuc.Cast<object>().ToArray());

        var lblSoCho = Theme.Label("Số chỗ", 8.5f, Theme.Muted, FontStyle.Bold);
        lblSoCho.Location = new Point(24, 190);

        _numSoCho = new NumericUpDown
        {
            Location = new Point(24, 212),
            Size = new Size(120, 30),
            Minimum = 1,
            Maximum = 50,
            Value = 4,
            Font = Theme.F(10f)
        };

        var btnHuy = Theme.Secondary("Hủy", 40);
        btnHuy.Location = new Point(210, 258);
        btnHuy.Size = new Size(90, 40);
        btnHuy.DialogResult = DialogResult.Cancel;

        var btnLuu = Theme.Primary("Lưu bàn", 40);
        btnLuu.Location = new Point(306, 258);
        btnLuu.Size = new Size(90, 40);
        btnLuu.Click += BtnLuu_Click;

        Controls.AddRange(new Control[]
        {
            lblTitle, lblTen, _txtTen, lblKhuVuc, _cboKhuVuc,
            lblSoCho, _numSoCho, btnHuy, btnLuu
        });

        AcceptButton = btnLuu;
        CancelButton = btnHuy;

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
