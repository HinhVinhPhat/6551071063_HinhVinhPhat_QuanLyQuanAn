/* ============================================================
   NÂNG CẤP 4: LƯU KHUYẾN MÃI / COMBO TRÊN DÒNG HÓA ĐƠN
   ------------------------------------------------------------
   - ChiTietHoaDon.KhuyenMaiId: khuyến mãi đã áp cho dòng (món hoặc combo)
   - ChiTietHoaDon.ComboChiTiet: món thành phần của combo để bếp chế biến
   Chạy sau NangCap3.sql. An toàn khi chạy lại.
   ============================================================ */

USE QuanLyQuanAn;
GO

/* ---- 1. Cột KhuyenMaiId ---- */
IF COL_LENGTH(N'dbo.ChiTietHoaDon', N'KhuyenMaiId') IS NULL
BEGIN
    ALTER TABLE dbo.ChiTietHoaDon
        ADD KhuyenMaiId INT NULL;
    PRINT N'Đã thêm cột ChiTietHoaDon.KhuyenMaiId.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ChiTietHoaDon_KhuyenMai')
BEGIN
    ALTER TABLE dbo.ChiTietHoaDon
        ADD CONSTRAINT FK_ChiTietHoaDon_KhuyenMai
            FOREIGN KEY (KhuyenMaiId) REFERENCES dbo.KhuyenMai(Id) ON DELETE SET NULL;
    PRINT N'Đã thêm khóa ngoại FK_ChiTietHoaDon_KhuyenMai.';
END
GO

/* ---- 2. Cột ComboChiTiet ---- */
IF COL_LENGTH(N'dbo.ChiTietHoaDon', N'ComboChiTiet') IS NULL
BEGIN
    ALTER TABLE dbo.ChiTietHoaDon
        ADD ComboChiTiet NVARCHAR(500) NULL;
    PRINT N'Đã thêm cột ChiTietHoaDon.ComboChiTiet.';
END
GO

/* ---- 3. Kiểm tra ---- */
SELECT c.Id, c.TenMon, c.KhuyenMaiId, k.Ten AS TenKhuyenMai,
       k.LoaiApDung, c.ComboChiTiet
FROM dbo.ChiTietHoaDon c
LEFT JOIN dbo.KhuyenMai k ON k.Id = c.KhuyenMaiId
WHERE c.KhuyenMaiId IS NOT NULL OR c.ComboChiTiet IS NOT NULL;
GO
