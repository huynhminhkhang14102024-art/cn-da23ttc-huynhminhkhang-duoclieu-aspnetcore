using DuocLieuMVC.DAL;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

public sealed class AdminCatalogBll(AdminCatalogDal dal)
{
    public Task<List<DatabaseCatalogRowVm>> SearchAsync(string key, string? query) => dal.SearchAsync(key, query?.Trim());
    public Task<DatabaseCatalogFormVm?> FindFormAsync(string key, int id) => dal.FindFormAsync(key, id);
    public Task<(bool Found, string? Error)> DeleteAsync(string key, int id) => dal.DeleteAsync(key, id);
    public Task<bool> SaveAsync(DatabaseCatalogFormVm model, bool isEdit) => dal.SaveAsync(model, isEdit);
    public Task<(List<Models.DatabaseFirst.CayDuocLieu>, List<Models.DatabaseFirst.Benh>, List<Models.DatabaseFirst.BaiThuoc>, List<Models.DatabaseFirst.TacDungPhu>)> GetLookupsAsync() => dal.GetLookupsAsync();

    public async Task<List<(string Field, string Error)>> ValidateFormAsync(DatabaseCatalogFormVm model, string key)
    {
        var errors = new List<(string, string)>();
        // Mọi danh mục ngoại trừ công dụng đều bắt buộc có tên.
        if (key != "uses" && string.IsNullOrWhiteSpace(model.Name))
        {
            errors.Add((nameof(model.Name), "Vui lòng nhập tên."));
        }

        if (key != "uses")
            CheckLength(nameof(model.Name), model.Name, key is "remedies" or "regions" or "processes" ? 200 : 150);

        switch (key)
        {
            case "uses":
                // Công dụng bắt buộc chọn cây và bệnh hợp lệ cùng nội dung công dụng.
                if (model.PlantId is null || !await dal.PlantExistsAsync(model.PlantId))
                {
                    errors.Add((nameof(model.PlantId), "Vui lòng chọn cây dược liệu có thật."));
                }

                if (model.DiseaseId is null || !await dal.DiseaseExistsAsync(model.DiseaseId))
                {
                    errors.Add((nameof(model.DiseaseId), "Vui lòng chọn bệnh có thật."));
                }

                if (string.IsNullOrWhiteSpace(model.UseText))
                {
                    errors.Add((nameof(model.UseText), "Vui lòng nhập công dụng."));
                }

                break;

            case "remedies":
                var selected = model.RemedyIngredients.Where(x => x.Selected).ToList();
                if (selected.Any(x => string.IsNullOrWhiteSpace(x.UsedPart)))
                    errors.Add(("", "Nhập bộ phận dùng cho từng thành phần được chọn."));
                if (selected.Any(x => x.Dosage is <= 0 || (x.Dosage.HasValue && string.IsNullOrWhiteSpace(x.Unit))))
                    errors.Add(("", "Khi có liều lượng, cần nhập số dương và đơn vị."));
                if (selected.Any(x => x.Dosage is { } dosage && decimal.Round(dosage, 3) != dosage))
                    errors.Add(("", "Liều lượng chỉ được có tối đa 3 chữ số thập phân."));
                CheckLength(nameof(model.Dosage), model.Dosage, 150);
                if (selected.GroupBy(x => (x.PlantId, x.UsedPart?.Trim().ToUpperInvariant())).Any(g => g.Count() > 1))
                    errors.Add(("", "Cây và bộ phận dùng bị lặp trong cùng bài thuốc."));
                break;

            case "regions":
                // Thời gian cập nhật do hệ thống ghi. Kiểm tra phần người dùng nhập trước khi lưu.
                if (string.IsNullOrWhiteSpace(model.Address))
                {
                    errors.Add((nameof(model.Address), "Vui lòng nhập địa chỉ vùng trồng."));
                }

                CheckLength(nameof(model.Address), model.Address, 255);
                CheckLength(nameof(model.Size), model.Size, 100);
                CheckScale(nameof(model.Area), model.Area, "Diện tích");
                CheckScale(nameof(model.Cost), model.Cost, "Chi phí");
                CheckScale(nameof(model.Revenue), model.Revenue, "Doanh thu");
                break;

            case "processes":
                // Quy trình canh tác bắt buộc gắn với một cây dược liệu có thật.
                if (model.PlantId is null || !await dal.PlantExistsAsync(model.PlantId))
                {
                    errors.Add((nameof(model.PlantId), "Vui lòng chọn cây dược liệu áp dụng quy trình."));
                }

                CheckLength(nameof(model.Purpose), model.Purpose, 200);
                break;
            case "sideeffects":
                CheckLength(nameof(model.Severity), model.Severity, 100);
                break;
        }
        return errors;

        void CheckLength(string field, string? value, int limit)
        {
            if (value?.Trim().Length > limit)
                errors.Add((field, $"Nội dung tối đa {limit} ký tự."));
        }

        void CheckScale(string field, decimal? value, string label)
        {
            if (value is { } number && decimal.Round(number, 2) != number)
                errors.Add((field, $"{label} chỉ được có tối đa 2 chữ số thập phân."));
        }
    }
}
