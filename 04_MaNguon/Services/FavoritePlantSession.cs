using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace DuocLieuMVC.Services;

// === DỊCH VỤ QUẢN LÝ DANH SÁCH DƯỢC LIỆU YÊU THÍCH TRONG SESSION ===
// Lớp tĩnh hỗ trợ đọc, chuẩn hóa và lưu trữ danh sách mã cây dược liệu yêu thích của người dùng theo phiên làm việc.
public static class FavoritePlantSession
{
    // === HẰNG SỐ KHÓA LƯU TRỮ SESSION ===
    // Khóa lưu chuỗi JSON chứa danh sách mã cây dược liệu yêu thích.
    public const string SessionKey = "DuocLieu.FavoritePlantIds";

    // Khóa lưu tổng số lượng cây dược liệu yêu thích để hiển thị nhanh trên giao diện.
    public const string CountSessionKey = "DuocLieu.FavoriteCount";

    // === ĐỌC DANH SÁCH MÃ CÂY YÊU THÍCH TỪ SESSION ===
    // Đọc danh sách mã cây đã lưu, tự động di chuyển dữ liệu từ khóa cũ (nếu có) và lọc giá trị không hợp lệ.
    public static List<int> ReadIds(ISession session)
    {
        // Đọc chuỗi JSON danh sách yêu thích từ khóa Session hiện hành.
        var json = session.GetString(SessionKey);

        // Nếu khóa mới chưa có dữ liệu, kiểm tra và chuyển đổi từ khóa giỏ hàng cũ để tương thích ngược.
        if (string.IsNullOrWhiteSpace(json))
        {
            json = session.GetString("DuocLieu.CartPlantIds");
            session.Remove("DuocLieu.CartPlantIds");
            session.Remove("DuocLieu.CartCount");
        }

        // Nếu vẫn không có dữ liệu, xóa bộ đếm và trả về danh sách rỗng.
        if (string.IsNullOrWhiteSpace(json))
        {
            session.Remove(CountSessionKey);
            return new List<int>();
        }

        try
        {
            // Giải mã chuỗi JSON, lọc bỏ các mã <= 0 và loại bỏ phần tử trùng lặp.
            var ids = (JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            // Ghi lại danh sách đã chuẩn hóa cùng số lượng mới nhất vào Session.
            WriteIds(session, ids);
            return ids;
        }
        catch (JsonException)
        {
            // Khi chuỗi JSON bị lỗi định dạng, xóa dữ liệu hỏng trong Session và trả về danh sách rỗng.
            WriteIds(session, new List<int>());
            return new List<int>();
        }
    }

    // === GHI DANH SÁCH MÃ CÂY YÊU THÍCH VÀO SESSION ===
    // Lưu danh sách mã cây dưới dạng JSON cùng tổng số lượng, đồng thời dọn dẹp các khóa Session cũ.
    public static void WriteIds(ISession session, List<int> ids)
    {
        // Luôn xóa các khóa cũ trước đây nhằm giữ Session gọn gàng.
        session.Remove("DuocLieu.CartPlantIds");
        session.Remove("DuocLieu.CartCount");

        // Nếu danh sách rỗng thì gỡ bỏ cả khóa danh sách lẫn khóa đếm khỏi Session.
        if (ids.Count == 0)
        {
            session.Remove(SessionKey);
            session.Remove(CountSessionKey);
            return;
        }

        // Tuần tự hóa danh sách mã cây sang JSON và cập nhật số lượng vào Session.
        session.SetString(SessionKey, JsonSerializer.Serialize(ids));
        session.SetInt32(CountSessionKey, ids.Count);
    }
}
