(() => {
    'use strict';
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    document.addEventListener('click', event => {
        if (reducedMotion.matches || !(event.target instanceof Element)) return;
        const control = event.target.closest('a[href], button, [role="button"]');
        if (!control || control.matches(':disabled, [aria-disabled="true"]')) return;
        if (typeof Element.prototype.animate !== 'function') return;
        const bounds = control.getBoundingClientRect();
        const x = event.detail === 0 ? bounds.left + bounds.width / 2 : event.clientX;
        const y = event.detail === 0 ? bounds.top + bounds.height / 2 : event.clientY;
        const ripple = document.createElement('span');
        ripple.className = 'interaction-ripple';
        ripple.setAttribute('aria-hidden', 'true');
        ripple.style.left = `${x - 16}px`;
        ripple.style.top = `${y - 16}px`;
        document.body.append(ripple);
        const animation = ripple.animate([
            { transform: 'scale(.4)', opacity: .8 },
            { transform: 'scale(2.2)', opacity: 0 }
        ], { duration: 380, easing: 'ease-out' });
        animation.finished.then(() => ripple.remove(), () => ripple.remove());
    }, { passive: true });
})();
