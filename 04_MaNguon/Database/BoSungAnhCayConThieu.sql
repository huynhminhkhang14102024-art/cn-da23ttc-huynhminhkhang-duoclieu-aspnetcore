-- Bổ sung ảnh đại diện cho các cây còn dùng ảnh minh họa đã rà soát.
-- Chép ảnh vào wwwroot trước khi chạy. Nguồn và giấy phép nằm trong DuocLieu_AnhBoSung_Nguon.csv.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @Anh TABLE
(
    TenCay nvarchar(255),
    TenKhoaHoc nvarchar(255),
    AnhCu nvarchar(400),
    AnhMoi nvarchar(400),
    GhiChu nvarchar(255),
    PRIMARY KEY (TenCay, TenKhoaHoc)
);

INSERT @Anh (TenCay, TenKhoaHoc, AnhCu, AnhMoi, GhiChu) VALUES
(N'Sâm cau', N'Curculigo orchioides Gaertn.', N'/images/plants/sam-cau.svg', N'/images/species/curculigo-orchioides-767443681.jpg', N'Ảnh thực địa hoặc cây trồng. Chris D Thomas (CC BY 4.0). https://www.inaturalist.org/photos/767443681'),
(N'Atiso', N'Cynara scolymus L.', N'/images/plants/default.svg', N'/images/species/cynara-scolymus-3919305057.jpg', N'Ảnh thực địa hoặc cây trồng. Tony Hisgett (CC BY 2.0). https://www.flickr.com/photos/hisgett/3919305057/'),
(N'Kim ngân hoa', N'Lonicera japonica Thunb.', N'/images/plants/default.svg', N'/images/species/lonicera-japonica-778643672.jpg', N'Ảnh thực địa hoặc cây trồng. Jane Weeden (CC BY 4.0). https://www.inaturalist.org/photos/778643672'),
(N'Nhân trần', N'Adenosma caeruleum R.Br.', N'/images/plants/default.svg', N'/images/species/adenosma-glutinosa-730789640.jpg', N'Ảnh thực địa hoặc cây trồng. Toby Y (CC BY 4.0). https://www.inaturalist.org/photos/730789640'),
(N'Ngải cứu', N'Artemisia vulgaris L.', N'/images/plants/default.svg', N'/images/species/artemisia-vulgaris-778564936.jpg', N'Ảnh thực địa hoặc cây trồng. Jonas V. (CC BY 4.0). https://www.inaturalist.org/photos/778564936'),
(N'Lá lốt', N'Piper lolot C.DC.', N'/images/plants/default.svg', N'/images/species/piper-sarmentosum-686414354.jpg', N'Ảnh thực địa hoặc cây trồng. Michael Berardozzi (CC BY 4.0). https://www.inaturalist.org/photos/686414354'),
(N'Hương nhu trắng', N'Ocimum gratissimum L.', N'/images/plants/default.svg', N'/images/species/ocimum-gratissimum-746265470.jpg', N'Ảnh thực địa hoặc cây trồng. 🪶🐾☘️Nandan Sreejith🦌🍄🌍 (CC BY 4.0). https://www.inaturalist.org/photos/746265470'),
(N'Ích mẫu', N'Leonurus japonicus Houtt.', N'/images/plants/default.svg', N'/images/species/leonurus-japonicus-772062503.jpg', N'Ảnh thực địa hoặc cây trồng. Marco Ribeiro (CC BY 4.0). https://www.inaturalist.org/photos/772062503'),
(N'Sài đất', N'Sphagneticola calendulacea (L.) Pruski', N'/images/plants/default.svg', N'/images/species/sphagneticola-calendulacea-667020838.jpg', N'Ảnh thực địa hoặc cây trồng. 葉淑蓮 (CC BY 4.0). https://www.inaturalist.org/photos/667020838'),
(N'Râu mèo', N'Orthosiphon aristatus (Blume) Miq.', N'/images/plants/default.svg', N'/images/species/orthosiphon-aristatus-762689055.jpg', N'Ảnh thực địa hoặc cây trồng. Alan Bell (CC BY 4.0). https://www.inaturalist.org/photos/762689055'),
(N'Xuyên tâm liên', N'Andrographis paniculata (Burm.f.) Nees', N'/images/plants/default.svg', N'/images/species/andrographis-paniculata-731432139.jpg', N'Ảnh thực địa hoặc cây trồng. Thomas Mesaglio (CC BY 4.0). https://www.inaturalist.org/photos/731432139'),
(N'Hòe hoa', N'Styphnolobium japonicum (L.) Schott', N'/images/plants/default.svg', N'/images/species/styphnolobium-japonicum-731617439.jpg', N'Ảnh thực địa hoặc cây trồng. Tom Field (CC BY 4.0). https://www.inaturalist.org/photos/731617439'),
(N'Vối', N'Cleistocalyx operculatus (Roxb.) Merr. & L.M.Perry', N'/images/plants/default.svg', N'/images/species/syzygium-nervosum-674411487.jpg', N'Ảnh thực địa hoặc cây trồng. Martin Rady (CC BY 4.0). https://www.inaturalist.org/photos/674411487'),
(N'Ổi', N'Psidium guajava L.', N'/images/plants/default.svg', N'/images/species/psidium-guajava-777772352.jpg', N'Ảnh thực địa hoặc cây trồng. iNaturalist (CC0, tác giả ghi trên trang nguồn nếu có) (CC0 1.0). https://www.inaturalist.org/photos/777772352'),
(N'Vông nem', N'Erythrina variegata L.', N'/images/plants/default.svg', N'/images/species/erythrina-variegata-635157195.jpg', N'Ảnh thực địa hoặc cây trồng. iNaturalist (CC0, tác giả ghi trên trang nguồn nếu có) (CC0 1.0). https://www.inaturalist.org/photos/635157195'),
(N'Xạ đen', N'Ehretia asperula Zoll. & Moritzi', N'/images/plants/default.svg', N'/images/species/ehretia-asperula-2515197694.jpg', N'Ảnh mẫu tiêu bản. Naturalis Biodiversity Center (L.3967028) (CC0 1.0). https://www.gbif.org/occurrence/2515197694'),
(N'Trà hoa vàng', N'Camellia chrysantha (Hu) Tuyama', N'/images/plants/default.svg', N'/images/species/camellia-nitidissima-9216112014.jpg', N'Ảnh thực địa hoặc cây trồng. 阿橋 KHQ (CC BY-SA 2.0). https://www.flickr.com/photos/52582306@N03/9216112014/'),
(N'Ngũ gia bì chân chim', N'Schefflera heptaphylla (L.) Frodin', N'/images/plants/default.svg', N'/images/species/heptapleurum-heptaphyllum-776422870.jpg', N'Ảnh thực địa hoặc cây trồng. Cheng-Te Hsu (CC BY 4.0). https://www.inaturalist.org/photos/776422870'),
(N'Sim rừng', N'Rhodomyrtus tomentosa (Aiton) Hassk.', N'/images/plants/default.svg', N'/images/species/rhodomyrtus-tomentosa-778515583.jpg', N'Ảnh thực địa hoặc cây trồng. Foo Chuan Wei (CC BY 4.0). https://www.inaturalist.org/photos/778515583'),
(N'Hoàn ngọc', N'Pseuderanthemum palatiferum (Nees) Radlk.', N'/images/plants/default.svg', N'/images/species/pseuderanthemum-latifolium-128366231.jpg', N'Ảnh thực địa hoặc cây trồng. Rejoice Gassah (CC BY 4.0). https://www.inaturalist.org/photos/128366231'),
(N'Lạc tiên', N'Passiflora foetida L.', N'/images/plants/default.svg', N'/images/species/passiflora-foetida-778791957.jpg', N'Ảnh thực địa hoặc cây trồng. iNaturalist (CC0, tác giả ghi trên trang nguồn nếu có) (CC0 1.0). https://www.inaturalist.org/photos/778791957'),
(N'Sắn dây', N'Pueraria montana var. thomsonii (Benth.) M.R.Almeida', N'/images/plants/default.svg', N'/images/species/pueraria-montana-var-thomsonii-452374727.jpg', N'Ảnh thực địa hoặc cây trồng. 葉子 (CC0 1.0). https://www.inaturalist.org/photos/452374727'),
(N'Mơ tam thể', N'Paederia foetida L.', N'/images/plants/default.svg', N'/images/species/paederia-foetida-777719633.jpg', N'Ảnh thực địa hoặc cây trồng. vrxz (CC BY-SA 4.0). https://www.inaturalist.org/photos/777719633');

DECLARE @Dich TABLE
(
    MaCay int PRIMARY KEY,
    AnhMoi nvarchar(400),
    GhiChu nvarchar(255)
);

BEGIN TRANSACTION;

INSERT @Dich (MaCay, AnhMoi, GhiChu)
SELECT c.MaCay, r.AnhMoi, r.GhiChu
FROM dbo.CayDuocLieu AS c
JOIN @Anh AS r ON r.TenCay = c.TenCay AND r.TenKhoaHoc = c.TenKhoaHoc
WHERE EXISTS
(
    SELECT 1
    FROM dbo.AnhCay AS a WITH (UPDLOCK, HOLDLOCK)
    WHERE a.MaCay = c.MaCay AND a.LaAnhDaiDien = 1 AND a.DuongDan = r.AnhCu
)
AND NOT EXISTS
(
    SELECT 1
    FROM dbo.AnhCay AS a WITH (UPDLOCK, HOLDLOCK)
    WHERE a.MaCay = c.MaCay AND a.LaAnhDaiDien = 1 AND a.DuongDan <> r.AnhCu
);

UPDATE a SET LaAnhDaiDien = 0
FROM dbo.AnhCay AS a
JOIN @Dich AS d ON d.MaCay = a.MaCay
WHERE a.LaAnhDaiDien = 1;

INSERT dbo.AnhCay (MaCay, DuongDan, MoTaAnh, LaAnhDaiDien)
SELECT d.MaCay, d.AnhMoi, d.GhiChu, 0
FROM @Dich AS d
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.AnhCay AS a
    WHERE a.MaCay = d.MaCay AND a.DuongDan = d.AnhMoi
);

UPDATE a SET LaAnhDaiDien = 1
FROM dbo.AnhCay AS a
JOIN @Dich AS d ON d.MaCay = a.MaCay
WHERE a.MaAnh =
(
    SELECT MIN(b.MaAnh)
    FROM dbo.AnhCay AS b
    WHERE b.MaCay = d.MaCay AND b.DuongDan = d.AnhMoi
);

COMMIT TRANSACTION;

SELECT COUNT(*) AS SoAnhDaiDienDaDoi FROM @Dich;
