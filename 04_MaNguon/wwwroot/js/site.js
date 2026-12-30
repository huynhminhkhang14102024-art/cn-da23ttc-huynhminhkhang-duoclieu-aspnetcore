// Khởi tạo các tương tác giao diện dùng chung trên toàn hệ thống sau khi cây DOM đã tải xong.
document.addEventListener('DOMContentLoaded', () => {
    // Ảnh từ SQL Server có thể trỏ tới tệp chưa được chép sang máy mới.
    const loadFallback = (target) => {
        if (!(target instanceof HTMLImageElement) || !target.dataset.fallbackSrc) return;
        const fallback = target.dataset.fallbackSrc;
        delete target.dataset.fallbackSrc;
        if (target.getAttribute('src') !== fallback) target.src = fallback;
    };
    document.addEventListener('error', event => loadFallback(event.target), true);
    document.querySelectorAll('img[data-fallback-src]').forEach(img => {
        if (img.complete && img.naturalWidth === 0) loadFallback(img);
    });

    // === Điều hướng chính trên thiết bị di động ===

    // Bật/tắt thanh điều hướng chính khi nhấn nút menu và cập nhật thuộc tính aria-expanded.
    const toggle = document.querySelector('[data-menu-toggle]');
    const nav = document.querySelector('.main-nav');
    toggle?.addEventListener('click', () => {
        const open = nav?.classList.toggle('open') ?? false;
        toggle.setAttribute('aria-expanded', String(open));
    });

    // === Menu thả xuống trên thanh điều hướng ===

    // Gắn sự kiện mở/đóng cho từng menu thả xuống và ngăn sự kiện nổi bọt lên document.
    document.querySelectorAll('[data-nav-dropdown]').forEach(dropdown => {
        const btn = dropdown.querySelector('.nav-dropdown-toggle');
        btn?.addEventListener('click', event => {
            event.stopPropagation();
            const open = dropdown.classList.toggle('open');
            btn.setAttribute('aria-expanded', String(open));
        });
    });

    // Đóng tất cả menu thả xuống đang mở khi người dùng nhấn ra vùng ngoài.
    document.addEventListener('click', () => {
        document.querySelectorAll('[data-nav-dropdown].open').forEach(dropdown => {
            dropdown.classList.remove('open');
            dropdown.querySelector('.nav-dropdown-toggle')?.setAttribute('aria-expanded', 'false');
        });
    });

    // === Thanh bên khu vực quản trị ===

    // Bật/tắt thanh bên (sidebar) trong giao diện Admin khi nhấn nút thu gọn/mở rộng.
    document.querySelector('[data-admin-toggle]')?.addEventListener('click', () => {
        document.querySelector('.admin-sidebar')?.classList.toggle('open');
    });

    // === Nút quay lại trang trước ===

    // Quay lại lịch sử trình duyệt nếu trang trước thuộc cùng nguồn gốc (same-origin); ngược lại chuyển về đường dẫn dự phòng.
    document.querySelectorAll('[data-go-back]').forEach(button => {
        button.addEventListener('click', () => {
            const fallback = button.dataset.fallback || '/';
            try {
                if (
                    document.referrer &&
                    new URL(document.referrer).origin === window.location.origin &&
                    window.history.length > 1
                ) {
                    window.history.back();
                    return;
                }
            } catch {
                // Bỏ qua lỗi phân tích URL không hợp lệ và chuyển sang đường dẫn dự phòng.
            }
            window.location.href = fallback;
        });
    });

    // === Hộp thoại xác nhận trước khi gửi biểu mẫu ===

    // Hiển thị cửa sổ xác nhận cho các biểu mẫu có thuộc tính data-confirm (ví dụ: thao tác xóa).
    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', e => {
            if (!window.confirm(form.dataset.confirm ?? 'Xác nhận thao tác?')) {
                e.preventDefault();
            }
        });
    });

    // === Tự động gửi biểu mẫu khi đổi tiêu chí sắp xếp ===

    // Tự động submit form lọc danh mục ngay khi người dùng thay đổi lựa chọn sắp xếp.
    document.querySelector('[data-catalog-sort]')?.addEventListener('change', event => {
        event.currentTarget.form?.requestSubmit();
    });
});
