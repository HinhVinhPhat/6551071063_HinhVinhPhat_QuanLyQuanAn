using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Views;

/// <summary>Tab quản trị tài khoản nhân viên.</summary>
public partial class UCTaiKhoan : UserControl
{
    private int _id;

    /// <summary>Báo số tài khoản đang chờ xác nhận.</summary>
    public event Action<int>? SoChoDuyetThayDoi;

    public UCTaiKhoan()
    {
        InitializeComponent();
        Dock = DockStyle.Fill;
        GanSuKien();
        LamTrong();
    }

    private void GanSuKien()
    {
        _btnThem.Click += (_, _) => LamTrong();
        _btnXacNhan.Click += (_, _) => VoiDongChon(() => TaiKhoanService.DoiTrangThai(_id, "HoatDong"));
        _btnKhoa.Click += (_, _) => VoiDongChon(() => TaiKhoanService.DoiTrangThai(_id, "Khoa"));
        _btnXoa.Click += (_, _) => XoaTaiKhoan();
        _btnTaiLai.Click += (_, _) => NapDuLieu();
        _btnLuu.Click += (_, _) => Luu();
        _luoi.SelectionChanged += (_, _) => HienDongChon();
    }

    private void Luu()
    {
        BaoKetQua(_id == 0
            ? TaiKhoanService.Them(_txtHoTen.Text, _txtTen.Text, _txtMatKhau.Text, _cboVaiTro.Text)
            : TaiKhoanService.Sua(_id, _txtHoTen.Text, _cboVaiTro.Text, _txtMatKhau.Text));
    }

    public void NapDuLieu()
    {
        if (!Session.LaQuanLy || !DataService.CoKetNoi()) return;

        try
        {
            var ds = TaiKhoanService.LayDanhSach();
            _luoi.Rows.Clear();

            foreach (var tk in ds)
            {
                var trangThai = tk.TrangThai switch
                {
                    "ChoDuyet" => "Chờ xác nhận",
                    "Khoa" => "Đã khóa",
                    _ => "Đang hoạt động"
                };
                var i = _luoi.Rows.Add(tk.HoTen, tk.TenDangNhap, tk.VaiTro, trangThai,
                    tk.NgayTao.ToString("dd/MM/yyyy"));
                _luoi.Rows[i].Tag = tk;
            }

            LamTrong();
            SoChoDuyetThayDoi?.Invoke(ds.Count(x => x.TrangThai == "ChoDuyet"));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được danh sách tài khoản.\n" + ex.Message,
                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LamTrong()
    {
        _luoi.CurrentCell = null;
        _luoi.ClearSelection();
        _id = 0;
        _lblDangChon.Text = "Tài khoản mới";
        _txtHoTen.Clear();
        _txtTen.Clear();
        _txtMatKhau.Clear();
        _txtTen.ReadOnly = false;
        _cboVaiTro.SelectedIndex = 0;
    }

    private void HienDongChon()
    {
        if (_luoi.CurrentRow?.Tag is not TaiKhoan tk) return;

        _id = tk.Id;
        _lblDangChon.Text = "Đang chọn #" + tk.Id;
        _txtHoTen.Text = tk.HoTen;
        _txtTen.Text = tk.TenDangNhap;
        _txtTen.ReadOnly = true;
        _txtMatKhau.Clear();
        _cboVaiTro.SelectedItem = tk.VaiTro;
    }

    private void XoaTaiKhoan() => VoiDongChon(() =>
        MessageBox.Show($"Xóa tài khoản \"{_txtTen.Text}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes
            ? TaiKhoanService.Xoa(_id)
            : (false, ""));

    private void VoiDongChon(Func<(bool Ok, string Loi)> viec)
    {
        if (_id <= 0)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản.", "Chưa chọn");
            return;
        }

        BaoKetQua(viec());
    }

    private void BaoKetQua((bool Ok, string Loi) kq)
    {
        if (kq.Loi.Length == 0) return;

        MessageBox.Show(kq.Loi, kq.Ok ? "Thành công" : "Không thực hiện được",
            MessageBoxButtons.OK, kq.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (kq.Ok) NapDuLieu();
    }
}