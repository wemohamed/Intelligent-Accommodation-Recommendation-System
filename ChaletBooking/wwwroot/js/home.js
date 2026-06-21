document.addEventListener('DOMContentLoaded', function () {
    // ── Scroll Reveal ──────────────────────────────────────────────────────────
    const revealObserver = new IntersectionObserver((entries) => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                e.target.classList.add('visible');
                revealObserver.unobserve(e.target);
            }
        });
    }, { threshold: 0.12 });

    document.querySelectorAll('.reveal').forEach(el => revealObserver.observe(el));

    // ── Transparent Navbar: watch hero exit ────────────────────────────────────
    const header = document.querySelector('.luxury-header');
    const hero   = document.querySelector('.lux-hero');

    if (hero && header && header.classList.contains('nav-transparent')) {
        const heroObserver = new IntersectionObserver(([entry]) => {
            header.classList.toggle('scrolled', !entry.isIntersecting);
        }, { threshold: 0.05 });
        heroObserver.observe(hero);
    }

    // ── Smooth Scroll for anchor links ────────────────────────────────────────
    document.querySelectorAll('a[href^="#"]').forEach(a => {
        a.addEventListener('click', e => {
            const target = document.querySelector(a.getAttribute('href'));
            if (target) {
                e.preventDefault();
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        });
    });
});
