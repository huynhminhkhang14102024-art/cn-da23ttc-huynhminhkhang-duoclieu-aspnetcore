namespace DuocLieuMVC.ViewModels;

public sealed record FavoriteControlVm(int PlantId, string PlantName, bool IsSaved, bool ShowLabel = false);
