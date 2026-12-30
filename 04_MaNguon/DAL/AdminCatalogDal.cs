using DuocLieuMVC.Data.DatabaseFirst;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DuocLieuMVC.DAL;

public sealed class AdminCatalogDal(DuocLieuDbContext _db)
{
    public async Task<List<DatabaseCatalogRowVm>> SearchAsync(string key, string? term)
    {
        return key switch
        {
            // Danh mục nhóm cây: tìm theo tên nhóm hoặc mô tả nhóm.
            "groups" => await _db.NhomCays
                .AsNoTracking()
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.TenNhom.Contains(term) ||
                    (item.MoTaNhom != null && item.MoTaNhom.Contains(term)))
                .OrderBy(item => item.TenNhom)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaNhom,
                    Name = item.TenNhom,
                    Detail = item.MoTaNhom,
                    RelatedInfo = item.CayDuocLieus.Count + " cây"
                })
                .ToListAsync(),

            // Danh mục bệnh: tìm theo tên bệnh, triệu chứng hoặc mô tả bệnh.
            "diseases" => await _db.Benhs
                .AsNoTracking()
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.TenBenh.Contains(term) ||
                    (item.TrieuChung != null && item.TrieuChung.Contains(term)) ||
                    (item.MoTaBenh != null && item.MoTaBenh.Contains(term)))
                .OrderBy(item => item.TenBenh)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaBenh,
                    Name = item.TenBenh,
                    Detail = item.TrieuChung ?? item.MoTaBenh,
                    RelatedInfo = item.CongDungCays.Count + " công dụng"
                })
                .ToListAsync(),

            // Danh mục công dụng cây: nạp kèm tên cây và tên bệnh để tìm kiếm và hiển thị ghép.
            "uses" => await _db.CongDungCays
                .AsNoTracking()
                .Include(item => item.MaCayNavigation)
                .Include(item => item.MaBenhNavigation)
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.CongDung.Contains(term) ||
                    item.MaCayNavigation.TenCay.Contains(term) ||
                    item.MaBenhNavigation.TenBenh.Contains(term))
                .OrderBy(item => item.MaCayNavigation.TenCay)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaCongDung,
                    Name = item.MaCayNavigation.TenCay + " — " + item.MaBenhNavigation.TenBenh,
                    Detail = item.CongDung,
                    RelatedInfo = item.LuuY
                })
                .ToListAsync(),

            // Danh mục bài thuốc: tìm theo tên bài thuốc, cách dùng hoặc cách bào chế.
            "remedies" => await _db.BaiThuocs
                .AsNoTracking()
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.TenBaiThuoc.Contains(term) ||
                    (item.CachDung != null && item.CachDung.Contains(term)) ||
                    (item.CachBaoChe != null && item.CachBaoChe.Contains(term)))
                .OrderBy(item => item.TenBaiThuoc)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaBaiThuoc,
                    Name = item.TenBaiThuoc,
                    Detail = item.CachDung ?? item.CachBaoChe,
                    RelatedInfo = $"{item.ThanhPhanBaiThuocs.Count} thành phần · {item.BaiThuocTacDungPhus.Count} tác dụng phụ"
                })
                .ToListAsync(),

            // Danh mục tác dụng phụ: tìm theo tên, mô tả, mức độ hoặc cách xử lý.
            "sideeffects" => await _db.TacDungPhus
                .AsNoTracking()
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.TenTDP.Contains(term) ||
                    (item.MoTa != null && item.MoTa.Contains(term)) ||
                    (item.MucDo != null && item.MucDo.Contains(term)) ||
                    (item.CachXuLy != null && item.CachXuLy.Contains(term)))
                .OrderBy(item => item.TenTDP)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaTDP,
                    Name = item.TenTDP,
                    Detail = string.IsNullOrWhiteSpace(item.MucDo)
                        ? (item.MoTa ?? item.CachXuLy)
                        : $"Mức độ: {item.MucDo}" + (string.IsNullOrWhiteSpace(item.MoTa) ? string.Empty : " — " + item.MoTa),
                    RelatedInfo = item.BaiThuocTacDungPhus.Count + " bài thuốc"
                })
                .ToListAsync(),

            // Danh mục vùng trồng: tìm theo tên vùng, địa chỉ hoặc quy mô.
            "regions" => await _db.VungTrongs
                .AsNoTracking()
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.TenVung.Contains(term) ||
                    item.DiaChi.Contains(term) ||
                    (item.QuyMo != null && item.QuyMo.Contains(term)))
                .OrderBy(item => item.TenVung)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaVung,
                    Name = item.TenVung,
                    Detail = item.DiaChi + (string.IsNullOrWhiteSpace(item.QuyMo) ? string.Empty : $" ({item.QuyMo})"),
                    RelatedInfo = item.CayVungTrongs.Count + " cây"
                })
                .ToListAsync(),

            // Danh mục quy trình canh tác: tìm theo tên quy trình, tên cây và các giai đoạn canh tác.
            "processes" => await _db.QuyTrinhCanhTacs
                .AsNoTracking()
                .Include(item => item.MaCayNavigation)
                .Where(item =>
                    string.IsNullOrEmpty(term) ||
                    item.TenQuyTrinh.Contains(term) ||
                    item.MaCayNavigation.TenCay.Contains(term) ||
                    (item.MucDichSuDung != null && item.MucDichSuDung.Contains(term)) ||
                    (item.QuyTrinhTrong != null && item.QuyTrinhTrong.Contains(term)) ||
                    (item.ChamSoc != null && item.ChamSoc.Contains(term)) ||
                    (item.ThuHai != null && item.ThuHai.Contains(term)))
                .OrderBy(item => item.MaCayNavigation.TenCay)
                .ThenBy(item => item.TenQuyTrinh)
                .Select(item => new DatabaseCatalogRowVm
                {
                    Id = item.MaQuyTrinh,
                    Name = item.TenQuyTrinh,
                    Detail = item.MucDichSuDung ?? item.QuyTrinhTrong ?? item.ChamSoc ?? item.ThuHai,
                    RelatedInfo = "Cây: " + item.MaCayNavigation.TenCay
                })
                .ToListAsync(),

            // Phòng vệ cho trường hợp phát sinh khóa danh mục ngoài cấu hình.
            _ => throw new InvalidOperationException("Danh mục chưa được hỗ trợ.")
        };
    }
    public async Task<(bool Found, string? Error)> DeleteAsync(string key, int id)
    {
        switch (key)
        {
            case "groups":
                var group = await _db.NhomCays.FindAsync(id);
                if (group is null)
                {
                    return (false, null);
                }

                // Chặn xóa nếu vẫn còn cây dược liệu thuộc nhóm này.
                if (await _db.CayDuocLieus.AnyAsync(item => item.MaNhom == id))
                {
                    return (true, "Nhóm đang được cây dược liệu sử dụng.");
                }

                _db.NhomCays.Remove(group);
                break;

            case "diseases":
                var disease = await _db.Benhs.FindAsync(id);
                if (disease is null)
                {
                    return (false, null);
                }

                // Chặn xóa nếu bệnh đang được gắn trong công dụng cây hoặc bài thuốc.
                if (await _db.CongDungCays.AnyAsync(item => item.MaBenh == id) ||
                    await _db.BaiThuocBenhs.AnyAsync(item => item.MaBenh == id))
                {
                    return (true, "Bệnh đang được công dụng hoặc bài thuốc tham chiếu.");
                }

                _db.Benhs.Remove(disease);
                break;

            case "uses":
                var use = await _db.CongDungCays.FindAsync(id);
                if (use is null)
                {
                    return (false, null);
                }

                _db.CongDungCays.Remove(use);
                break;

            case "remedies":
                var remedy = await _db.BaiThuocs.FindAsync(id);
                if (remedy is null)
                {
                    return (false, null);
                }

                // Chặn xóa nếu bài thuốc còn liên kết bệnh, tác dụng phụ hoặc thành phần dược liệu.
                if (await _db.BaiThuocBenhs.AnyAsync(item => item.MaBaiThuoc == id) ||
                    await _db.BaiThuocTacDungPhus.AnyAsync(item => item.MaBaiThuoc == id) ||
                    await _db.ThanhPhanBaiThuocs.AnyAsync(item => item.MaBaiThuoc == id))
                {
                    return (true, "Bài thuốc đang có bệnh, tác dụng phụ hoặc thành phần liên quan. Hãy bỏ chọn liên kết trước khi xóa.");
                }

                _db.BaiThuocs.Remove(remedy);
                break;

            case "sideeffects":
                var sideEffect = await _db.TacDungPhus.FindAsync(id);
                if (sideEffect is null)
                {
                    return (false, null);
                }

                // Chặn xóa nếu tác dụng phụ vẫn đang được gán cho bài thuốc.
                if (await _db.BaiThuocTacDungPhus.AnyAsync(item => item.MaTDP == id))
                {
                    return (true, "Tác dụng phụ đang được gán cho bài thuốc. Hãy bỏ chọn bài thuốc liên quan trước khi xóa.");
                }

                _db.TacDungPhus.Remove(sideEffect);
                break;

            case "regions":
                var region = await _db.VungTrongs.FindAsync(id);
                if (region is null)
                {
                    return (false, null);
                }

                // Chặn xóa nếu vùng trồng đang liên kết với cây dược liệu.
                if (await _db.CayVungTrongs.AnyAsync(item => item.MaVung == id))
                {
                    return (true, "Vùng trồng đang được cây dược liệu tham chiếu. Hãy bỏ chọn cây trồng trước khi xóa.");
                }

                _db.VungTrongs.Remove(region);
                break;

            case "processes":
                var process = await _db.QuyTrinhCanhTacs.FindAsync(id);
                if (process is null)
                {
                    return (false, null);
                }

                _db.QuyTrinhCanhTacs.Remove(process);
                break;
        }
        await _db.SaveChangesAsync();
        return (true, null);
    }
    public async Task<bool> SaveAsync(DatabaseCatalogFormVm model, bool isEdit)
    {
        var key = model.Catalog;
        switch (key)
        {
            case "groups":
                var group = isEdit ? await _db.NhomCays.FindAsync(model.Id) : new NhomCay();
                if (group is null)
                {
                    return false;
                }

                group.TenNhom = model.Name!.Trim();
                group.MoTaNhom = CleanOptional(model.Description);
                if (!isEdit)
                {
                    _db.NhomCays.Add(group);
                }

                break;

            case "diseases":
                var disease = isEdit ? await _db.Benhs.FindAsync(model.Id) : new Benh();
                if (disease is null)
                {
                    return false;
                }

                disease.TenBenh = model.Name!.Trim();
                disease.TrieuChung = CleanOptional(model.Detail);
                disease.MoTaBenh = CleanOptional(model.Description);
                if (!isEdit)
                {
                    _db.Benhs.Add(disease);
                }

                break;

            case "uses":
                var use = isEdit ? await _db.CongDungCays.FindAsync(model.Id) : new CongDungCay();
                if (use is null)
                {
                    return false;
                }

                use.MaCay = model.PlantId!.Value;
                use.MaBenh = model.DiseaseId!.Value;
                use.CongDung = model.UseText!.Trim();
                use.LuuY = CleanOptional(model.Notes);
                use.NguonThamKhao = CleanOptional(model.Source);
                if (!isEdit)
                {
                    _db.CongDungCays.Add(use);
                }

                break;

            case "remedies":
                // Khi sửa bài thuốc, nạp sẵn 3 bảng quan hệ để đồng bộ thay đổi.
                var remedy = isEdit
                    ? await _db.BaiThuocs
                        .AsSplitQuery()
                        .Include(item => item.BaiThuocBenhs)
                        .Include(item => item.BaiThuocTacDungPhus)
                        .Include(item => item.ThanhPhanBaiThuocs)
                        .FirstOrDefaultAsync(item => item.MaBaiThuoc == model.Id)
                    : new BaiThuoc();
                if (remedy is null)
                {
                    return false;
                }

                remedy.TenBaiThuoc = model.Name!.Trim();
                remedy.CachBaoChe = CleanOptional(model.Detail);
                remedy.CachDung = CleanOptional(model.UseText);
                remedy.LieuLuongDung = CleanOptional(model.Dosage);
                remedy.LuuY = CleanOptional(model.Notes);
                remedy.NguonThamKhao = CleanOptional(model.Source);
                if (!isEdit)
                {
                    _db.BaiThuocs.Add(remedy);
                }

                // Đồng bộ danh sách bệnh, tác dụng phụ và thành phần dược liệu của bài thuốc.
                await SyncRemedyRelationsAsync(remedy, model);
                break;

            case "sideeffects":
                // Khi sửa tác dụng phụ, nạp sẵn các liên kết bài thuốc để đồng bộ.
                var sideEffect = isEdit
                    ? await _db.TacDungPhus
                        .Include(item => item.BaiThuocTacDungPhus)
                        .FirstOrDefaultAsync(item => item.MaTDP == model.Id)
                    : new TacDungPhu();
                if (sideEffect is null)
                {
                    return false;
                }

                sideEffect.TenTDP = model.Name!.Trim();
                sideEffect.MucDo = CleanOptional(model.Severity);
                sideEffect.MoTa = CleanOptional(model.Description);
                sideEffect.CachXuLy = CleanOptional(model.HandlingMethod);
                sideEffect.LuuY = CleanOptional(model.Notes);
                if (!isEdit)
                {
                    _db.TacDungPhus.Add(sideEffect);
                }

                // Đồng bộ danh sách bài thuốc có tác dụng phụ này.
                await SyncSideEffectRemediesAsync(sideEffect, model.SelectedRemedyIds);
                break;

            case "regions":
                // Khi sửa vùng trồng, nạp sẵn danh sách cây trồng liên kết để đồng bộ.
                var region = isEdit
                    ? await _db.VungTrongs
                        .Include(item => item.CayVungTrongs)
                        .FirstOrDefaultAsync(item => item.MaVung == model.Id)
                    : new VungTrong();
                if (region is null)
                {
                    return false;
                }

                region.TenVung = model.Name!.Trim();
                region.DiaChi = model.Address!.Trim();
                region.QuyMo = CleanOptional(model.Size);
                region.DienTich = model.Area;
                region.ChiPhi = model.Cost;
                region.DoanhThu = model.Revenue;
                region.NgayCapNhatSoLieu = DateTime.UtcNow;
                region.GhiChu = CleanOptional(model.Notes);
                if (!isEdit)
                {
                    _db.VungTrongs.Add(region);
                }

                // Đồng bộ danh sách cây dược liệu phân bố tại vùng trồng.
                await SyncRegionPlantsAsync(region, model.SelectedPlantIds);
                break;

            case "processes":
                var process = isEdit ? await _db.QuyTrinhCanhTacs.FindAsync(model.Id) : new QuyTrinhCanhTac();
                if (process is null)
                {
                    return false;
                }

                process.MaCay = model.PlantId!.Value;
                process.TenQuyTrinh = model.Name!.Trim();
                process.MucDichSuDung = CleanOptional(model.Purpose);
                process.QuyTrinhTrong = CleanOptional(model.PlantingProcess);
                process.ChamSoc = CleanOptional(model.CareProcess);
                process.ThuHai = CleanOptional(model.HarvestProcess);
                process.GhiChu = CleanOptional(model.Notes);
                process.NguonThamKhao = CleanOptional(model.Source);
                if (!isEdit)
                {
                    _db.QuyTrinhCanhTacs.Add(process);
                }

                break;
        }

        // Lưu toàn bộ thay đổi xuống SQL Server và chuyển hướng về danh sách.
        await _db.SaveChangesAsync();
        return true;
    }
    // === Đồng bộ quan hệ nhiều-nhiều ===

    // Đồng bộ các bảng trung gian của bài thuốc: bệnh liên quan, tác dụng phụ và thành phần dược liệu.
    private async Task SyncRemedyRelationsAsync(BaiThuoc remedy, DatabaseCatalogFormVm model)
    {
        // Kiểm tra cây thành phần trước khi thay đổi các quan hệ đang theo dõi.
        var selectedPlantIds = model.RemedyIngredients.Where(input => input.Selected)
            .Select(input => input.PlantId).Distinct().ToList();
        var validPlantCount = await _db.CayDuocLieus.AsNoTracking()
            .CountAsync(plant => selectedPlantIds.Contains(plant.MaCay));
        if (validPlantCount != selectedPlantIds.Count)
            throw new DbUpdateConcurrencyException("Một cây thành phần đã chọn không còn tồn tại.");

        // --- 1. Đồng bộ bệnh liên quan với bài thuốc ---
        var selectedDiseases = model.SelectedDiseaseIds.Distinct().ToHashSet();
        var validDiseases = await _db.Benhs
            .AsNoTracking()
            .Where(item => selectedDiseases.Contains(item.MaBenh))
            .Select(item => item.MaBenh)
            .ToListAsync();
        var validDiseaseSet = validDiseases.ToHashSet();
        if (validDiseases.Count != selectedDiseases.Count)
            throw new DbUpdateConcurrencyException("Một liên kết đã chọn không còn tồn tại.");

        // Gỡ các liên kết bệnh không còn được chọn.
        foreach (var existing in remedy.BaiThuocBenhs.Where(link => !validDiseaseSet.Contains(link.MaBenh)).ToList())
        {
            _db.BaiThuocBenhs.Remove(existing);
        }

        // Thêm mới các liên kết bệnh chưa có trong bài thuốc.
        foreach (var diseaseId in validDiseaseSet)
        {
            if (remedy.BaiThuocBenhs.All(link => link.MaBenh != diseaseId))
            {
                remedy.BaiThuocBenhs.Add(new BaiThuocBenh { MaBenh = diseaseId });
            }
        }

        // --- 2. Đồng bộ tác dụng phụ của bài thuốc ---
        var selectedEffects = model.SelectedSideEffectIds.Distinct().ToHashSet();
        var validEffects = await _db.TacDungPhus
            .AsNoTracking()
            .Where(item => selectedEffects.Contains(item.MaTDP))
            .Select(item => item.MaTDP)
            .ToListAsync();
        var validEffectSet = validEffects.ToHashSet();
        if (validEffects.Count != selectedEffects.Count)
            throw new DbUpdateConcurrencyException("Một liên kết đã chọn không còn tồn tại.");

        // Gỡ các liên kết tác dụng phụ đã bỏ chọn.
        foreach (var existing in remedy.BaiThuocTacDungPhus.Where(link => !validEffectSet.Contains(link.MaTDP)).ToList())
        {
            _db.BaiThuocTacDungPhus.Remove(existing);
        }

        // Thêm mới các liên kết tác dụng phụ vừa được chọn.
        foreach (var effectId in validEffectSet)
        {
            if (remedy.BaiThuocTacDungPhus.All(link => link.MaTDP != effectId))
            {
                remedy.BaiThuocTacDungPhus.Add(new BaiThuocTacDungPhu { MaTDP = effectId });
            }
        }

        // --- 3. Đồng bộ thành phần dược liệu (cây, bộ phận dùng, liều lượng, đơn vị, ghi chú) ---
        // Mã thành phần xác định từng dòng, kể cả khi một cây xuất hiện nhiều lần.
        var existingById = remedy.ThanhPhanBaiThuocs.ToDictionary(x => x.MaThanhPhan);
        foreach (var input in model.RemedyIngredients.Where(x => x.Selected || x.IngredientId != 0))
        {
            ThanhPhanBaiThuoc target;
            if (input.IngredientId != 0)
            {
                if (!existingById.Remove(input.IngredientId, out var saved) || saved.MaCay != input.PlantId)
                    throw new DbUpdateConcurrencyException("Thành phần đã thay đổi.");
                if (!input.Selected)
                {
                    _db.ThanhPhanBaiThuocs.Remove(saved);
                    continue;
                }
                target = saved;
            }
            else
            {
                target = new ThanhPhanBaiThuoc { MaCay = input.PlantId };
                remedy.ThanhPhanBaiThuocs.Add(target);
            }
            target.BoPhanDung = input.UsedPart!.Trim();
            target.LieuLuong = input.Dosage;
            target.DonVi = CleanOptional(input.Unit);
            target.GhiChu = CleanOptional(input.Note);
        }
    }

    // Đồng bộ danh sách bài thuốc được gắn với một tác dụng phụ.
    private async Task SyncSideEffectRemediesAsync(TacDungPhu sideEffect, List<int> selectedRemedyIds)
    {
        var selected = selectedRemedyIds.Distinct().ToHashSet();
        var validIds = await _db.BaiThuocs
            .AsNoTracking()
            .Where(item => selected.Contains(item.MaBaiThuoc))
            .Select(item => item.MaBaiThuoc)
            .ToListAsync();
        var validSet = validIds.ToHashSet();
        if (validIds.Count != selected.Count)
            throw new DbUpdateConcurrencyException("Một liên kết đã chọn không còn tồn tại.");

        // Xóa các liên kết bài thuốc đã bị bỏ chọn.
        foreach (var existing in sideEffect.BaiThuocTacDungPhus.Where(link => !validSet.Contains(link.MaBaiThuoc)).ToList())
        {
            _db.BaiThuocTacDungPhus.Remove(existing);
        }

        // Thêm các liên kết bài thuốc mới được chọn.
        foreach (var remedyId in validSet)
        {
            if (sideEffect.BaiThuocTacDungPhus.All(link => link.MaBaiThuoc != remedyId))
            {
                sideEffect.BaiThuocTacDungPhus.Add(new BaiThuocTacDungPhu { MaBaiThuoc = remedyId });
            }
        }
    }

    // Đồng bộ danh sách cây dược liệu phân bố tại một vùng trồng.
    private async Task SyncRegionPlantsAsync(VungTrong region, List<int> selectedPlantIds)
    {
        var selected = selectedPlantIds.Distinct().ToHashSet();
        var validIds = await _db.CayDuocLieus
            .AsNoTracking()
            .Where(item => selected.Contains(item.MaCay))
            .Select(item => item.MaCay)
            .ToListAsync();
        var validSet = validIds.ToHashSet();
        if (validIds.Count != selected.Count)
            throw new DbUpdateConcurrencyException("Một liên kết đã chọn không còn tồn tại.");

        // Xóa các liên kết cây không còn được chọn cho vùng trồng.
        foreach (var existing in region.CayVungTrongs.Where(link => !validSet.Contains(link.MaCay)).ToList())
        {
            _db.CayVungTrongs.Remove(existing);
        }

        // Thêm các liên kết cây mới được chọn.
        foreach (var plantId in validSet)
        {
            if (region.CayVungTrongs.All(link => link.MaCay != plantId))
            {
                region.CayVungTrongs.Add(new CayVungTrong { MaCay = plantId });
            }
        }
    }

    // === Kiểm tra dữ liệu & nạp biểu mẫu ===
    public async Task<DatabaseCatalogFormVm?> FindFormAsync(string catalog, int id)
    {
        switch (catalog)
        {
            case "groups":
                var group = await _db.NhomCays
                    .AsNoTracking()
                    .FirstOrDefaultAsync(item => item.MaNhom == id);
                return group is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        Name = group.TenNhom,
                        Description = group.MoTaNhom
                    };

            case "diseases":
                var disease = await _db.Benhs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(item => item.MaBenh == id);
                return disease is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        Name = disease.TenBenh,
                        Detail = disease.TrieuChung,
                        Description = disease.MoTaBenh
                    };

            case "uses":
                var use = await _db.CongDungCays
                    .AsNoTracking()
                    .FirstOrDefaultAsync(item => item.MaCongDung == id);
                return use is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        PlantId = use.MaCay,
                        DiseaseId = use.MaBenh,
                        UseText = use.CongDung,
                        Notes = use.LuuY,
                        Source = use.NguonThamKhao,
                    };

            case "remedies":
                // Sử dụng AsSplitQuery để tránh tích Đề-các khi nạp đồng thời 3 tập quan hệ của bài thuốc.
                var remedy = await _db.BaiThuocs
                    .AsNoTracking()
                    .AsSplitQuery()
                        .Include(item => item.BaiThuocBenhs)
                    .Include(item => item.BaiThuocTacDungPhus)
                    .Include(item => item.ThanhPhanBaiThuocs)
                    .FirstOrDefaultAsync(item => item.MaBaiThuoc == id);
                return remedy is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        Name = remedy.TenBaiThuoc,
                        Detail = remedy.CachBaoChe,
                        UseText = remedy.CachDung,
                        Dosage = remedy.LieuLuongDung,
                        Notes = remedy.LuuY,
                        Source = remedy.NguonThamKhao,
                        SelectedDiseaseIds = remedy.BaiThuocBenhs.Select(link => link.MaBenh).Distinct().ToList(),
                        SelectedSideEffectIds = remedy.BaiThuocTacDungPhus.Select(link => link.MaTDP).Distinct().ToList(),
                        SelectedPlantIds = remedy.ThanhPhanBaiThuocs.Select(link => link.MaCay).Distinct().ToList(),
                        RemedyIngredients = remedy.ThanhPhanBaiThuocs
                            .OrderBy(link => link.MaThanhPhan)
                            .Select(link => new RemedyIngredientInputVm
                            {
                                IngredientId = link.MaThanhPhan,
                                PlantId = link.MaCay,
                                Selected = true,
                                UsedPart = link.BoPhanDung,
                                Dosage = link.LieuLuong,
                                Unit = link.DonVi,
                                Note = link.GhiChu
                            })
                            .ToList()
                    };

            case "sideeffects":
                var sideEffect = await _db.TacDungPhus
                    .AsNoTracking()
                    .Include(item => item.BaiThuocTacDungPhus)
                    .FirstOrDefaultAsync(item => item.MaTDP == id);
                return sideEffect is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        Name = sideEffect.TenTDP,
                        Severity = sideEffect.MucDo,
                        Description = sideEffect.MoTa,
                        HandlingMethod = sideEffect.CachXuLy,
                        Notes = sideEffect.LuuY,
                        SelectedRemedyIds = sideEffect.BaiThuocTacDungPhus.Select(link => link.MaBaiThuoc).Distinct().ToList()
                    };

            case "regions":
                var region = await _db.VungTrongs
                    .AsNoTracking()
                    .Include(item => item.CayVungTrongs)
                    .FirstOrDefaultAsync(item => item.MaVung == id);
                return region is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        Name = region.TenVung,
                        Address = region.DiaChi,
                        Size = region.QuyMo,
                        Area = region.DienTich,
                        Cost = region.ChiPhi,
                        Revenue = region.DoanhThu,
                        Notes = region.GhiChu,
                        SelectedPlantIds = region.CayVungTrongs.Select(link => link.MaCay).Distinct().ToList()
                    };

            case "processes":
                var process = await _db.QuyTrinhCanhTacs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(item => item.MaQuyTrinh == id);
                return process is null
                    ? null
                    : new DatabaseCatalogFormVm
                    {
                        Catalog = catalog,
                        Id = id,
                        PlantId = process.MaCay,
                        Name = process.TenQuyTrinh,
                        Purpose = process.MucDichSuDung,
                        PlantingProcess = process.QuyTrinhTrong,
                        CareProcess = process.ChamSoc,
                        HarvestProcess = process.ThuHai,
                        Notes = process.GhiChu,
                        Source = process.NguonThamKhao,
                    };

            default:
                return null;
        }
    }
    public async Task<(List<CayDuocLieu>, List<Benh>, List<BaiThuoc>, List<TacDungPhu>)> GetLookupsAsync()
    {
        var plants = await _db.CayDuocLieus.AsNoTracking().OrderBy(item => item.TenCay).ToListAsync();
        var diseases = await _db.Benhs.AsNoTracking().OrderBy(item => item.TenBenh).ToListAsync();
        var remedies = await _db.BaiThuocs.AsNoTracking().OrderBy(item => item.TenBaiThuoc).ToListAsync();
        var sideEffects = await _db.TacDungPhus.AsNoTracking().OrderBy(item => item.TenTDP).ToListAsync();
        return (plants, diseases, remedies, sideEffects);
    }
    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
    public Task<bool> PlantExistsAsync(int? id) => _db.CayDuocLieus.AnyAsync(p => p.MaCay == id);
    public Task<bool> DiseaseExistsAsync(int? id) => _db.Benhs.AnyAsync(p => p.MaBenh == id);
}
