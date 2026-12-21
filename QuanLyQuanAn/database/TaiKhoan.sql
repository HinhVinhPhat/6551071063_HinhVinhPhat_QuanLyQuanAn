/* ============================================================
   TaiKhoan.sql
   Chạy sau khi đã có database QuanLyQuanAn (file QuanLyQuanAn.sql).

   Nội dung:
   - Tạo bảng TaiKhoan
   - Seed 2 tài khoản mẫu:
       admin     / 123456  -> Quản lý
       nhanvien  / 123456  -> Nhân viên
   - Mật khẩu lưu dạng SHA-256 (64 ký tự hex)
   ============================================================ */

USE [QuanLyQuanAn];
GO

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        Id           INT           IDENTITY(1,1) NOT NULL,
        HoTen        NVARCHAR(100) NOT NULL,
        TenDangNhap  NVARCHAR(50)  NOT NULL,
        MatKhauHash  CHAR(64)      NOT NULL,
        VaiTro       NVARCHAR(20)  NOT NULL,
        NgayTao      DATETIME2(0)  NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_TaiKhoan PRIMARY KEY (Id),
        CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap),
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Quản lý', N'Nhân viên'))
    );

    PRINT N'Đã tạo bảng TaiKhoan.';
END
ELSE
BEGIN
    PRINT N'Bảng TaiKhoan đã tồn tại, bỏ qua bước tạo.';
END
GO

/* SHA-256 của chuỗi "123456" */
DECLARE @MatKhauMacDinh CHAR(64) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'admin')
BEGIN
    INSERT INTO dbo.TaiKhoan (HoTen, TenDangNhap, MatKhauHash, VaiTro)
    VALUES (N'Quản lý quán', N'admin', @MatKhauMacDinh, N'Quản lý');

    PRINT N'Đã thêm tài khoản admin / 123456 (Quản lý).';
END

IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = N'nhanvien')
BEGIN
    INSERT INTO dbo.TaiKhoan (HoTen, TenDangNhap, MatKhauHash, VaiTro)
    VALUES (N'Nhân viên quán', N'nhanvien', @MatKhauMacDinh, N'Nhân viên');

    PRINT N'Đã thêm tài khoản nhanvien / 123456 (Nhân viên).';
END
GO

SELECT Id, HoTen, TenDangNhap, VaiTro, NgayTao
FROM dbo.TaiKhoan
ORDER BY Id;
GO

PRINT N'HOÀN TẤT: bảng TaiKhoan đã sẵn sàng.';
GO
