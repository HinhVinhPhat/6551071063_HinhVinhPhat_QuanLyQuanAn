using System.Globalization;
using System.Text;
using QRCoder;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

/// <summary>Tạo mã QR chuyển khoản theo chuẩn VietQR/EMVCo.</summary>
public static class VietQrHelper
{
    public static bool CoTheTaoQr(CauHinhThanhToan? cauHinh)
        => cauHinh != null &&
           !string.IsNullOrWhiteSpace(cauHinh.MaNganHang) &&
           !string.IsNullOrWhiteSpace(cauHinh.SoTaiKhoan);

    public static string TaoNoiDung(string tenBan)
    {
        var noiDung = "TT " + BoDau(tenBan);
        noiDung = new string(noiDung
            .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
            .ToArray()).Trim();

        return noiDung.Length <= 25 ? noiDung : noiDung[..25];
    }

    public static string TaoPayload(CauHinhThanhToan cauHinh, decimal soTien,
        string noiDung)
    {
        static string Truong(string id, string giaTri)
            => id + giaTri.Length.ToString("D2") + giaTri;

        var taiKhoan = Truong("00", cauHinh.MaNganHang.Trim()) +
                       Truong("01", cauHinh.SoTaiKhoan.Trim());

        var nhaCungCap = Truong("00", "A000000727") +
                         Truong("01", taiKhoan) +
                         Truong("02", "QRIBFTTA");

        var payload = "000201" +
                      Truong("38", nhaCungCap) +
                      "5303704" +
                      "5802VN";

        if (soTien > 0)
            payload += Truong("54", Math.Round(soTien, 0).ToString("0"));

        if (!string.IsNullOrWhiteSpace(noiDung))
            payload += Truong("62", Truong("08", noiDung.Trim()));

        payload += "6304";
        var crc = Crc16Ccitt(payload);
        return payload + crc.ToString("X4");
    }

    public static Image? TaoAnhQr(CauHinhThanhToan? cauHinh, decimal soTien,
        string noiDung)
    {
        if (!CoTheTaoQr(cauHinh)) return null;

        try
        {
            var payload = TaoPayload(cauHinh!, soTien, noiDung);

            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
            var png = new PngByteQRCode(data).GetGraphic(10);

            using var stream = new MemoryStream(png);
            return Image.FromStream(stream);
        }
        catch
        {
            return null;
        }
    }

    private static ushort Crc16Ccitt(string text)
    {
        ushort crc = 0xFFFF;

        foreach (var c in Encoding.UTF8.GetBytes(text))
        {
            crc ^= (ushort)(c << 8);

            for (var i = 0; i < 8; i++)
            {
                crc = (crc & 0x8000) != 0
                    ? (ushort)((crc << 1) ^ 0x1021)
                    : (ushort)(crc << 1);
            }
        }

        return crc;
    }

    private static string BoDau(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";

        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString()
            .Replace('đ', 'd')
            .Replace('Đ', 'D')
            .Normalize(NormalizationForm.FormC);
    }
}
