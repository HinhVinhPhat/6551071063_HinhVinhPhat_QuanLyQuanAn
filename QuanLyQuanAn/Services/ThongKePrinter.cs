using System.Drawing.Printing;
using System.Text;

namespace QuanLyQuanAn.Services;

/// <summary>In / xem trước báo cáo thống kê doanh thu trên máy in mặc định.</summary>
public static class ThongKePrinter
{
    /// <summary>Tạo tài liệu in báo cáo thống kê theo khoảng ngày.</summary>
    public static PrintDocument TaoTaiLieu(ThongKe thongKe, DateTime tuNgay, DateTime denNgay)
    {
        var tu = tuNgay.Date;
        var den = denNgay.Date;
        if (tu > den) (tu, den) = (den, tu);

        var thoiDiemIn = DateTime.Now;
        var taiLieu = new PrintDocument
        {
            DocumentName = $"Báo cáo thống kê doanh thu {tu:dd/MM/yyyy} - {den:dd/MM/yyyy}",
            DefaultPageSettings =
            {
                Margins = new Margins(40, 40, 40, 40)
            }
        };

        var soTrang = 0;
        var dongTheoNgay = 0;
        var dongTop = 0;
        var xongBangNgay = false;
        var xongBangTop = false;
        var xongGhiChu = false;

        // Xem trước và in thật dùng chung tài liệu: phải đặt lại từ đầu mỗi lần in.
        taiLieu.BeginPrint += (_, _) =>
        {
            soTrang = 0;
            dongTheoNgay = 0;
            dongTop = 0;
            xongBangNgay = false;
            xongBangTop = false;
            xongGhiChu = false;
        };

        taiLieu.PrintPage += (_, e) =>
        {
            // Không dùng ClearType khi in để nét chữ tiếng Việt ổn định trên máy in.
            e.Graphics!.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            var g = e.Graphics;
            var trai = e.MarginBounds.Left;
            var phai = e.MarginBounds.Right;
            var y = (float)e.MarginBounds.Top;
            var duoi = e.MarginBounds.Bottom;
            var duoiNoiDung = duoi - 24;

            using var fontTieuDe = new Font("Arial", 16f, FontStyle.Bold);
            using var fontBaoCao = new Font("Arial", 13.5f, FontStyle.Bold);
            using var fontThuong = new Font("Arial", 9.5f);
            using var fontDam = new Font("Arial", 9.5f, FontStyle.Bold);
            using var fontNho = new Font("Arial", 8.5f);
            using var fontTong = new Font("Arial", 13f, FontStyle.Bold);
            using var but = new SolidBrush(Color.Black);

            void VeChu(string text, Font font, float x, float yVe,
                StringAlignment canh = StringAlignment.Near)
            {
                var kichThuoc = ChuIn.Do(g, text, font);
                var xVe = canh switch
                {
                    StringAlignment.Far => x - kichThuoc.Width,
                    StringAlignment.Center => trai + (phai - trai - kichThuoc.Width) / 2,
                    _ => x
                };
                ChuIn.Ve(g, text, font, but, xVe, yVe);
            }

            void VeChanTrang()
            {
                VeChu($"Trang {soTrang}", fontNho, phai, duoi - 12, StringAlignment.Far);
            }

            e.HasMorePages = false;
            soTrang++;

            // ----- Đầu trang -----
            VeChu("QUÁN ĂN NGON", fontTieuDe, trai, y, StringAlignment.Center);
            y += 30;
            VeChu("Địa chỉ: 123 Đường ABC, TP. Hồ Chí Minh", fontNho, trai, y,
                StringAlignment.Center);
            y += 18;
            VeChu("Điện thoại: 0123 456 789", fontNho, trai, y, StringAlignment.Center);
            y += 26;
            VeChu("BÁO CÁO THỐNG KÊ DOANH THU" + (soTrang > 1 ? " (tiếp theo)" : ""),
                fontBaoCao, trai, y, StringAlignment.Center);
            y += 26;
            g.DrawLine(Pens.Black, trai, y, phai, y);
            y += 8;
            VeChu($"Kỳ báo cáo: {tu:dd/MM/yyyy} - {den:dd/MM/yyyy}", fontThuong, trai, y);
            VeChu($"Ngày in: {thoiDiemIn:dd/MM/yyyy HH:mm}", fontNho, phai, y,
                StringAlignment.Far);
            y += 20;
            g.DrawLine(Pens.Black, trai, y, phai, y);
            y += 10;

            if (soTrang == 1)
            {
                VeChu("Tổng doanh thu", fontDam, trai, y);
                VeChu(thongKe.DoanhThu.ToString("N0") + "đ", fontTong, phai, y,
                    StringAlignment.Far);
                y += 26;
                VeChu($"Số hóa đơn: {thongKe.SoHoaDon:N0}", fontThuong, trai, y);
                VeChu($"Số món bán ra: {thongKe.SoMon:N0}", fontThuong,
                    trai + (phai - trai) / 2, y);
                y += 20;
                VeChu($"Trung bình/hóa đơn: {thongKe.TrungBinhHoaDon:N0}đ", fontThuong,
                    trai, y);
                y += 22;
                g.DrawLine(Pens.Black, trai, y, phai, y);
                y += 10;
            }

            // ----- Doanh thu theo ngày -----
            if (!xongBangNgay)
            {
                if (y + 54 > duoiNoiDung)
                {
                    VeChanTrang();
                    e.HasMorePages = true;
                    return;
                }

                VeChu(dongTheoNgay == 0 ? "DOANH THU THEO NGÀY" : "DOANH THU THEO NGÀY (tiếp theo)",
                    fontDam, trai, y);
                y += 20;
                VeChu("Ngày", fontDam, trai, y);
                VeChu("Doanh thu", fontDam, phai, y, StringAlignment.Far);
                y += 18;
                g.DrawLine(Pens.Black, trai, y, phai, y);
                y += 6;

                var dsNgay = thongKe.TheoNgay ?? new List<DoanhThuNgay>();
                while (dongTheoNgay < dsNgay.Count)
                {
                    if (y > duoiNoiDung - 20)
                    {
                        VeChanTrang();
                        e.HasMorePages = true;
                        return;
                    }

                    var d = dsNgay[dongTheoNgay];
                    VeChu(d.Ngay.ToString("dd/MM/yyyy"), fontThuong, trai, y);
                    VeChu(d.DoanhThu.ToString("N0") + "đ", fontThuong, phai, y,
                        StringAlignment.Far);
                    y += 19;
                    dongTheoNgay++;
                }

                if (y + 26 > duoiNoiDung)
                {
                    VeChanTrang();
                    e.HasMorePages = true;
                    return;
                }

                if (dsNgay.Count == 0)
                {
                    VeChu("Chưa có dữ liệu doanh thu trong khoảng ngày đã chọn.", fontNho,
                        trai, y);
                    y += 20;
                }
                else
                {
                    g.DrawLine(Pens.Black, trai, y, phai, y);
                    y += 6;
                    VeChu("Tổng cộng", fontDam, trai, y);
                    VeChu(dsNgay.Sum(x => x.DoanhThu).ToString("N0") + "đ", fontDam, phai, y,
                        StringAlignment.Far);
                    y += 24;
                }

                xongBangNgay = true;
                y += 6;
            }

            // ----- Top món bán chạy -----
            if (!xongBangTop)
            {
                if (y + 54 > duoiNoiDung)
                {
                    VeChanTrang();
                    e.HasMorePages = true;
                    return;
                }

                VeChu(dongTop == 0 ? "TOP MÓN BÁN CHẠY" : "TOP MÓN BÁN CHẠY (tiếp theo)",
                    fontDam, trai, y);
                y += 20;
                var cotSoLuong = phai - 100;
                VeChu("Món", fontDam, trai, y);
                VeChu("SL", fontDam, cotSoLuong, y, StringAlignment.Far);
                VeChu("Doanh thu", fontDam, phai, y, StringAlignment.Far);
                y += 18;
                g.DrawLine(Pens.Black, trai, y, phai, y);
                y += 6;

                var dsTop = thongKe.TopMon ?? new List<MonBanChay>();
                while (dongTop < dsTop.Count)
                {
                    if (y > duoiNoiDung - 20)
                    {
                        VeChanTrang();
                        e.HasMorePages = true;
                        return;
                    }

                    var m = dsTop[dongTop];
                    var maxTen = Math.Max(80f, cotSoLuong - trai - 70f);
                    VeChu(CatChu(g, m.TenMon, fontThuong, maxTen), fontThuong, trai, y);
                    VeChu(m.SoLuong.ToString("N0"), fontThuong, cotSoLuong, y,
                        StringAlignment.Far);
                    VeChu(m.DoanhThu.ToString("N0") + "đ", fontThuong, phai, y,
                        StringAlignment.Far);
                    y += 19;
                    dongTop++;
                }

                if (dsTop.Count == 0)
                {
                    if (y > duoiNoiDung - 20)
                    {
                        VeChanTrang();
                        e.HasMorePages = true;
                        return;
                    }
                    VeChu("Chưa có dữ liệu bán hàng trong khoảng ngày đã chọn.", fontNho,
                        trai, y);
                    y += 20;
                }

                xongBangTop = true;
                y += 8;
            }

            // ----- Ghi chú -----
            if (!xongGhiChu)
            {
                if (y > duoiNoiDung - 44)
                {
                    VeChanTrang();
                    e.HasMorePages = true;
                    return;
                }

                g.DrawLine(Pens.Black, trai, y, phai, y);
                y += 8;
                VeChu("Ghi chú: Doanh thu chỉ tính các hóa đơn đã thanh toán trong khoảng ngày đã chọn.",
                    fontNho, trai, y);
                y += 17;
                VeChu("Báo cáo được tạo tự động từ phần mềm Quản Lý Quán Ăn.", fontNho,
                    trai, y);
                xongGhiChu = true;
            }

            VeChanTrang();
        };

        return taiLieu;
    }

    /// <summary>Mở hộp thoại xem trước / in báo cáo thống kê doanh thu.</summary>
    public static void XemTruoc(ThongKe thongKe, DateTime tuNgay, DateTime denNgay)
    {
        try
        {
            using var taiLieu = TaoTaiLieu(thongKe, tuNgay, denNgay);
            using var xemTruoc = new PrintPreviewDialog
            {
                Document = taiLieu,
                Text = "Xem trước báo cáo thống kê doanh thu",
                Width = 900,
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
                ex.Message + "\n\nNội dung báo cáo:\n\n" + TaoNoiDungText(thongKe, tuNgay, denNgay),
                "Không in được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Nội dung dạng văn bản khi không mở được hộp thoại in.</summary>
    public static string TaoNoiDungText(ThongKe thongKe, DateTime tuNgay, DateTime denNgay)
    {
        var tu = tuNgay.Date;
        var den = denNgay.Date;
        if (tu > den) (tu, den) = (den, tu);

        var sb = new StringBuilder();
        sb.AppendLine("QUÁN ĂN NGON");
        sb.AppendLine("BÁO CÁO THỐNG KÊ DOANH THU");
        sb.AppendLine($"Kỳ báo cáo: {tu:dd/MM/yyyy} - {den:dd/MM/yyyy}");
        sb.AppendLine($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}");
        sb.AppendLine(new string('-', 46));
        sb.AppendLine($"Tổng doanh thu: {thongKe.DoanhThu:N0}đ");
        sb.AppendLine($"Số hóa đơn: {thongKe.SoHoaDon:N0}");
        sb.AppendLine($"Số món bán ra: {thongKe.SoMon:N0}");
        sb.AppendLine($"Trung bình/hóa đơn: {thongKe.TrungBinhHoaDon:N0}đ");
        sb.AppendLine();
        sb.AppendLine("DOANH THU THEO NGÀY");

        if (thongKe.TheoNgay == null || thongKe.TheoNgay.Count == 0)
        {
            sb.AppendLine("(Chưa có dữ liệu)");
        }
        else
        {
            foreach (var d in thongKe.TheoNgay)
                sb.AppendLine($"{d.Ngay:dd/MM/yyyy}: {d.DoanhThu:N0}đ");
        }

        sb.AppendLine();
        sb.AppendLine("TOP MÓN BÁN CHẠY");

        if (thongKe.TopMon == null || thongKe.TopMon.Count == 0)
        {
            sb.AppendLine("(Chưa có dữ liệu)");
        }
        else
        {
            for (var i = 0; i < thongKe.TopMon.Count; i++)
            {
                var m = thongKe.TopMon[i];
                sb.AppendLine($"{i + 1}. {m.TenMon} - SL {m.SoLuong:N0} - {m.DoanhThu:N0}đ");
            }
        }

        sb.AppendLine();
        sb.AppendLine("Ghi chú: Doanh thu chỉ tính các hóa đơn đã thanh toán trong khoảng ngày đã chọn.");
        return sb.ToString();
    }

    private static string CatChu(Graphics g, string text, Font font, float maxWidth)
    {
        if (string.IsNullOrEmpty(text) || ChuIn.Do(g, text, font).Width <= maxWidth)
            return text;

        const string ellipsis = "...";
        var cat = text;
        while (cat.Length > 1 && ChuIn.Do(g, cat + ellipsis, font).Width > maxWidth)
            cat = cat[..^1];

        return cat.TrimEnd() + ellipsis;
    }
}
