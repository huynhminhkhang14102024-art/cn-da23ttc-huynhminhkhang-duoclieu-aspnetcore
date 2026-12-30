-- Giữ hàng ảnh gốc, chỉ đổi cờ đại diện nếu ảnh hiện tại đúng với đợt rà soát.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @Anh TABLE (MaCay int, TenKhoaHoc nvarchar(100), AnhCu nvarchar(400), AnhMoi nvarchar(400), GhiChu nvarchar(255));
INSERT @Anh VALUES
(6,N'Coleus amboinicus',N'/uploads/plants/b530c9f35687453895bb845ab4e4ef97.jpg',N'/images/species/coleus-amboinicus-476031298.jpg',N'https://www.inaturalist.org/photos/476031298; CC-BY-SA; (c) Owen VanAntwerpen, some rights reserved (CC BY-SA)'),
(1008,N'Cynara scolymus',N'/uploads/plants/bc297f8302b54ff4b06ffbcb48d733a3.jpg',N'/images/plants/default.svg',N'Ảnh minh họa tạm. Ảnh cũ không thuộc loài và chưa có ảnh thật thay thế đã xác minh.');
DECLARE @DaXacDinh TABLE (MaCay int PRIMARY KEY, AnhMoi nvarchar(400), GhiChu nvarchar(255));
BEGIN TRANSACTION;
INSERT @DaXacDinh
SELECT r.MaCay,r.AnhMoi,r.GhiChu
FROM @Anh r
JOIN dbo.CayDuocLieu c ON c.MaCay=r.MaCay AND (c.TenKhoaHoc=r.TenKhoaHoc OR c.TenKhoaHoc LIKE r.TenKhoaHoc+N' %')
JOIN dbo.AnhCay a WITH (UPDLOCK,HOLDLOCK) ON a.MaCay=c.MaCay AND a.DuongDan=r.AnhCu AND a.LaAnhDaiDien=1;

UPDATE a SET LaAnhDaiDien=0
FROM dbo.AnhCay a INNER JOIN @DaXacDinh d ON d.MaCay=a.MaCay
WHERE a.LaAnhDaiDien=1;

INSERT dbo.AnhCay(MaCay,DuongDan,MoTaAnh,LaAnhDaiDien)
SELECT d.MaCay,d.AnhMoi,d.GhiChu,0 FROM @DaXacDinh d
WHERE NOT EXISTS (SELECT 1 FROM dbo.AnhCay a WHERE a.MaCay=d.MaCay AND a.DuongDan=d.AnhMoi);

-- Có thể đã có ảnh thay thế trong thư viện của cây. Đặt cờ cho đúng một hàng.
UPDATE a SET LaAnhDaiDien=1
FROM dbo.AnhCay a
JOIN @DaXacDinh d ON a.MaCay=d.MaCay
WHERE a.MaAnh=(SELECT MIN(candidate.MaAnh) FROM dbo.AnhCay candidate
               WHERE candidate.MaCay=d.MaCay AND candidate.DuongDan=d.AnhMoi);
COMMIT;
SELECT COUNT(*) AS SoAnhDaiDienDaDoi FROM @DaXacDinh;
