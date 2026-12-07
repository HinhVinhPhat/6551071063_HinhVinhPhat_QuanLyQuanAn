using System.Drawing.Printing;
using QuanLyQuanAn.Models;

namespace QuanLyQuanAn.Services;

/// <summary>
/// Tạo bản in hóa đơn / phiếu tạm tính và mở cửa sổ xem trước khi in.
/// </summary>
public static class HoaDonPrinter
{
    public const string TenQuan = "QUÁN ĂN HÌNH PHÁT";
    public const string DiaChi = "123 Nguyễn Văn Linh, Quận 7, TP. Hồ Chí Minh";
    public const string DienThoai = "ĐT: 0909 123 456";
    public const string ThuNgan = "Hình Vĩnh Phát";

    public static void ShowPreview(IWin32Window? owner, HoaDon hoaDon, bool tamTinh)
    {
        try
        {
            using var document = new PrintDocument
            {
                DocumentName = tamTinh ? $"Phieu tam tinh HD{hoaDon.Id:0000}" : $"Hoa don HD{hoaDon.Id:0000}"
            };
            document.DefaultPageSettings.Margins = new Margins(60, 50, 50, 50);

            int itemIndex = 0;
            bool firstPage = true;
            float y = 0;

            document.PrintPage += (_, e) =>
            {
                var g = e.Graphics;
                if (g == null)
                {
                    return;
                }

                var bounds = e.MarginBounds;
                float center = bounds.Left + bounds.Width / 2f;
                float right = bounds.Right;

                using var fontTitle = new Font("Segoe UI", 18F, FontStyle.Bold);
                using var fontSub = new Font("Segoe UI", 9F);
                using var fontBold = new Font("Segoe UI", 10F, FontStyle.Bold);
                using var fontNormal = new Font("Segoe UI", 10F);
                using var fontSmall = new Font("Segoe UI", 8.5F);
                using var fontTotal = new Font("Segoe UI", 13F, FontStyle.Bold);
                using var brush = new SolidBrush(Color.FromArgb(31, 41, 55));
                using var brushMuted = new SolidBrush(Color.FromArgb(107, 114, 128));
                using var brushAccent = new SolidBrush(Color.FromArgb(240, 124, 34));
                using var pen = new Pen(Color.FromArgb(200, 206, 214));

                if (firstPage)
                {
                    firstPage = false;
                    y = bounds.Top;

                    DrawCentered(g, TenQuan, fontTitle, brush, center, ref y);
                    y += 4;
                    DrawCentered(g, DiaChi, fontSub, brushMuted, center, ref y);
                    DrawCentered(g, DienThoai, fontSub, brushMuted, center, ref y);
                    y += 14;

                    g.DrawLine(pen, bounds.Left, y, right, y);
                    y += 18;

                    DrawCentered(g, tamTinh ? "PHIẾU TẠM TÍNH" : "HÓA ĐƠN THANH TOÁN", fontBold, brush, center, ref y);
                    y += 6;
                    DrawCentered(g, $"Số: HD{hoaDon.Id:0000}", fontNormal, brushMuted, center, ref y);
                    y += 18;

                    var thoiDiem = hoaDon.ThoiGianThanhToan ?? DateTime.Now;
                    g.DrawString($"Bàn: {hoaDon.TenBan}", fontNormal, brush, bounds.Left, y);
                    g.DrawString($"Thời gian: {thoiDiem:dd/MM/yyyy HH:mm}", fontNormal, brush, center - 30, y);
                    y += 24;
                    g.DrawString($"Thu ngân: {ThuNgan}", fontNormal, brush, bounds.Left, y);
                    y += 24;

                    g.DrawLine(pen, bounds.Left, y, right, y);
                    y += 12;

                    float colQty = right - 190;
                    float colPrice = right - 140;
                    g.DrawString("Món", fontSmall, brushMuted, bounds.Left, y);
                    g.DrawString("SL", fontSmall, brushMuted, colQty, y);
                    g.DrawString("Đơn giá", fontSmall, brushMuted, colPrice, y);
                    g.DrawString("Thành tiền", fontSmall, brushMuted, right - 70, y);
                    y += 20;
                }

                while (itemIndex < hoaDon.ChiTiet.Count)
                {
                    if (y > bounds.Bottom - 170)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    var dong = hoaDon.ChiTiet[itemIndex];
                    g.DrawString($"● {dong.TenMon}", fontNormal, brush, bounds.Left, y);
                    g.DrawString(dong.SoLuong.ToString(), fontNormal, brush, right - 190, y);
                    g.DrawString(Theme.Tien(dong.DonGia), fontNormal, brush, right - 140, y);
                    g.DrawString(Theme.Tien(dong.ThanhTien), fontNormal, brush, right - 74, y);
                    y += 22;

                    if (!string.IsNullOrWhiteSpace(dong.GhiChu))
                    {
                        g.DrawString($"   Ghi chú: {dong.GhiChu}", fontSmall, brushMuted, bounds.Left, y);
                        y += 18;
                    }

                    itemIndex++;
                }

                y += 8;
                g.DrawLine(pen, bounds.Left, y, right, y);
                y += 14;

                DrawAmountRow(g, "Tạm tính", Theme.Tien(hoaDon.TamTinh), fontNormal, brush, bounds.Left, right, ref y);
                if (hoaDon.GiamGiaPhanTram > 0)
                {
                    DrawAmountRow(g, $"Giảm giá ({hoaDon.GiamGiaPhanTram:0.#}%)", "-" + Theme.Tien(hoaDon.TienGiam), fontNormal, brushMuted, bounds.Left, right, ref y);
                }

                if (hoaDon.VATPhanTram > 0)
                {
                    DrawAmountRow(g, $"VAT ({hoaDon.VATPhanTram:0.#}%)", "+" + Theme.Tien(hoaDon.TienVAT), fontNormal, brushMuted, bounds.Left, right, ref y);
                }

                y += 6;
                g.DrawString("TỔNG THANH TOÁN", fontTotal, brush, bounds.Left, y);
                var tong = Theme.Tien(hoaDon.TongThanhToan);
                var size = g.MeasureString(tong, fontTotal);
                g.DrawString(tong, fontTotal, brushAccent, right - size.Width, y - 3);
                y += 40;

                g.DrawLine(pen, bounds.Left, y, right, y);
                y += 14;

                DrawCentered(g, "Cảm ơn quý khách và hẹn gặp lại!", fontSub, brushMuted, center, ref y);
                DrawCentered(g, "Hóa đơn được tạo bởi ứng dụng Quản Lý Quán Ăn", fontSmall, brushMuted, center, ref y);

                e.HasMorePages = false;
            };

            using var preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 940,
                Height = 820,
                StartPosition = FormStartPosition.CenterParent,
                Text = "Xem trước bản in",
                UseAntiAlias = true
            };
            preview.ShowDialog(owner);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể mở bản in. Vui lòng kiểm tra máy in đã được cài đặt chưa.\n\n" + ex.Message,
                "Lỗi in",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private static void DrawCentered(Graphics g, string text, Font font, Brush brush, float center, ref float y)
    {
        var size = g.MeasureString(text, font);
        g.DrawString(text, font, brush, center - size.Width / 2f, y);
        y += size.Height + 2;
    }

    private static void DrawAmountRow(
        Graphics g,
        string label,
        string value,
        Font font,
        Brush brush,
        float left,
        float right,
        ref float y)
    {
        g.DrawString(label, font, brush, left, y);
        var size = g.MeasureString(value, font);
        g.DrawString(value, font, brush, right - size.Width, y);
        y += 22;
    }
}
