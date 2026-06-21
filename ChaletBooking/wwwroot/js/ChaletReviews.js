(function () {
    const section = document.getElementById('reviewsSection');
    if (!section) return;

    const chaletId = section.dataset.chaletId;
    const showSentiment = section.dataset.showSentiment === 'true';

    const L = {
        basedOn: section.dataset.labelsBasedOn,
        loadMore: section.dataset.labelsLoadMore,
        noReviews: section.dataset.labelsNoReviews,
        submitted: section.dataset.labelsSubmitted,
        error: section.dataset.labelsError,
        rateLimit: section.dataset.labelsRateLimit,
        positive: section.dataset.labelsPositive,
        neutral: section.dataset.labelsNeutral,
        negative: section.dataset.labelsNegative,
        adminReply: section.dataset.labelsAdminReply,
    };

    let currentPage = 1;
    let totalPages = 1;

    // --- Fetch summary ---
    fetch(`/Review/GetSummary?chaletId=${chaletId}`)
        .then(r => r.json())
        .then(data => renderSummary(data))
        .catch(() => {});

    // --- Fetch first page of reviews ---
    loadReviews(1);

    function loadReviews(page) {
        fetch(`/Review/GetReviews?chaletId=${chaletId}&page=${page}`)
            .then(r => r.json())
            .then(data => {
                currentPage = data.page;
                totalPages = data.totalPages;
                renderReviews(data.data, page === 1);
                const wrap = document.getElementById('loadMoreWrap');
                if (wrap) wrap.style.display = currentPage < totalPages ? '' : 'none';
            })
            .catch(() => {});
    }

    document.getElementById('loadMoreBtn')?.addEventListener('click', function () {
        if (currentPage < totalPages) loadReviews(currentPage + 1);
    });

    // --- Render summary ---
    function renderSummary(data) {
        const card = document.getElementById('reviewSummaryCard');
        if (!card || !data || data.totalReviews === 0) return;

        const stars = renderStars(Math.round(data.averageRating));
        let sentimentHtml = '';
        if (showSentiment && data.sentimentSummary) {
            sentimentHtml = `
                <div class="gr-sentiment" dir="ltr">
                    <i class="bi bi-robot"></i>
                    <span>${escapeHtml(data.sentimentSummary)}</span>
                </div>`;
        }

        card.className = 'gr-summary';
        card.innerHTML = `
            <div class="gr-avg-number">${data.averageRating.toFixed(1)}</div>
            <div>
                <div class="gr-stars">${stars}</div>
                <div class="gr-count">${escapeHtml(L.basedOn)} ${data.totalReviews}</div>
            </div>
            ${sentimentHtml}`;
        card.style.display = '';
    }

    // --- Render review list ---
    function renderReviews(reviews, replace) {
        const list = document.getElementById('reviewsList');
        if (!list) return;

        if (replace) list.innerHTML = '';

        if (replace && reviews.length === 0) {
            list.innerHTML = `<p class="text-muted small mt-2">${escapeHtml(L.noReviews)}</p>`;
            return;
        }

        reviews.forEach(r => {
            const stars = renderStarsSmall(r.rating);
            const badge = (showSentiment && r.sentimentLabel)
                ? `<span class="gr-badge gr-badge-${r.sentimentLabel.toLowerCase()}">${escapeHtml(getSentimentLabel(r.sentimentLabel))}</span>`
                : '';
            const replyHtml = r.adminReply ? `
                <div class="gr-reply">
                    <div class="gr-reply-label"><i class="bi bi-building"></i>${escapeHtml(L.adminReply)}</div>
                    <div class="gr-reply-text">${escapeHtml(r.adminReply)}</div>
                </div>` : '';

            const card = document.createElement('div');
            card.className = 'gr-card';
            card.innerHTML = `
                <div class="gr-card-top">
                    <div>
                        <div class="gr-guest-name">${escapeHtml(r.guestName)}</div>
                        <div class="gr-stars-sm">${stars}</div>
                    </div>
                    <div class="d-flex align-items-center gap-2 flex-wrap justify-content-end">
                        ${badge}
                        <span class="gr-meta">${escapeHtml(r.createdAt)}</span>
                    </div>
                </div>
                <div class="gr-body">${escapeHtml(r.reviewText)}</div>
                ${replyHtml}`;
            list.appendChild(card);
        });
    }

    function getSentimentLabel(label) {
        if (label === 'Positive') return L.positive;
        if (label === 'Negative') return L.negative;
        return L.neutral;
    }

    // --- Star rating picker ---
    const starPicker = document.getElementById('starPicker');
    const selectedRatingInput = document.getElementById('selectedRating');

    if (starPicker) {
        const stars = starPicker.querySelectorAll('.gr-star-pick');
        stars.forEach(star => {
            star.addEventListener('mouseenter', function () {
                highlightPickerStars(parseInt(this.dataset.value));
            });
            star.addEventListener('mouseleave', function () {
                highlightPickerStars(parseInt(selectedRatingInput.value));
            });
            star.addEventListener('click', function () {
                const val = parseInt(this.dataset.value);
                selectedRatingInput.value = val;
                highlightPickerStars(val);
            });
        });

        function highlightPickerStars(val) {
            stars.forEach((s, idx) => {
                s.className = idx < val
                    ? 'bi bi-star-fill gr-star-pick filled'
                    : 'bi bi-star gr-star-pick';
            });
        }
    }

    // --- Submit review ---
    const submitBtn = document.getElementById('submitReviewBtn');
    if (submitBtn) {
        submitBtn.addEventListener('click', function () {
            const rating = parseInt(selectedRatingInput?.value || '0');
            const text = document.getElementById('reviewTextInput')?.value?.trim() || '';
            const guestName = document.getElementById('guestNameInput')?.value?.trim() || '';
            const msgEl = document.getElementById('reviewFormMsg');

            if (!guestName || rating < 1 || rating > 5 || text.length < 10) {
                let vErr = '';
                if (!guestName) vErr = 'Please enter your name.';
                else if (rating < 1 || rating > 5) vErr = 'Please select a rating (1-5 stars).';
                else if (text.length < 10) vErr = 'Review must be at least 10 characters.';
                if (msgEl) msgEl.innerHTML = `<span class="text-danger">${escapeHtml(vErr)}</span>`;
                return;
            }

            submitBtn.disabled = true;
            fetch('/Review/Submit', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: `ChaletId=${encodeURIComponent(chaletId)}&GuestName=${encodeURIComponent(guestName)}&Rating=${encodeURIComponent(rating)}&ReviewText=${encodeURIComponent(text)}`
            })
            .then(r => {
                if (r.status === 429) return { success: false, message: L.rateLimit };
                if (!r.ok) return r.text().then(t => ({ success: false, message: `HTTP ${r.status}: ${t.substring(0, 200)}` }));
                return r.json();
            })
            .then(data => {
                if (msgEl) {
                    msgEl.innerHTML = data.success
                        ? `<span class="text-success">${escapeHtml(data.message || L.submitted)}</span>`
                        : `<span class="text-danger">${escapeHtml(data.message || L.error)}</span>`;
                }
                if (data.success) {
                    document.getElementById('guestNameInput').value = '';
                    document.getElementById('reviewTextInput').value = '';
                    selectedRatingInput.value = '0';
                    starPicker?.querySelectorAll('.gr-star-pick').forEach(s => {
                        s.className = 'bi bi-star gr-star-pick';
                    });
                }
            })
            .catch(err => {
                if (msgEl) msgEl.innerHTML = `<span class="text-danger">Fetch error: ${escapeHtml(err.message || String(err))}</span>`;
            })
            .finally(() => { submitBtn.disabled = false; });
        });
    }

    // Summary stars (gr-stars class)
    function renderStars(count) {
        let html = '';
        for (let i = 1; i <= 5; i++) {
            html += i <= count ? '<i class="bi bi-star-fill"></i>' : '<i class="bi bi-star"></i>';
        }
        return html;
    }

    // Review card stars (gr-stars-sm class)
    function renderStarsSmall(count) {
        let html = '';
        for (let i = 1; i <= 5; i++) {
            html += i <= count ? '<i class="bi bi-star-fill"></i>' : '<i class="bi bi-star"></i>';
        }
        return html;
    }

    function escapeHtml(str) {
        if (!str) return '';
        return String(str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }
})();
