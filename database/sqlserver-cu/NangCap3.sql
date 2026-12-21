/* ============================================================
   NÂNG CẤP 3: KHUYẾN MÃI THEO MÓN / THEO COMBO
   ------------------------------------------------------------
   - KhuyenMai.LoaiApDung: HoaDon (toàn hóa đơn) | MonAn (món) | Combo
   - Bảng KhuyenMaiMonAn: danh sách món áp dụng (và số lượng với combo)
   An toàn khi chạy lại.
   ============================================================ */

USE QuanLyQuanAn;
GO

/* ---- 1. Cột LoaiApDung ---- */
IF COL_LENGTH(N'dbo.KhuyenMai', N'LoaiApDung') IS NULL
BEGIN
    ALTER TABLE dbo.KhuyenMai
        ADD LoaiApDung NVARCHAR(20) NOT NULL
            CONSTRAINT DF_KhuyenMai_LoaiApDung DEFAULT (N'HoaDon');
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_KhuyenMai_LoaiApDung')
BEGIN
    ALTER TABLE dbo.KhuyenMai
        ADD CONSTRAINT CK_KhuyenMai_LoaiApDung
            CHECK (LoaiApDung IN (N'HoaDon', N'MonAn', N'Combo'));
END
GO

/* ---- 2. Bảng món áp dụng khuyến mãi / thành phần combo ---- */
IF OBJECT_ID(N'dbo.KhuyenMaiMonAn', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhuyenMaiMonAn
    (
        Id           INT IDENTITY(1,1) NOT NULL,
        KhuyenMaiId  INT NOT NULL,
        MonAnId      INT NOT NULL,
        SoLuong      INT NOT NULL CONSTRAINT DF_KhuyenMaiMonAn_SoLuong DEFAULT (1),

        CONSTRAINT PK_KhuyenMaiMonAn PRIMARY KEY (Id),
        CONSTRAINT FK_KhuyenMaiMonAn_KhuyenMai
            FOREIGN KEY (KhuyenMaiId) REFERENCES dbo.KhuyenMai(Id) ON DELETE CASCADE,
        CONSTRAINT FK_KhuyenMaiMonAn_MonAn
            FOREIGN KEY (MonAnId) REFERENCES dbo.MonAn(Id),
        CONSTRAINT UQ_KhuyenMaiMonAn UNIQUE (KhuyenMaiId, MonAnId),
        CONSTRAINT CK_KhuyenMaiMonAn_SoLuong CHECK (SoLuong > 0)
    );
    CREATE INDEX IX_KhuyenMaiMonAn_MonAnId ON dbo.KhuyenMaiMonAn(MonAnId);
END
GO

/* ---- 3. Dữ liệu mẫu ---- */
IF NOT EXISTS (SELECT 1 FROM dbo.KhuyenMai WHERE Ten = N'Giảm 20% món nước')
BEGIN
    DECLARE @kmMon INT;

    INSERT INTO dbo.KhuyenMai
        (Ten, MoTa, LoaiGiam, GiaTri, NgayBatDau, NgayKetThuc, DangHoatDong, SoNguoiToiThieu, LoaiApDung)
    VALUES
        (N'Giảm 20% món nước', N'Giảm 20% cho các món nước khi gọi món.',
         N'PhanTram', 20, DATEADD(DAY, -7, CAST(SYSDATETIME() AS DATE)),
         DATEADD(DAY, 60, CAST(SYSDATETIME() AS DATE)), 1, 0, N'MonAn');

    SET @kmMon = SCOPE_IDENTITY();

    INSERT INTO dbo.KhuyenMaiMonAn (KhuyenMaiId, MonAnId, SoLuong)
    SELECT @kmMon, m.Id, 1
    FROM dbo.MonAn m
    WHERE m.Ten IN (N'Phở bò tái nạm', N'Bún bò Huế', N'Hủ tiếu Nam Vang', N'Bún chả Hà Nội')
      AND NOT EXISTS (SELECT 1 FROM dbo.KhuyenMaiMonAn x
                      WHERE x.KhuyenMaiId = @kmMon AND x.MonAnId = m.Id);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.KhuyenMai WHERE Ten = N'Combo cơm tấm + trà đá')
BEGIN
    DECLARE @kmCombo INT;

    INSERT INTO dbo.KhuyenMai
        (Ten, MoTa, LoaiGiam, GiaTri, NgayBatDau, NgayKetThuc, DangHoatDong, SoNguoiToiThieu, LoaiApDung)
    VALUES
        (N'Combo cơm tấm + trà đá', N'Combo tiết kiệm: cơm tấm sườn bì kèm trà đá.',
         N'SoTien', 65000, DATEADD(DAY, -7, CAST(SYSDATETIME() AS DATE)),
         DATEADD(DAY, 60, CAST(SYSDATETIME() AS DATE)), 1, 0, N'Combo');

    SET @kmCombo = SCOPE_IDENTITY();

    INSERT INTO dbo.KhuyenMaiMonAn (KhuyenMaiId, MonAnId, SoLuong)
    SELECT @kmCombo, m.Id, 1
    FROM dbo.MonAn m
    WHERE m.Ten IN (N'Cơm tấm sườn bì', N'Trà đá')
      AND NOT EXISTS (SELECT 1 FROM dbo.KhuyenMaiMonAn x
                      WHERE x.KhuyenMaiId = @kmCombo AND x.MonAnId = m.Id);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.KhuyenMai WHERE Ten = N'Combo lẩu Thái 2 người')
BEGIN
    DECLARE @kmCombo2 INT;

    INSERT INTO dbo.KhuyenMai
        (Ten, MoTa, LoaiGiam, GiaTri, NgayBatDau, NgayKetThuc, DangHoatDong, SoNguoiToiThieu, LoaiApDung)
    VALUES
        (N'Combo lẩu Thái 2 người', N'Lẩu Thái hải sản kèm 2 nước ngọt.',
         N'SoTien', 199000, DATEADD(DAY, -7, CAST(SYSDATETIME() AS DATE)),
         DATEADD(DAY, 60, CAST(SYSDATETIME() AS DATE)), 1, 2, N'Combo');

    SET @kmCombo2 = SCOPE_IDENTITY();

    INSERT INTO dbo.KhuyenMaiMonAn (KhuyenMaiId, MonAnId, SoLuong)
    SELECT @kmCombo2, m.Id, CASE WHEN m.Ten = N'Nước ngọt lon' THEN 2 ELSE 1 END
    FROM dbo.MonAn m
    WHERE m.Ten IN (N'Lẩu Thái hải sản', N'Nước ngọt lon')
      AND NOT EXISTS (SELECT 1 FROM dbo.KhuyenMaiMonAn x
                      WHERE x.KhuyenMaiId = @kmCombo2 AND x.MonAnId = m.Id);
END
GO

/* ---- 4. Kiểm tra ---- */
SELECT k.Id, k.Ten, k.LoaiApDung, k.LoaiGiam, k.GiaTri,
       COUNT(c.Id) AS SoMon
FROM dbo.KhuyenMai k
LEFT JOIN dbo.KhuyenMaiMonAn c ON c.KhuyenMaiId = k.Id
GROUP BY k.Id, k.Ten, k.LoaiApDung, k.LoaiGiam, k.GiaTri
ORDER BY k.Id;
GO
