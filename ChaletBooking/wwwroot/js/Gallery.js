// Initialize PhotoSwipe for each gallery
document.querySelectorAll('.chg-images').forEach(gallery => {
    const lightbox = new PhotoSwipeLightbox({
        gallery: '#' + gallery.id, // Unique ID for each gallery
        children: 'a',            // Target <a> tags inside the gallery
        pswpModule: PhotoSwipe    // PhotoSwipe module reference
    });
    lightbox.init();
});

// Toggle Show More/Less buttons
document.querySelectorAll('.chg-toggle-button').forEach(button => {
    button.addEventListener('click', () => {
        const galleryId = button.getAttribute('data-gallery');
        const gallery = document.getElementById(galleryId);
        const showMoreText = button.getAttribute('data-show-more');
        const showLessText = button.getAttribute('data-show-less');

        if (gallery.classList.contains('expanded')) {
            gallery.classList.remove('expanded');
            button.textContent = showMoreText;
            const section = gallery.closest('.chg-section');
            if (section) section.scrollIntoView({ behavior: 'smooth', block: 'start' });
        } else {
            gallery.classList.add('expanded');
            button.textContent = showLessText;
        }
    });
});

// Pause other videos when one plays
document.querySelectorAll('.chg-video').forEach(video => {
    video.addEventListener('play', () => {
        document.querySelectorAll('.chg-video').forEach(v => {
            if (v !== video) v.pause();
        });
    });
});