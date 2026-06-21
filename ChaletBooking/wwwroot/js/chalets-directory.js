(function () {
    var searchInput = document.getElementById('dir-search');
    var sortSelect = document.getElementById('dir-sort');
    var grid = document.getElementById('dir-grid');
    var noResults = document.getElementById('dir-no-results');
    var countEl = document.getElementById('dir-count');
    var clearBtn = document.getElementById('dir-clear-search');

    if (!grid) return;

    var cards = Array.from(grid.querySelectorAll('.dir-card'));
    var totalCount = cards.length;
    var debounceTimer;

    // Debounced search
    searchInput.addEventListener('input', function () {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(filterAndSort, 300);
    });

    sortSelect.addEventListener('change', filterAndSort);

    if (clearBtn) {
        clearBtn.addEventListener('click', function () {
            searchInput.value = '';
            filterAndSort();
            searchInput.focus();
        });
    }

    function filterAndSort() {
        var query = searchInput.value.toLowerCase().trim();

        // Filter
        var visible = [];
        cards.forEach(function (card) {
            var name = (card.dataset.name || '').toLowerCase();
            var nameAr = card.dataset.nameAr || '';
            var match = !query || name.indexOf(query) !== -1 || nameAr.indexOf(query) !== -1;
            card.style.display = match ? '' : 'none';
            if (match) visible.push(card);
        });

        // Sort
        var sortBy = sortSelect.value;
        visible.sort(function (a, b) {
            switch (sortBy) {
                case 'price-asc':
                    return parseFloat(a.dataset.price) - parseFloat(b.dataset.price);
                case 'price-desc':
                    return parseFloat(b.dataset.price) - parseFloat(a.dataset.price);
                case 'name-asc':
                    return (a.dataset.name || '').localeCompare(b.dataset.name || '');
                case 'capacity-desc':
                    return parseInt(b.dataset.capacity) - parseInt(a.dataset.capacity);
                case 'newest':
                    return parseInt(b.dataset.id) - parseInt(a.dataset.id);
                default:
                    return 0;
            }
        });

        // Re-append in sorted order
        visible.forEach(function (card) {
            grid.appendChild(card);
        });

        // Update count
        countEl.textContent = visible.length + ' / ' + totalCount;

        // Toggle no-results state
        if (visible.length === 0) {
            noResults.classList.add('visible');
        } else {
            noResults.classList.remove('visible');
        }
    }
})();
