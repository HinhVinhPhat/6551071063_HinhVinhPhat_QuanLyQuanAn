/* ============================================================
   NangCap2.sql
   Nâng cấp database QuanLyQuanAn:
   - HoaDon.SoNguoi                 (số người của bàn)
   - KhuyenMai.SoNguoiToiThieu      (khuyến mãi áp dụng từ X người)
   - ChiTietHoaDon.TrangThaiMon     (ChoCheBien / SanSang / DaPhucVu)
   - Bảng TuyChonGhiChu             (ghi chú nhanh do quản lý cấu hình)

   Chạy MỘT LẦN trong SSMS. An toàn khi chạy lại nhiều lần.
   KHÔNG xóa dữ liệu hiện có.
   ============================================================ */

USE [QuanLyQuanAn];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

/* ---------- 1. HoaDon.SoNguoi ---------- */
IF COL_LENGTH(N'dbo.HoaDon', N'SoNguoi') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDon
        ADD SoNguoi INT NOT NULL
            CONSTRAINT DF_HoaDon_SoNguoi DEFAULT (1);
    PRINT N'Đã thêm cột HoaDon.SoNguoi.';
END
ELSE
    PRINT N'Cột HoaDon.SoNguoi đã tồn tại.';
GO

/* ---------- 2. KhuyenMai.SoNguoiToiThieu ---------- */
IF COL_LENGTH(N'dbo.KhuyenMai', N'SoNguoiToiThieu') IS NULL
BEGIN
    ALTER TABLE dbo.KhuyenMai
        ADD SoNguoiToiThieu INT NOT NULL
            CONSTRAINT DF_KhuyenMai_SoNguoiToiThieu DEFAULT (0);
    PRINT N'Đã thêm cột KhuyenMai.SoNguoiToiThieu.';
END
ELSE
    PRINT N'Cột KhuyenMai.SoNguoiToiThieu đã tồn tại.';
GO

/* ---------- 3. ChiTietHoaDon.TrangThaiMon ---------- */
IF COL_LENGTH(N'dbo.ChiTietHoaDon', N'TrangThaiMon') IS NULL
BEGIN
    ALTER TABLE dbo.ChiTietHoaDon
        ADD TrangThaiMon NVARCHAR(20) NOT NULL
            CONSTRAINT DF_ChiTietHoaDon_TrangThaiMon DEFAULT (N'ChoCheBien');
    PRINT N'Đã thêm cột ChiTietHoaDon.TrangThaiMon.';
END
ELSE
    PRINT N'Cột ChiTietHoaDon.TrangThaiMon đã tồn tại.';
GO

/* ---------- 4. Bảng tùy chọn ghi chú ---------- */
IF OBJECT_ID(N'dbo.TuyChonGhiChu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TuyChonGhiChu
    (
        Id        INT            IDENTITY(1,1) NOT NULL,
        Ten       NVARCHAR(100)  NOT NULL,
        ThuTu     INT            NOT NULL CONSTRAINT DF_TuyChonGhiChu_ThuTu DEFAULT (0),
        DangDung  BIT            NOT NULL CONSTRAINT DF_TuyChonGhiChu_DangDung DEFAULT (1),

        CONSTRAINT PK_TuyChonGhiChu PRIMARY KEY (Id)
    );

    PRINT N'Đã tạo bảng TuyChonGhiChu.';
END
ELSE
    PRINT N'Bảng TuyChonGhiChu đã tồn tại.';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TuyChonGhiChu)
BEGIN
    INSERT INTO dbo.TuyChonGhiChu (Ten, ThuTu, DangDung)
    VALUES
    (N'Không ớt', 1, 1),
    (N'Ít ớt', 2, 1),
    (N'Không hành', 3, 1),
    (N'Không đá', 4, 1),
    (N'Ít đá', 5, 1),
    (N'Nhiều đá', 6, 1),
    (N'Không đường', 7, 1),
    (N'Ít đường', 8, 1),
    (N'Không bột ngọt', 9, 1),
    (N'Mang về', 10, 1);

    PRINT N'Đã thêm 10 tùy chọn ghi chú mẫu.';
END
GO

PRINT N'HOÀN TẤT: nâng cấp database QuanLyQuanAn (đợt 2) thành công.';
GO
