using QuanLyQuanAn.Models;
using QuanLyQuanAn.Services;
using QuanLyQuanAn.UI;

namespace QuanLyQuanAn.Forms;

/// <summary>Hộp thoại thanh toán: khuyến mãi, VAT và hình thức thu tiền.</summary>
public class FormThanhToan : Form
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

    private readonly TextBox _txtGiamGia;
    private readonly TextBox _txtVat;
    private readonly ComboBox _cboKhuyenMai;
    private readonly Label _lblKhuyenMaiInfo;
    private readonly RadioButton _rdTienMat;
    private readonly RadioButton _rdChuyenKhoan;
    private readonly PictureBox _picQr;
    private readonly Label _lblQrInfo;
    private readonly Label _lblTong;

    public decimal GiamGiaPhanTram { get; private set; }
    public decimal VatPhanTram { get; private set; }
    public KhuyenMai? KhuyenMaiChon { get; private set; }
    public decimal TienKhuyenMai { get; private set; }
    public string PhuongThuc { get; private set; } = "Tiền mặt";

    private decimal TongHienTai { get; set; }

    public FormThanhToan(decimal tamTinh, decimal giamGia, decimal vat,
        IReadOnlyList<KhuyenMai> khuyenMais, CauHinhThanhToan cauHinh,
        string tenBan)
    {
        _tamTinh = tamTinh;
        _cauHinh = cauHinh;
        _tenBan = tenBan;

        Text = "Thanh toán";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(840, 660);
        BackColor = Color.White;
        Font = Theme.F(9.5f);

        var lblTitle = Theme.Label("Thanh toán · " + tenBan, 16f, Theme.TextColor,
            FontStyle.Bold);
        lblTitle.Location = new Point(24, 18);

        // ----- Cột trái: các khoản tiền -----
        var lblTamTinh = Theme.Label("Tạm tính", 9f, Theme.Muted);
        lblTamTinh.Location = new Point(24, 62);
        var lblTamTinhGiaTri = Theme.Label(tamTinh.ToString("N0") + "đ", 11f,
            Theme.TextColor, FontStyle.Bold);
        lblTamTinhGiaTri.Location = new Point(200, 59);

        var lblGiamGia = Theme.Label("Giảm giá (%)", 9f, Theme.Navy3);
        lblGiamGia.Location = new Point(24, 100);

        _txtGiamGia = Theme.Input();
        _txtGiamGia.Location = new Point(200, 96);
        _txtGiamGia.Size = new Size(130, 28);
        _txtGiamGia.Text = giamGia.ToString("0.##");
        _txtGiamGia.TextAlign = HorizontalAlignment.Right;
        _txtGiamGia.ReadOnly = true;
        _txtGiamGia.TabStop = false;
        _txtGiamGia.BackColor = Color.FromArgb(248, 250, 252);

        var lblVat = Theme.Label("VAT (%)", 9f, Theme.Navy3);
        lblVat.Location = new Point(24, 136);

        _txtVat = Theme.Input();
        _txtVat.Location = new Point(200, 132);
        _txtVat.Size = new Size(130, 28);
        _txtVat.Text = vat.ToString("0.##");
        _txtVat.TextAlign = HorizontalAlignment.Right;
        _txtVat.ReadOnly = true;
        _txtVat.TabStop = false;
        _txtVat.BackColor = Color.FromArgb(248, 250, 252);

        var lblGhiChuGiam = Theme.Label(
            "Giảm giá và VAT được thiết lập khi gọi món.", 8f, Theme.Muted);
        lblGhiChuGiam.Location = new Point(344, 100);

        var lblKhuyenMai = Theme.Label("Khuyến mãi", 9f, Theme.Navy3);
        lblKhuyenMai.Location = new Point(24, 172);

        _cboKhuyenMai = new ComboBox
        {
            Location = new Point(24, 194),
            Size = new Size(460, 31),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Theme.F(9.5f)
        };

        var luaChon = new List<object> { new LuaChonKhuyenMai(null) };
        luaChon.AddRange(khuyenMais.Select(k => (object)new LuaChonKhuyenMai(k)));
        _cboKhuyenMai.Items.AddRange(luaChon.ToArray());
        _cboKhuyenMai.SelectedIndex = 0;

        _lblKhuyenMaiInfo = Theme.Label("", 8.5f, Theme.Muted);
        _lblKhuyenMaiInfo.Location = new Point(24, 232);
        _lblKhuyenMaiInfo.MaximumSize = new Size(460, 40);

        var lblHinhThuc = Theme.Label("Hình thức thanh toán", 9f, Theme.Navy3);
        lblHinhThuc.Location = new Point(24, 284);

        _rdTienMat = new RadioButton
        {
            Text = "Thu tiền mặt",
            Location = new Point(24, 308),
            Size = new Size(170, 26),
            Checked = true,
            Font = Theme.F(9.5f)
        };

        var coQr = VietQrHelper.CoTheTaoQr(cauHinh);
        _rdChuyenKhoan = new RadioButton
        {
            Text = "Chuyển khoản QR",
            Location = new Point(210, 308),
            Size = new Size(190, 26),
            Enabled = coQr,
            Font = Theme.F(9.5f)
        };

        var lblQrCanhBao = Theme.Label(
            coQr ? "" : "Quản lý chưa cấu hình tài khoản ngân hàng để nhận chuyển khoản.",
            8.5f, Theme.Red);
        lblQrCanhBao.Location = new Point(24, 342);
        lblQrCanhBao.MaximumSize = new Size(460, 36);

        _lblQrInfo = Theme.Label(
            coQr
                ? $"{cauHinh.TenNganHang} · STK {cauHinh.SoTaiKhoan} · {cauHinh.ChuTaiKhoan}"
                : "",
            8.5f, Theme.Muted);
        _lblQrInfo.Location = new Point(24, 368);
        _lblQrInfo.MaximumSize = new Size(460, 44);

        // ----- Cột phải: mã QR -----
        var pnlQr = new Panel
        {
            Location = new Point(520, 62),
            Size = new Size(292, 400),
            BackColor = Color.FromArgb(248, 250, 252)
        };

        _picQr = new PictureBox
        {
            Location = new Point(21, 15),
            Size = new Size(250, 250),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.White
        };

        var lblQrTitle = Theme.Label("QR chuyển khoản", 9f, Theme.Navy3, FontStyle.Bold);
        lblQrTitle.Location = new Point(16, 274);

        var lblQrMoTa = Theme.Label(
            coQr
                ? "Khách quét mã bằng ứng dụng ngân hàng.\nSố tiền và nội dung đã được điền sẵn."
                : "Chưa có cấu hình tài khoản nhận tiền.\nVào Quản trị → Tài khoản nhận chuyển khoản để thiết lập.",
            8.5f, Theme.Muted);
        lblQrMoTa.Location = new Point(16, 298);
        lblQrMoTa.MaximumSize = new Size(262, 92);

        pnlQr.Controls.Add(_picQr);
        pnlQr.Controls.Add(lblQrTitle);
        pnlQr.Controls.Add(lblQrMoTa);

        var pnlLine = new Panel
        {
            BackColor = Theme.Line,
            Location = new Point(24, 482),
            Size = new Size(788, 1)
        };

        var lblTongLabel = Theme.Label("Tổng thanh toán", 10f, Theme.Navy3);
        lblTongLabel.Location = new Point(24, 500);

        _lblTong = Theme.Label("0đ", 22f, Theme.OrangeDark, FontStyle.Bold);
        _lblTong.Location = new Point(24, 522);

        var btnHuy = Theme.Secondary("Hủy", 46);
        btnHuy.Location = new Point(520, 588);
        btnHuy.Size = new Size(130, 46);
        btnHuy.DialogResult = DialogResult.Cancel;

        var btnXacNhan = Theme.Primary("Xác nhận thanh toán", 46);
        btnXacNhan.Location = new Point(662, 588);
        btnXacNhan.Size = new Size(150, 46);
        btnXacNhan.Click += BtnXacNhan_Click;

        Controls.AddRange(new Control[]
        {
            lblTitle, lblTamTinh, lblTamTinhGiaTri, lblGiamGia, _txtGiamGia,
            lblGhiChuGiam, lblVat, _txtVat, lblKhuyenMai, _cboKhuyenMai,
            _lblKhuyenMaiInfo, lblHinhThuc, _rdTienMat, _rdChuyenKhoan,
            lblQrCanhBao, _lblQrInfo, pnlQr, pnlLine, lblTongLabel, _lblTong,
            btnHuy, btnXacNhan
        });

        AcceptButton = btnXacNhan;
        CancelButton = btnHuy;

        _cboKhuyenMai.SelectedIndexChanged += (_, _) => CapNhatTong();
        _rdTienMat.CheckedChanged += (_, _) => CapNhatQr();
        _rdChuyenKhoan.CheckedChanged += (_, _) => CapNhatQr();

        CapNhatTong();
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
