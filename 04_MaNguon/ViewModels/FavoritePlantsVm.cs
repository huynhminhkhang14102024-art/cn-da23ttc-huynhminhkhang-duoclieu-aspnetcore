using DuocLieuMVC.Models.DatabaseFirst;

namespace DuocLieuMVC.ViewModels;

// ViewModel hiển thị danh sách cây dược liệu yêu thích được lưu trong phiên làm việc
public sealed class FavoritePlantsVm
{
    // === Danh sách cây yêu thích ===

    // Danh sách các thực thể cây dược liệu đã được người dùng đánh dấu yêu thích
    public IReadOnlyList<CayDuocLieu> Items { get; init; } = Array.Empty<CayDuocLieu>();
}
