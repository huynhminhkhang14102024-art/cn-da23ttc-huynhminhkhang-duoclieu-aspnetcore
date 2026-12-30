-- Chạy trong database nghiệp vụ đã có bảng dbo.CayDuocLieu.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID(N'dbo.CayDuocLieu', N'U') IS NULL
    THROW 50000, N'Hãy chọn database nghiệp vụ đã khởi tạo.', 1;

IF OBJECT_ID(N'dbo.GiaoDichKho', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GiaoDichKho
    (
        MaGiaoDich bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_GiaoDichKho PRIMARY KEY,
        MaYeuCau uniqueidentifier NOT NULL CONSTRAINT UQ_GiaoDichKho_MaYeuCau UNIQUE,
        MaCay int NOT NULL CONSTRAINT FK_GiaoDichKho_CayDuocLieu REFERENCES dbo.CayDuocLieu(MaCay),
        SoLuongKg decimal(12,3) NOT NULL CONSTRAINT CK_GiaoDichKho_SoLuong CHECK (SoLuongKg <> 0),
        NguoiLap nvarchar(256) NOT NULL,
        GhiChu nvarchar(250) NULL,
        NgayLapUtc datetime2(0) NOT NULL CONSTRAINT DF_GiaoDichKho_NgayLap DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_GiaoDichKho_MaCay ON dbo.GiaoDichKho(MaCay) INCLUDE (SoLuongKg);
END;
GO

CREATE OR ALTER PROCEDURE dbo.GhiGiaoDichKho
    @MaYeuCau uniqueidentifier,
    @MaCay int,
    @SoLuongKg decimal(12,3),
    @NguoiLap nvarchar(256),
    @GhiChu nvarchar(250)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @KetQua int;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Khóa theo cây để hai phiếu xuất đồng thời không thể dùng cùng số tồn.
        IF NOT EXISTS (SELECT 1 FROM dbo.CayDuocLieu WITH (UPDLOCK, HOLDLOCK) WHERE MaCay = @MaCay)
            SET @KetQua = 1;
        ELSE IF EXISTS (SELECT 1 FROM dbo.GiaoDichKho WHERE MaYeuCau = @MaYeuCau)
            SET @KetQua = 2;
        ELSE IF @SoLuongKg < 0 AND -@SoLuongKg >
            (SELECT COALESCE(SUM(SoLuongKg), 0) FROM dbo.GiaoDichKho WHERE MaCay = @MaCay)
            SET @KetQua = 3;
        ELSE
        BEGIN
            INSERT dbo.GiaoDichKho (MaYeuCau, MaCay, SoLuongKg, NguoiLap, GhiChu)
            VALUES (@MaYeuCau, @MaCay, @SoLuongKg, @NguoiLap, @GhiChu);
            SET @KetQua = 0;
        END;

        COMMIT TRANSACTION;
        SELECT @KetQua AS [Value];
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
