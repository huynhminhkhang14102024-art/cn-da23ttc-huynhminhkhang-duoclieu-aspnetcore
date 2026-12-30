/*
    ĐỒ ÁN: QUẢN LÝ DANH MỤC CÂY DƯỢC LIỆU
    PHẦN 1 - TẠO CƠ SỞ DỮ LIỆU, 15 BẢNG VÀ CÁC CHỈ MỤC

    Cách hoạt động:
    - Nếu database chưa tồn tại: tạo mới.
    - Nếu bảng đã tồn tại: giữ dữ liệu và bổ sung các cột mà bản web hiện tại cần.
    - Tạo khóa chính, khóa ngoại và các chỉ mục cho bảng mới.

    LƯU Ý: Nếu cơ sở dữ liệu đã có bảng với cấu trúc khác, lệnh
    IF OBJECT_ID bỏ qua bảng đã có. Script chỉ nâng cấp các cột được liệt kê riêng bên dưới.
    Hãy sao lưu trước khi thay đổi cơ sở dữ liệu đang sử dụng.
*/

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

IF DB_ID(N'QuanLyCayDuocLieu') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [QuanLyCayDuocLieu] COLLATE Vietnamese_100_CI_AS');
END;
GO

USE [QuanLyCayDuocLieu];
GO

/* 
   A. HE THONG TAI KHOAN, PHAN QUYEN
 */

-- 1. Vai trò: phân quyền quản trị viên và người sử dụng.
IF OBJECT_ID(N'dbo.VaiTro', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VaiTro
    (
        MaVaiTro    INT            NOT NULL,
        TenVaiTro   NVARCHAR(50)   NOT NULL,
        MoTa        NVARCHAR(255)  NULL,
        CONSTRAINT PK_VaiTro PRIMARY KEY (MaVaiTro),
        CONSTRAINT UQ_VaiTro_TenVaiTro UNIQUE (TenVaiTro)
    );
END;
GO

-- 2. Tài khoản: MatKhauHash chứa chuỗi băm mật khẩu, KHÔNG lưu mật khẩu thuần.
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        MaTK          INT IDENTITY(1,1) NOT NULL,
        MaVaiTro      INT               NOT NULL,
        TenDN         NVARCHAR(50)      NOT NULL,
        MatKhauHash   NVARCHAR(255)     NOT NULL,
        HoTen         NVARCHAR(150)     NULL,
        Email         NVARCHAR(255)     NULL,
        TrangThai     BIT               NOT NULL
                       CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT (1),
        NgayTao       DATETIME2(0)      NOT NULL
                       CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaTK),
        CONSTRAINT FK_TaiKhoan_VaiTro FOREIGN KEY (MaVaiTro)
            REFERENCES dbo.VaiTro(MaVaiTro),
        CONSTRAINT UQ_TaiKhoan_TenDN UNIQUE (TenDN)
    );
END;
GO

/* =====================================================
   B. DANH MUC VA DAC DIEM CAY DUOC LIEU
   ===================================================== */

-- 3. Nhóm cây: mỗi nhóm quản lý nhiều cây dược liệu.
IF OBJECT_ID(N'dbo.NhomCay', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhomCay
    (
        MaNhom      INT IDENTITY(1,1) NOT NULL,
        TenNhom     NVARCHAR(150)     NOT NULL,
        MoTaNhom    NVARCHAR(MAX)     NULL,
        CONSTRAINT PK_NhomCay PRIMARY KEY (MaNhom),
        CONSTRAINT UQ_NhomCay_TenNhom UNIQUE (TenNhom)
    );
END;
GO

-- 4. Cây dược liệu: MaNhom là khóa ngoại trỏ tới nhóm cây.
IF OBJECT_ID(N'dbo.CayDuocLieu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CayDuocLieu
    (
        MaCay           INT IDENTITY(1,1) NOT NULL,
        MaNhom          INT               NOT NULL,
        TenCay          NVARCHAR(150)     NOT NULL,
        TenKhoaHoc      NVARCHAR(255)     NULL,
        BoPhanDung      NVARCHAR(255)     NULL,
        Than            NVARCHAR(MAX)     NULL,
        La              NVARCHAR(MAX)     NULL,
        Hoa             NVARCHAR(MAX)     NULL,
        Qua             NVARCHAR(MAX)     NULL,
        Re              NVARCHAR(MAX)     NULL,
        Canh            NVARCHAR(MAX)     NULL,
        MoTa            NVARCHAR(MAX)     NULL,
        NguonThamKhao   NVARCHAR(500)     NULL,
        NgayTao         DATETIME2(0)      NOT NULL
                        CONSTRAINT DF_CayDuocLieu_NgayTao DEFAULT (SYSUTCDATETIME()),
        NgayCapNhat     DATETIME2(0)      NULL,
        CONSTRAINT PK_CayDuocLieu PRIMARY KEY (MaCay),
        CONSTRAINT FK_CayDuocLieu_NhomCay FOREIGN KEY (MaNhom)
            REFERENCES dbo.NhomCay(MaNhom)
    );
END;
GO

-- 5. Ảnh cây: một cây có thể có nhiều ảnh, tối đa một ảnh đại diện.
IF OBJECT_ID(N'dbo.AnhCay', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AnhCay
    (
        MaAnh          INT IDENTITY(1,1) NOT NULL,
        MaCay          INT               NOT NULL,
        DuongDan       NVARCHAR(500)     NOT NULL,
        MoTaAnh        NVARCHAR(255)     NULL,
        LaAnhDaiDien   BIT               NOT NULL
                       CONSTRAINT DF_AnhCay_LaAnhDaiDien DEFAULT (0),
        CONSTRAINT PK_AnhCay PRIMARY KEY (MaAnh),
        CONSTRAINT FK_AnhCay_CayDuocLieu FOREIGN KEY (MaCay)
            REFERENCES dbo.CayDuocLieu(MaCay)
    );
END;
GO

-- 6. Quy trình canh tác: một cây có thể có nhiều quy trình khác nhau.
IF OBJECT_ID(N'dbo.QuyTrinhCanhTac', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QuyTrinhCanhTac
    (
        MaQuyTrinh     INT IDENTITY(1,1) NOT NULL,
        MaCay          INT               NOT NULL,
        TenQuyTrinh    NVARCHAR(200)     NOT NULL,
        MucDichSuDung  NVARCHAR(200)     NULL,
        QuyTrinhTrong  NVARCHAR(MAX)     NULL,
        ChamSoc        NVARCHAR(MAX)     NULL,
        ThuHai         NVARCHAR(MAX)     NULL,
        GhiChu         NVARCHAR(MAX)     NULL,
        NguonThamKhao  NVARCHAR(500)     NULL,
        CONSTRAINT PK_QuyTrinhCanhTac PRIMARY KEY (MaQuyTrinh),
        CONSTRAINT FK_QuyTrinhCanhTac_CayDuocLieu FOREIGN KEY (MaCay)
            REFERENCES dbo.CayDuocLieu(MaCay),
        CONSTRAINT UQ_QuyTrinhCanhTac_Cay_Ten UNIQUE (MaCay, TenQuyTrinh)
    );
END;
GO

/* =====================================================
   C. DIA DIEM / VUNG TRONG
   ===================================================== */

-- 7. Vùng trồng: DienTich và DienTichTrong tính theo mét vuông (m²);
-- ChiPhi và DoanhThu là số liệu VND của toàn vùng tại thời điểm ghi nhận.
IF OBJECT_ID(N'dbo.VungTrong', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VungTrong
    (
        MaVung       INT IDENTITY(1,1) NOT NULL,
        TenVung      NVARCHAR(200)     NOT NULL,
        DiaChi       NVARCHAR(255)     NOT NULL,
        QuyMo        NVARCHAR(100)     NULL,
        DienTich     DECIMAL(14,2)     NULL,
        ChiPhi       DECIMAL(18,2)     NULL,
        DoanhThu     DECIMAL(18,2)     NULL,
        GhiChu       NVARCHAR(MAX)     NULL,
        NgayCapNhatSoLieu DATETIME2(0) NOT NULL CONSTRAINT DF_VungTrong_NgayCapNhatSoLieu DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_VungTrong PRIMARY KEY (MaVung),
        CONSTRAINT CK_VungTrong_DienTich CHECK (DienTich IS NULL OR DienTich >= 0),
        CONSTRAINT CK_VungTrong_ChiPhi CHECK (ChiPhi IS NULL OR ChiPhi >= 0),
        CONSTRAINT CK_VungTrong_DoanhThu CHECK (DoanhThu IS NULL OR DoanhThu >= 0)
    );
END;
GO

-- 8. Bảng nối nhiều-nhiều giữa cây dược liệu và vùng trồng.
IF OBJECT_ID(N'dbo.CayVungTrong', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CayVungTrong
    (
        MaCay          INT           NOT NULL,
        MaVung         INT           NOT NULL,
        DienTichTrong  DECIMAL(14,2) NULL,
        NgayBatDau     DATE          NULL,
        GhiChu         NVARCHAR(500) NULL,
        CONSTRAINT PK_CayVungTrong PRIMARY KEY (MaCay, MaVung),
        CONSTRAINT FK_CayVungTrong_CayDuocLieu FOREIGN KEY (MaCay)
            REFERENCES dbo.CayDuocLieu(MaCay),
        CONSTRAINT FK_CayVungTrong_VungTrong FOREIGN KEY (MaVung)
            REFERENCES dbo.VungTrong(MaVung),
        CONSTRAINT CK_CayVungTrong_DienTichTrong
            CHECK (DienTichTrong IS NULL OR DienTichTrong >= 0)
    );
END;
GO

/* =====================================================
   D. BENH VA CONG DUNG CAY
   ===================================================== */

-- 9. Danh mục bệnh/triệu chứng phục vụ mục đích tra cứu.
IF OBJECT_ID(N'dbo.Benh', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Benh
    (
        MaBenh       INT IDENTITY(1,1) NOT NULL,
        TenBenh      NVARCHAR(150)     NOT NULL,
        TrieuChung   NVARCHAR(MAX)     NULL,
        MoTaBenh     NVARCHAR(MAX)     NULL,
        CONSTRAINT PK_Benh PRIMARY KEY (MaBenh),
        CONSTRAINT UQ_Benh_TenBenh UNIQUE (TenBenh)
    );
END;
GO

-- 10. Công dụng: bảng nối giữa cây dược liệu và bệnh/triệu chứng.
-- Mỗi cặp (MaCay, MaBenh) có một mô tả và lưu ý liên quan.
IF OBJECT_ID(N'dbo.CongDungCay', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CongDungCay
    (
        MaCongDung   INT IDENTITY(1,1) NOT NULL,
        MaCay        INT               NOT NULL,
        MaBenh       INT               NOT NULL,
        CongDung     NVARCHAR(MAX)     NOT NULL,
        LuuY         NVARCHAR(MAX)     NULL,
        NguonThamKhao NVARCHAR(500)    NULL,
        DaXacMinh    BIT               NOT NULL CONSTRAINT DF_CongDungCay_DaXacMinh DEFAULT 0,
        CONSTRAINT PK_CongDungCay PRIMARY KEY (MaCongDung),
        CONSTRAINT FK_CongDungCay_CayDuocLieu FOREIGN KEY (MaCay)
            REFERENCES dbo.CayDuocLieu(MaCay),
        CONSTRAINT FK_CongDungCay_Benh FOREIGN KEY (MaBenh)
            REFERENCES dbo.Benh(MaBenh),
        CONSTRAINT UQ_CongDungCay_Cay_Benh UNIQUE (MaCay, MaBenh)
    );
END;
GO

/* =====================================================
   E. BAI THUOC, THANH PHAN, BENH, TAC DUNG PHU
   ===================================================== */

-- 11. Danh mục bài thuốc.
IF OBJECT_ID(N'dbo.BaiThuoc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BaiThuoc
    (
        MaBaiThuoc     INT IDENTITY(1,1) NOT NULL,
        TenBaiThuoc    NVARCHAR(200)     NOT NULL,
        CachBaoChe     NVARCHAR(MAX)     NULL,
        CachDung       NVARCHAR(MAX)     NULL,
        LieuLuongDung  NVARCHAR(150)     NULL,
        LuuY           NVARCHAR(MAX)     NULL,
        NguonThamKhao  NVARCHAR(500)     NULL,
        DaXacMinh      BIT               NOT NULL CONSTRAINT DF_BaiThuoc_DaXacMinh DEFAULT 0,
        CONSTRAINT PK_BaiThuoc PRIMARY KEY (MaBaiThuoc)
    );
END;
GO

-- 12. Thành phần: một bài thuốc có thể có nhiều cây,
-- và mỗi cây có thể xuất hiện trong nhiều bài thuốc khác nhau.
IF OBJECT_ID(N'dbo.ThanhPhanBaiThuoc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ThanhPhanBaiThuoc
    (
        MaThanhPhan   INT IDENTITY(1,1) NOT NULL,
        MaBaiThuoc    INT               NOT NULL,
        MaCay         INT               NOT NULL,
        BoPhanDung    NVARCHAR(100)     NOT NULL,
        LieuLuong     DECIMAL(12,3)     NULL,
        DonVi         NVARCHAR(50)      NULL,
        GhiChu        NVARCHAR(255)     NULL,
        CONSTRAINT PK_ThanhPhanBaiThuoc PRIMARY KEY (MaThanhPhan),
        CONSTRAINT FK_ThanhPhanBaiThuoc_BaiThuoc FOREIGN KEY (MaBaiThuoc)
            REFERENCES dbo.BaiThuoc(MaBaiThuoc),
        CONSTRAINT FK_ThanhPhanBaiThuoc_CayDuocLieu FOREIGN KEY (MaCay)
            REFERENCES dbo.CayDuocLieu(MaCay),
        CONSTRAINT UQ_ThanhPhanBaiThuoc_Bai_Cay_BoPhan
            UNIQUE (MaBaiThuoc, MaCay, BoPhanDung),
        CONSTRAINT CK_ThanhPhanBaiThuoc_LieuLuong
            CHECK (LieuLuong IS NULL OR LieuLuong > 0),
        CONSTRAINT CK_ThanhPhanBaiThuoc_DonVi
            CHECK (LieuLuong IS NULL OR DonVi IS NOT NULL)
    );
END;
GO

-- 13. Bảng nối nhiều-nhiều giữa bài thuốc và bệnh.
IF OBJECT_ID(N'dbo.BaiThuocBenh', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BaiThuocBenh
    (
        MaBaiThuoc  INT           NOT NULL,
        MaBenh      INT           NOT NULL,
        GhiChu      NVARCHAR(500) NULL,
        CONSTRAINT PK_BaiThuocBenh PRIMARY KEY (MaBaiThuoc, MaBenh),
        CONSTRAINT FK_BaiThuocBenh_BaiThuoc FOREIGN KEY (MaBaiThuoc)
            REFERENCES dbo.BaiThuoc(MaBaiThuoc),
        CONSTRAINT FK_BaiThuocBenh_Benh FOREIGN KEY (MaBenh)
            REFERENCES dbo.Benh(MaBenh)
    );
END;
GO

-- 14. Danh mục tác dụng phụ.
IF OBJECT_ID(N'dbo.TacDungPhu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TacDungPhu
    (
        MaTDP       INT IDENTITY(1,1) NOT NULL,
        TenTDP      NVARCHAR(150)     NOT NULL,
        MoTa        NVARCHAR(MAX)     NULL,
        MucDo       NVARCHAR(100)     NULL,
        CachXuLy    NVARCHAR(MAX)     NULL,
        LuuY        NVARCHAR(MAX)     NULL,
        CONSTRAINT PK_TacDungPhu PRIMARY KEY (MaTDP),
        CONSTRAINT UQ_TacDungPhu_TenTDP UNIQUE (TenTDP)
    );
END;
GO

-- 15. Bảng nối nhiều-nhiều giữa bài thuốc và tác dụng phụ.
IF OBJECT_ID(N'dbo.BaiThuocTacDungPhu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BaiThuocTacDungPhu
    (
        MaBaiThuoc  INT           NOT NULL,
        MaTDP       INT           NOT NULL,
        LuuY        NVARCHAR(500) NULL,
        CONSTRAINT PK_BaiThuocTacDungPhu PRIMARY KEY (MaBaiThuoc, MaTDP),
        CONSTRAINT FK_BaiThuocTacDungPhu_BaiThuoc FOREIGN KEY (MaBaiThuoc)
            REFERENCES dbo.BaiThuoc(MaBaiThuoc),
        CONSTRAINT FK_BaiThuocTacDungPhu_TacDungPhu FOREIGN KEY (MaTDP)
            REFERENCES dbo.TacDungPhu(MaTDP)
    );
END;
GO

/* =====================================================
   F. INDEX PHUC VU TIM KIEM VA JOIN
   ===================================================== */

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.TaiKhoan') AND name = N'UX_TaiKhoan_Email')
    CREATE UNIQUE INDEX UX_TaiKhoan_Email ON dbo.TaiKhoan(Email) WHERE Email IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.TaiKhoan') AND name = N'IX_TaiKhoan_MaVaiTro')
    CREATE INDEX IX_TaiKhoan_MaVaiTro ON dbo.TaiKhoan(MaVaiTro);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CayDuocLieu') AND name = N'IX_CayDuocLieu_MaNhom')
    CREATE INDEX IX_CayDuocLieu_MaNhom ON dbo.CayDuocLieu(MaNhom);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CayDuocLieu') AND name = N'IX_CayDuocLieu_TenCay')
    CREATE INDEX IX_CayDuocLieu_TenCay ON dbo.CayDuocLieu(TenCay);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AnhCay') AND name = N'IX_AnhCay_MaCay')
    CREATE INDEX IX_AnhCay_MaCay ON dbo.AnhCay(MaCay);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.AnhCay') AND name = N'UX_AnhCay_AnhDaiDien')
    CREATE UNIQUE INDEX UX_AnhCay_AnhDaiDien ON dbo.AnhCay(MaCay) WHERE LaAnhDaiDien = 1;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.QuyTrinhCanhTac') AND name = N'IX_QuyTrinhCanhTac_MaCay')
    CREATE INDEX IX_QuyTrinhCanhTac_MaCay ON dbo.QuyTrinhCanhTac(MaCay);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CayVungTrong') AND name = N'IX_CayVungTrong_MaVung')
    CREATE INDEX IX_CayVungTrong_MaVung ON dbo.CayVungTrong(MaVung);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CongDungCay') AND name = N'IX_CongDungCay_MaBenh')
    CREATE INDEX IX_CongDungCay_MaBenh ON dbo.CongDungCay(MaBenh);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ThanhPhanBaiThuoc') AND name = N'IX_ThanhPhanBaiThuoc_MaCay')
    CREATE INDEX IX_ThanhPhanBaiThuoc_MaCay ON dbo.ThanhPhanBaiThuoc(MaCay);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BaiThuoc') AND name = N'IX_BaiThuoc_TenBaiThuoc')
    CREATE INDEX IX_BaiThuoc_TenBaiThuoc ON dbo.BaiThuoc(TenBaiThuoc);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BaiThuocBenh') AND name = N'IX_BaiThuocBenh_MaBenh')
    CREATE INDEX IX_BaiThuocBenh_MaBenh ON dbo.BaiThuocBenh(MaBenh);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BaiThuocTacDungPhu') AND name = N'IX_BaiThuocTacDungPhu_MaTDP')
    CREATE INDEX IX_BaiThuocTacDungPhu_MaTDP ON dbo.BaiThuocTacDungPhu(MaTDP);
GO

-- Bổ sung: không cho phép hai cây có cùng tên khoa học (nếu dữ liệu cũ không trùng).
-- Chỉ mục lọc vẫn cho phép nhiều cây chưa xác định tên khoa học (NULL).
-- Nếu dữ liệu cũ có tên khoa học trùng, KHÔNG tự xóa/sửa; thông báo để xử lý thủ công.
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.CayDuocLieu')
      AND name = N'UX_CayDuocLieu_TenKhoaHoc'
)
BEGIN
    IF EXISTS (
        SELECT 1 FROM dbo.CayDuocLieu
        WHERE TenKhoaHoc IS NOT NULL
        GROUP BY TenKhoaHoc
        HAVING COUNT(*) > 1
    )
        PRINT N'CHÚ Ý: Có tên khoa học trùng; chưa tạo chỉ mục UNIQUE, hãy kiểm tra mục 03.';
    ELSE
        CREATE UNIQUE INDEX UX_CayDuocLieu_TenKhoaHoc
        ON dbo.CayDuocLieu(TenKhoaHoc)
        WHERE TenKhoaHoc IS NOT NULL;
END;
GO


-- Đồng bộ các cột mới khi chạy lại trên database đã được tạo bằng script cũ.
IF COL_LENGTH(N'dbo.QuyTrinhCanhTac', N'NguonThamKhao') IS NULL
    ALTER TABLE dbo.QuyTrinhCanhTac ADD NguonThamKhao nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.VungTrong', N'NgayCapNhatSoLieu') IS NULL
    ALTER TABLE dbo.VungTrong ADD NgayCapNhatSoLieu datetime2(0) NOT NULL
        CONSTRAINT DF_VungTrong_NgayCapNhatSoLieu DEFAULT SYSUTCDATETIME();
IF COL_LENGTH(N'dbo.CongDungCay', N'NguonThamKhao') IS NULL
    ALTER TABLE dbo.CongDungCay ADD NguonThamKhao nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.CongDungCay', N'DaXacMinh') IS NULL
    ALTER TABLE dbo.CongDungCay ADD DaXacMinh bit NOT NULL CONSTRAINT DF_CongDungCay_DaXacMinh DEFAULT 0;
IF COL_LENGTH(N'dbo.BaiThuoc', N'DaXacMinh') IS NULL
    ALTER TABLE dbo.BaiThuoc ADD DaXacMinh bit NOT NULL CONSTRAINT DF_BaiThuoc_DaXacMinh DEFAULT 0;
GO

/*
    PHẦN 2 - THÊM DỮ LIỆU MẪU CHO 15 BẢNG

    - Dữ liệu chỉ phục vụ thử nghiệm, không phải thông tin điều trị đã kiểm chứng.
    - WHERE NOT EXISTS giúp tránh chèn trùng khi chạy lại.
    - Các lệnh INSERT nằm cùng một giao dịch (TRANSACTION).
      COMMIT: lưu mọi thay đổi sau khi tất cả đều thành công.
      ROLLBACK: hoàn tác phần chèn của lần chạy này nếu có lỗi.
    - Không xóa dữ liệu đã có.
*/
USE [QuanLyCayDuocLieu];
GO
SET NOCOUNT ON;    -- Không in thông báo (N rows affected) cho từng câu lệnh.
SET XACT_ABORT ON; -- Lỗi nghiêm trọng sẽ làm giao dịch không thể COMMIT.
GO

BEGIN TRY
    BEGIN TRANSACTION;   -- Bắt đầu thêm dữ liệu mẫu.

/* ===== 01. VAI TRÒ ===== */
-- Danh mục vai trò có mã cố định 1 (quản trị) và 2 (người dùng).
IF NOT EXISTS (SELECT 1 FROM dbo.VaiTro WHERE MaVaiTro = 1)
    INSERT INTO dbo.VaiTro (MaVaiTro, TenVaiTro, MoTa)
    VALUES (1, N'Quản trị viên', N'Quản lý toàn bộ hệ thống');
IF NOT EXISTS (SELECT 1 FROM dbo.VaiTro WHERE MaVaiTro = 2)
    INSERT INTO dbo.VaiTro (MaVaiTro, TenVaiTro, MoTa)
    VALUES (2, N'Người sử dụng', N'Tra cứu cây và bài thuốc');


/* ===== 02. TÀI KHOẢN MẪU ===== */
-- Tài khoản được khóa (TrangThai = 0); chưa thể đăng nhập.
-- Hai tài khoản demo bị khóa; chuỗi hash mô phỏng, không có mật khẩu sử dụng được.
-- Khi làm đăng nhập thật, tạo hash từ ASP.NET Core Identity/PasswordHasher.
INSERT INTO dbo.TaiKhoan (TenDN, MatKhauHash, MaVaiTro, HoTen, Email, TrangThai)
SELECT v.TenDN, v.MatKhauHash, v.MaVaiTro, v.HoTen, v.Email, v.TrangThai
FROM (VALUES
        (N'admin_demo', N'AQAAAAIAAYagAAAAEAgvgPcm7gWOAQLs6/V3BHYUUa4sWuIY+T7ZSxwQZ2y5zVpmUmpaKSzo35+4tSekWw==', 1, N'Tài khoản quản trị thử nghiệm (đã khóa)', N'admin-demo@example.invalid', 0),
        (N'user_demo', N'AQAAAAIAAYagAAAAEFjkvRD9VlZRW3bmmsX0/nqk3fHZ+1CQBkifJCBFELWocvoANr9aJe3vt2CRIZfAqA==', 2, N'Tài khoản người dùng thử nghiệm (đã khóa)', N'user-demo@example.invalid', 0)
) AS v(TenDN, MatKhauHash, MaVaiTro, HoTen, Email, TrangThai)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan AS t WHERE t.TenDN = v.TenDN);



/* ===== 03. NHÓM CÂY ===== */
-- Thêm nhóm cây theo tên, không thêm nếu tên đã tồn tại.
-- Thêm các nhóm chưa có, không làm trùng nhóm đã tồn tại.
INSERT INTO dbo.NhomCay (TenNhom, MoTaNhom)
SELECT v.TenNhom, v.MoTaNhom
FROM (VALUES
        (N'Cây thân thảo', N'Các loài cây thân mềm, không phát triển thân gỗ rõ rệt.'),
        (N'Cây thân gỗ', N'Các loài có thân sinh trưởng thứ cấp và hóa gỗ.'),
        (N'Cây dạng bụi', N'Nhóm cây thường phân cành thành bụi.'),
        (N'Cây dây leo', N'Các loài có thân leo hoặc bám vào giá đỡ.')
) AS v(TenNhom, MoTaNhom)

WHERE NOT EXISTS (
    SELECT 1 FROM dbo.NhomCay AS e WHERE e.TenNhom = v.TenNhom
);



/* ===== 04. CÂY DƯỢC LIỆU ===== */
-- Nối với NhomCay bằng TenNhom để lấy MaNhom cho khóa ngoại.
INSERT INTO dbo.CayDuocLieu (MaNhom, TenCay, TenKhoaHoc, BoPhanDung, Than, La, Hoa, Qua, Re, Canh, MoTa)
SELECT n.MaNhom, v.TenCay, v.TenKhoaHoc, v.BoPhanDung, v.Than, v.La, v.Hoa, v.Qua, v.Re, v.Canh, v.MoTa
FROM (VALUES
        (N'Cây thân thảo', N'Gừng', N'Zingiber officinale Roscoe', N'Thân rễ', N'Thân thảo, có thân rễ dưới đất.', N'Lá thuôn dài, mọc so le.', NULL, NULL, N'Thân rễ phân nhánh.', N'Thân khí sinh dạng giả.', N'Mẫu minh họa đặc điểm cây gừng.'),
        (N'Cây thân thảo', N'Rau má', N'Centella asiatica (L.) Urb.', N'Phần trên mặt đất', N'Thân mềm, bò lan trên đất.', N'Lá gần tròn, cuống dài.', NULL, NULL, N'Rễ mọc tại các đốt thân.', N'Nhánh bò lan.', N'Mẫu minh họa đặc điểm cây rau má.'),
        (N'Cây thân thảo', N'Nghệ', N'Curcuma longa L.', N'Thân rễ', N'Cây thân thảo có thân rễ phát triển.', N'Lá lớn, mọc thành bẹ.', NULL, NULL, N'Thân rễ màu vàng cam.', N'Thân giả hình thành từ bẹ lá.', N'Mẫu minh họa đặc điểm cây nghệ.'),
        (N'Cây thân thảo', N'Sả', N'Cymbopogon citratus (DC.) Stapf', N'Lá và phần gốc thân', N'Mọc thành bụi, gốc bẹ lá áp sát nhau.', N'Lá dài, hẹp, có mùi thơm.', NULL, NULL, N'Rễ chùm.', N'Đẻ nhánh từ gốc.', N'Mẫu minh họa đặc điểm cây sả.'),
        (N'Cây thân thảo', N'Tía tô', N'Perilla frutescens (L.) Britton', N'Lá', N'Thân thảo, phân cành.', N'Lá có răng cưa, có mùi thơm.', N'Hoa nhỏ mọc thành cụm.', NULL, N'Rễ phân nhánh.', N'Cành mọc đối.', N'Mẫu minh họa đặc điểm cây tía tô.'),
        (N'Cây thân thảo', N'Húng chanh', N'Coleus amboinicus Lour.', N'Lá', N'Thân mọng nước, có lông mịn.', N'Lá dày, mép khía, mùi thơm.', NULL, NULL, N'Rễ có thể phát sinh ở đốt.', N'Phân cành.', N'Mẫu minh họa đặc điểm cây húng chanh.'),
        (N'Cây thân thảo', N'Diếp cá', N'Houttuynia cordata Thunb.', N'Phần trên mặt đất', N'Thân mềm, mọc bò hoặc đứng.', N'Lá hình tim, có mùi đặc trưng.', N'Cụm hoa nhỏ.', NULL, N'Thân rễ bò ngầm.', N'Thân có nhiều đốt.', N'Mẫu minh họa đặc điểm cây diếp cá.'),
        (N'Cây thân thảo', N'Bạc hà', N'Mentha arvensis L.', N'Lá và ngọn', N'Thân thảo, thân có tiết diện gần vuông.', N'Lá mọc đối, có mùi thơm.', N'Hoa nhỏ. ', NULL, N'Rễ và thân ngầm phát triển.', N'Cành phân nhánh.', N'Mẫu minh họa đặc điểm cây bạc hà.'),
        (N'Cây thân thảo', N'Nha đam', N'Aloe vera (L.) Burm.f.', N'Lá', N'Thân ngắn.', N'Lá mọng nước, có gai mềm ở mép.', NULL, NULL, N'Rễ chùm.', N'Ít phân cành.', N'Mẫu minh họa đặc điểm cây nha đam.'),
        (N'Cây thân thảo', N'Mã đề', N'Plantago major L.', N'Lá và hạt', N'Thân rất ngắn.', N'Lá mọc thành hoa thị ở gốc.', N'Cụm hoa dạng bông.', N'Quả nang nhỏ.', N'Rễ chùm.', N'Ít thấy cành.', N'Mẫu minh họa đặc điểm cây mã đề.'),
        (N'Cây thân gỗ', N'Quế', N'Cinnamomum cassia (L.) J.Presl', N'Vỏ thân', N'Thân gỗ, vỏ thơm.', N'Lá dày, thuôn dài.', N'Hoa nhỏ mọc thành chùm.', N'Quả mọng nhỏ.', N'Rễ cây gỗ.', N'Phân cành tạo tán.', N'Mẫu minh họa đặc điểm cây quế.'),
        (N'Cây dạng bụi', N'Đinh lăng', N'Polyscias fruticosa (L.) Harms', N'Lá, rễ', N'Cây bụi, thân có thể hóa gỗ.', N'Lá kép xẻ nhiều thùy.', NULL, NULL, N'Rễ phân nhánh.', N'Nhiều cành nhỏ.', N'Mẫu minh họa đặc điểm cây đinh lăng.'),
        (N'Cây dây leo', N'Dây thìa canh', N'Gymnema sylvestre (Retz.) R.Br. ex Sm.', N'Lá', N'Thân leo hóa gỗ.', N'Lá mọc đối, hình bầu dục.', N'Hoa nhỏ mọc thành chùm.', N'Quả dạng đại.', N'Rễ cọc.', N'Cành leo bám.', N'Mẫu minh họa đặc điểm dây thìa canh.')
) AS v(TenNhom, TenCay, TenKhoaHoc, BoPhanDung, Than, La, Hoa, Qua, Re, Canh, MoTa)
JOIN dbo.NhomCay AS n ON n.TenNhom = v.TenNhom
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CayDuocLieu AS c WHERE c.TenKhoaHoc = v.TenKhoaHoc
);

/* ===== 05. ẢNH CÂY ===== */
-- Đường dẫn ảnh hiện chỉ là placeholder; cần bổ sung ảnh thật trong wwwroot/uploads/cay/.
INSERT INTO dbo.AnhCay (MaCay, DuongDan, MoTaAnh, LaAnhDaiDien)
SELECT c.MaCay, v.DuongDan, v.MoTaAnh,
    CASE WHEN EXISTS (SELECT 1 FROM dbo.AnhCay AS a
                      WHERE a.MaCay = c.MaCay AND a.LaAnhDaiDien = 1)
         THEN CAST(0 AS BIT) ELSE CAST(1 AS BIT) END
FROM (VALUES
        (N'Zingiber officinale Roscoe', N'/uploads/cay/demo-gung.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Centella asiatica (L.) Urb.', N'/uploads/cay/demo-rau-ma.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Curcuma longa L.', N'/uploads/cay/demo-nghe.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Cymbopogon citratus (DC.) Stapf', N'/uploads/cay/demo-sa.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Perilla frutescens (L.) Britton', N'/uploads/cay/demo-tia-to.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Coleus amboinicus Lour.', N'/uploads/cay/demo-hung-chanh.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Houttuynia cordata Thunb.', N'/uploads/cay/demo-diep-ca.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Mentha arvensis L.', N'/uploads/cay/demo-bac-ha.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Aloe vera (L.) Burm.f.', N'/uploads/cay/demo-nha-dam.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Plantago major L.', N'/uploads/cay/demo-ma-de.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Cinnamomum cassia (L.) J.Presl', N'/uploads/cay/demo-que.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Polyscias fruticosa (L.) Harms', N'/uploads/cay/demo-dinh-lang.jpg', N'Ảnh minh họa cần tải lên sau'),
        (N'Gymnema sylvestre (Retz.) R.Br. ex Sm.', N'/uploads/cay/demo-day-thia-canh.jpg', N'Ảnh minh họa cần tải lên sau')
) AS v(TenKhoaHoc, DuongDan, MoTaAnh)
JOIN dbo.CayDuocLieu AS c ON c.TenKhoaHoc = v.TenKhoaHoc
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.AnhCay AS a
    WHERE a.MaCay = c.MaCay AND a.DuongDan = v.DuongDan
);



/* ===== 06. QUY TRÌNH CANH TÁC ===== */
INSERT INTO dbo.QuyTrinhCanhTac
    (MaCay, TenQuyTrinh, MucDichSuDung, QuyTrinhTrong, ChamSoc, ThuHai, GhiChu)
SELECT c.MaCay, v.TenQuyTrinh, v.MucDichSuDung, v.QuyTrinhTrong, v.ChamSoc,
       v.ThuHai, v.GhiChu
FROM (VALUES
        (N'Zingiber officinale Roscoe', N'Quy trình tham khảo mô phỏng - Gừng', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Centella asiatica (L.) Urb.', N'Quy trình tham khảo mô phỏng - Rau má', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Curcuma longa L.', N'Quy trình tham khảo mô phỏng - Nghệ', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Cymbopogon citratus (DC.) Stapf', N'Quy trình tham khảo mô phỏng - Sả', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Perilla frutescens (L.) Britton', N'Quy trình tham khảo mô phỏng - Tía tô', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Coleus amboinicus Lour.', N'Quy trình tham khảo mô phỏng - Húng chanh', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Houttuynia cordata Thunb.', N'Quy trình tham khảo mô phỏng - Diếp cá', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Mentha arvensis L.', N'Quy trình tham khảo mô phỏng - Bạc hà', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Aloe vera (L.) Burm.f.', N'Quy trình tham khảo mô phỏng - Nha đam', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Plantago major L.', N'Quy trình tham khảo mô phỏng - Mã đề', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Cinnamomum cassia (L.) J.Presl', N'Quy trình tham khảo mô phỏng - Quế', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Polyscias fruticosa (L.) Harms', N'Quy trình tham khảo mô phỏng - Đinh lăng', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.'),
        (N'Gymnema sylvestre (Retz.) R.Br. ex Sm.', N'Quy trình tham khảo mô phỏng - Dây thìa canh', N'Minh họa nghiệp vụ lập hồ sơ canh tác', N'Khảo sát đất và điều kiện sinh trưởng; lựa chọn cây giống khỏe; ghi nhật ký gieo trồng.', N'Theo dõi độ ẩm, chăm sóc theo điều kiện thực tế và ghi nhận sâu bệnh; không tự ý dùng hóa chất.', N'Chỉ thu hái đúng bộ phận khi đủ điều kiện; ghi nhận ngày thu hái và lô sản phẩm.', N'MẪU GIẢ LẬP: cần xác minh quy trình kỹ thuật tại địa phương trước khi áp dụng.')
) AS v(TenKhoaHoc, TenQuyTrinh, MucDichSuDung, QuyTrinhTrong, ChamSoc, ThuHai, GhiChu)
JOIN dbo.CayDuocLieu c ON c.TenKhoaHoc = v.TenKhoaHoc
WHERE NOT EXISTS (SELECT 1 FROM dbo.QuyTrinhCanhTac AS qt
                  WHERE qt.MaCay = c.MaCay AND qt.TenQuyTrinh = v.TenQuyTrinh);



/* ===== 07. VÙNG TRỒNG ===== */
-- Chi phí, doanh thu là số liệu giả lập (VND); diện tích tính theo m².
INSERT INTO dbo.VungTrong (TenVung, DiaChi, QuyMo, DienTich, ChiPhi, DoanhThu, GhiChu)
SELECT v.TenVung, v.DiaChi, v.QuyMo, v.DienTich, v.ChiPhi, v.DoanhThu, v.GhiChu
FROM (VALUES
        (N'Khu mô phỏng miền núi phía Bắc', N'Địa điểm mô phỏng 01, khu vực miền núi phía Bắc', N'Mô phỏng - vừa', 5000.0, 95000000.0, 120000000.0, N'Số liệu giả lập cho chức năng thống kê.'),
        (N'Khu mô phỏng đồng bằng Bắc Bộ', N'Địa điểm mô phỏng 02, khu vực đồng bằng Bắc Bộ', N'Mô phỏng - nhỏ', 3000.0, 52000000.0, 70000000.0, N'Số liệu giả lập cho chức năng thống kê.'),
        (N'Khu mô phỏng Tây Nguyên', N'Địa điểm mô phỏng 03, khu vực Tây Nguyên', N'Mô phỏng - lớn', 8000.0, 140000000.0, 200000000.0, N'Số liệu giả lập cho chức năng thống kê.'),
        (N'Khu mô phỏng Nam Bộ', N'Địa điểm mô phỏng 04, khu vực Nam Bộ', N'Mô phỏng - vừa', 4500.0, 85000000.0, 110000000.0, N'Số liệu giả lập cho chức năng thống kê.'),
        (N'Khu mô phỏng vùng ven đô', N'Địa điểm mô phỏng 05, vùng ven đô', N'Mô phỏng - nhỏ', 2200.0, 32000000.0, 48000000.0, N'Số liệu giả lập cho chức năng thống kê.'),
        (N'Khu mô phỏng cây leo giàn', N'Địa điểm mô phỏng 06, vùng trồng cây leo giàn', N'Mô phỏng - nhỏ', 2000.0, 29000000.0, 39000000.0, N'Số liệu giả lập cho chức năng thống kê.')
) AS v(TenVung, DiaChi, QuyMo, DienTich, ChiPhi, DoanhThu, GhiChu)

WHERE NOT EXISTS (
    SELECT 1 FROM dbo.VungTrong AS e WHERE e.TenVung = v.TenVung
);

/* ===== 08. CÂY - VÙNG TRỒNG ===== */
-- Bảng liên kết được tạo bằng cách tìm MaCay, MaVung từ tên.
INSERT INTO dbo.CayVungTrong (MaCay, MaVung, DienTichTrong, NgayBatDau, GhiChu)
SELECT c.MaCay, vung.MaVung, v.DienTichTrong,
       CONVERT(DATE, v.NgayBatDau, 23),
       N'Số liệu mô phỏng, không đại diện vùng trồng thực tế.'
FROM (VALUES
        (N'Gừng', N'Khu mô phỏng miền núi phía Bắc', 1200, N'2025-03-01'),
        (N'Nghệ', N'Khu mô phỏng miền núi phía Bắc', 900, N'2025-03-05'),
        (N'Đinh lăng', N'Khu mô phỏng miền núi phía Bắc', 600, N'2025-03-10'),
        (N'Tía tô', N'Khu mô phỏng đồng bằng Bắc Bộ', 500, N'2025-04-01'),
        (N'Diếp cá', N'Khu mô phỏng đồng bằng Bắc Bộ', 600, N'2025-04-01'),
        (N'Mã đề', N'Khu mô phỏng đồng bằng Bắc Bộ', 450, N'2025-04-15'),
        (N'Quế', N'Khu mô phỏng Tây Nguyên', 2000, N'2025-02-10'),
        (N'Đinh lăng', N'Khu mô phỏng Tây Nguyên', 1200, N'2025-02-15'),
        (N'Nghệ', N'Khu mô phỏng Tây Nguyên', 1500, N'2025-02-20'),
        (N'Rau má', N'Khu mô phỏng Nam Bộ', 750, N'2025-05-01'),
        (N'Sả', N'Khu mô phỏng Nam Bộ', 650, N'2025-05-05'),
        (N'Húng chanh', N'Khu mô phỏng Nam Bộ', 400, N'2025-05-10'),
        (N'Bạc hà', N'Khu mô phỏng vùng ven đô', 300, N'2025-06-01'),
        (N'Nha đam', N'Khu mô phỏng vùng ven đô', 500, N'2025-06-05'),
        (N'Tía tô', N'Khu mô phỏng vùng ven đô', 350, N'2025-06-10'),
        (N'Dây thìa canh', N'Khu mô phỏng cây leo giàn', 500, N'2025-04-01'),
        (N'Mã đề', N'Khu mô phỏng cây leo giàn', 200, N'2025-04-10')
) AS v(TenCay, TenVung, DienTichTrong, NgayBatDau)
JOIN dbo.CayDuocLieu c ON c.TenCay = v.TenCay
JOIN dbo.VungTrong vung ON vung.TenVung = v.TenVung
WHERE NOT EXISTS (SELECT 1 FROM dbo.CayVungTrong AS x
                  WHERE x.MaCay = c.MaCay AND x.MaVung = vung.MaVung);



/* ===== 09. BỆNH / TRIỆU CHỨNG ===== */
-- Tên bệnh và triệu chứng chỉ phục vụ minh họa, không hỗ trợ chẩn đoán.
INSERT INTO dbo.Benh (TenBenh, TrieuChung, MoTaBenh)
SELECT v.TenBenh, v.TrieuChung, v.MoTaBenh
FROM (VALUES
        (N'Khó tiêu', N'Cảm giác nặng bụng hoặc khó chịu sau khi ăn.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Cảm lạnh', N'Có thể kèm sổ mũi, hắt hơi, khó chịu.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Ho', N'Phản xạ ho có thể do nhiều nguyên nhân.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Đầy bụng', N'Cảm giác căng hoặc chướng bụng.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Đau họng', N'Cảm giác đau hoặc rát vùng họng.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Kích ứng da nhẹ', N'Da có thể đỏ hoặc ngứa nhẹ.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Mệt mỏi', N'Cảm giác thiếu năng lượng, nhiều nguyên nhân khác nhau.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.'),
        (N'Buồn nôn', N'Cảm giác khó chịu và muốn nôn.', N'Dữ liệu danh mục minh họa, không phải chẩn đoán.')
) AS v(TenBenh, TrieuChung, MoTaBenh)

WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Benh AS e WHERE e.TenBenh = v.TenBenh
);

/* ===== 10. CÔNG DỤNG CÂY - BỆNH ===== */
INSERT INTO dbo.CongDungCay (MaCay, MaBenh, CongDung, LuuY)
SELECT c.MaCay, b.MaBenh,
       N'Liên kết tra cứu minh họa giữa ' + c.TenCay + N' và ' + b.TenBenh
       + N'. Chưa xác minh hiệu quả hoặc chỉ định y khoa.',
       N'Dữ liệu kiểm thử, không dùng để khuyên tự điều trị.'
FROM (VALUES
        (N'Gừng', N'Khó tiêu'),
        (N'Gừng', N'Cảm lạnh'),
        (N'Rau má', N'Kích ứng da nhẹ'),
        (N'Nghệ', N'Khó tiêu'),
        (N'Sả', N'Đầy bụng'),
        (N'Sả', N'Cảm lạnh'),
        (N'Tía tô', N'Cảm lạnh'),
        (N'Tía tô', N'Ho'),
        (N'Húng chanh', N'Ho'),
        (N'Húng chanh', N'Đau họng'),
        (N'Diếp cá', N'Kích ứng da nhẹ'),
        (N'Bạc hà', N'Đầy bụng'),
        (N'Nha đam', N'Kích ứng da nhẹ'),
        (N'Mã đề', N'Ho'),
        (N'Quế', N'Cảm lạnh'),
        (N'Đinh lăng', N'Mệt mỏi'),
        (N'Dây thìa canh', N'Mệt mỏi'),
        (N'Rau má', N'Buồn nôn')
) AS v(TenCay, TenBenh)
JOIN dbo.CayDuocLieu AS c ON c.TenCay = v.TenCay
JOIN dbo.Benh AS b ON b.TenBenh = v.TenBenh
WHERE NOT EXISTS (SELECT 1 FROM dbo.CongDungCay AS x
                  WHERE x.MaCay = c.MaCay AND x.MaBenh = b.MaBenh);



/* ===== 11. BÀI THUỐC (MẪU GIẢ LẬP) ===== */
-- Bài thuốc mô phỏng không có liều dùng hay hướng dẫn tự điều trị.
INSERT INTO dbo.BaiThuoc (TenBaiThuoc, CachBaoChe, CachDung, LieuLuongDung, LuuY, NguonThamKhao)
SELECT v.TenBaiThuoc, v.CachBaoChe, v.CachDung, v.LieuLuongDung, v.LuuY, v.NguonThamKhao
FROM (VALUES
        (N'Mẫu 01 - Gừng và Sả', N'Chưa có quy trình bào chế đã thẩm định.', N'Không dùng trực tiếp - dữ liệu mô phỏng.', NULL, N'Bài thuốc giả lập để minh họa quan hệ bảng; không phải đơn thuốc.', NULL),
        (N'Mẫu 02 - Rau má và Diếp cá', N'Chưa có quy trình bào chế đã thẩm định.', N'Không dùng trực tiếp - dữ liệu mô phỏng.', NULL, N'Bài thuốc giả lập để minh họa quan hệ bảng; không phải đơn thuốc.', NULL),
        (N'Mẫu 03 - Tía tô và Gừng', N'Chưa có quy trình bào chế đã thẩm định.', N'Không dùng trực tiếp - dữ liệu mô phỏng.', NULL, N'Bài thuốc giả lập để minh họa quan hệ bảng; không phải đơn thuốc.', NULL),
        (N'Mẫu 04 - Bạc hà và Húng chanh', N'Chưa có quy trình bào chế đã thẩm định.', N'Không dùng trực tiếp - dữ liệu mô phỏng.', NULL, N'Bài thuốc giả lập để minh họa quan hệ bảng; không phải đơn thuốc.', NULL),
        (N'Mẫu 05 - Nghệ và Gừng', N'Chưa có quy trình bào chế đã thẩm định.', N'Không dùng trực tiếp - dữ liệu mô phỏng.', NULL, N'Bài thuốc giả lập để minh họa quan hệ bảng; không phải đơn thuốc.', NULL),
        (N'Mẫu 06 - Đinh lăng và Mã đề', N'Chưa có quy trình bào chế đã thẩm định.', N'Không dùng trực tiếp - dữ liệu mô phỏng.', NULL, N'Bài thuốc giả lập để minh họa quan hệ bảng; không phải đơn thuốc.', NULL)
) AS v(TenBaiThuoc, CachBaoChe, CachDung, LieuLuongDung, LuuY, NguonThamKhao)

WHERE NOT EXISTS (
    SELECT 1 FROM dbo.BaiThuoc AS e WHERE e.TenBaiThuoc = v.TenBaiThuoc
);



/* ===== 12. THÀNH PHẦN BÀI THUỐC ===== */
-- Kiểm tra từng tên trước khi nối để phát hiện tên thiếu hoặc khớp nhiều mã.
DECLARE @MauThanhPhanBaiThuoc TABLE (TenBaiThuoc nvarchar(200) NOT NULL, TenCay nvarchar(200) NOT NULL, BoPhanDung nvarchar(200) NOT NULL);
INSERT INTO @MauThanhPhanBaiThuoc VALUES
        (N'Mẫu 01 - Gừng và Sả', N'Gừng', N'Thân rễ'),
        (N'Mẫu 01 - Gừng và Sả', N'Sả', N'Lá'),
        (N'Mẫu 02 - Rau má và Diếp cá', N'Rau má', N'Phần trên mặt đất'),
        (N'Mẫu 02 - Rau má và Diếp cá', N'Diếp cá', N'Phần trên mặt đất'),
        (N'Mẫu 03 - Tía tô và Gừng', N'Tía tô', N'Lá'),
        (N'Mẫu 03 - Tía tô và Gừng', N'Gừng', N'Thân rễ'),
        (N'Mẫu 04 - Bạc hà và Húng chanh', N'Bạc hà', N'Lá'),
        (N'Mẫu 04 - Bạc hà và Húng chanh', N'Húng chanh', N'Lá'),
        (N'Mẫu 05 - Nghệ và Gừng', N'Nghệ', N'Thân rễ'),
        (N'Mẫu 05 - Nghệ và Gừng', N'Gừng', N'Thân rễ'),
        (N'Mẫu 06 - Đinh lăng và Mã đề', N'Đinh lăng', N'Lá'),
        (N'Mẫu 06 - Đinh lăng và Mã đề', N'Mã đề', N'Lá');

IF EXISTS (SELECT 1 FROM @MauThanhPhanBaiThuoc v LEFT JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
LEFT JOIN dbo.CayDuocLieu c ON c.TenCay = v.TenCay GROUP BY v.TenBaiThuoc, v.TenCay, v.BoPhanDung HAVING COUNT(bt.MaBaiThuoc) <> 1 OR COUNT(c.MaCay) <> 1)
BEGIN
    SELECT v.TenBaiThuoc, v.TenCay, v.BoPhanDung FROM @MauThanhPhanBaiThuoc v LEFT JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
LEFT JOIN dbo.CayDuocLieu c ON c.TenCay = v.TenCay GROUP BY v.TenBaiThuoc, v.TenCay, v.BoPhanDung HAVING COUNT(bt.MaBaiThuoc) <> 1 OR COUNT(c.MaCay) <> 1;
    THROW 51001, N'Tên tham chiếu thiếu hoặc không duy nhất trong ThanhPhanBaiThuoc.', 1;
END;

INSERT INTO dbo.ThanhPhanBaiThuoc
    (MaBaiThuoc, MaCay, BoPhanDung, LieuLuong, DonVi, GhiChu)
SELECT bt.MaBaiThuoc, c.MaCay, v.BoPhanDung, NULL, NULL,
       N'Thành phần minh họa; không có liều lượng để sử dụng.'
FROM @MauThanhPhanBaiThuoc v
JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
JOIN dbo.CayDuocLieu c ON c.TenCay = v.TenCay
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.ThanhPhanBaiThuoc AS x
    WHERE x.MaBaiThuoc = bt.MaBaiThuoc AND x.MaCay = c.MaCay
          AND x.BoPhanDung = v.BoPhanDung
);

-- Đếm theo đúng khóa của các cặp mẫu, gồm cả liên kết đã có từ lần chạy trước.
DECLARE @DemThanhPhanBaiThuoc int = (SELECT COUNT(*) FROM @MauThanhPhanBaiThuoc v
JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
JOIN dbo.CayDuocLieu c ON c.TenCay = v.TenCay
JOIN dbo.ThanhPhanBaiThuoc x ON x.MaBaiThuoc = bt.MaBaiThuoc AND x.MaCay = c.MaCay AND x.BoPhanDung = v.BoPhanDung);
IF @DemThanhPhanBaiThuoc <> 12
    THROW 51002, N'Sai số liên kết mẫu trong ThanhPhanBaiThuoc.', 1;

/* ===== 13. BÀI THUỐC - BỆNH ===== */
-- Kiểm tra từng tên trước khi nối để phát hiện tên thiếu hoặc khớp nhiều mã.
DECLARE @MauBaiThuocBenh TABLE (TenBaiThuoc nvarchar(200) NOT NULL, TenBenh nvarchar(200) NOT NULL);
INSERT INTO @MauBaiThuocBenh VALUES
        (N'Mẫu 01 - Gừng và Sả', N'Đầy bụng'),
        (N'Mẫu 02 - Rau má và Diếp cá', N'Kích ứng da nhẹ'),
        (N'Mẫu 03 - Tía tô và Gừng', N'Cảm lạnh'),
        (N'Mẫu 04 - Bạc hà và Húng chanh', N'Ho'),
        (N'Mẫu 04 - Bạc hà và Húng chanh', N'Đau họng'),
        (N'Mẫu 05 - Nghệ và Gừng', N'Khó tiêu'),
        (N'Mẫu 06 - Đinh lăng và Mã đề', N'Mệt mỏi');

IF EXISTS (SELECT 1 FROM @MauBaiThuocBenh v LEFT JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
LEFT JOIN dbo.Benh b ON b.TenBenh = v.TenBenh GROUP BY v.TenBaiThuoc, v.TenBenh HAVING COUNT(bt.MaBaiThuoc) <> 1 OR COUNT(b.MaBenh) <> 1)
BEGIN
    SELECT v.TenBaiThuoc, v.TenBenh FROM @MauBaiThuocBenh v LEFT JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
LEFT JOIN dbo.Benh b ON b.TenBenh = v.TenBenh GROUP BY v.TenBaiThuoc, v.TenBenh HAVING COUNT(bt.MaBaiThuoc) <> 1 OR COUNT(b.MaBenh) <> 1;
    THROW 51001, N'Tên tham chiếu thiếu hoặc không duy nhất trong BaiThuocBenh.', 1;
END;

INSERT INTO dbo.BaiThuocBenh (MaBaiThuoc, MaBenh, GhiChu)
SELECT bt.MaBaiThuoc, b.MaBenh,
       N'Liên kết minh họa, không xác nhận hiệu quả chữa bệnh.'
FROM @MauBaiThuocBenh v
JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
JOIN dbo.Benh b ON b.TenBenh = v.TenBenh
WHERE NOT EXISTS (SELECT 1 FROM dbo.BaiThuocBenh x
                  WHERE x.MaBaiThuoc = bt.MaBaiThuoc AND x.MaBenh = b.MaBenh);

-- Đếm theo đúng khóa của các cặp mẫu, gồm cả liên kết đã có từ lần chạy trước.
DECLARE @DemBaiThuocBenh int = (SELECT COUNT(*) FROM @MauBaiThuocBenh v
JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
JOIN dbo.Benh b ON b.TenBenh = v.TenBenh
JOIN dbo.BaiThuocBenh x ON x.MaBaiThuoc = bt.MaBaiThuoc AND x.MaBenh = b.MaBenh);
IF @DemBaiThuocBenh <> 7
    THROW 51002, N'Sai số liên kết mẫu trong BaiThuocBenh.', 1;



/* ===== 14. TÁC DỤNG PHỤ ===== */
-- Danh mục minh họa, không khẳng định tác dụng phụ của một bài thuốc thực tế.
INSERT INTO dbo.TacDungPhu (TenTDP, MoTa, MucDo, CachXuLy, LuuY)
SELECT v.TenTDP, v.MoTa, v.MucDo, v.CachXuLy, v.LuuY
FROM (VALUES
        (N'Kích ứng da', N'Ví dụ về triệu chứng cần lưu ý khi sử dụng sản phẩm bôi ngoài.', N'Chưa phân loại', N'Ngừng sử dụng và hỏi nhân viên y tế khi có triệu chứng.', N'Mô tả danh mục mang tính tổng quát, không quy cho bài thuốc cụ thể.'),
        (N'Khó chịu tiêu hóa', N'Ví dụ: đầy bụng hoặc khó chịu đường tiêu hóa.', N'Chưa phân loại', N'Ngừng sử dụng và hỏi nhân viên y tế khi có triệu chứng.', N'Mô tả danh mục mang tính tổng quát, không quy cho bài thuốc cụ thể.'),
        (N'Phản ứng dị ứng', N'Phản ứng quá mẫn có thể xuất hiện với nhiều sản phẩm.', N'Chưa phân loại', N'Tìm hỗ trợ y tế khi có biểu hiện nghiêm trọng.', N'Mô tả danh mục mang tính tổng quát, không quy cho bài thuốc cụ thể.'),
        (N'Buồn nôn', N'Triệu chứng buồn nôn có thể có nhiều nguyên nhân.', N'Chưa phân loại', N'Ngừng sử dụng và hỏi nhân viên y tế khi có triệu chứng.', N'Mô tả danh mục mang tính tổng quát, không quy cho bài thuốc cụ thể.'),
        (N'Tương tác thuốc', N'Sản phẩm thảo dược có thể tương tác với thuốc đang dùng.', N'Chưa phân loại', N'Trao đổi với bác sĩ hoặc dược sĩ trước khi dùng phối hợp.', N'Mô tả danh mục mang tính tổng quát, không quy cho bài thuốc cụ thể.')
) AS v(TenTDP, MoTa, MucDo, CachXuLy, LuuY)

WHERE NOT EXISTS (
    SELECT 1 FROM dbo.TacDungPhu AS e WHERE e.TenTDP = v.TenTDP
);



/* ===== 15. BÀI THUỐC - TÁC DỤNG PHỤ ===== */
-- Kiểm tra từng tên trước khi nối để phát hiện tên thiếu hoặc khớp nhiều mã.
DECLARE @MauBaiThuocTacDungPhu TABLE (TenBaiThuoc nvarchar(200) NOT NULL, TenTDP nvarchar(200) NOT NULL);
INSERT INTO @MauBaiThuocTacDungPhu VALUES
        (N'Mẫu 01 - Gừng và Sả', N'Khó chịu tiêu hóa'),
        (N'Mẫu 01 - Gừng và Sả', N'Phản ứng dị ứng'),
        (N'Mẫu 02 - Rau má và Diếp cá', N'Kích ứng da'),
        (N'Mẫu 03 - Tía tô và Gừng', N'Phản ứng dị ứng'),
        (N'Mẫu 04 - Bạc hà và Húng chanh', N'Phản ứng dị ứng'),
        (N'Mẫu 05 - Nghệ và Gừng', N'Tương tác thuốc'),
        (N'Mẫu 05 - Nghệ và Gừng', N'Buồn nôn'),
        (N'Mẫu 06 - Đinh lăng và Mã đề', N'Tương tác thuốc');

IF EXISTS (SELECT 1 FROM @MauBaiThuocTacDungPhu v LEFT JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
LEFT JOIN dbo.TacDungPhu tdp ON tdp.TenTDP = v.TenTDP GROUP BY v.TenBaiThuoc, v.TenTDP HAVING COUNT(bt.MaBaiThuoc) <> 1 OR COUNT(tdp.MaTDP) <> 1)
BEGIN
    SELECT v.TenBaiThuoc, v.TenTDP FROM @MauBaiThuocTacDungPhu v LEFT JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
LEFT JOIN dbo.TacDungPhu tdp ON tdp.TenTDP = v.TenTDP GROUP BY v.TenBaiThuoc, v.TenTDP HAVING COUNT(bt.MaBaiThuoc) <> 1 OR COUNT(tdp.MaTDP) <> 1;
    THROW 51001, N'Tên tham chiếu thiếu hoặc không duy nhất trong BaiThuocTacDungPhu.', 1;
END;

INSERT INTO dbo.BaiThuocTacDungPhu (MaBaiThuoc, MaTDP, LuuY)
SELECT bt.MaBaiThuoc, tdp.MaTDP,
       N'Liên kết dữ liệu kiểm thử, chưa xác nhận mối liên hệ dược lý.'
FROM @MauBaiThuocTacDungPhu v
JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
JOIN dbo.TacDungPhu tdp ON tdp.TenTDP = v.TenTDP
WHERE NOT EXISTS (SELECT 1 FROM dbo.BaiThuocTacDungPhu x
                  WHERE x.MaBaiThuoc = bt.MaBaiThuoc AND x.MaTDP = tdp.MaTDP);

-- Đếm theo đúng khóa của các cặp mẫu, gồm cả liên kết đã có từ lần chạy trước.
DECLARE @DemBaiThuocTacDungPhu int = (SELECT COUNT(*) FROM @MauBaiThuocTacDungPhu v
JOIN dbo.BaiThuoc bt ON bt.TenBaiThuoc = v.TenBaiThuoc
JOIN dbo.TacDungPhu tdp ON tdp.TenTDP = v.TenTDP
JOIN dbo.BaiThuocTacDungPhu x ON x.MaBaiThuoc = bt.MaBaiThuoc AND x.MaTDP = tdp.MaTDP);
IF @DemBaiThuocTacDungPhu <> 8
    THROW 51002, N'Sai số liên kết mẫu trong BaiThuocTacDungPhu.', 1;

    -- Chỉ xác nhận (COMMIT) sau khi toàn bộ 15 nhóm INSERT thành công.
    COMMIT TRANSACTION;
    SELECT @DemThanhPhanBaiThuoc AS SoThanhPhanMau, @DemBaiThuocBenh AS SoLienKetBenhMau, @DemBaiThuocTacDungPhu AS SoLienKetTacDungPhuMau;
    PRINT N'ĐÃ THÊM DỮ LIỆU MẪU THÀNH CÔNG (hoặc bỏ qua các dòng đã tồn tại).';
END TRY
BEGIN CATCH
    -- Nếu xảy ra lỗi: hủy những dữ liệu mới thêm trong giao dịch hiện tại.
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    -- Hiển thị đúng thông báo và vị trí lỗi để bạn dễ sửa.
    DECLARE @DongBiLoi INT = ERROR_LINE();
    DECLARE @ThongBaoLoi NVARCHAR(2048) = ERROR_MESSAGE();
    PRINT N'ĐÃ HOÀN TÁC GIAO DỊCH VÌ CÓ LỖI.';
    RAISERROR(N'Lỗi thêm dữ liệu mẫu (dòng %d): %s', 16, 1, @DongBiLoi, @ThongBaoLoi);
END CATCH;
GO


/*
    PHẦN 3 - KIỂM TRA CƠ SỞ DỮ LIỆU VÀ XEM DỮ LIỆU
    Chạy sau khi phần 1 và phần 2 thành công.
*/
USE [QuanLyCayDuocLieu];
GO

-- 1. Đếm số bảng chính (dự kiến 15).
SELECT N'Số bảng chính' AS ChiTieu, COUNT(*) AS GiaTri
FROM sys.tables
WHERE schema_id = SCHEMA_ID(N'dbo')
  AND name IN (N'VaiTro', N'TaiKhoan', N'NhomCay', N'CayDuocLieu', N'AnhCay', N'QuyTrinhCanhTac', N'VungTrong', N'CayVungTrong', N'Benh', N'CongDungCay', N'BaiThuoc', N'ThanhPhanBaiThuoc', N'BaiThuocBenh', N'TacDungPhu', N'BaiThuocTacDungPhu');
GO

-- 2. Số dòng THỰC TẾ của từng bảng (COUNT_BIG chính xác hơn sys.partitions).
SELECT N'VaiTro' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[VaiTro]
UNION ALL
SELECT N'TaiKhoan' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[TaiKhoan]
UNION ALL
SELECT N'NhomCay' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[NhomCay]
UNION ALL
SELECT N'CayDuocLieu' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[CayDuocLieu]
UNION ALL
SELECT N'AnhCay' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[AnhCay]
UNION ALL
SELECT N'QuyTrinhCanhTac' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[QuyTrinhCanhTac]
UNION ALL
SELECT N'VungTrong' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[VungTrong]
UNION ALL
SELECT N'CayVungTrong' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[CayVungTrong]
UNION ALL
SELECT N'Benh' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[Benh]
UNION ALL
SELECT N'CongDungCay' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[CongDungCay]
UNION ALL
SELECT N'BaiThuoc' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[BaiThuoc]
UNION ALL
SELECT N'ThanhPhanBaiThuoc' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[ThanhPhanBaiThuoc]
UNION ALL
SELECT N'BaiThuocBenh' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[BaiThuocBenh]
UNION ALL
SELECT N'TacDungPhu' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[TacDungPhu]
UNION ALL
SELECT N'BaiThuocTacDungPhu' AS TenBang, COUNT_BIG(*) AS SoDong FROM dbo.[BaiThuocTacDungPhu]
ORDER BY TenBang;
GO

-- 3. Xem cây dược liệu và nhóm cây tương ứng.
SELECT c.MaCay, c.TenCay, c.TenKhoaHoc, n.TenNhom
FROM dbo.CayDuocLieu AS c
INNER JOIN dbo.NhomCay AS n ON c.MaNhom = n.MaNhom
ORDER BY c.MaCay;
GO

-- 4. Phát hiện tên khoa học bị trùng (nếu có).
SELECT TenKhoaHoc, COUNT_BIG(*) AS SoLanXuatHien
FROM dbo.CayDuocLieu
WHERE TenKhoaHoc IS NOT NULL
GROUP BY TenKhoaHoc
HAVING COUNT_BIG(*) > 1;
GO

-- 5. Cảnh báo diện tích đã phân bổ lớn hơn diện tích vùng trồng.
SELECT v.MaVung, v.TenVung, v.DienTich,
       SUM(ISNULL(cv.DienTichTrong, 0)) AS TongDienTichTrong
FROM dbo.VungTrong AS v
LEFT JOIN dbo.CayVungTrong AS cv ON v.MaVung = cv.MaVung
GROUP BY v.MaVung, v.TenVung, v.DienTich
HAVING v.DienTich IS NOT NULL
   AND SUM(ISNULL(cv.DienTichTrong, 0)) > v.DienTich;
GO

-- 6. Xem trực tiếp toàn bộ 15 bảng (mỗi SELECT tạo một tab kết quả).
-- 01. Vai trò
SELECT * FROM dbo.[VaiTro];
-- 02. Tài khoản
SELECT * FROM dbo.[TaiKhoan];
-- 03. Nhóm cây
SELECT * FROM dbo.[NhomCay];
-- 04. Cây dược liệu
SELECT * FROM dbo.[CayDuocLieu];
-- 05. Ảnh cây
SELECT * FROM dbo.[AnhCay];
-- 06. Quy trình canh tác
SELECT * FROM dbo.[QuyTrinhCanhTac];
-- 07. Vùng trồng
SELECT * FROM dbo.[VungTrong];
-- 08. Cây - vùng trồng
SELECT * FROM dbo.[CayVungTrong];
-- 09. Bệnh
SELECT * FROM dbo.[Benh];
-- 10. Công dụng cây
SELECT * FROM dbo.[CongDungCay];
-- 11. Bài thuốc
SELECT * FROM dbo.[BaiThuoc];
-- 12. Thành phần bài thuốc
SELECT * FROM dbo.[ThanhPhanBaiThuoc];
-- 13. Bài thuốc - bệnh
SELECT * FROM dbo.[BaiThuocBenh];
-- 14. Tác dụng phụ
SELECT * FROM dbo.[TacDungPhu];
-- 15. Bài thuốc - tác dụng phụ
SELECT * FROM dbo.[BaiThuocTacDungPhu];
GO
