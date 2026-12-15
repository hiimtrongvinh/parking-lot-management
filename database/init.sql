-- =============================================================================
-- Hệ thống Quản lý Bãi đỗ xe (Parking Lot Management System)
-- Database Initialization Script (Microsoft SQL Server)
-- =============================================================================

IF DB_ID(N'QuanLyBaiDoXe') IS NULL
BEGIN
    CREATE DATABASE QuanLyBaiDoXe;
END
GO

USE QuanLyBaiDoXe;
GO

-- =============================================================================
-- 1. TABLES
-- =============================================================================

IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhanVien (
        Hoten      NVARCHAR(50)  NOT NULL,
        Namsinh    INT           NOT NULL,
        Calamviec  NVARCHAR(250) NULL,
        Taikhoan   VARCHAR(50)   NOT NULL,
        Matkhau    VARCHAR(100)  NOT NULL,
        CONSTRAINT PK_NhanVien PRIMARY KEY (Taikhoan)
    );
END
GO

IF OBJECT_ID(N'dbo.KhuVucDo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhuVucDo (
        Makhuvuc VARCHAR(1)   NOT NULL,
        Succhua  INT          NOT NULL,
        Loaixe   NVARCHAR(20) NOT NULL,
        CONSTRAINT PK_KhuVucDo PRIMARY KEY (Makhuvuc)
    );
END
GO

IF OBJECT_ID(N'dbo.ViTriDo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ViTriDo (
        Mavitri   VARCHAR(3) NOT NULL,
        Makhuvuc  VARCHAR(1) NOT NULL,
        Trangthai BIT        NOT NULL CONSTRAINT DF_ViTriDo_Trangthai DEFAULT (0),
        CONSTRAINT PK_ViTriDo PRIMARY KEY (Mavitri),
        CONSTRAINT FK_ViTriDo_KhuVucDo FOREIGN KEY (Makhuvuc) REFERENCES dbo.KhuVucDo(Makhuvuc)
    );
END
GO

IF OBJECT_ID(N'dbo.VeXe', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VeXe (
        Mave         INT          NOT NULL,
        Bienso       VARCHAR(15)  NOT NULL,
        Loaixe       NVARCHAR(20) NOT NULL,
        Mauxe        NVARCHAR(30) NULL,
        Vitri        VARCHAR(3)   NOT NULL,
        Dongia       INT          NOT NULL,
        Giave        INT          NULL,
        Thoigiannhan DATETIME     NOT NULL,
        Thoigiantra  DATETIME     NULL,
        CONSTRAINT PK_VeXe PRIMARY KEY (Mave, Thoigiannhan),
        CONSTRAINT FK_VeXe_ViTriDo FOREIGN KEY (Vitri) REFERENCES dbo.ViTriDo(Mavitri)
    );
END
GO

-- =============================================================================
-- 2. STORED PROCEDURES
-- =============================================================================

IF OBJECT_ID(N'dbo.ThemNhanVien', N'P') IS NOT NULL
    DROP PROCEDURE dbo.ThemNhanVien;
GO

CREATE PROCEDURE dbo.ThemNhanVien
    @Hoten     NVARCHAR(50),
    @Namsinh   INT,
    @Calamviec NVARCHAR(250),
    @Taikhoan  VARCHAR(50),
    @Matkhau   VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.NhanVien (Hoten, Namsinh, Calamviec, Taikhoan, Matkhau)
    VALUES (@Hoten, @Namsinh, @Calamviec, @Taikhoan, @Matkhau);
END
GO

IF OBJECT_ID(N'dbo.SuaNhanVien', N'P') IS NOT NULL
    DROP PROCEDURE dbo.SuaNhanVien;
GO

CREATE PROCEDURE dbo.SuaNhanVien
    @Hoten     NVARCHAR(50),
    @Namsinh   INT,
    @Calamviec NVARCHAR(250),
    @Taikhoan  VARCHAR(50),
    @Matkhau   VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.NhanVien
    SET Hoten     = @Hoten,
        Namsinh   = @Namsinh,
        Calamviec = @Calamviec,
        Matkhau   = @Matkhau
    WHERE Taikhoan = @Taikhoan;
END
GO

IF OBJECT_ID(N'dbo.XoaNhanVien', N'P') IS NOT NULL
    DROP PROCEDURE dbo.XoaNhanVien;
GO

CREATE PROCEDURE dbo.XoaNhanVien
    @Taikhoan VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.NhanVien
    WHERE Taikhoan = @Taikhoan;
END
GO

IF OBJECT_ID(N'dbo.ThemXeVao', N'P') IS NOT NULL
    DROP PROCEDURE dbo.ThemXeVao;
GO

CREATE PROCEDURE dbo.ThemXeVao
    @Mave   INT,
    @Bienso VARCHAR(15),
    @Loaixe NVARCHAR(20),
    @Mauxe  NVARCHAR(30),
    @Vitri  VARCHAR(3),
    @Dongia INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;
        INSERT INTO dbo.VeXe (Mave, Bienso, Loaixe, Mauxe, Vitri, Dongia, Thoigiannhan)
        VALUES (@Mave, @Bienso, @Loaixe, @Mauxe, @Vitri, @Dongia, GETDATE());

        UPDATE dbo.ViTriDo
        SET Trangthai = 1
        WHERE Mavitri = @Vitri;
    COMMIT TRAN;
END
GO

IF OBJECT_ID(N'dbo.TraXeRa', N'P') IS NOT NULL
    DROP PROCEDURE dbo.TraXeRa;
GO

CREATE PROCEDURE dbo.TraXeRa
    @Vitri VARCHAR(3)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Hientai DATETIME = GETDATE();

    BEGIN TRAN;
        UPDATE dbo.VeXe
        SET Thoigiantra = @Hientai,
            Giave       = Dongia * (DATEDIFF(DAY, Thoigiannhan, @Hientai) + 1)
        WHERE Vitri = @Vitri
          AND Thoigiantra IS NULL;

        UPDATE dbo.ViTriDo
        SET Trangthai = 0
        WHERE Mavitri = @Vitri;
    COMMIT TRAN;
END
GO

-- =============================================================================
-- 3. SEED DATA
-- =============================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVucDo WHERE Makhuvuc = 'A')
    INSERT INTO dbo.KhuVucDo (Makhuvuc, Succhua, Loaixe) VALUES ('A', 25, N'Xe ô tô');

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVucDo WHERE Makhuvuc = 'B')
    INSERT INTO dbo.KhuVucDo (Makhuvuc, Succhua, Loaixe) VALUES ('B', 25, N'Xe máy');

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVucDo WHERE Makhuvuc = 'C')
    INSERT INTO dbo.KhuVucDo (Makhuvuc, Succhua, Loaixe) VALUES ('C', 25, N'Xe đạp');
GO

-- Khởi tạo 75 vị trí đỗ xe (A1-A25, B1-B25, C1-C25)
DECLARE @khuVuc CHAR(1) = 'A';
DECLARE @i INT = 1;
DECLARE @maViTri VARCHAR(3);

WHILE @khuVuc <= 'C'
BEGIN
    WHILE @i <= 25
    BEGIN
        SET @maViTri = @khuVuc + CAST(@i AS VARCHAR(2));

        IF NOT EXISTS (SELECT 1 FROM dbo.ViTriDo WHERE Mavitri = @maViTri)
        BEGIN
            INSERT INTO dbo.ViTriDo (Mavitri, Makhuvuc, Trangthai)
            VALUES (@maViTri, @khuVuc, 0);
        END

        SET @i = @i + 1;
    END

    SET @i = 1;
    SET @khuVuc = CHAR(ASCII(@khuVuc) + 1);
END
GO

-- Dữ liệu nhân viên mẫu (chỉ chèn khi bảng đang trống)
IF NOT EXISTS (SELECT 1 FROM dbo.NhanVien)
BEGIN
    INSERT INTO dbo.NhanVien (Hoten, Namsinh, Calamviec, Taikhoan, Matkhau)
    VALUES
        (N'Nguyễn Văn An', 2000, N'Ngày thứ 2, Ngày thứ 4, Ngày thứ 6', 'nv_an', '123456'),
        (N'Trần Thị Bình', 2001, N'Đêm thứ 3, Đêm thứ 5, Ngày chủ nhật', 'nv_binh', '123456');
END
GO
