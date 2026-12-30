// Điều khiển trang tra cứu công dụng cây dược liệu: hiệu ứng số liệu, thanh công cụ dính, hiệu ứng cuộn, bộ lọc trực tiếp và hộp thoại xem nhanh.
document.addEventListener('DOMContentLoaded', () => {
    // Kiểm tra tùy chọn giảm chuyển động của hệ điều hành để tôn trọng khả năng tiếp cận (accessibility).
    const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // === 1. Hiệu ứng đếm số liệu thống kê ở phần Hero ===

    // Tăng dần giá trị các chỉ số thống kê từ 0 tới đích với đường cong ease-out bậc ba.
    const animateCounters = () => {
        const counters = document.querySelectorAll('[data-count-target]');
        if (!counters.length || prefersReducedMotion) {
            return;
        }

        counters.forEach((el, index) => {
            const target = Number.parseInt(el.dataset.countTarget ?? '0', 10);
            if (!Number.isFinite(target) || target <= 0) {
                return;
            }

            // Tính thời lượng hoạt ảnh và độ trễ khởi động lần lượt cho từng bộ đếm.
            const duration = Math.min(950, 480 + target * 12);
            const startDelay = 160 + index * 70;
            const startTime = performance.now() + startDelay;

            el.textContent = '0';

            // Cập nhật số hiển thị theo từng khung hình (requestAnimationFrame).
            const tick = now => {
                if (now < startTime) {
                    requestAnimationFrame(tick);
                    return;
                }

                const progress = Math.min(1, (now - startTime) / duration);
                const eased = 1 - Math.pow(1 - progress, 3);
                el.textContent = String(Math.round(eased * target));

                if (progress < 1) {
                    requestAnimationFrame(tick);
                } else {
                    el.textContent = String(target);
                }
            };

            requestAnimationFrame(tick);
        });
    };
    animateCounters();

    // === 2. Hiệu ứng nổi cho thanh công cụ dính khi cuộn trang ===

    // Thêm lớp is-stuck khi thanh lọc chạm đỉnh vùng nhìn để đổ bóng tách nền.
    const controlPanel = document.querySelector('.uses-control-panel');
    if (controlPanel) {
        const onScroll = () => {
            const rect = controlPanel.getBoundingClientRect();
            controlPanel.classList.toggle('is-stuck', rect.top <= 84);
        };
        window.addEventListener('scroll', onScroll, { passive: true });
        onScroll();
    }

    // Truy xuất lưới hiển thị và danh sách thẻ công dụng; thoát sớm nếu không có thẻ nào.
    const grid = document.querySelector('[data-uses-grid]');
    const cards = [...document.querySelectorAll('[data-uses-card]')];
    if (!cards.length) {
        return;
    }

    // === 3. Hiệu ứng xuất hiện lần lượt theo cuộn trang (IntersectionObserver) ===

    // Ẩn chờ và cho từng thẻ hiện lên theo nhịp bậc thang khi đi vào khung nhìn.
    if (!prefersReducedMotion && 'IntersectionObserver' in window) {
        cards.forEach((card, index) => {
            card.classList.add('is-reveal-pending');
            card.style.setProperty('--reveal-delay', `${Math.min(index % 4, 3) * 75}ms`);
        });

        const revealObserver = new IntersectionObserver(
            entries => {
                let batchIndex = 0;
                entries.forEach(entry => {
                    if (!entry.isIntersecting) {
                        return;
                    }

                    const card = entry.target;
                    card.style.setProperty('--reveal-delay', `${batchIndex * 65}ms`);
                    card.classList.remove('is-reveal-pending');
                    card.classList.add('is-revealed');
                    revealObserver.unobserve(card);
                    batchIndex += 1;
                });
            },
            { threshold: 0.08, rootMargin: '0px 0px -30px 0px' }
        );

        cards.forEach(card => revealObserver.observe(card));
    }

    // === 4. Hiệu ứng ánh sáng theo con trỏ chuột trên từng thẻ ===

    // Cập nhật tọa độ cục bộ (--mx, --my) của con trỏ chuột để CSS vẽ vùng sáng bám theo.
    if (!prefersReducedMotion) {
        cards.forEach(card => {
            card.addEventListener('pointermove', event => {
                const rect = card.getBoundingClientRect();
                card.style.setProperty('--mx', `${event.clientX - rect.left}px`);
                card.style.setProperty('--my', `${event.clientY - rect.top}px`);
            });
        });
    }

    // === 5. Bộ lọc danh mục, tìm kiếm trực tiếp, lọc xác minh & sắp xếp ===

    // Truy xuất các phần tử điều khiển lọc, tìm kiếm, sắp xếp và thông báo kết quả.
    const filterButtons = [...document.querySelectorAll('[data-uses-filter]')];
    const verifiedToggle = document.querySelector('[data-uses-verified-toggle]');
    const searchInput = document.querySelector('[data-uses-search]');
    const clearButton = document.querySelector('[data-uses-clear]');
    const sortSelect = document.querySelector('[data-uses-sort]');
    const countEl = document.querySelector('[data-uses-count]');
    const noResultsEl = document.querySelector('[data-uses-no-results]');
    const resetAllBtn = document.querySelector('[data-uses-reset-all]');

    // Lưu trạng thái danh mục đang chọn và cờ chỉ hiển thị công dụng đã xác minh.
    let activeCategory = 'all';
    let onlyVerified = false;

    // Chuẩn hóa chuỗi tiếng Việt không dấu (kể cả chuyển đ/Đ thành d) phục vụ tìm kiếm gần đúng.
    const normalize = value =>
        (value ?? '')
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .replace(/Đ/g, 'd')
            .toLocaleLowerCase('vi');

    // Cập nhật số đếm kết quả và kích hoạt hiệu ứng nảy nhẹ khi giá trị thay đổi.
    const bumpCounter = newValue => {
        if (!countEl) {
            return;
        }

        const prev = countEl.textContent;
        countEl.textContent = String(newValue);
        if (prev !== String(newValue) && !prefersReducedMotion) {
            countEl.classList.remove('is-bumped');
            void countEl.offsetWidth;
            countEl.classList.add('is-bumped');
        }
    };

    // Áp dụng toàn bộ điều kiện lọc, sắp xếp lại lưới thẻ và cập nhật giao diện kết quả.
    const applyFilters = (animatePop = true) => {
        const rawTerm = searchInput?.value.trim() ?? '';
        const term = normalize(rawTerm);

        // Chỉ hiển thị nút xóa nhanh ô tìm kiếm khi có nội dung nhập.
        if (clearButton) {
            clearButton.hidden = rawTerm.length === 0;
        }

        // Lọc các thẻ thỏa mãn đồng thời danh mục, trạng thái xác minh và từ khóa tìm kiếm.
        const visibleCards = cards.filter(card => {
            const matchesCategory = activeCategory === 'all' || card.dataset.category === activeCategory;
            const matchesVerified = !onlyVerified || card.dataset.verified === 'true';
            const matchesSearch = !term || normalize(card.dataset.searchText).includes(term);
            const visible = matchesCategory && matchesVerified && matchesSearch;
            card.hidden = !visible;
            return visible;
        });

        // Sắp xếp các thẻ hiển thị theo tiêu chí người dùng đã chọn.
        const sortMode = sortSelect?.value ?? 'plant-az';
        visibleCards.sort((a, b) => {
            if (sortMode === 'plant-za') {
                return (b.dataset.plant ?? '').localeCompare(a.dataset.plant ?? '', 'vi');
            }
            if (sortMode === 'disease-az') {
                const cmp = (a.dataset.disease ?? '').localeCompare(b.dataset.disease ?? '', 'vi');
                return cmp !== 0 ? cmp : (a.dataset.plant ?? '').localeCompare(b.dataset.plant ?? '', 'vi');
            }
            if (sortMode === 'verified-first') {
                const av = a.dataset.verified === 'true' ? 0 : 1;
                const bv = b.dataset.verified === 'true' ? 0 : 1;
                if (av !== bv) {
                    return av - bv;
                }
                return (a.dataset.plant ?? '').localeCompare(b.dataset.plant ?? '', 'vi');
            }
            return (a.dataset.plant ?? '').localeCompare(b.dataset.plant ?? '', 'vi');
        });

        // Sắp xếp lại DOM trong lưới và kích hoạt hiệu ứng pop-in lần lượt cho các thẻ hiển thị.
        visibleCards.forEach((card, idx) => {
            grid?.append(card);
            card.classList.remove('is-reveal-pending');
            card.classList.add('is-revealed');

            if (animatePop && !prefersReducedMotion) {
                card.classList.remove('is-pop-in');
                card.style.setProperty('--pop-delay', `${Math.min(idx, 7) * 45}ms`);
                void card.offsetWidth;
                card.classList.add('is-pop-in');
            }
        });

        // Cập nhật bộ đếm số lượng và hiển thị thông báo rỗng nếu không có kết quả phù hợp.
        bumpCounter(visibleCards.length);
        if (noResultsEl) {
            noResultsEl.hidden = visibleCards.length > 0;
        }
    };

    // Gắn sự kiện chọn danh mục công dụng cho từng nút lọc.
    filterButtons.forEach(button => {
        button.addEventListener('click', () => {
            activeCategory = button.dataset.usesFilter ?? 'all';
            filterButtons.forEach(btn => {
                const isActive = btn === button;
                btn.classList.toggle('active', isActive);
                btn.setAttribute('aria-pressed', String(isActive));
            });
            applyFilters(true);
        });
    });

    // Bật/tắt chế độ chỉ hiển thị các công dụng đã xác minh.
    verifiedToggle?.addEventListener('click', () => {
        onlyVerified = !onlyVerified;
        verifiedToggle.classList.toggle('active', onlyVerified);
        verifiedToggle.setAttribute('aria-pressed', String(onlyVerified));
        applyFilters(true);
    });

    // Lọc trực tiếp mỗi khi người dùng gõ vào ô tìm kiếm.
    searchInput?.addEventListener('input', () => applyFilters(true));

    // Xóa nội dung ô tìm kiếm, đặt lại tiêu điểm (focus) và áp dụng lại bộ lọc.
    clearButton?.addEventListener('click', () => {
        if (!searchInput) {
            return;
        }
        searchInput.value = '';
        searchInput.focus();
        applyFilters(true);
    });

    // Lọc và sắp xếp lại ngay khi thay đổi tùy chọn sắp xếp.
    sortSelect?.addEventListener('change', () => applyFilters(true));

    // Khôi phục toàn bộ bộ lọc, từ khóa và sắp xếp về trạng thái mặc định ban đầu.
    resetAllBtn?.addEventListener('click', () => {
        activeCategory = 'all';
        onlyVerified = false;
        if (searchInput) {
            searchInput.value = '';
        }
        if (sortSelect) {
            sortSelect.value = 'plant-az';
        }

        filterButtons.forEach(btn => {
            const isAll = btn.dataset.usesFilter === 'all';
            btn.classList.toggle('active', isAll);
            btn.setAttribute('aria-pressed', String(isAll));
        });

        if (verifiedToggle) {
            verifiedToggle.classList.remove('active');
            verifiedToggle.setAttribute('aria-pressed', 'false');
        }

        applyFilters(true);
    });

    // === 6. Hộp thoại xem nhanh chi tiết công dụng (<dialog>) ===

    // Khởi tạo logic đổ dữ liệu vào hộp thoại xem nhanh nếu phần tử dialog tồn tại trên trang.
    const dialog = document.getElementById('uses-detail-dialog');
    if (dialog) {
        const modalImage = document.getElementById('uses-modal-image');
        const modalCategory = document.getElementById('uses-modal-category');
        const modalGroup = document.getElementById('uses-modal-group');
        const modalVerified = document.getElementById('uses-modal-verified');
        const modalTitle = document.getElementById('uses-modal-title');
        const modalScientific = document.getElementById('uses-modal-scientific');
        const modalDisease = document.getElementById('uses-modal-disease');
        const modalPart = document.getElementById('uses-modal-part');
        const modalSymptomWrap = document.getElementById('uses-modal-symptom-wrap');
        const modalSymptom = document.getElementById('uses-modal-symptom');
        const modalUse = document.getElementById('uses-modal-use');
        const modalCautionWrap = document.getElementById('uses-modal-caution-wrap');
        const modalCaution = document.getElementById('uses-modal-caution');
        const modalSourceWrap = document.getElementById('uses-modal-source-wrap');
        const modalSource = document.getElementById('uses-modal-source');
        const modalDiseaseLink = document.getElementById('uses-modal-disease-link');
        const modalPlantLink = document.getElementById('uses-modal-plant-link');
        const closeBtn = dialog.querySelector('[data-uses-modal-close]');

        // Đọc thuộc tính dataset từ thẻ được chọn, điền thông tin vào hộp thoại và mở modal.
        const openModalFromCard = card => {
            const d = card.dataset;

            // Ảnh minh họa và mô tả alt của cây dược liệu.
            if (modalImage) {
                modalImage.src = d.detailImage || '/images/plants/default.svg';
                modalImage.alt = `Hình ảnh ${d.detailPlant || 'dược liệu'}`;
            }

            // Nhãn danh mục, nhóm cây và huy hiệu xác minh.
            if (modalCategory) {
                modalCategory.textContent = d.categoryLabel || 'Công dụng';
            }
            if (modalGroup) {
                modalGroup.textContent = d.detailGroup || 'Dược liệu';
            }
            if (modalVerified) {
                modalVerified.hidden = d.detailVerified !== 'true';
            }

            // Tên cây, tên khoa học, tên bệnh và bộ phận dùng.
            if (modalTitle) {
                modalTitle.textContent = d.detailPlant || '';
            }
            if (modalScientific) {
                modalScientific.textContent = d.detailScientific || '';
                modalScientific.hidden = !d.detailScientific;
            }
            if (modalDisease) {
                modalDisease.textContent = d.detailDisease || '—';
            }
            if (modalPart) {
                modalPart.textContent = d.detailPart || 'Chưa cập nhật';
            }

            // Khối triệu chứng bệnh (ẩn nếu không có nội dung).
            if (modalSymptomWrap && modalSymptom) {
                const hasSymptom = Boolean(d.detailSymptom?.trim());
                modalSymptomWrap.hidden = !hasSymptom;
                modalSymptom.textContent = d.detailSymptom || '';
            }

            // Nội dung công dụng chi tiết.
            if (modalUse) {
                modalUse.textContent = d.detailUse || '';
            }

            // Khối lưu ý sử dụng (ẩn nếu không có nội dung).
            if (modalCautionWrap && modalCaution) {
                const hasCaution = Boolean(d.detailCaution?.trim());
                modalCautionWrap.hidden = !hasCaution;
                modalCaution.textContent = d.detailCaution || '';
            }

            // Khối nguồn tham khảo (ẩn nếu không có nội dung).
            if (modalSourceWrap && modalSource) {
                const hasSource = Boolean(d.detailSource?.trim());
                modalSourceWrap.hidden = !hasSource;
                modalSource.textContent = d.detailSource || '';
            }

            // Liên kết xem trang chi tiết bệnh và trang chi tiết cây dược liệu.
            if (modalDiseaseLink) {
                modalDiseaseLink.href = d.detailDiseaseUrl || '#';
            }
            if (modalPlantLink) {
                modalPlantLink.href = d.detailPlantUrl || '#';
            }

            // Mở hộp thoại ở chế độ modal chuẩn HTML5.
            dialog.showModal();
        };

        // Gắn sự kiện mở hộp thoại xem nhanh cho mọi nút quick-view trên các thẻ.
        document.querySelectorAll('[data-uses-quickview]').forEach(button => {
            button.addEventListener('click', () => {
                const card = button.closest('[data-uses-card]');
                if (card) {
                    openModalFromCard(card);
                }
            });
        });

        // Đóng hộp thoại khi nhấn nút đóng hoặc nhấn vào lớp nền (backdrop) bên ngoài nội dung dialog.
        closeBtn?.addEventListener('click', () => dialog.close());
        dialog.addEventListener('click', event => {
            if (event.target === dialog) {
                dialog.close();
            }
        });
    }
});
