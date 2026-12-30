using System.ComponentModel.DataAnnotations;

namespace DuocLieuMVC.ViewModels;

// === ViewModel biểu mẫu quản trị danh mục cơ sở dữ liệu ===

// ViewModel biểu mẫu dùng chung cho các thao tác thêm/sửa danh mục trong khu vực quản trị
public sealed class DatabaseCatalogFormVm
{
    // === Định danh danh mục & thông tin chung ===

    // Mã định danh loại danh mục đang thao tác (mặc định là "groups")
    [Required]
    public string Catalog { get; set; } = "groups";

    // Mã định danh của bản ghi đang chỉnh sửa (0 khi tạo mới)
    public int Id { get; set; }

    // Tên chính của bản ghi (tên nhóm, tên bệnh, tên bài thuốc, tên vùng trồng,...)
    public string? Name { get; set; }

    // Mô tả tổng quan của bản ghi
    public string? Description { get; set; }

    // Thông tin chi tiết bổ sung (triệu chứng bệnh, cách bào chế,...)
    public string? Detail { get; set; }

    // Địa chỉ thực tế (dùng cho danh mục vùng trồng)
    public string? Address { get; set; }

    // Quy mô sản xuất / canh tác (dùng cho danh mục vùng trồng)
    public string? Size { get; set; }

    // Diện tích canh tác (dùng cho danh mục vùng trồng)
    [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "Diện tích phải từ 0 đến 999999999999.99.")]
    public decimal? Area { get; set; }

    // Chi phí đầu tư / vận hành (dùng cho danh mục vùng trồng)
    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Chi phí phải từ 0 đến 9999999999999999.99.")]
    public decimal? Cost { get; set; }

    // Doanh thu ước tính hoặc thực tế (dùng cho danh mục vùng trồng)
    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Doanh thu phải từ 0 đến 9999999999999999.99.")]
    public decimal? Revenue { get; set; }

    // Hướng dẫn cách dùng hoặc nội dung công dụng
    public string? UseText { get; set; }

    // Liều lượng sử dụng khuyến nghị
    public string? Dosage { get; set; }

    // Lưu ý, cảnh báo hoặc ghi chú bổ sung
    public string? Notes { get; set; }

    // Nguồn tài liệu tham khảo kiểm chứng
    [StringLength(500, ErrorMessage = "Nguồn tham khảo tối đa 500 ký tự.")]
    public string? Source { get; set; }

    // Mã cây dược liệu liên kết (dùng cho công dụng cây, quy trình canh tác)
    public int? PlantId { get; set; }

    // Mã bệnh liên kết (dùng cho công dụng cây)
    public int? DiseaseId { get; set; }

    // === Quy trình canh tác (QuyTrinhCanhTac) ===

    // Mục đích sử dụng đầu ra của quy trình canh tác
    public string? Purpose { get; set; }

    // Các bước kỹ thuật trồng cây dược liệu
    public string? PlantingProcess { get; set; }

    // Hướng dẫn chăm sóc trong quá trình sinh trưởng
    public string? CareProcess { get; set; }

    // Hướng dẫn thời điểm và kỹ thuật thu hái
    public string? HarvestProcess { get; set; }

    // === Tác dụng phụ (TacDungPhu) ===

    // Mức độ nghiêm trọng của tác dụng phụ
    public string? Severity { get; set; }

    // Phương pháp xử lý khi gặp tác dụng phụ
    public string? HandlingMethod { get; set; }

    // === Quan hệ nhiều-nhiều (Bài thuốc, Tác dụng phụ, Vùng trồng) ===

    // Danh sách mã cây dược liệu được chọn để liên kết
    public List<int> SelectedPlantIds { get; set; } = new();

    // Danh sách chi tiết thành phần cây thuốc trong bài thuốc (kèm bộ phận dùng, liều lượng)
    public List<RemedyIngredientInputVm> RemedyIngredients { get; set; } = new();

    // Danh sách mã bệnh được chọn để liên kết
    public List<int> SelectedDiseaseIds { get; set; } = new();

    // Danh sách mã tác dụng phụ được chọn để liên kết
    public List<int> SelectedSideEffectIds { get; set; } = new();

    // Danh sách mã bài thuốc được chọn để liên kết
    public List<int> SelectedRemedyIds { get; set; } = new();
}

// ViewModel biểu diễn một dòng nhập liệu thành phần dược liệu trong biểu mẫu bài thuốc
public sealed class RemedyIngredientInputVm
{
    public int IngredientId { get; set; }
    // Mã cây dược liệu tương ứng với thành phần
    public int PlantId { get; set; }

    // Cờ đánh dấu cây dược liệu này có được chọn đưa vào bài thuốc hay không
    public bool Selected { get; set; }

    // Bộ phận của cây được sử dụng trong bài thuốc
    [StringLength(100, ErrorMessage = "Bộ phận dùng tối đa 100 ký tự.")]
    public string? UsedPart { get; set; }

    // Liều lượng sử dụng của thành phần
    [Range(typeof(decimal), "0.001", "999999999.999", ErrorMessage = "Liều lượng phải từ 0.001 đến 999999999.999.")]
    public decimal? Dosage { get; set; }

    // Đơn vị đo liều lượng (gram, lát, nắm,...)
    [StringLength(50, ErrorMessage = "Đơn vị tối đa 50 ký tự.")]
    public string? Unit { get; set; }

    // Ghi chú sơ chế hoặc lưu ý riêng cho thành phần này
    [StringLength(255, ErrorMessage = "Ghi chú thành phần tối đa 255 ký tự.")]
    public string? Note { get; set; }
}

// === ViewModel danh sách quản trị danh mục ===

// ViewModel trang danh sách tổng hợp cho một danh mục trong khu vực quản trị
public sealed class DatabaseCatalogIndexVm
{
    // Mã định danh của danh mục hiện tại
    public string Catalog { get; init; } = string.Empty;

    // Tiêu đề hiển thị của trang danh mục
    public string Title { get; init; } = string.Empty;

    // Từ khóa tìm kiếm người dùng đang áp dụng
    public string Query { get; init; } = string.Empty;

    // Danh sách các dòng dữ liệu hiển thị trong bảng
    public IReadOnlyList<DatabaseCatalogRowVm> Rows { get; init; } = Array.Empty<DatabaseCatalogRowVm>();
}

// ViewModel biểu diễn một dòng dữ liệu tóm tắt trong bảng danh mục quản trị
public sealed class DatabaseCatalogRowVm
{
    // Mã định danh của bản ghi
    public int Id { get; init; }

    // Tên hiển thị chính của bản ghi
    public string Name { get; init; } = string.Empty;

    // Thông tin mô tả ngắn hoặc chi tiết phụ
    public string? Detail { get; init; }

    // Chuỗi tóm tắt các đối tượng liên quan (số lượng liên kết, trạng thái,...)
    public string? RelatedInfo { get; init; }
}

// === ViewModel tra cứu theo Bệnh (liên kết Cây dược liệu & Bài thuốc từ CSDL) ===

// ViewModel trang danh sách tra cứu bệnh kèm thống kê liên kết điều trị
public sealed class BenhIndexVm
{
    public int? SelectedDiseaseId { get; init; }

    // Tiêu đề trang tra cứu bệnh
    public string Title { get; init; } = "Tra cứu theo bệnh";

    // Mô tả giới thiệu chức năng tra cứu bệnh
    public string Description { get; init; } = string.Empty;

    // Từ khóa tìm kiếm hiện tại
    public string Query { get; init; } = string.Empty;

    // Tổng số bệnh lý khớp kết quả
    public int TotalDiseases { get; init; }

    // Tổng số loài cây dược liệu khác nhau có liên kết hỗ trợ điều trị
    public int TotalLinkedPlants { get; init; }

    // Tổng số bài thuốc khác nhau có liên kết điều trị
    public int TotalLinkedRemedies { get; init; }

    // Danh sách chi tiết từng bệnh lý
    public IReadOnlyList<BenhItemVm> Items { get; init; } = Array.Empty<BenhItemVm>();
}

// ViewModel biểu diễn chi tiết một bệnh lý theo đúng các cột trong bảng Benh cùng liên kết điều trị
public sealed class BenhItemVm
{
    // Mã bệnh (Benh.MaBenh)
    public int Id { get; init; }

    // Tên bệnh (Benh.TenBenh)
    public string Name { get; init; } = string.Empty;

    // Triệu chứng đặc trưng của bệnh (Benh.TrieuChung)
    public string? Symptoms { get; init; }

    // Mô tả chi tiết về bệnh (Benh.MoTaBenh)
    public string? Description { get; init; }

    // Danh sách cây dược liệu hỗ trợ điều trị (JOIN qua CongDungCay -> CayDuocLieu)
    public IReadOnlyList<BenhPlantRefVm> Plants { get; init; } = Array.Empty<BenhPlantRefVm>();

    // Danh sách bài thuốc điều trị (JOIN qua BaiThuocBenh -> BaiThuoc)
    public IReadOnlyList<BenhRemedyRefVm> Remedies { get; init; } = Array.Empty<BenhRemedyRefVm>();
}

// ViewModel tham chiếu một cây dược liệu hỗ trợ điều trị một bệnh cụ thể
public sealed class BenhPlantRefVm
{
    // Mã cây dược liệu
    public int PlantId { get; init; }

    // Tên cây dược liệu
    public string PlantName { get; init; } = string.Empty;

    // Bộ phận dùng của cây
    public string? UsedPart { get; init; }

    // Tóm tắt công dụng của cây đối với bệnh này (CongDungCay.CongDung)
    public string UseSummary { get; init; } = string.Empty;
}

// ViewModel tham chiếu một bài thuốc liên kết điều trị bệnh
public sealed class BenhRemedyRefVm
{
    // Mã bài thuốc
    public int RemedyId { get; init; }

    // Tên bài thuốc
    public string RemedyName { get; init; } = string.Empty;

    // Ghi chú điều trị từ bảng liên kết BaiThuocBenh
    public string? Note { get; init; }
}

// === ViewModel tra cứu Công dụng dược liệu ===

// ViewModel trang danh sách tra cứu công dụng dược liệu kèm thống kê tổng quan
public sealed class CongDungIndexVm
{
    public int? SelectedDiseaseId { get; init; }

    // Tiêu đề trang công dụng dược liệu
    public string Title { get; init; } = "Công dụng dược liệu";

    // Mô tả giới thiệu trang tra cứu công dụng
    public string Description { get; init; } = string.Empty;

    // Từ khóa tìm kiếm hiện tại
    public string Query { get; init; } = string.Empty;

    // Tổng số bản ghi công dụng khớp kết quả
    public int TotalUses { get; init; }

    // Tổng số loài cây dược liệu khác nhau trong kết quả
    public int TotalPlants { get; init; }

    // Tổng số loại bệnh khác nhau trong kết quả
    public int TotalDiseases { get; init; }

    // Danh sách chi tiết từng công dụng dược liệu
    public IReadOnlyList<CongDungItemVm> Items { get; init; } = Array.Empty<CongDungItemVm>();
}

// ViewModel biểu diễn một mục công dụng của cây dược liệu đối với một bệnh cụ thể
public sealed class CongDungItemVm
{
    // Mã bản ghi công dụng
    public int Id { get; init; }

    // Mã cây dược liệu
    public int PlantId { get; init; }

    // Tên cây dược liệu
    public string PlantName { get; init; } = string.Empty;

    // Tên khoa học của cây dược liệu
    public string? ScientificName { get; init; }

    // Tên nhóm cây dược liệu (từ bảng NhomCay)
    public string PlantGroup { get; init; } = string.Empty;

    // Bộ phận của cây được sử dụng
    public string? UsedPart { get; init; }

    // Đường dẫn ảnh đại diện của cây dược liệu
    public string ImageUrl { get; init; } = "/images/plants/default.svg";

    // Mã bệnh liên quan
    public int DiseaseId { get; init; }

    // Tên bệnh được hỗ trợ điều trị
    public string DiseaseName { get; init; } = string.Empty;

    // Triệu chứng đặc trưng của bệnh
    public string? DiseaseSymptom { get; init; }

    // Nội dung mô tả công dụng chi tiết (CongDungCay.CongDung)
    public string UseDescription { get; init; } = string.Empty;

    // Lưu ý thận trọng khi sử dụng (CongDungCay.LuuY)
    public string? Caution { get; init; }

    // Nguồn tài liệu tham khảo (CongDungCay.NguonThamKhao)
    public string? ReferenceSource { get; init; }
}

// === ViewModel tra cứu Bài thuốc ===

// ViewModel trang danh mục bài thuốc kèm các chỉ số thống kê từ CSDL
public sealed class BaiThuocIndexVm
{
    // Tiêu đề trang danh mục bài thuốc
    public string Title { get; init; } = "Danh mục bài thuốc";

    // Mô tả giới thiệu chức năng tra cứu bài thuốc
    public string Description { get; init; } = string.Empty;

    // Từ khóa tìm kiếm hiện tại
    public string Query { get; init; } = string.Empty;

    // Tổng số bài thuốc tìm thấy
    public int TotalRemedies { get; init; }

    // Tổng số loài cây dược liệu khác nhau cấu thành các bài thuốc
    public int TotalPlantsUsed { get; init; }

    // Tổng số loại bệnh khác nhau được các bài thuốc hỗ trợ điều trị
    public int TotalDiseasesCovered { get; init; }

    // Tổng số loại tác dụng phụ khác nhau được ghi nhận
    public int TotalSideEffectsCount { get; init; }

    // Danh sách chi tiết từng bài thuốc
    public IReadOnlyList<BaiThuocItemVm> Items { get; init; } = Array.Empty<BaiThuocItemVm>();
}

// ViewModel biểu diễn thông tin đầy đủ của một bài thuốc (khớp các cột bảng BaiThuoc và các bảng liên kết)
public sealed class BaiThuocItemVm
{
    // Mã bài thuốc (BaiThuoc.MaBaiThuoc)
    public int Id { get; init; }

    // Tên bài thuốc (BaiThuoc.TenBaiThuoc)
    public string Name { get; init; } = string.Empty;

    // Hướng dẫn cách bào chế bài thuốc (BaiThuoc.CachBaoChe)
    public string? Preparation { get; init; }

    // Hướng dẫn cách sử dụng / cách uống bài thuốc (BaiThuoc.CachDung)
    public string? Usage { get; init; }

    // Liều lượng dùng khuyến nghị (BaiThuoc.LieuLuongDung)
    public string? Dosage { get; init; }

    // Lưu ý và cảnh báo chung khi dùng bài thuốc (BaiThuoc.LuuY)
    public string? Caution { get; init; }

    // Nguồn tài liệu tham khảo (BaiThuoc.NguonThamKhao)
    public string? ReferenceSource { get; init; }

    // Danh sách thành phần cây dược liệu cấu thành bài thuốc (JOIN ThanhPhanBaiThuoc -> CayDuocLieu)
    public IReadOnlyList<BaiThuocPlantRefVm> Ingredients { get; init; } = Array.Empty<BaiThuocPlantRefVm>();

    // Danh sách bệnh liên quan kèm công dụng hỗ trợ điều trị (JOIN BaiThuocBenh -> Benh)
    public IReadOnlyList<BaiThuocDiseaseRefVm> DiseaseLinks { get; init; } = Array.Empty<BaiThuocDiseaseRefVm>();

    // Danh sách chuỗi tên bệnh liên quan (tiện cho hiển thị ngắn và tìm kiếm)
    public IReadOnlyList<string> Diseases { get; init; } = Array.Empty<string>();

    // Danh sách các cảnh báo tác dụng phụ đi kèm bài thuốc (JOIN BaiThuocTacDungPhu -> TacDungPhu)
    public IReadOnlyList<BaiThuocSideEffectVm> SideEffects { get; init; } = Array.Empty<BaiThuocSideEffectVm>();
}

// ViewModel thông tin tham chiếu một vị thuốc (cây dược liệu) trong bảng ThanhPhanBaiThuoc
public sealed class BaiThuocPlantRefVm
{
    // Mã cây dược liệu (ThanhPhanBaiThuoc.MaCay)
    public int PlantId { get; init; }

    // Tên cây dược liệu (CayDuocLieu.TenCay)
    public string PlantName { get; init; } = string.Empty;

    // Tên khoa học của cây dược liệu (CayDuocLieu.TenKhoaHoc)
    public string? ScientificName { get; init; }

    // Đường dẫn ảnh đại diện của cây dược liệu
    public string ImageUrl { get; init; } = "/images/plants/default.svg";

    // Bộ phận dùng trong bài thuốc (ThanhPhanBaiThuoc.BoPhanDung)
    public string UsedPart { get; init; } = string.Empty;

    // Giá trị liều lượng / trọng lượng (ThanhPhanBaiThuoc.LieuLuong)
    public decimal? DosageValue { get; init; }

    // Đơn vị tính liều lượng (ThanhPhanBaiThuoc.DonVi)
    public string? Unit { get; init; }

    // Chuỗi liều lượng và đơn vị đã định dạng (ví dụ: "12 g")
    public string? DosageText { get; init; }

    // Ghi chú riêng của thành phần (ThanhPhanBaiThuoc.GhiChu)
    public string? Note { get; init; }
}

// ViewModel thông tin một bệnh liên kết với bài thuốc (từ BaiThuocBenh -> Benh)
public sealed class BaiThuocDiseaseRefVm
{
    // Mã bệnh
    public int DiseaseId { get; init; }

    // Tên bệnh
    public string DiseaseName { get; init; } = string.Empty;

    // Ghi chú công dụng điều trị của bài thuốc với bệnh này
    public string? Note { get; init; }
}

// ViewModel thông tin cảnh báo tác dụng phụ liên quan đến bài thuốc
public sealed class BaiThuocSideEffectVm
{
    // Tên tác dụng phụ (TacDungPhu.TenTDP)
    public string Name { get; init; } = string.Empty;

    // Mức độ nghiêm trọng (TacDungPhu.MucDo)
    public string? Severity { get; init; }

    // Mô tả biểu hiện của tác dụng phụ (TacDungPhu.MoTa)
    public string? Description { get; init; }

    // Hướng dẫn cách xử lý khi gặp tác dụng phụ (TacDungPhu.CachXuLy)
    public string? HandlingMethod { get; init; }

    // Lưu ý kết hợp từ danh mục tác dụng phụ và liên kết bài thuốc
    public string? Caution { get; init; }
}

// === ViewModel tra cứu Vùng trồng dược liệu ===

// ViewModel trang danh sách vùng trồng dược liệu (chỉ hiển thị đúng thuộc tính thực tế của vùng trồng)
public sealed class VungTrongIndexVm
{
    // Tiêu đề trang vùng trồng dược liệu
    public string Title { get; init; } = "Vùng trồng dược liệu";

    // Mô tả giới thiệu thông tin vùng trồng
    public string Description { get; init; } = string.Empty;

    // Từ khóa tìm kiếm hiện tại
    public string Query { get; init; } = string.Empty;

    // Tổng số vùng trồng khớp kết quả
    public int TotalRegions { get; init; }

    // Tổng số loài cây dược liệu khác nhau được trồng tại các vùng này
    public int TotalLinkedPlants { get; init; }

    // Tổng diện tích canh tác cộng dồn
    public decimal? TotalArea { get; init; }

    // Danh sách chi tiết từng vùng trồng
    public IReadOnlyList<VungTrongItemVm> Items { get; init; } = Array.Empty<VungTrongItemVm>();
}

// ViewModel biểu diễn thông tin một vùng trồng dược liệu (loại bỏ chi phí/doanh thu ước lượng khỏi giao diện người dùng)
public sealed class VungTrongItemVm
{
    // Mã vùng trồng (VungTrong.MaVung)
    public int Id { get; init; }

    // Tên vùng trồng (VungTrong.TenVung)
    public string Name { get; init; } = string.Empty;

    // Địa chỉ cụ thể của vùng trồng: xã/huyện/tỉnh (VungTrong.DiaChi)
    public string Address { get; init; } = string.Empty;

    // Quy mô vùng trồng (VungTrong.QuyMo)
    public string? Scale { get; init; }

    // Diện tích canh tác (VungTrong.DienTich)
    public decimal? Area { get; init; }
    public decimal? Cost { get; init; }
    public decimal? Revenue { get; init; }

    // Ghi chú bổ sung về thổ nhưỡng, khí hậu hoặc tiêu chuẩn canh tác (VungTrong.GhiChu)
    public string? Notes { get; init; }

    // Danh sách các loài cây dược liệu được canh tác tại vùng trồng (JOIN CayVungTrong -> CayDuocLieu)
    public IReadOnlyList<VungTrongPlantRefVm> Plants { get; init; } = Array.Empty<VungTrongPlantRefVm>();
}

// ViewModel tham chiếu một loài cây dược liệu được trồng tại vùng trồng (bảng CayVungTrong)
public sealed class VungTrongPlantRefVm
{
    // Mã cây dược liệu
    public int PlantId { get; init; }

    // Tên cây dược liệu
    public string PlantName { get; init; } = string.Empty;

    // Diện tích trồng riêng của loài cây tại vùng (CayVungTrong.DienTichTrong)
    public decimal? PlantArea { get; init; }

    // Ghi chú canh tác riêng (CayVungTrong.GhiChu)
    public string? Notes { get; init; }
}

// === ViewModel tra cứu Quy trình trồng & thu hái ===

// ViewModel lựa chọn cây dược liệu cho bộ lọc quy trình canh tác
public sealed class PlantOptionVm
{
    // Mã cây dược liệu
    public int PlantId { get; init; }

    // Tên cây dược liệu
    public string PlantName { get; init; } = string.Empty;
}

// ViewModel trang danh sách quy trình canh tác và thu hái cây dược liệu
public sealed class QuyTrinhIndexVm
{
    // Tiêu đề trang quy trình canh tác
    public string Title { get; init; } = "Quy trình trồng & thu hái";

    // Mô tả giới thiệu trang tra cứu quy trình
    public string Description { get; init; } = string.Empty;

    // Từ khóa tìm kiếm hiện tại
    public string Query { get; init; } = string.Empty;

    // Mã cây dược liệu đang được lọc (nếu người dùng chọn riêng 1 cây như Actiso)
    public int? SelectedPlantId { get; init; }

    // Danh sách cây có quy trình canh tác lấy từ CSDL để đổ vào bộ lọc chọn cây
    public IReadOnlyList<PlantOptionVm> PlantOptions { get; init; } = Array.Empty<PlantOptionVm>();

    // Tổng số quy trình canh tác tìm thấy
    public int TotalProcesses { get; init; }

    // Tổng số loài cây dược liệu có quy trình tương ứng
    public int TotalPlants { get; init; }

    // Danh sách chi tiết từng quy trình canh tác
    public IReadOnlyList<QuyTrinhItemVm> Items { get; init; } = Array.Empty<QuyTrinhItemVm>();
}

// ViewModel biểu diễn đầy đủ thông tin một quy trình trồng, chăm sóc và thu hái gắn với cây dược liệu
public sealed class QuyTrinhItemVm
{
    // Mã quy trình canh tác (QuyTrinhCanhTac.MaQuyTrinh)
    public int Id { get; init; }

    // Mã cây dược liệu áp dụng quy trình (QuyTrinhCanhTac.MaCay)
    public int PlantId { get; init; }

    // Tên cây dược liệu (CayDuocLieu.TenCay)
    public string PlantName { get; init; } = string.Empty;

    // Tên khoa học của cây dược liệu (CayDuocLieu.TenKhoaHoc)
    public string? ScientificName { get; init; }

    // Bộ phận dùng của cây (CayDuocLieu.BoPhanDung)
    public string? UsedPart { get; init; }

    // Tên nhóm cây dược liệu (NhomCay.TenNhom)
    public string? GroupName { get; init; }

    // Đường dẫn ảnh đại diện của cây dược liệu
    public string ImageUrl { get; init; } = "/images/plants/default.svg";

    // Tên quy trình canh tác (QuyTrinhCanhTac.TenQuyTrinh)
    public string Name { get; init; } = string.Empty;

    // Mục đích sử dụng của nguyên liệu sau thu hái (QuyTrinhCanhTac.MucDichSuDung)
    public string? Purpose { get; init; }

    // Hướng dẫn kỹ thuật gieo trồng (QuyTrinhCanhTac.QuyTrinhTrong)
    public string? Planting { get; init; }

    // Hướng dẫn kỹ thuật chăm sóc (QuyTrinhCanhTac.ChamSoc)
    public string? Care { get; init; }

    // Hướng dẫn kỹ thuật và thời điểm thu hái (QuyTrinhCanhTac.ThuHai)
    public string? Harvest { get; init; }

    // Ghi chú của bản ghi quy trình (QuyTrinhCanhTac.GhiChu)
    public string? Notes { get; init; }

    // Nguồn tài liệu tham khảo kỹ thuật (QuyTrinhCanhTac.NguonThamKhao)
    public string? ReferenceSource { get; init; }
}

// === ViewModel thống kê thực tế từ CSDL cho trang Giới thiệu (About) ===

// ViewModel thống kê trực tiếp từ SQL Server thay thế hoàn toàn số liệu hardcode trên trang Giới thiệu
public sealed class AboutStatsVm
{
    // Tổng số cây dược liệu hiện có trong bảng CayDuocLieu
    public int PlantCount { get; init; }

    // Tổng số nhóm cây trong bảng NhomCay
    public int GroupCount { get; init; }

    // Tổng số bài thuốc trong bảng BaiThuoc
    public int RemedyCount { get; init; }

    // Tổng số bệnh lý trong bảng Benh
    public int DiseaseCount { get; init; }

    // Tổng số vùng trồng trong bảng VungTrong
    public int RegionCount { get; init; }

    // Tổng số quy trình canh tác trong bảng QuyTrinhCanhTac
    public int ProcessCount { get; init; }
}
