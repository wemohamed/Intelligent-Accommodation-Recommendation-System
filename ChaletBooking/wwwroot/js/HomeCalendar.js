document.addEventListener('DOMContentLoaded', function () {
    // Helper function to format a date as yyyy-mm-dd
    function formatDateYYYYMMDD(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    // Helper to determine if an event is in the past (date-only comparison)
    const isPastEvent = (eventStart) => {
        const now = new Date();
        now.setHours(0, 0, 0, 0);
        const eventDate = new Date(eventStart);
        eventDate.setHours(0, 0, 0, 0);
        return eventDate < now;
    };

    const calendarEl = document.getElementById('calendar');

    // Get localized variables from the global window.calendarConfig object
    const config = window.calendarConfig || {
        filterEnabled: false,
        locale: 'en',
        direction: 'ltr',
        translations: {
            available: 'Available',
            booked: 'Booked',
            pending: 'Pending',
            today: 'Today',
            calendar: 'Calendar',
            list: 'List',
            date: 'Date',
            status: 'Status',
            viewDetails: 'View Details',
            bookNow: 'Book Now',
            chaletDetails: 'Chalet Details',
            errorLoadingCalendar: 'Error Loading Calendar',
            failedToLoadData: 'Failed to load availability data. Please try again later.',
            pastDate: 'Past Date',
            dateUnavailable: 'This date has already passed and is unavailable for booking.'
        }
    };

    // Status configuration for event labels and colors
    const statusConfig = {
        available: {
            color: '#10B981',
            textColor: '#FFFFFF',
            label: config.translations.available
        },
        booked: {
            color: '#EF4444',
            textColor: '#FFFFFF',
            label: config.translations.booked
        },
        pending: {
            color: '#F59E0B',
            textColor: '#FFFFFF',
            label: config.translations.pending
        }
    };

    // ── Chalet filter state ──────────────────────────────────────
    const filterEnabled = config.filterEnabled || false;
    let selectedChaletId = null;
    const eventsCache = {};

    function filterEvents(events) {
        if (!selectedChaletId) return events;
        return events.filter(function (e) {
            var props = e.extendedProps || e;
            return props.chaletId == selectedChaletId;
        });
    }

    // Build event source based on filter mode
    const eventSourceConfig = filterEnabled
        ? {
            events: function (fetchInfo, successCallback, failureCallback) {
                const key = fetchInfo.startStr;
                if (eventsCache[key]) {
                    successCallback(filterEvents(eventsCache[key]));
                    return;
                }
                fetch('/Booking/GetAllChaletsCalendar?start=' +
                    encodeURIComponent(fetchInfo.startStr) + '&end=' +
                    encodeURIComponent(fetchInfo.endStr))
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        eventsCache[key] = data;
                        successCallback(filterEvents(data));
                    })
                    .catch(function (err) {
                        console.error('Failed to fetch events:', err);
                        failureCallback(err);
                        Swal.fire({
                            icon: 'error',
                            title: config.translations.errorLoadingCalendar,
                            text: config.translations.failedToLoadData,
                            confirmButtonColor: '#3085d6'
                        });
                    });
            }
        }
        : {
            url: '/Booking/GetAllChaletsCalendar',
            method: 'GET',
            failure: function (error) {
                console.error('Failed to fetch events:', error);
                Swal.fire({
                    icon: 'error',
                    title: config.translations.errorLoadingCalendar,
                    text: config.translations.failedToLoadData,
                    confirmButtonColor: '#3085d6'
                });
            }
        };

    // Initialize FullCalendar with a fixed time zone for Oman and localization
    const calendar = new FullCalendar.Calendar(calendarEl, {
        timeZone: 'Asia/Muscat',
        initialView: 'dayGridMonth',
        displayEventTime: false,
        themeSystem: 'standard',
        height: 'auto',
        handleWindowResize: true,
        locale: config.locale, // Set locale based on current culture
        headerToolbar: {
            left: 'prev,next',
            center: 'title',
            right: 'today'
        },
        views: {
            dayGridMonth: {
                titleFormat: { year: 'numeric', month: 'long' },
                dayMaxEventRows: 4,
                fixedWeekCount: false,
                dayHeaderFormat: {
                    weekday: window.innerWidth < 768 ? 'narrow' : 'short'
                }
            }
        },
        windowResize: function (view) {
            const isNarrow = window.innerWidth < 768;
            calendar.setOption('dayHeaderFormat', {
                weekday: isNarrow ? 'narrow' : 'short'
            });
        },
        buttonText: {
            today: config.translations.today,
            month: config.translations.calendar
        },
        validRange: function (nowDate) {
            // No longer limiting the calendar to only show current and future dates
            // This allows past dates to be visible but styled differently
            return { start: '2024-01-01' };
        },
        eventSources: [eventSourceConfig],
        eventDidMount: function (info) {
            const eventStart = info.event.start;
            const isPast = isPastEvent(eventStart);

            // Base styling for all events
            info.el.style.borderRadius = '4px';
            info.el.style.border = 'none';
            info.el.style.boxShadow = '0 2px 4px rgba(0,0,0,0.1)';

            // Additional styling for past events
            if (isPast) {
                info.el.style.opacity = '0.7';
                info.el.style.filter = 'grayscale(30%)';
                info.el.style.cursor = 'not-allowed';

                // Add a data attribute for potential JavaScript targeting
                info.el.setAttribute('data-past-event', 'true');
            }
        },
        eventClick: function (info) {
            info.jsEvent.preventDefault();
            const eventObj = info.event;
            const eventStart = eventObj.start;
            const eventEnd = eventObj.end;
            const isPast = isPastEvent(eventStart);
            const status = eventObj.extendedProps.status;

            // For past events, do nothing
            if (isPast) {
                return;
            }

            // Handling for current/future events
            // Use our custom formatter so the dates are in yyyy-mm-dd format
            const checkInStr = formatDateYYYYMMDD(eventStart);
            const checkOutStr = eventEnd ? formatDateYYYYMMDD(eventEnd) : "";

            Swal.fire({
                title: eventObj.extendedProps.chaletName || config.translations.chaletDetails,
                html: `
                    <div class="event-modal-content">
                        <p><strong>${config.translations.date}:</strong> ${formatDateYYYYMMDD(eventStart)}${eventEnd ? ' - ' + formatDateYYYYMMDD(eventEnd) : ''}</p>
                        <p><strong>${config.translations.status}:</strong> ${statusConfig[status] ? statusConfig[status].label : eventObj.title}</p>
                    </div>
                    <div class="event-actions">
                        <a href="/Home/Details?chaletId=${eventObj.extendedProps.chaletId}" class="btn btn-details">${config.translations.viewDetails}</a>
                        ${status === 'available'
                        ? `<a href="/Booking/CreateBooking?chaletId=${eventObj.extendedProps.chaletId}&checkIn=${checkInStr}${(eventEnd ? '&checkOut=' + checkOutStr : '')}" class="btn btn-book-now">${config.translations.bookNow}</a>`
                        : ''}
                    </div>
                `,
                showCloseButton: true,
                showConfirmButton: false,
                width: '600px'
            });
        },
        dayCellDidMount: function (info) {
            // Add custom styling to past date cells
            const date = info.date;
            const isPast = isPastEvent(date);

            if (isPast) {
                // Add a custom class to past date cells for CSS targeting
                info.el.classList.add('fc-day-past-custom');
            }
        },
        firstDay: 0,
        businessHours: {
            daysOfWeek: [0, 1, 2, 3, 4, 5, 6],
            startTime: '08:00',
            endTime: '20:00'
        },
        nowIndicator: true,
        navLinks: true,
        dayMaxEvents: true,
        weekNumbers: false,
        selectable: false,
        direction: config.direction // Set direction based on locale
    });

    calendar.render();

    // Mark calendar element for CSS targeting when filter mode is active
    if (filterEnabled) {
        calendarEl.classList.add('cal-filter-mode');
    }

    // ── Chip interaction (only when filter is enabled) ────────────
    if (filterEnabled) {
        const chips = document.querySelectorAll('.cal-chip');

        // Auto-select first chip
        if (chips.length > 0) {
            selectedChaletId = parseInt(chips[0].dataset.chaletId);
            chips[0].classList.add('cal-chip--active');
            calendar.refetchEvents();
        }

        chips.forEach(function (chip) {
            chip.addEventListener('click', function () {
                selectedChaletId = parseInt(chip.dataset.chaletId);
                chips.forEach(function (c) { c.classList.remove('cal-chip--active'); });
                chip.classList.add('cal-chip--active');
                calendar.refetchEvents();
            });
        });
    }
});
