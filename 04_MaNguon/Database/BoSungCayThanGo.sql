-- Chạy trên CSDL đã cài danh mục Dược Mộc. Không tạo hoặc sửa schema.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @DanhMuc TABLE (
  Nhom nvarchar(150), Ten nvarchar(150), KhoaHoc nvarchar(255), DanhPhap nvarchar(100),
  BoPhan nvarchar(255), Than nvarchar(max), La nvarchar(max), Hoa nvarchar(max), Qua nvarchar(max),
  MoTa nvarchar(max), Nguon nvarchar(500), Anh nvarchar(400), GhiChuAnh nvarchar(255)
);

INSERT @DanhMuc VALUES
(N'Cây thân gỗ', N'Neem (xoan Ấn Độ)', N'Azadirachta indica A.Juss.', N'Azadirachta indica', N'Lá', N'Cây gỗ, tán rộng', N'Lá kép lông chim, lá chét có răng cưa', N'Hoa trắng nhỏ thành cụm', N'Quả hạch hình thuôn', N'Phân bố và sinh cảnh: Nguồn gốc Nam Á; ưa nắng và chịu khô khi đã bén rễ. Công dụng ghi nhận: NParks ghi nhận lá trong các cách dùng ngoài da theo kinh nghiệm dân gian Ấn Độ.', N'https://www.nparks.gov.sg/florafaunaweb/flora/2/7/2738', N'/images/species/azadirachta-indica-778920895.jpg', N'https://www.inaturalist.org/photos/778920895; CC0; no rights reserved'),
(N'Cây thân gỗ', N'Chùm ngây', N'Moringa oleifera Lam.', N'Moringa oleifera', N'Lá', N'Cây gỗ nhỏ, tán thưa', N'Lá kép nhiều lần, lá chét nhỏ và tròn đầu', N'Hoa trắng ngà', N'Quả nang dài, có ba gờ', N'Phân bố và sinh cảnh: Gốc Nam Á, trồng ở nhiều vùng nhiệt đới có đất thoát nước. Công dụng ghi nhận: Lá được dùng làm thực phẩm. NParks cũng ghi nhận cây trong các cách dùng dược liệu dân gian.', N'https://www.nparks.gov.sg/FloraFaunaWeb/Flora/3/0/3034', N'/images/species/moringa-oleifera-763822327.jpg', N'https://www.inaturalist.org/photos/763822327; CC-BY; (c) 🪶🐾☘️Nandan Sreejith🦌🍄🌍, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Đinh hương', N'Syzygium aromaticum (L.) Merr. & L.M.Perry', N'Syzygium aromaticum', N'Nụ hoa khô', N'Cây gỗ thường xanh', N'Lá đơn mọc đối, có tinh dầu', N'Nụ hoa thuôn, chuyển hồng đỏ trước khi nở', NULL, N'Phân bố và sinh cảnh: Bản địa quần đảo Maluku, Indonesia; được trồng ở vùng nhiệt đới ẩm. Công dụng ghi nhận: Nụ hoa khô là đinh hương, dùng làm gia vị và nguyên liệu lấy tinh dầu. Kew ghi nhận loài có công dụng dược liệu.', N'https://www.nparks.gov.sg/florafaunaweb/flora/3/1/3154 ; https://powo.science.kew.org/taxon/601421-1/general-information', N'/images/species/syzygium-aromaticum-440974338.jpg', N'https://www.inaturalist.org/photos/440974338; CC-BY; (c) Eric Knight, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Me', N'Tamarindus indica L.', N'Tamarindus indica', N'Thịt quả, lá', N'Cây gỗ lớn, tán xòe', N'Lá kép lông chim với nhiều đôi lá chét nhỏ', N'Hoa vàng nhạt có vân đỏ', N'Quả đậu vỏ nâu, thịt quả chua', N'Phân bố và sinh cảnh: Gốc châu Phi nhiệt đới, trồng rộng ở các vùng nóng; chịu mùa khô. Công dụng ghi nhận: NParks ghi nhận quả và lá trong kinh nghiệm dân gian liên quan đến tiêu hóa. Thịt quả cũng được dùng làm thực phẩm.', N'https://www.nparks.gov.sg/florafaunaweb/flora/3/1/3174', N'/images/species/tamarindus-indica-777022116.jpg', N'https://www.inaturalist.org/photos/777022116; CC-BY; (c) Satyaji Wibowo, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Me rừng (amla)', N'Phyllanthus emblica L.', N'Phyllanthus emblica', N'Quả', N'Cây gỗ nhỏ đến vừa', N'Lá nhỏ xếp sít trên cành con, nhìn giống lá kép', N'Hoa nhỏ ở nách lá', N'Quả tròn xanh vàng, có rãnh dọc mờ', N'Phân bố và sinh cảnh: Gặp ở vùng nhiệt đới và cận nhiệt châu Á, từ Nam Á tới Đông Nam Á. Công dụng ghi nhận: Quả được dùng làm thực phẩm và nguyên liệu trong y học truyền thống Nam Á. NParks ghi hồ sơ dưới tên đồng nghĩa Emblica officinalis.', N'https://www.nparks.gov.sg/florafaunaweb/flora/3/6/3699', N'/images/species/phyllanthus-emblica-767105207.jpg', N'https://www.inaturalist.org/photos/767105207; CC-BY; (c) Mitul and Vijul Singh, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Bael (mộc quất)', N'Aegle marmelos (L.) Corrêa', N'Aegle marmelos', N'Quả', N'Cây gỗ có gai ở cành', N'Lá kép, thường có ba lá chét', N'Hoa trắng xanh có hương', N'Quả tròn, vỏ rất cứng', N'Phân bố và sinh cảnh: Bản địa Nam Á; gặp trong rừng gió mùa và được trồng ở vùng nóng. Công dụng ghi nhận: NParks ghi nhận quả phơi khô trong kinh nghiệm dân gian liên quan đến tiêu hóa.', N'https://www.nparks.gov.sg/florafaunaweb/flora/3/2/3292', N'/images/species/aegle-marmelos-777368446.jpg', N'https://www.inaturalist.org/photos/777368446; CC-BY; (c) Raja Sekhar Chimirala, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Bàng', N'Terminalia catappa L.', N'Terminalia catappa', N'Lá, vỏ', N'Cây gỗ, cành xếp tầng rõ', N'Lá lớn, phiến rộng ở đầu, tập trung gần đầu cành', N'Hoa nhỏ thành bông', N'Quả hạch dẹt, có gờ', N'Phân bố và sinh cảnh: Phổ biến ở vùng ven biển nhiệt đới, chịu nắng và đất cát ven biển. Công dụng ghi nhận: PROSEA ghi nhận lá và vỏ trong các cách dùng dân gian, cùng với việc sử dụng các bộ phận giàu tanin.', N'https://www.nparks.gov.sg/florafaunaweb/flora/3/1/3181 ; https://prosea.prota4u.org/view.aspx?id=4704', N'/images/species/terminalia-catappa-772701007.jpg', N'https://www.inaturalist.org/photos/772701007; CC-BY; (c) The Great Walter, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Chiêu liêu (kha tử)', N'Terminalia chebula Retz.', N'Terminalia chebula', N'Quả khô', N'Cây gỗ rụng lá', N'Lá đơn hình bầu dục, đầu nhọn', N'Hoa nhỏ màu trắng vàng thành bông', N'Quả hình trứng hoặc thuôn, thường có gờ dọc', N'Phân bố và sinh cảnh: Gặp ở Nam Á và một phần Đông Nam Á, trong rừng thưa và rừng gió mùa. Công dụng ghi nhận: PROSEA ghi nhận quả khô là dược liệu truyền thống và là nguồn nguyên liệu giàu tanin.', N'https://plantuse.plantnet.org/en/Terminalia_chebula_%28PROSEA%29 ; https://www.jircas.go.jp/en/database/thaivege/099', N'/images/species/terminalia-chebula-487062472.jpg', N'https://www.inaturalist.org/photos/487062472; CC-BY-SA; (c) Dinesh Valke, some rights reserved (CC BY-SA)'),
(N'Cây thân gỗ', N'Muồng hoàng yến', N'Cassia fistula L.', N'Cassia fistula', N'Thịt quả', N'Cây gỗ có tán thưa', N'Lá kép lông chim chẵn', N'Chùm hoa vàng dài rủ xuống', N'Quả đậu rất dài, hình trụ, nâu sẫm lúc chín', N'Phân bố và sinh cảnh: Gốc Nam Á, trồng ở nhiều nơi nhiệt đới có nắng. Công dụng ghi nhận: NParks ghi nhận thịt quả trong tài liệu dân gian về tác dụng nhuận tràng. Đây là thông tin về dược liệu, không phải chỉ dẫn tự sử dụng.', N'https://www.nparks.gov.sg/florafaunaweb/flora/2/7/2787', N'/images/species/cassia-fistula-773574737.jpg', N'https://www.inaturalist.org/photos/773574737; CC-BY; (c) Siva Naturewild, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Hậu phác', N'Magnolia officinalis Rehder & E.H.Wilson', N'Magnolia officinalis', N'Vỏ thân', N'Cây gỗ rụng lá', N'Lá lớn, thường tụ ở đầu cành', N'Hoa lớn màu trắng, thơm', N'Cụm quả có nhiều đại', N'Phân bố và sinh cảnh: Bản địa Trung Quốc, gặp ở vùng núi có khí hậu ôn đới ẩm. Công dụng ghi nhận: Vỏ thân là dược liệu hậu phác trong y học cổ truyền Trung Quốc; chuyên khảo định danh AHPA mô tả nguyên liệu vỏ.', N'https://powo.science.kew.org/taxon/554787-1 ; https://www.botanicalauthentication.org/index.php/Magnolia_officinalis_%28bark%29', N'/images/species/magnolia-officinalis-548504630.jpg', N'https://www.inaturalist.org/photos/548504630; CC-BY; (c) Wang.QG, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Đỗ trọng', N'Eucommia ulmoides Oliv.', N'Eucommia ulmoides', N'Vỏ thân', N'Cây gỗ rụng lá', N'Lá đơn có mép răng cưa; khi xé thấy sợi trắng đàn hồi', N'Hoa nhỏ, không có bao hoa rõ', N'Quả khô có cánh', N'Phân bố và sinh cảnh: Bản địa Trung Quốc; được trồng ở vùng ôn đới và vùng núi. Công dụng ghi nhận: Kew MPNS xác nhận vỏ thân khô là nguyên liệu dược liệu đỗ trọng.', N'https://www.iplant.cn/foc/pdf/Eucommia.pdf ; https://powo.science.kew.org/taxon/554475-1 ; https://mpns.science.kew.org/mpns-portal/drugDetail?drugName=eucommia+bark', N'/images/species/eucommia-ulmoides-744535550.jpg', N'https://www.inaturalist.org/photos/744535550; CC-BY; (c) 振远 王, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Sơn tra Trung Quốc', N'Crataegus pinnatifida Bunge', N'Crataegus pinnatifida', N'Quả chín khô', N'Cây gỗ nhỏ rụng lá', N'Lá chia thùy sâu, mép răng cưa', N'Hoa trắng thành cụm', N'Quả mọng dạng táo nhỏ, chín đỏ', N'Phân bố và sinh cảnh: Gặp ở Đông Á ôn đới và được trồng lấy quả. Công dụng ghi nhận: Kew MPNS ghi nhận quả chín khô của sơn tra Trung Quốc trong các tài liệu dược điển. Loài này được phân biệt với các cây khác cũng gọi là sơn tra.', N'https://powo.science.kew.org/taxon/724002-1 ; https://mpns.science.kew.org/mpns-portal/plantDetail?dbs=wcsCmp&plantId=3267840', N'/images/species/crataegus-pinnatifida-741213510.jpg', N'https://www.inaturalist.org/photos/741213510; CC-BY; (c) Tatyana Petrenko, some rights reserved (CC BY)'),
(N'Cây thân gỗ', N'Bạch đàn xanh', N'Eucalyptus globulus Labill.', N'Eucalyptus globulus', N'Lá từ cành trưởng thành', N'Cây gỗ thường xanh, vỏ ngoài bong từng mảng', N'Lá trưởng thành dài cong hình lưỡi liềm', N'Hoa thường trắng, nhiều nhị', N'Quả nang gỗ', N'Phân bố và sinh cảnh: Bản địa đông nam Australia, kể cả Tasmania; được trồng ở nhiều vùng có khí hậu ôn hòa. Công dụng ghi nhận: EMA có chuyên khảo về các chế phẩm dược liệu từ lá bạch đàn xanh.', N'https://www.ema.europa.eu/en/medicines/herbal/eucalypti-folium ; https://powo.science.kew.org/results?q=Eucalyptus%20globulus', N'/images/species/eucalyptus-globulus-778442560.jpg', N'https://www.inaturalist.org/photos/778442560; CC-BY; (c) pmgaspar, some rights reserved (CC BY)');

DECLARE @CayMoi TABLE (MaCay int PRIMARY KEY, TenKhoaHoc nvarchar(255));
BEGIN TRANSACTION;

IF EXISTS (
  SELECT 1 FROM @DanhMuc d
  WHERE (SELECT COUNT(*) FROM dbo.NhomCay n WHERE n.TenNhom=d.Nhom)<>1
)
    THROW 51001, N'Không xác định duy nhất nhóm cây trong database đích.', 1;

-- Không cập nhật bản ghi cũ. So sánh tên Việt và tên khoa học có hoặc không kèm tác giả.
INSERT dbo.CayDuocLieu(MaNhom, TenCay, TenKhoaHoc, BoPhanDung, Than, La, Hoa, Qua, MoTa, NguonThamKhao)
OUTPUT inserted.MaCay, inserted.TenKhoaHoc INTO @CayMoi
SELECT n.MaNhom,d.Ten,d.KhoaHoc,d.BoPhan,d.Than,d.La,d.Hoa,d.Qua,d.MoTa,d.Nguon
FROM @DanhMuc d JOIN dbo.NhomCay n ON n.TenNhom=d.Nhom
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CayDuocLieu c WITH (UPDLOCK, HOLDLOCK)
  WHERE c.TenCay=d.Ten OR c.TenKhoaHoc=d.DanhPhap OR c.TenKhoaHoc LIKE d.DanhPhap+N' %'
    OR (d.DanhPhap=N'Phyllanthus emblica' AND (c.TenKhoaHoc=N'Emblica officinalis' OR c.TenKhoaHoc LIKE N'Emblica officinalis %'))
);

INSERT dbo.AnhCay(MaCay,DuongDan,MoTaAnh,LaAnhDaiDien)
SELECT m.MaCay,d.Anh,d.GhiChuAnh,1
FROM @CayMoi m JOIN @DanhMuc d ON d.KhoaHoc=m.TenKhoaHoc;

COMMIT;
SELECT COUNT(*) AS SoCayDaThem FROM @CayMoi;
SELECT MaCay,TenKhoaHoc FROM @CayMoi ORDER BY MaCay;
SELECT n.TenNhom,COUNT(c.MaCay) AS SoCay FROM dbo.NhomCay n
LEFT JOIN dbo.CayDuocLieu c ON c.MaNhom=n.MaNhom
GROUP BY n.TenNhom ORDER BY n.TenNhom;

