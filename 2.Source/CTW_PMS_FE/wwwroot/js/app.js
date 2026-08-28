// Đóng mobile sidebar khi click vào menu item
document.addEventListener('click', function (e) {
    var navLink = e.target.closest('#navbar-nav .nav-link');
    if (!navLink) return;

    // Chỉ đóng trên mobile (sidebar dạng overlay)
    if (!document.body.classList.contains('vertical-sidebar-enable')) return;

    // Không đóng nếu là nút toggle submenu (không có href thực)
    var href = navLink.getAttribute('href');
    if (!href || href === 'javascript:void(0)' || href === '#') return;

    document.body.classList.remove('vertical-sidebar-enable');
});

window.setDotNetHelper = function (dotNetHelper) {
    window.dotNetHelper = dotNetHelper;
    console.log('dotNetHelper set successfully');
};

window.downloadFileFromStream = (fileName, base64Data) => {
    const link = document.createElement('a');
    link.href = 'data:application/vnd.openxmlformats-officedocument.wordprocessingml.document;base64,' + base64Data;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

window.downloadFileExcelFromStream = (fileName, base64String) => {
    const linkSource = `data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,${base64String}`;
    const downloadLink = document.createElement("a");
    downloadLink.href = linkSource;
    downloadLink.download = fileName;
    downloadLink.click();
};

window.focusFirstInvalidField = () => {
    // 1) Tìm tất cả control có class .is-invalid (cả input và .invalid-feedback)
    const invalidInputs = document.querySelectorAll('.is-invalid');
    const invalidMessages = document.querySelectorAll('.invalid-feedback');
    const allInvalidTargets = invalidInputs.length > 0 ? invalidInputs : invalidMessages;
    if (!allInvalidTargets || allInvalidTargets.length === 0) return;

    // 2) Với mỗi invalid target, tìm section-card cha và mở rộng nếu đang collapse
    const sectionsToExpand = new Set();
    allInvalidTargets.forEach(el => {
        const section = el.closest('.section-card');
        console.log('Found invalid target in section:', section);
        if (!section || sectionsToExpand.has(section)) return;

        // Kiểm tra section có đang collapse không (body có display: none)
        const body = section.querySelector(':scope > .section-body');
        console.log('Found invalid target in section:', body);
        if (body && body.style.display === 'none') {
            sectionsToExpand.add(section);
        }
    });

    // 3) Click toggle button cho mỗi section đang collapse
    sectionsToExpand.forEach(section => {
        const toggleBtn = section.querySelector(':scope > .section-header button');
        if (toggleBtn) {
            toggleBtn.click();
        }
    });

    // 4) Sau khi Blazor render, focus field invalid đầu tiên
    // Dùng nhiều setTimeout lồng nhau để chờ Blazor xử lý xong
    const tryFocus = (attempt) => {
        if (attempt <= 0) return;

        const visibleInvalid = Array.from(document.querySelectorAll('.is-invalid'))
            .find(el => {
                const rect = el.getBoundingClientRect();
                const style = window.getComputedStyle(el);
                return rect.width > 0 && rect.height > 0 && style.display !== 'none' && style.visibility !== 'hidden';
            });

        if (visibleInvalid) {
            visibleInvalid.scrollIntoView({ behavior: 'smooth', block: 'center' });
            try { visibleInvalid.focus({ preventScroll: true }); }
            catch (e) { visibleInvalid.focus(); }
        } else {
            // Chờ thêm 100ms rồi thử lại
            setTimeout(() => tryFocus(attempt - 1), 100);
        }
    };

    setTimeout(() => tryFocus(10), 50);
};

window.getCurrentPosition = function () {
    return new Promise(function (resolve, reject) {
        if (!navigator.geolocation) {
            reject('Geolocation is not supported by your browser');
        } else {
            const options = {
                enableHighAccuracy: true, // Use GPS if possible
                timeout: 10000,
                maximumAge: 0            // Ignore cached positions
            };

            navigator.geolocation.getCurrentPosition(
                function (position) {
                    resolve({
                        latitude: position.coords.latitude,
                        longitude: position.coords.longitude
                    });
                },
                function (error) {
                    reject(error.message);
                },
                options
            );
        }
    });
};