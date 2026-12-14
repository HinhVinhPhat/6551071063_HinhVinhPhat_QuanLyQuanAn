/* ============================================================
   NangCap.sql
   Nâng cấp database QuanLyQuanAn đang có lên phiên bản mới:
   - Bảng KhuyenMai (khuyến mãi)
   - Bảng CauHinhThanhToan (tài khoản nhận chuyển khoản)
   - HoaDon thêm: KhuyenMaiId, TienKhuyenMai, PhuongThucThanhToan

   Chạy file này MỘT LẦN trong SSMS. An toàn khi chạy lại nhiều lần.
   KHÔNG xóa dữ liệu hiện có.
   ============================================================ */

USE [QuanLyQuanAn];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

/* ---------- 1. Bảng khuyến mãi ---------- */
IF OBJECT_ID(N'dbo.KhuyenMai', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhuyenMai
    (
        Id            INT            IDENTITY(1,1) NOT NULL,
        Ten           NVARCHAR(100)  NOT NULL,
        MoTa          NVARCHAR(255)  NOT NULL CONSTRAINT DF_KhuyenMai_MoTa DEFAULT (N''),
        LoaiGiam      NVARCHAR(20)   NOT NULL, -- PhanTram | SoTien
        GiaTri        DECIMAL(18,2)  NOT NULL,
        NgayBatDau    DATETIME2(0)   NOT NULL,
        NgayKetThuc   DATETIME2(0)   NOT NULL,
        DangHoatDong  BIT            NOT NULL CONSTRAINT DF_KhuyenMai_HoatDong DEFAULT (1),

        CONSTRAINT PK_KhuyenMai PRIMARY KEY (Id),
        CONSTRAINT CK_KhuyenMai_LoaiGiam CHECK (LoaiGiam IN (N'PhanTram', N'SoTien')),
        CONSTRAINT CK_KhuyenMai_GiaTri CHECK (GiaTri >= 0)
    );

    PRINT N'Đã tạo bảng KhuyenMai.';
END
ELSE
    PRINT N'Bảng KhuyenMai đã tồn tại.';
GO

/* ---------- 2. Bảng cấu hình thanh toán ---------- */
IF OBJECT_ID(N'dbo.CauHinhThanhToan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CauHinhThanhToan
    (
        Id            INT            NOT NULL,
        TenNganHang   NVARCHAR(100)  NOT NULL CONSTRAINT DF_CauHinhTenNH DEFAULT (N''),
        MaNganHang    NVARCHAR(20)   NOT NULL CONSTRAINT DF_CauHinhMaNH DEFAULT (N''), -- mã BIN
        SoTaiKhoan    NVARCHAR(50)   NOT NULL CONSTRAINT DF_CauHinhSTK DEFAULT (N''),
        ChuTaiKhoan   NVARCHAR(100)  NOT NULL CONSTRAINT DF_CauHinhChuTK DEFAULT (N''),

        CONSTRAINT PK_CauHinhThanhToan PRIMARY KEY (Id)
    );

    PRINT N'Đã tạo bảng CauHinhThanhToan.';
END
ELSE
    PRINT N'Bảng CauHinhThanhToan đã tồn tại.';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CauHinhThanhToan WHERE Id = 1)
INSERT INTO dbo.CauHinhThanhToan (Id, TenNganHang, MaNganHang, SoTaiKhoan, ChuTaiKhoan)
VALUES (1, N'Vietcombank', N'970436', N'', N'');
GO

/* ---------- 3. Bổ sung cột cho HoaDon ---------- */
IF COL_LENGTH(N'dbo.HoaDon', N'KhuyenMaiId') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDon ADD KhuyenMaiId INT NULL;
    PRINT N'Đã thêm cột HoaDon.KhuyenMaiId.';
END
GO

IF COL_LENGTH(N'dbo.HoaDon', N'TienKhuyenMai') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDon
        ADD TienKhuyenMai DECIMAL(18,2) NOT NULL
            CONSTRAINT DF_HoaDon_TienKhuyenMai DEFAULT (0);
    PRINT N'Đã thêm cột HoaDon.TienKhuyenMai.';
END
GO

IF COL_LENGTH(N'dbo.HoaDon', N'PhuongThucThanhToan') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDon
        ADD PhuongThucThanhToan NVARCHAR(20) NOT NULL
            CONSTRAINT DF_HoaDon_PhuongThucThanhToan DEFAULT (N'Tiền mặt');
    PRINT N'Đã thêm cột HoaDon.PhuongThucThanhToan.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_HoaDon_KhuyenMai')
BEGIN
    ALTER TABLE dbo.HoaDon
        ADD CONSTRAINT FK_HoaDon_KhuyenMai
            FOREIGN KEY (KhuyenMaiId) REFERENCES dbo.KhuyenMai(Id);
    PRINT N'Đã thêm khóa ngoại FK_HoaDon_KhuyenMai.';
END
GO

/* ---------- 4. Khuyến mãi mẫu ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.KhuyenMai)
BEGIN
    INSERT INTO dbo.KhuyenMai (Ten, MoTa, LoaiGiam, GiaTri, NgayBatDau, NgayKetThuc, DangHoatDong)
    VALUES
    (N'Giảm 10% hóa đơn', N'Áp dụng cho mọi hóa đơn trong thời gian khuyến mãi.',
     N'PhanTram', 10, DATEADD(DAY, -30, CAST(SYSDATETIME() AS DATE)),
     DATEADD(DAY, 365, CAST(SYSDATETIME() AS DATE)), 1),
    (N'Giảm 20.000đ', N'Giảm trực tiếp 20.000đ cho hóa đơn từ 100.000đ.',
     N'SoTien', 20000, DATEADD(DAY, -30, CAST(SYSDATETIME() AS DATE)),
     DATEADD(DAY, 365, CAST(SYSDATETIME() AS DATE)), 1);

    PRINT N'Đã thêm 2 khuyến mãi mẫu.';
END
GO

PRINT N'HOÀN TẤT: nâng cấp database QuanLyQuanAn thành công.';
GO
