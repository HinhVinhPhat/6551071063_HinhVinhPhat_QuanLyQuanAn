/* ============================================================
   QuanLyQuanAn.sql
   Chạy toàn bộ file này trong SQL Server Management Studio (SSMS).

   Nội dung:
   - Tạo database QuanLyQuanAn
   - Tạo 8 bảng: BanAn, MonAn, HoaDon, ChiTietHoaDon, TaiKhoan, KhuyenMai, CauHinhThanhToan, TuyChonGhiChu
   - Thêm dữ liệu mẫu: 12 bàn, 18 món, 14 hóa đơn, 32 dòng chi tiết, 2 khuyến mãi
   - Kiểm tra số liệu cuối file

   LƯU Ý: File này sẽ XÓA các bảng cũ nếu đã tồn tại rồi tạo lại.
   ============================================================ */

USE [master];
GO

IF DB_ID(N'QuanLyQuanAn') IS NULL
BEGIN
    CREATE DATABASE [QuanLyQuanAn] COLLATE Vietnamese_CI_AS;
    PRINT N'Đã tạo database QuanLyQuanAn.';
END
ELSE
BEGIN
    PRINT N'Database QuanLyQuanAn đã tồn tại.';
END
GO

USE [QuanLyQuanAn];
GO

SET NOCOUNT ON;
GO

/* ------------------------------------------------------------
   1. XÓA BẢNG CŨ (theo thứ tự khóa ngoại)
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NOT NULL DROP TABLE dbo.ChiTietHoaDon;
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID(N'dbo.MonAn', N'U') IS NOT NULL DROP TABLE dbo.MonAn;
IF OBJECT_ID(N'dbo.BanAn', N'U') IS NOT NULL DROP TABLE dbo.BanAn;
IF OBJECT_ID(N'dbo.KhuyenMai', N'U') IS NOT NULL DROP TABLE dbo.KhuyenMai;
IF OBJECT_ID(N'dbo.CauHinhThanhToan', N'U') IS NOT NULL DROP TABLE dbo.CauHinhThanhToan;
IF OBJECT_ID(N'dbo.TuyChonGhiChu', N'U') IS NOT NULL DROP TABLE dbo.TuyChonGhiChu;
GO

/* ------------------------------------------------------------
   2. TẠO BẢNG
   ------------------------------------------------------------ */

CREATE TABLE dbo.BanAn
(
    Id          INT           IDENTITY(1,1) NOT NULL,
    Ten         NVARCHAR(50)  NOT NULL,
    KhuVuc      NVARCHAR(50)  NOT NULL,
    SoCho       INT           NOT NULL CONSTRAINT DF_BanAn_SoCho DEFAULT (4),
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_BanAn_TrangThai DEFAULT (N'Trong'),

    CONSTRAINT PK_BanAn PRIMARY KEY (Id),
    CONSTRAINT CK_BanAn_SoCho CHECK (SoCho > 0),
    CONSTRAINT CK_BanAn_TrangThai CHECK (TrangThai IN (N'Trong', N'CoKhach'))
);
GO

CREATE TABLE dbo.MonAn
(
    Id        INT            IDENTITY(1,1) NOT NULL,
    Ten       NVARCHAR(100)  NOT NULL,
    Loai      NVARCHAR(50)   NOT NULL,
    DonGia    DECIMAL(18,2)  NOT NULL,
    DonVi     NVARCHAR(20)   NOT NULL,
    DangBan   BIT            NOT NULL CONSTRAINT DF_MonAn_DangBan DEFAULT (1),

    CONSTRAINT PK_MonAn PRIMARY KEY (Id),
    CONSTRAINT CK_MonAn_DonGia CHECK (DonGia >= 0)
);
GO

CREATE TABLE dbo.KhuyenMai
(
    Id            INT            IDENTITY(1,1) NOT NULL,
    Ten           NVARCHAR(100)  NOT NULL,
    MoTa          NVARCHAR(255)  NOT NULL CONSTRAINT DF_KhuyenMai_MoTa DEFAULT (N''),
    LoaiGiam      NVARCHAR(20)   NOT NULL,
    GiaTri        DECIMAL(18,2)  NOT NULL,
    NgayBatDau    DATETIME2(0)   NOT NULL,
    NgayKetThuc   DATETIME2(0)   NOT NULL,
    DangHoatDong  BIT            NOT NULL CONSTRAINT DF_KhuyenMai_HoatDong DEFAULT (1),
    SoNguoiToiThieu INT          NOT NULL CONSTRAINT DF_KhuyenMai_SoNguoiToiThieu DEFAULT (0),

    CONSTRAINT PK_KhuyenMai PRIMARY KEY (Id),
    CONSTRAINT CK_KhuyenMai_LoaiGiam CHECK (LoaiGiam IN (N'PhanTram', N'SoTien')),
    CONSTRAINT CK_KhuyenMai_GiaTri CHECK (GiaTri >= 0)
);
GO

CREATE TABLE dbo.CauHinhThanhToan
(
    Id            INT            NOT NULL,
    TenNganHang   NVARCHAR(100)  NOT NULL CONSTRAINT DF_CauHinhTenNH DEFAULT (N''),
    MaNganHang    NVARCHAR(20)   NOT NULL CONSTRAINT DF_CauHinhMaNH DEFAULT (N''),
    SoTaiKhoan    NVARCHAR(50)   NOT NULL CONSTRAINT DF_CauHinhSTK DEFAULT (N''),
    ChuTaiKhoan   NVARCHAR(100)  NOT NULL CONSTRAINT DF_CauHinhChuTK DEFAULT (N''),

    CONSTRAINT PK_CauHinhThanhToan PRIMARY KEY (Id)
);
GO

CREATE TABLE dbo.TuyChonGhiChu
(
    Id        INT            IDENTITY(1,1) NOT NULL,
    Ten       NVARCHAR(100)  NOT NULL,
    ThuTu     INT            NOT NULL CONSTRAINT DF_TuyChonGhiChu_ThuTu DEFAULT (0),
    DangDung  BIT            NOT NULL CONSTRAINT DF_TuyChonGhiChu_DangDung DEFAULT (1),

    CONSTRAINT PK_TuyChonGhiChu PRIMARY KEY (Id)
);
GO

CREATE TABLE dbo.HoaDon
(
    Id                    INT            IDENTITY(1,1) NOT NULL,
    BanId                 INT            NOT NULL,
    TenBan                NVARCHAR(50)   NOT NULL,
    ThoiGianMo            DATETIME2(0)   NOT NULL CONSTRAINT DF_HoaDon_ThoiGianMo DEFAULT (SYSDATETIME()),
    ThoiGianThanhToan     DATETIME2(0)   NULL,
    GiamGiaPhanTram       DECIMAL(5,2)   NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT (0),
    VATPhanTram           DECIMAL(5,2)   NOT NULL CONSTRAINT DF_HoaDon_VAT DEFAULT (0),
    DaThanhToan           BIT            NOT NULL CONSTRAINT DF_HoaDon_DaThanhToan DEFAULT (0),
    GhiChu                NVARCHAR(255)  NOT NULL CONSTRAINT DF_HoaDon_GhiChu DEFAULT (N''),
    KhuyenMaiId           INT            NULL,
    TienKhuyenMai         DECIMAL(18,2)  NOT NULL CONSTRAINT DF_HoaDon_TienKhuyenMai DEFAULT (0),
    PhuongThucThanhToan   NVARCHAR(20)   NOT NULL CONSTRAINT DF_HoaDon_PhuongThucThanhToan DEFAULT (N'Tiền mặt'),
    SoNguoi               INT            NOT NULL CONSTRAINT DF_HoaDon_SoNguoi DEFAULT (1),

    CONSTRAINT PK_HoaDon PRIMARY KEY (Id),
    CONSTRAINT FK_HoaDon_BanAn FOREIGN KEY (BanId) REFERENCES dbo.BanAn(Id),
    CONSTRAINT FK_HoaDon_KhuyenMai FOREIGN KEY (KhuyenMaiId) REFERENCES dbo.KhuyenMai(Id),
    CONSTRAINT CK_HoaDon_GiamGia CHECK (GiamGiaPhanTram BETWEEN 0 AND 100),
    CONSTRAINT CK_HoaDon_VAT CHECK (VATPhanTram BETWEEN 0 AND 100)
);
GO

CREATE TABLE dbo.ChiTietHoaDon
(
    Id        INT            IDENTITY(1,1) NOT NULL,
    HoaDonId  INT            NOT NULL,
    MonAnId   INT            NOT NULL,
    TenMon    NVARCHAR(100)  NOT NULL,
    DonGia    DECIMAL(18,2)  NOT NULL,
    SoLuong   INT            NOT NULL,
    GhiChu    NVARCHAR(255)  NOT NULL CONSTRAINT DF_ChiTietHoaDon_GhiChu DEFAULT (N''),
    TrangThaiMon NVARCHAR(20) NOT NULL CONSTRAINT DF_ChiTietHoaDon_TrangThaiMon DEFAULT (N'ChoCheBien'),

    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (Id),
    CONSTRAINT FK_ChiTietHoaDon_HoaDon
        FOREIGN KEY (HoaDonId) REFERENCES dbo.HoaDon(Id) ON DELETE CASCADE,
    CONSTRAINT CK_ChiTietHoaDon_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_ChiTietHoaDon_DonGia CHECK (DonGia >= 0)
);
GO

/* MonAnId chỉ là mã món tại thời điểm bán (snapshot),
   không đặt khóa ngoại để vẫn xóa/ngừng bán món mà không ảnh hưởng hóa đơn cũ. */

CREATE INDEX IX_HoaDon_BanId_DaThanhToan
    ON dbo.HoaDon (BanId, DaThanhToan);
GO

CREATE INDEX IX_HoaDon_ThoiGianThanhToan
    ON dbo.HoaDon (ThoiGianThanhToan)
    WHERE DaThanhToan = 1;
GO

CREATE INDEX IX_ChiTietHoaDon_HoaDonId
    ON dbo.ChiTietHoaDon (HoaDonId);
GO

CREATE INDEX IX_ChiTietHoaDon_MonAnId
    ON dbo.ChiTietHoaDon (MonAnId);
GO

PRINT N'Đã tạo các bảng.';
GO

/* ------------------------------------------------------------
   3. DỮ LIỆU MẪU - BÀN ĂN (12 bàn)
   ------------------------------------------------------------ */
SET IDENTITY_INSERT dbo.BanAn ON;

INSERT INTO dbo.BanAn (Id, Ten, KhuVuc, SoCho, TrangThai) VALUES
    (1,  N'Bàn 01', N'Tầng trệt',  4,  N'Trong'),
    (2,  N'Bàn 02', N'Tầng trệt',  4,  N'Trong'),
    (3,  N'Bàn 03', N'Tầng trệt',  4,  N'Trong'),
    (4,  N'Bàn 04', N'Tầng trệt',  2,  N'Trong'),
    (5,  N'Bàn 05', N'Tầng 1',     4,  N'Trong'),
    (6,  N'Bàn 06', N'Tầng 1',     4,  N'Trong'),
    (7,  N'Bàn 07', N'Tầng 1',     6,  N'Trong'),
    (8,  N'Bàn 08', N'Tầng 1',     6,  N'Trong'),
    (9,  N'Bàn 09', N'Sân vườn',   6,  N'Trong'),
    (10, N'Bàn 10', N'Sân vườn',   6,  N'Trong'),
    (11, N'Bàn 11', N'Phòng VIP',  8,  N'Trong'),
    (12, N'Bàn 12', N'Phòng VIP', 10,  N'Trong');

SET IDENTITY_INSERT dbo.BanAn OFF;
GO

/* ------------------------------------------------------------
   4. DỮ LIỆU MẪU - MÓN ĂN (18 món)
   ------------------------------------------------------------ */
SET IDENTITY_INSERT dbo.MonAn ON;

INSERT INTO dbo.MonAn (Id, Ten, Loai, DonGia, DonVi, DangBan) VALUES
    (1,  N'Chả giò chiên',        N'Khai vị',     45000,  N'Phần', 1),
    (2,  N'Gỏi cuốn tôm thịt',    N'Khai vị',     40000,  N'Phần', 1),
    (3,  N'Bánh xèo miền Tây',    N'Khai vị',     55000,  N'Cái',  1),
    (4,  N'Cơm tấm sườn bì',      N'Món chính',   65000,  N'Phần', 1),
    (5,  N'Cơm gà xối mỡ',        N'Món chính',   55000,  N'Phần', 1),
    (6,  N'Mì xào hải sản',       N'Món chính',   65000,  N'Phần', 1),
    (7,  N'Lẩu Thái hải sản',     N'Món chính',  189000,  N'Nồi',  1),
    (8,  N'Phở bò tái nạm',       N'Món nước',    55000,  N'Tô',   1),
    (9,  N'Bún bò Huế',           N'Món nước',    50000,  N'Tô',   1),
    (10, N'Hủ tiếu Nam Vang',     N'Món nước',    50000,  N'Tô',   1),
    (11, N'Bún chả Hà Nội',       N'Món nước',    50000,  N'Phần', 1),
    (12, N'Trà đá',               N'Đồ uống',      5000,  N'Ly',   1),
    (13, N'Trà chanh sả',         N'Đồ uống',     20000,  N'Ly',   1),
    (14, N'Cà phê sữa đá',        N'Đồ uống',     25000,  N'Ly',   1),
    (15, N'Nước ngọt lon',        N'Đồ uống',     15000,  N'Lon',  1),
    (16, N'Bia Sài Gòn',          N'Đồ uống',     20000,  N'Chai', 1),
    (17, N'Chè ba màu',           N'Tráng miệng', 25000,  N'Ly',   1),
    (18, N'Bánh flan caramel',    N'Tráng miệng', 20000,  N'Cái',  1);

SET IDENTITY_INSERT dbo.MonAn OFF;
GO

/* ------------------------------------------------------------
   4b. DỮ LIỆU MẪU - KHUYẾN MÃI VÀ CẤU HÌNH THANH TOÁN
   ------------------------------------------------------------ */
INSERT INTO dbo.KhuyenMai (Ten, MoTa, LoaiGiam, GiaTri, NgayBatDau, NgayKetThuc, DangHoatDong, SoNguoiToiThieu)
VALUES
    (N'Giảm 10% hóa đơn', N'Áp dụng cho mọi hóa đơn trong thời gian khuyến mãi.',
     N'PhanTram', 10, DATEADD(DAY, -30, CAST(SYSDATETIME() AS DATE)),
     DATEADD(DAY, 365, CAST(SYSDATETIME() AS DATE)), 1, 0),
    (N'Giảm 20.000đ cho bàn đông', N'Giảm trực tiếp 20.000đ cho bàn từ 4 người.',
     N'SoTien', 20000, DATEADD(DAY, -30, CAST(SYSDATETIME() AS DATE)),
     DATEADD(DAY, 365, CAST(SYSDATETIME() AS DATE)), 1, 4);
GO

INSERT INTO dbo.CauHinhThanhToan (Id, TenNganHang, MaNganHang, SoTaiKhoan, ChuTaiKhoan)
VALUES (1, N'Vietcombank', N'970436', N'', N'');
GO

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
GO

/* ------------------------------------------------------------
   5. DỮ LIỆU MẪU - HÓA ĐƠN (14 hóa đơn trong 7 ngày gần nhất)
   ------------------------------------------------------------ */
DECLARE @Today DATETIME2(0) = CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0));

SET IDENTITY_INSERT dbo.HoaDon ON;

;WITH HoaDonMau (Id, BanId, TenBan, DaysAgo, Gio, Phut, GiamGia, VAT) AS
(
    SELECT 1,  2,  N'Bàn 02', 0, 12, 15,  0,  8 UNION ALL
    SELECT 2,  5,  N'Bàn 05', 0, 13, 30,  0,  8 UNION ALL
    SELECT 3,  9,  N'Bàn 09', 0, 14, 45, 10,  8 UNION ALL
    SELECT 4,  1,  N'Bàn 01', 1, 15,  0,  0,  8 UNION ALL
    SELECT 5,  7,  N'Bàn 07', 1, 16, 15,  5,  8 UNION ALL
    SELECT 6,  11, N'Bàn 11', 2, 17, 30, 15, 10 UNION ALL
    SELECT 7,  3,  N'Bàn 03', 2, 18, 45,  0,  8 UNION ALL
    SELECT 8,  6,  N'Bàn 06', 3, 11,  0,  0,  8 UNION ALL
    SELECT 9,  10, N'Bàn 10', 3, 12, 15,  5,  8 UNION ALL
    SELECT 10, 8,  N'Bàn 08', 4, 13, 30,  0,  8 UNION ALL
    SELECT 11, 4,  N'Bàn 04', 5, 14, 45,  0,  8 UNION ALL
    SELECT 12, 5,  N'Bàn 05', 5, 15,  0,  0,  8 UNION ALL
    SELECT 13, 12, N'Bàn 12', 6, 16, 15, 10, 10 UNION ALL
    SELECT 14, 1,  N'Bàn 01', 6, 17, 30,  0,  8
)
INSERT INTO dbo.HoaDon
    (Id, BanId, TenBan, ThoiGianMo, ThoiGianThanhToan,
     GiamGiaPhanTram, VATPhanTram, DaThanhToan, GhiChu)
SELECT
    Id,
    BanId,
    TenBan,
    DATEADD(MINUTE, -45, DATEADD(MINUTE, Phut, DATEADD(HOUR, Gio, DATEADD(DAY, -DaysAgo, @Today)))),
    DATEADD(MINUTE, Phut, DATEADD(HOUR, Gio, DATEADD(DAY, -DaysAgo, @Today))),
    GiamGia,
    VAT,
    1,
    N''
FROM HoaDonMau;

SET IDENTITY_INSERT dbo.HoaDon OFF;
GO

/* ------------------------------------------------------------
   6. DỮ LIỆU MẪU - CHI TIẾT HÓA ĐƠN (32 dòng)
   ------------------------------------------------------------ */
SET IDENTITY_INSERT dbo.ChiTietHoaDon ON;

;WITH ChiTietMau (Id, HoaDonId, MonAnId, TenMon, DonGia, SoLuong, GhiChu) AS
(
    SELECT 1,  1, 4,  N'Cơm tấm sườn bì',      65000, 2, N'' UNION ALL
    SELECT 2,  1, 12, N'Trà đá',                 5000, 2, N'' UNION ALL

    SELECT 3,  2, 8,  N'Phở bò tái nạm',        55000, 1, N'' UNION ALL
    SELECT 4,  2, 14, N'Cà phê sữa đá',         25000, 1, N'' UNION ALL

    SELECT 5,  3, 7,  N'Lẩu Thái hải sản',     189000, 1, N'' UNION ALL
    SELECT 6,  3, 16, N'Bia Sài Gòn',           20000, 4, N'' UNION ALL
    SELECT 7,  3, 1,  N'Chả giò chiên',         45000, 2, N'' UNION ALL

    SELECT 8,  4, 5,  N'Cơm gà xối mỡ',         55000, 2, N'' UNION ALL
    SELECT 9,  4, 13, N'Trà chanh sả',          20000, 2, N'' UNION ALL

    SELECT 10, 5, 9,  N'Bún bò Huế',            50000, 3, N'' UNION ALL
    SELECT 11, 5, 17, N'Chè ba màu',            25000, 3, N'' UNION ALL

    SELECT 12, 6, 7,  N'Lẩu Thái hải sản',     189000, 2, N'' UNION ALL
    SELECT 13, 6, 16, N'Bia Sài Gòn',           20000, 6, N'' UNION ALL
    SELECT 14, 6, 2,  N'Gỏi cuốn tôm thịt',     40000, 2, N'' UNION ALL

    SELECT 15, 7, 6,  N'Mì xào hải sản',        65000, 2, N'' UNION ALL
    SELECT 16, 7, 15, N'Nước ngọt lon',         15000, 2, N'' UNION ALL

    SELECT 17, 8, 3,  N'Bánh xèo miền Tây',     55000, 2, N'' UNION ALL
    SELECT 18, 8, 12, N'Trà đá',                 5000, 2, N'' UNION ALL

    SELECT 19, 9, 10, N'Hủ tiếu Nam Vang',      50000, 4, N'' UNION ALL
    SELECT 20, 9, 14, N'Cà phê sữa đá',         25000, 4, N'' UNION ALL

    SELECT 21, 10, 4, N'Cơm tấm sườn bì',       65000, 3, N'' UNION ALL
    SELECT 22, 10, 16, N'Bia Sài Gòn',          20000, 3, N'' UNION ALL
    SELECT 23, 10, 18, N'Bánh flan caramel',    20000, 3, N'' UNION ALL

    SELECT 24, 11, 11, N'Bún chả Hà Nội',       50000, 2, N'' UNION ALL
    SELECT 25, 11, 13, N'Trà chanh sả',         20000, 2, N'' UNION ALL

    SELECT 26, 12, 8,  N'Phở bò tái nạm',       55000, 2, N'' UNION ALL
    SELECT 27, 12, 1,  N'Chả giò chiên',        45000, 1, N'' UNION ALL

    SELECT 28, 13, 7,  N'Lẩu Thái hải sản',    189000, 1, N'' UNION ALL
    SELECT 29, 13, 16, N'Bia Sài Gòn',          20000, 8, N'' UNION ALL
    SELECT 30, 13, 17, N'Chè ba màu',           25000, 4, N'' UNION ALL

    SELECT 31, 14, 5,  N'Cơm gà xối mỡ',        55000, 2, N'' UNION ALL
    SELECT 32, 14, 15, N'Nước ngọt lon',        15000, 2, N''
)
INSERT INTO dbo.ChiTietHoaDon
    (Id, HoaDonId, MonAnId, TenMon, DonGia, SoLuong, GhiChu)
SELECT Id, HoaDonId, MonAnId, TenMon, DonGia, SoLuong, GhiChu
FROM ChiTietMau;

SET IDENTITY_INSERT dbo.ChiTietHoaDon OFF;
GO

/* Cập nhật lại mốc IDENTITY sau khi chèn ID thủ công */
DBCC CHECKIDENT ('dbo.BanAn', RESEED, 12);
DBCC CHECKIDENT ('dbo.MonAn', RESEED, 18);
DBCC CHECKIDENT ('dbo.HoaDon', RESEED, 14);
DBCC CHECKIDENT ('dbo.ChiTietHoaDon', RESEED, 32);
GO

PRINT N'Đã thêm dữ liệu mẫu.';
GO

/* ------------------------------------------------------------
   7. KIỂM TRA
   ------------------------------------------------------------ */
SELECT N'BanAn' AS Bang, COUNT(*) AS SoDong FROM dbo.BanAn
UNION ALL SELECT N'MonAn', COUNT(*) FROM dbo.MonAn
UNION ALL SELECT N'HoaDon', COUNT(*) FROM dbo.HoaDon
UNION ALL SELECT N'ChiTietHoaDon', COUNT(*) FROM dbo.ChiTietHoaDon
UNION ALL SELECT N'KhuyenMai', COUNT(*) FROM dbo.KhuyenMai
UNION ALL SELECT N'CauHinhThanhToan', COUNT(*) FROM dbo.CauHinhThanhToan
UNION ALL SELECT N'TuyChonGhiChu', COUNT(*) FROM dbo.TuyChonGhiChu;
GO

SELECT TOP 10
    ct.TenMon,
    SUM(ct.SoLuong) AS SoLuongBan,
    SUM(ct.SoLuong * ct.DonGia) AS DoanhThu
FROM dbo.ChiTietHoaDon ct
JOIN dbo.HoaDon hd ON hd.Id = ct.HoaDonId
WHERE hd.DaThanhToan = 1
GROUP BY ct.TenMon
ORDER BY SoLuongBan DESC, DoanhThu DESC;
GO

PRINT N'HOÀN TẤT: database QuanLyQuanAn đã sẵn sàng.';
GO
