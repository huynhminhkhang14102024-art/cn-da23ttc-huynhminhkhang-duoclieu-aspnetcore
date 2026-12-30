using DuocLieuMVC.DAL;
using DuocLieuMVC.Models.DatabaseFirst;
using DuocLieuMVC.ViewModels;

namespace DuocLieuMVC.BLL;

public sealed class AdminPlantBll(AdminPlantDal dal, ICayDuocLieuDal plants)
{
    public Task<List<CayDuocLieu>> SearchAsync(string? query, int? group) => dal.SearchAsync(query, group);
    public Task<List<NhomCay>> GroupsAsync() => plants.GetAllGroupsAsync();
    public Task<CayDuocLieu?> FindAsync(int id) => dal.FindAsync(id);
    public Task<(string Name, List<string> Files, bool HasRelations)?> DeleteAsync(int id) => dal.DeleteAsync(id);

    public async Task<List<(string Field, string Error)>> ValidateAsync(CayDuocLieuFormVm model)
    {
        var errors = new List<(string, string)>();
        if (!await dal.GroupExistsAsync(model.MaNhom))
            errors.Add((nameof(model.MaNhom), "Nhóm cây không tồn tại."));
        if (!string.IsNullOrWhiteSpace(model.TenKhoaHoc) &&
            await dal.ScientificNameExistsAsync(model.TenKhoaHoc.Trim(), model.MaCay))
            errors.Add((nameof(model.TenKhoaHoc), "Tên khoa học này đã được sử dụng."));
        return errors;
    }

    public Task SaveAsync(CayDuocLieuFormVm form, CayDuocLieu entity, string? imageUrl, bool create)
    {
        if (!create) entity.NgayCapNhat = DateTime.UtcNow;
        entity.TenCay = form.TenCay.Trim();
        entity.TenKhoaHoc = string.IsNullOrWhiteSpace(form.TenKhoaHoc) ? null : form.TenKhoaHoc.Trim();
        entity.MaNhom = form.MaNhom;
        entity.BoPhanDung = form.BoPhanDung;
        entity.Than = form.Than;
        entity.La = form.La;
        entity.Hoa = form.Hoa;
        entity.Qua = form.Qua;
        entity.Re = form.Re;
        entity.Canh = form.Canh;
        entity.MoTa = form.MoTa;
        entity.NguonThamKhao = form.NguonThamKhao;
        return dal.SaveAsync(entity, imageUrl, create);
    }
}
