-- Nang cap 6: trang thai tai khoan (ChoDuyet / HoatDong / Khoa). Chay nhieu lan van an toan.
USE [QuanLyQuanAn];
GO

IF COL_LENGTH('dbo.TaiKhoan', 'TrangThai') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD TrangThai NVARCHAR(20) NOT NULL
        CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT (N'HoatDong');
GO
