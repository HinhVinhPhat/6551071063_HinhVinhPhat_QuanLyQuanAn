-- Nang cap 5: ho tro xoa mem ban an va khuyen mai da phat sinh hoa don.
-- Chay nhieu lan van an toan (chi them cot neu chua co).
USE [QuanLyQuanAn];
GO

IF COL_LENGTH('dbo.BanAn', 'DaXoa') IS NULL
BEGIN
    ALTER TABLE dbo.BanAn
    ADD DaXoa BIT NOT NULL CONSTRAINT DF_BanAn_DaXoa DEFAULT (0);
END
GO

IF COL_LENGTH('dbo.KhuyenMai', 'DaXoa') IS NULL
BEGIN
    ALTER TABLE dbo.KhuyenMai
    ADD DaXoa BIT NOT NULL CONSTRAINT DF_KhuyenMai_DaXoa DEFAULT (0);
END
GO

PRINT N'HOAN TAT: da bo sung cot DaXoa cho BanAn va KhuyenMai.';
GO
