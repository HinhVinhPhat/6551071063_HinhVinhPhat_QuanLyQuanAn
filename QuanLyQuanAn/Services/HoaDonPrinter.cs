using System.Drawing.Printing;
using System.Text;

namespace QuanLyQuanAn.Services;

/// <summary>In / xem trước phiếu tạm tính và hóa đơn trên máy in mặc định.</summary>
public static class HoaDonPrinter
{
    public sealed record DongIn(string TenMon, int SoLuong, decimal DonGia, string ComboChiTiet = "")
    {
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public sealed record DuLieuIn(
        string TieuDe,
        string TenBan,
        DateTime ThoiGian,
        string NhanVien,
        IReadOnlyList<DongIn> ChiTiet,
        decimal GiamGiaPhanTram,
        decimal VatPhanTram,
        string GhiChu,
        decimal TienKhuyenMai = 0,
        string PhuongThuc = "")
    {
        public decimal TamTinh => ChiTiet.Sum(x => x.ThanhTien);
        public decimal GiamGiaTien => Math.Round(TamTinh * GiamGiaPhanTram / 100m, 0);
        public decimal SauGiamGia =>
            Math.Max(0, TamTinh - GiamGiaTien - TienKhuyenMai);
        public decimal VatTien => Math.Round(SauGiamGia * VatPhanTram / 100m, 0);
        public decimal TongTien => SauGiamGia + VatTien;
    }

    public static void XemTruoc(DuLieuIn duLieu)
    {
        try
        {
            using var taiLieu = new PrintDocument
            {
                DocumentName = duLieu.TieuDe,
                DefaultPageSettings =
                {
                    Margins = new Margins(40, 40, 40, 40)
                }
            };

            var dongHienTai = 0;

            taiLieu.PrintPage += (_, e) =>
            {
                // Không dùng ClearType khi in: một số máy in/driver làm nét chữ tiếng Việt
                // bị vỡ hoặc lệch dấu. AntiAlias + Arial cho bản in ổn định hơn.
                e.Graphics!.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint.AntiAlias;

                var trai = e.MarginBounds.Left;
                var phai = e.MarginBounds.Right;
                var y = (float)e.MarginBounds.Top;
                var duoi = e.MarginBounds.Bottom;

                using var fontTieuDe = new Font("Arial", 16f, FontStyle.Bold);
                using var fontThuong = new Font("Arial", 9.5f);
                using var fontDam = new Font("Arial", 9.5f, FontStyle.Bold);
                using var fontNho = new Font("Arial", 8.5f);
                using var fontTong = new Font("Arial", 13f, FontStyle.Bold);
                using var but = new SolidBrush(Color.Black);

                void VeChu(string text, Font font, float x, float yVe,
                    StringAlignment canh = StringAlignment.Near)
                {
                    var kichThuoc = e.Graphics.MeasureString(text, font);
                    var xVe = canh switch
                    {
                        StringAlignment.Far => phai - kichThuoc.Width,
                        StringAlignment.Center => trai + (phai - trai - kichThuoc.Width) / 2,
                        _ => x
                    };
                    e.Graphics.DrawString(text, font, but, xVe, yVe);
                }

                if (dongHienTai == 0)
                {
                    VeChu("QUÁN ĂN NGON", fontTieuDe, trai, y, StringAlignment.Center);
                    y += 32;
                    VeChu("Địa chỉ: 123 Đường ABC, TP. Hồ Chí Minh", fontNho, trai, y,
                        StringAlignment.Center);
                    y += 20;
                    VeChu("Điện thoại: 0123 456 789", fontNho, trai, y, StringAlignment.Center);
                    y += 30;

                    VeChu(duLieu.TieuDe.ToUpperInvariant(), fontDam, trai, y,
                        StringAlignment.Center);
                    y += 28;

                    e.Graphics.DrawLine(Pens.Black, trai, y, phai, y);
                    y += 8;

                    VeChu($"Bàn: {duLieu.TenBan}", fontThuong, trai, y);
                    VeChu($"Thời gian: {duLieu.ThoiGian:dd/MM/yyyy HH:mm}",
                        fontThuong, phai, y, StringAlignment.Far);
                    y += 20;
                    VeChu($"Nhân viên: {duLieu.NhanVien}", fontThuong, trai, y);
                    y += 20;

                    e.Graphics.DrawLine(Pens.Black, trai, y, phai, y);
                    y += 8;

                    VeChu("Tên món", fontDam, trai, y);
                    VeChu("SL", fontDam, trai + 300, y, StringAlignment.Far);
                    VeChu("Đơn giá", fontDam, trai + 400, y, StringAlignment.Far);
                    VeChu("Thành tiền", fontDam, phai, y, StringAlignment.Far);
                    y += 22;
                }

                while (dongHienTai < duLieu.ChiTiet.Count)
                {
                    if (y > duoi - 150)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    var dong = duLieu.ChiTiet[dongHienTai];
                    VeChu(dong.TenMon, fontThuong, trai, y);
                    VeChu(dong.SoLuong.ToString(), fontThuong, trai + 300, y,
                        StringAlignment.Far);
                    VeChu(dong.DonGia.ToString("N0"), fontThuong, trai + 400, y,
                        StringAlignment.Far);
                    VeChu(dong.ThanhTien.ToString("N0"), fontThuong, phai, y,
                        StringAlignment.Far);

                    y += 22;

                    if (!string.IsNullOrWhiteSpace(dong.ComboChiTiet))
                    {
                        VeChu("   " + dong.ComboChiTiet, fontNho, trai, y);
                        y += 18;
                    }

                    dongHienTai++;
                }

                e.Graphics.DrawLine(Pens.Black, trai, y, phai, y);
                y += 10;

                void DongTien(string nhan, decimal tien, Font font)
                {
                    VeChu(nhan, font, trai, y);
                    VeChu(tien.ToString("N0") + "đ", font, phai, y, StringAlignment.Far);
                    y += 22;
                }

                DongTien("Tạm tính", duLieu.TamTinh, fontThuong);

                if (duLieu.GiamGiaPhanTram > 0)
                    DongTien($"Giảm giá ({duLieu.GiamGiaPhanTram:0.##}%)",
                        -duLieu.GiamGiaTien, fontThuong);

                if (duLieu.TienKhuyenMai > 0)
                    DongTien("Khuyến mãi", -duLieu.TienKhuyenMai, fontThuong);

                if (duLieu.VatPhanTram > 0)
                    DongTien($"VAT ({duLieu.VatPhanTram:0.##}%)", duLieu.VatTien, fontThuong);

                y += 4;
                e.Graphics.DrawLine(Pens.Black, trai, y, phai, y);
                y += 10;

                VeChu("TỔNG CỘNG", fontTong, trai, y);
                VeChu(duLieu.TongTien.ToString("N0") + "đ", fontTong, phai, y,
                    StringAlignment.Far);
                y += 34;

                if (!string.IsNullOrWhiteSpace(duLieu.PhuongThuc))
                {
                    VeChu("Hình thức thanh toán: " + duLieu.PhuongThuc, fontThuong, trai, y);
                    y += 20;
                }

                if (!string.IsNullOrWhiteSpace(duLieu.GhiChu))
                {
                    VeChu("Ghi chú: " + duLieu.GhiChu, fontNho, trai, y);
                    y += 20;
                }

                VeChu("Cảm ơn quý khách và hẹn gặp lại!", fontNho, trai, y,
                    StringAlignment.Center);
            };

            using var xemTruoc = new PrintPreviewDialog
            {
                Document = taiLieu,
                Text = "Xem trước " + duLieu.TieuDe.ToLowerInvariant(),
                Width = 850,
                Height = 950,
                StartPosition = FormStartPosition.CenterParent,
                UseAntiAlias = true
            };

            xemTruoc.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không mở được hộp thoại in (có thể máy chưa cài máy in).\n" +
                ex.Message + "\n\nNội dung phiếu:\n\n" + TaoNoiDungText(duLieu),
                "Không in được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static string TaoNoiDungText(DuLieuIn duLieu)
    {
        var sb = new StringBuilder();
        sb.AppendLine("QUÁN ĂN NGON");
        sb.AppendLine(duLieu.TieuDe.ToUpperInvariant());
        sb.AppendLine($"Bàn: {duLieu.TenBan}");
        sb.AppendLine($"Thời gian: {duLieu.ThoiGian:dd/MM/yyyy HH:mm}");
        sb.AppendLine($"Nhân viên: {duLieu.NhanVien}");
        sb.AppendLine(new string('-', 46));

        foreach (var dong in duLieu.ChiTiet)
        {
            sb.AppendLine($"{dong.TenMon} x{dong.SoLuong}  " +
                          $"{dong.DonGia:N0}  = {dong.ThanhTien:N0}đ");

            if (!string.IsNullOrWhiteSpace(dong.ComboChiTiet))
                sb.AppendLine("   " + dong.ComboChiTiet);
        }

        sb.AppendLine(new string('-', 46));
        sb.AppendLine($"Tạm tính: {duLieu.TamTinh:N0}đ");

        if (duLieu.GiamGiaPhanTram > 0)
            sb.AppendLine($"Giảm giá ({duLieu.GiamGiaPhanTram:0.##}%): -{duLieu.GiamGiaTien:N0}đ");

        if (duLieu.TienKhuyenMai > 0)
            sb.AppendLine($"Khuyến mãi: -{duLieu.TienKhuyenMai:N0}đ");

        if (duLieu.VatPhanTram > 0)
            sb.AppendLine($"VAT ({duLieu.VatPhanTram:0.##}%): {duLieu.VatTien:N0}đ");

        sb.AppendLine($"TỔNG CỘNG: {duLieu.TongTien:N0}đ");

        if (!string.IsNullOrWhiteSpace(duLieu.PhuongThuc))
            sb.AppendLine("Hình thức thanh toán: " + duLieu.PhuongThuc);

        if (!string.IsNullOrWhiteSpace(duLieu.GhiChu))
            sb.AppendLine("Ghi chú: " + duLieu.GhiChu);

        return sb.ToString();
    }
}
