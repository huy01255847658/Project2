// EventHub UI interactions
(function () {
    // Navbar & Admin topbar scroll elevation
    var header = document.querySelector('.eh-header');
    var topbar = document.querySelector('.adm-topbar');
    function updateScroll() {
        var scrolled = window.scrollY > 8;
        if (header) header.classList.toggle('is-scrolled', scrolled);
        if (topbar) topbar.classList.toggle('is-scrolled', scrolled);
    }
    if (header || topbar) {
        updateScroll();
        window.addEventListener('scroll', updateScroll, { passive: true });
    }

    // Copy helper for [data-copy] buttons (event link, ticket code, etc.)
    document.addEventListener('click', function (e) {
        var btn = e.target.closest('[data-copy]');
        if (!btn) return;
        var text = btn.getAttribute('data-copy');
        if (!text || !navigator.clipboard) return;
        navigator.clipboard.writeText(text).then(function () {
            var label = btn.querySelector('[data-copy-label]');
            var icon = !label ? btn.querySelector('i') : null;
            var prev = label ? label.textContent : '';
            var prevIconClass = icon ? icon.className : '';
            btn.classList.add('is-copied');
            if (label) {
                label.textContent = 'Đã sao chép';
            } else if (icon) {
                icon.className = 'bi bi-check2';
            }
            setTimeout(function () {
                btn.classList.remove('is-copied');
                if (label) {
                    label.textContent = prev;
                } else if (icon) {
                    icon.className = prevIconClass;
                }
            }, 1800);
        }).catch(function () { });
    });

    // Auto-hide transient success notices after 5.5s
    document.querySelectorAll('.dg-notice[data-autohide]').forEach(function (el) {
        setTimeout(function () {
            el.style.transition = 'opacity .35s ease, transform .35s ease';
            el.style.opacity = '0';
            el.style.transform = 'translateY(-4px)';
            setTimeout(function () { el.style.display = 'none'; }, 380);
        }, 5500);
    });
})();
