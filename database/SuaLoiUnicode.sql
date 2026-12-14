/* ============================================================
   SỬA LỖI MÃ HOÁ TIẾNG VIỆT
   ------------------------------------------------------------
   Một số dữ liệu mẫu (khuyến mãi, tùy chọn ghi chú) bị lưu sai
   do script UTF-8 không có BOM khi chạy bằng sqlcmd mặc định.
   Script này ghi lại đúng nội dung tiếng Việt. An toàn khi chạy lại.
   ============================================================ */

USE QuanLyQuanAn;
GO

/* ---- Khuyến mãi ---- */
UPDATE dbo.KhuyenMai
SET Ten  = N'Giảm 10% hóa đơn',
    MoTa = N'Áp dụng cho mọi hóa đơn trong thời gian khuyến mãi.'
WHERE Id = 1;

UPDATE dbo.KhuyenMai
SET Ten  = N'Giảm 20.000đ cho bàn đông',
    MoTa = N'Giảm trực tiếp 20.000đ cho bàn từ 4 người.'
WHERE Id = 2;

/* ---- Tùy chọn ghi chú nhanh ---- */
UPDATE dbo.TuyChonGhiChu SET Ten = N'Không ớt'       WHERE Id = 1;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Ít ớt'          WHERE Id = 2;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Không hành'     WHERE Id = 3;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Không đá'       WHERE Id = 4;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Ít đá'          WHERE Id = 5;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Nhiều đá'       WHERE Id = 6;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Không đường'    WHERE Id = 7;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Ít đường'       WHERE Id = 8;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Không bột ngọt' WHERE Id = 9;
UPDATE dbo.TuyChonGhiChu SET Ten = N'Mang về'        WHERE Id = 10;
GO

/* ---- Hình thức thanh toán mặc định của hóa đơn ---- */
IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_HoaDon_PhuongThucThanhToan')
    ALTER TABLE dbo.HoaDon DROP CONSTRAINT DF_HoaDon_PhuongThucThanhToan;
GO

ALTER TABLE dbo.HoaDon
    ADD CONSTRAINT DF_HoaDon_PhuongThucThanhToan DEFAULT (N'Tiền mặt') FOR PhuongThucThanhToan;
GO

UPDATE dbo.HoaDon
SET PhuongThucThanhToan = N'Tiền mặt'
WHERE PhuongThucThanhToan NOT IN (N'Tiền mặt', N'Chuyển khoản');
GO

SELECT Id, Ten, MoTa FROM dbo.KhuyenMai ORDER BY Id;
SELECT Id, Ten FROM dbo.TuyChonGhiChu ORDER BY Id;
GO
