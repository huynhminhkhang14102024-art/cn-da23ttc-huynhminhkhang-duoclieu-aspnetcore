// Xử lý lọc theo nhóm, tìm kiếm không dấu và sắp xếp danh sách bệnh ngay trên trình duyệt.
document.addEventListener('DOMContentLoaded', () => {
    // === Khởi tạo phần tử DOM & trạng thái lọc ===

    // Lấy toàn bộ thẻ bệnh; nếu trang không có thẻ nào thì thoát sớm.
    const cards = [...document.querySelectorAll('[data-disease-card]')];
    if (!cards.length) {
        return;
    }

    // Truy xuất các nút lọc nhóm bệnh, ô tìm kiếm, hộp chọn sắp xếp, bộ đếm và thông báo rỗng.
    const filterButtons = [...document.querySelectorAll('[data-disease-filter]')];
    const searchInput = document.querySelector('[data-disease-search]');
    const sortSelect = document.querySelector('[data-disease-sort]');
    const count = document.querySelector('[data-disease-count]');
    const noResults = document.querySelector('[data-disease-no-results]');

    // Lưu trạng thái nhóm bệnh đang được chọn (mặc định là tất cả).
    let activeCategory = 'all';

    // === Hàm chuẩn hóa chuỗi tiếng Việt không dấu ===

    // Tách dấu tổ hợp (NFD), xóa ký tự dấu và chuyển về chữ thường theo chuẩn tiếng Việt.
    const normalize = value =>
        value
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .toLocaleLowerCase('vi');

    // === Lọc, sắp xếp & cập nhật danh sách thẻ bệnh ===

    // Tính toán các thẻ phù hợp với bộ lọc hiện tại, sắp xếp lại thứ tự hiển thị và cập nhật bộ đếm.
    const updateCards = () => {
        const term = normalize(searchInput?.value.trim() ?? '');

        // Ẩn/hiện từng thẻ dựa trên danh mục đang chọn và từ khóa tìm kiếm.
        const visibleCards = cards.filter(card => {
            const matchesCategory = activeCategory === 'all' || card.dataset.category === activeCategory;
            const matchesSearch = normalize(card.dataset.searchText ?? '').includes(term);
            card.hidden = !matchesCategory || !matchesSearch;
            return !card.hidden;
        });

        // Sắp xếp các thẻ hiển thị theo thứ tự Z -> A hoặc A -> Z dựa trên tiêu đề tiếng Việt.
        if (sortSelect?.value === 'za') {
            visibleCards.sort((a, b) => b.dataset.title.localeCompare(a.dataset.title, 'vi'));
        } else {
            visibleCards.sort((a, b) => a.dataset.title.localeCompare(b.dataset.title, 'vi'));
        }

        // Gắn lại thứ tự các thẻ hợp lệ vào lưới hiển thị.
        const grid = document.querySelector('.disease-grid');
        visibleCards.forEach(card => grid?.append(card));

        // Cập nhật số lượng kết quả và trạng thái hiển thị khung "không có kết quả".
        if (count) {
            count.textContent = String(visibleCards.length);
        }
        if (noResults) {
            noResults.hidden = visibleCards.length > 0;
        }
    };

    // === Gắn sự kiện tương tác cho bộ lọc, tìm kiếm & sắp xếp ===

    // Chuyển nhóm lọc khi nhấn nút danh mục và cập nhật trạng thái active / aria-pressed.
    filterButtons.forEach(button => {
        button.addEventListener('click', () => {
            activeCategory = button.dataset.diseaseFilter ?? 'all';
            filterButtons.forEach(filter => {
                const active = filter === button;
                filter.classList.toggle('active', active);
                filter.setAttribute('aria-pressed', String(active));
            });
            updateCards();
        });
    });

    // Cập nhật danh sách ngay khi người dùng gõ từ khóa hoặc đổi kiểu sắp xếp.
    searchInput?.addEventListener('input', updateCards);
    sortSelect?.addEventListener('change', updateCards);

    // Chạy đồng bộ trạng thái ban đầu ngay khi trang vừa tải xong.
    updateCards();
});
