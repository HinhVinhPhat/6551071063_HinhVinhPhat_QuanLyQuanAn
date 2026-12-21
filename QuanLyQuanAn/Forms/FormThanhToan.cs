using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn.Forms;

/// <summary>Hộp thoại thanh toán: khuyến mãi, VAT và hình thức thu tiền.</summary>
public partial class FormThanhToan : Form
{
    private sealed record LuaChonKhuyenMai(KhuyenMai? Km)
    {
        public override string ToString()
        {
            if (Km == null) return "Không áp dụng";

            return Km.LoaiGiam == "PhanTram"
                ? $"{Km.Ten} (-{Km.GiaTri:0.##}%)"
                : $"{Km.Ten} (-{Km.GiaTri:N0}đ)";
        }
    }

    private readonly decimal _tamTinh;
    private readonly CauHinhThanhToan _cauHinh;
    private readonly string _tenBan;

    public decimal GiamGiaPhanTram { get; private set; }
    public decimal VatPhanTram { get; private set; }
    public KhuyenMai? KhuyenMaiChon { get; private set; }
    public decimal TienKhuyenMai { get; private set; }
    public string PhuongThuc { get; private set; } = "Tiền mặt";

    private decimal TongHienTai { get; set; }

    public FormThanhToan()
        : this(0m, 0m, 0m, Array.Empty<KhuyenMai>(), new CauHinhThanhToan(), "")
    {
    }

    public FormThanhToan(decimal tamTinh, decimal giamGia, decimal vat,
        IReadOnlyList<KhuyenMai> khuyenMais, CauHinhThanhToan cauHinh,
        string tenBan)
    {
        _tamTinh = tamTinh;
        _cauHinh = cauHinh;
        _tenBan = tenBan;

        InitializeComponent();

        _lblTitle.Text = "Thanh toán · " + tenBan;
        _lblTamTinhGiaTri.Text = tamTinh.ToString("N0") + "đ";
        _txtGiamGia.Text = giamGia.ToString("0.##");
        _txtVat.Text = vat.ToString("0.##");

        var luaChon = new List<object> { new LuaChonKhuyenMai(null) };
        luaChon.AddRange(khuyenMais.Select(k => (object)new LuaChonKhuyenMai(k)));
        _cboKhuyenMai.Items.AddRange(luaChon.ToArray());

        var coQr = VietQrHelper.CoTheTaoQr(cauHinh);
        _rdChuyenKhoan.Enabled = coQr;
        _lblQrCanhBao.Text = coQr
            ? ""
            : "Quản lý chưa cấu hình tài khoản ngân hàng để nhận chuyển khoản.";
        _lblQrInfo.Text = coQr
            ? $"{cauHinh.TenNganHang} · STK {cauHinh.SoTaiKhoan} · {cauHinh.ChuTaiKhoan}"
            : "";
        _lblQrMoTa.Text = coQr
            ? "Khách quét mã bằng ứng dụng ngân hàng.\nSố tiền và nội dung đã được điền sẵn."
            : "Chưa có cấu hình tài khoản nhận tiền.\nVào Quản trị → Tài khoản nhận chuyển khoản để thiết lập.";

        _cboKhuyenMai.SelectedIndex = 0;
        CapNhatTong();
    }

    private void CboKhuyenMai_SelectedIndexChanged(object? sender, EventArgs e)
    {
        CapNhatTong();
    }

    private void RdPhuongThuc_CheckedChanged(object? sender, EventArgs e)
    {
        CapNhatQr();
    }

    private static decimal DocPhanTram(string text)
        => decimal.TryParse(text.Replace("%", "").Trim(), out var value)
            ? Math.Clamp(value, 0, 100)
            : 0;

    private LuaChonKhuyenMai? LuaChonHienTai
        => _cboKhuyenMai.SelectedItem as LuaChonKhuyenMai;

    private decimal TinhTienKhuyenMai(decimal sauGiam)
    {
        var km = LuaChonHienTai?.Km;
        if (km == null) return 0;

        var tien = km.LoaiGiam == "PhanTram"
            ? sauGiam * km.GiaTri / 100m
            : km.GiaTri;

        return Math.Clamp(Math.Round(tien, 0, MidpointRounding.AwayFromZero), 0, sauGiam);
    }

    private void CapNhatTong()
    {
        GiamGiaPhanTram = DocPhanTram(_txtGiamGia.Text);
        VatPhanTram = DocPhanTram(_txtVat.Text);

        var sauGiam = Math.Max(0, _tamTinh * (1 - GiamGiaPhanTram / 100m));
        TienKhuyenMai = TinhTienKhuyenMai(sauGiam);
        KhuyenMaiChon = LuaChonHienTai?.Km;

        var truocVat = Math.Max(0, sauGiam - TienKhuyenMai);
        TongHienTai = Math.Round(truocVat * (1 + VatPhanTram / 100m), 0,
            MidpointRounding.AwayFromZero);

        _lblTong.Text = TongHienTai.ToString("N0") + "đ";

        var km = KhuyenMaiChon;
        _lblKhuyenMaiInfo.Text = km == null
            ? "Không áp dụng khuyến mãi."
            : $"Đã giảm {TienKhuyenMai:N0}đ · {km.MoTa}";

        CapNhatQr();
    }

    private void CapNhatQr()
    {
        if (!_rdChuyenKhoan.Checked)
        {
            ThayAnhQr(null);
            return;
        }

        if (!VietQrHelper.CoTheTaoQr(_cauHinh))
        {
            ThayAnhQr(null);
            return;
        }

        var noiDung = VietQrHelper.TaoNoiDung(_tenBan);
        ThayAnhQr(VietQrHelper.TaoAnhQr(_cauHinh, TongHienTai, noiDung));
    }

    private void ThayAnhQr(Image? anh)
    {
        var anhCu = _picQr.Image;
        _picQr.Image = anh;
        if (anhCu != null && !ReferenceEquals(anhCu, anh)) anhCu.Dispose();
    }

    private void BtnXacNhan_Click(object? sender, EventArgs e)
    {
        CapNhatTong();

        if (_rdChuyenKhoan.Checked && !VietQrHelper.CoTheTaoQr(_cauHinh))
        {
            MessageBox.Show("Chưa cấu hình tài khoản ngân hàng để nhận chuyển khoản.",
                "Thiếu cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        PhuongThuc = _rdChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt";
        DialogResult = DialogResult.OK;
        Close();
    }
}
