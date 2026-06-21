// MODIFY BOOKING EXT FILE - Updated with Meal Selection System

// Global price adjustments variable - INITIALIZE TO PREVENT UNDEFINED ERRORS
let currentPriceAdjustments = [];

// Auto-update the checkout date to 1 day after the check-in date
function autoUpdateCheckOutDate() {
    const checkInDateInput = document.getElementById('Booking_CheckInDate');
    const checkInDate = flatpickr.parseDate(checkInDateInput.value, "Y-m-d");
    if (checkInDate) {
        const newCheckOutDate = new Date(checkInDate);
        newCheckOutDate.setDate(newCheckOutDate.getDate() + 1);

        // Temporarily store current disabled dates
        const currentDisabled = checkOutPicker.config.disable;

        // Remove disabled dates so flatpickr can set the new date
        checkOutPicker.set('disable', []);

        // Force set the checkout date (this will update the input's value)
        checkOutPicker.setDate(newCheckOutDate, true);

        // Restore the original disabled dates
        checkOutPicker.set('disable', currentDisabled);

        updateTotalPrice();
    }
}

// Update chalet pricing
function updateChaletPricing(selectElement) {
    var chaletId = selectElement.value;
    const childrenInput = document.getElementById('Booking_NumberOfChildren');

    if (!chaletId) {
        if (childrenInput) {
            childrenInput.disabled = true;
            childrenInput.value = 0; // Reset to 0
        }
        currentPriceAdjustments = []; // Clear old adjustments
        return;
    }

    $.ajax({
        url: '/Booking/GetChaletPricing',
        data: { chaletId: chaletId },
        success: function (data) {
            document.getElementById('chaletWeekdayPrice').value = data.weekdayPrice;
            document.getElementById('chaletWeekendPrice').value = data.weekendPrice;
            document.getElementById('securityDepositAmount').value = data.securityDepositAmount;
            document.getElementById('booking_numberOfGuests').max = data.numberOfGuests;

            // Handle children input based on AllowsChildren
            if (childrenInput) {
                if (data.allowsChildren === false) {
                    childrenInput.disabled = true; // Disable the input
                    childrenInput.value = 0; // Reset to 0
                } else {
                    childrenInput.disabled = false; // Enable the input
                }
            }

            // Store adjustments for pricing
            currentPriceAdjustments = Array.isArray(data.priceAdjustments)
                ? data.priceAdjustments.map(adj => ({
                    start: new Date(adj.startDate),
                    end: new Date(adj.endDate),
                    amount: parseFloat(adj.adjustmentAmount)
                }))
                : [];

            updateTotalPrice();
        },
        error: function (err) {
            console.error("Error fetching chalet pricing", err);
            currentPriceAdjustments = []; // Clear adjustments on error
            if (childrenInput) {
                childrenInput.disabled = false;
            }
        }
    });
}

function updateTotalPrice() {
    const isOverriding = document.getElementById('OverridePricing')?.checked || false;
    const includeDeposit = document.getElementById('IncludeSecurityDeposit')?.checked !== false;

    const newMealTotal = getSelectedMealsTotal();

    const weekdayPrice = parseFloat(document.getElementById("chaletWeekdayPrice")?.value) || 0;
    const weekendPrice = parseFloat(document.getElementById("chaletWeekendPrice")?.value) || 0;
    const securityDepositAmount = parseFloat(document.getElementById("securityDepositAmount")?.value) || 0;

    let chaletPrice = 0;
    const checkInValue = document.getElementById("Booking_CheckInDate").value;
    const checkOutValue = document.getElementById("Booking_CheckOutDate").value;

    if (checkInValue && checkOutValue) {
        let checkInDate = new Date(checkInValue);
        let checkOutDate = new Date(checkOutValue);

        if (checkOutDate > checkInDate) {
            for (let d = new Date(checkInDate); d < checkOutDate; d.setDate(d.getDate() + 1)) {
                const currentDay = d.getDay();
                const isWeekend = currentDay === 4 || currentDay === 5;
                const basePrice = isWeekend ? weekendPrice : weekdayPrice;

                const dailyAdjustment = currentPriceAdjustments
                    .filter(adj => d >= adj.start && d <= adj.end)
                    .reduce((sum, adj) => sum + adj.amount, 0);

                chaletPrice += basePrice + dailyAdjustment;
            }
        }
    }

    document.getElementById('chaletPrice').textContent = `OMR ${chaletPrice.toFixed(3)}`;

    const discount = parseFloat(document.getElementById("Discount")?.value) || 0;
    const discountAmount = (chaletPrice * discount) / 100;
    const chaletAfterDiscount = chaletPrice - discountAmount;

    document.getElementById('discount').textContent = `(%) ${discountAmount.toFixed(3)}`;
    document.getElementById('chaletAfterDiscount').textContent = `OMR ${chaletAfterDiscount.toFixed(3)}`;

    const subtotal = chaletAfterDiscount + newMealTotal;
    document.getElementById('subtotalPrice').textContent = `OMR ${subtotal.toFixed(3)}`;
    document.getElementById('mealsTotal').textContent = `OMR ${newMealTotal.toFixed(3)}`;

    let finalTotal = 0;

    if (isOverriding) {
        const overridePrice = parseFloat(document.getElementById('OverriddenTotalPrice')?.value) || 0;
        document.getElementById('overrideAmount').textContent = `OMR ${overridePrice.toFixed(3)}`;
        document.getElementById('calculatedPricesSection').style.display = 'none';
        document.getElementById('overridePriceDisplay').style.display = 'block';
        finalTotal = overridePrice;
    } else {
        document.getElementById('calculatedPricesSection').style.display = 'block';
        document.getElementById('overridePriceDisplay').style.display = 'none';
        finalTotal = subtotal;
    }

    const depositToAdd = includeDeposit ? securityDepositAmount : 0;
    document.getElementById('securityDepositAmount').textContent = `OMR ${depositToAdd.toFixed(3)}`;

    const depositBadge = document.getElementById('depositWaivedBadge');
    if (depositBadge) {
        depositBadge.style.display = includeDeposit ? 'none' : 'inline';
    }

    finalTotal += depositToAdd;
    document.getElementById('totalPrice').textContent = `OMR ${finalTotal.toFixed(3)}`;

    const totalElement = document.getElementById('totalPrice');
    if (isOverriding) {
        totalElement.classList.add('text-primary');
        totalElement.classList.remove('text-success', 'text-warning');
    } else if (!includeDeposit) {
        totalElement.classList.add('text-warning');
        totalElement.classList.remove('text-success', 'text-primary');
    } else {
        totalElement.classList.add('text-success');
        totalElement.classList.remove('text-primary', 'text-warning');
    }
}
function togglePriceOverride() {
    const isOverriding = document.getElementById('OverridePricing').checked;
    const overrideSection = document.getElementById('overridePriceSection');
    const discountInput = document.getElementById('Discount');

    if (isOverriding) {
        overrideSection.style.display = 'block';
        discountInput.disabled = true;

        // Only focus if the field is empty and page is fully loaded
        const overridePriceInput = document.getElementById('OverriddenTotalPrice');
        if (overridePriceInput && !overridePriceInput.value && document.body.classList.contains('page-loaded')) {
            setTimeout(() => overridePriceInput.focus(), 100);
        }
    } else {
        overrideSection.style.display = 'none';
        discountInput.disabled = false;

        // Only clear if user is manually unchecking AND page is fully loaded
        const overridePriceInput = document.getElementById('OverriddenTotalPrice');
        if (overridePriceInput && document.body.classList.contains('page-loaded')) {
            overridePriceInput.value = '';
        }
    }
    updateTotalPrice();
}

let checkInPicker;
let checkOutPicker;

function initializeDatePickers() {
    const commonConfig = {
        enableTime: false,
        dateFormat: "Y-m-d",
        disableMobile: true,
        onChange: function (selectedDates, dateStr) {
            $(this.element).trigger('change');
            updateTotalPrice();
        }
    };

    const checkInInputValue = document.getElementById("Booking_CheckInDate").value;
    checkInPicker = flatpickr("#Booking_CheckInDate", {
        ...commonConfig,
        defaultDate: checkInInputValue,
        onChange: function (selectedDates, dateStr) {
            if (selectedDates[0]) {
                const minCheckOut = new Date(selectedDates[0]);
                minCheckOut.setDate(minCheckOut.getDate() + 1);
                checkOutPicker.set('minDate', minCheckOut);
            }
            $(this.element).trigger('change');
            updateTotalPrice();
        }
    });

    const today = new Date();
    const tomorrow = new Date(today.getFullYear(), today.getMonth(), today.getDate() + 1);
    const checkOutInputValue = document.getElementById("Booking_CheckOutDate").value;
    checkOutPicker = flatpickr("#Booking_CheckOutDate", {
        ...commonConfig,
        minDate: tomorrow,
        defaultDate: checkOutInputValue || tomorrow
    });
}

// Update unavailable dates for full-day pickers
function updateUnavailableDates(chaletId) {
    if (!chaletId) return;

    const currentBookingId = $('#Booking_Id').val();

    $.ajax({
        url: '/Booking/GetUnavailableDates',
        data: {
            chaletId: chaletId,
            currentBookingId: currentBookingId
        },
        success: function (data) {
            const unavailableDates = data.map(range => ({
                from: new Date(range.start),
                to: new Date(range.end)
            }));

            checkInPicker.set('disable', unavailableDates);
            checkOutPicker.set('disable', unavailableDates);
        },
        error: function (err) {
            console.error("Error fetching unavailable dates:", err);
        }
    });
}

// Update unavailable dates for the evening slot picker
function updateUnavailableEveningDates(chaletId) {
    if (!chaletId || !window._eveningFp) return;

    const currentBookingId = $('#Booking_Id').val();

    $.ajax({
        url: '/Booking/GetUnavailableEveningDates',
        data: {
            chaletId: chaletId,
            currentBookingId: currentBookingId
        },
        success: function (data) {
            // data is an array of "yyyy-MM-dd" strings
            window._eveningFp.set('disable', data);
        },
        error: function (err) {
            console.error("Error fetching unavailable evening dates:", err);
        }
    });
}

// Guest Info Validations
document.addEventListener("DOMContentLoaded", function () {
    // Initialize date pickers FIRST
    initializeDatePickers();

    // Initialize price adjustments to prevent undefined errors
    currentPriceAdjustments = [];

    // IMPORTANT: Mark page as loaded BEFORE any toggle operations
    document.body.classList.add('page-loaded');

    const chaletSelect = document.getElementById('Booking_ChaletId');
    if (chaletSelect) {
        new TomSelect(chaletSelect, { allowEmptyOption: true, create: false });
        chaletSelect.addEventListener('change', function () {
            updateChaletPricing(this);
            updateUnavailableDates(this.value);
            updateUnavailableEveningDates(this.value);
        });
        if (chaletSelect.value) {
            updateChaletPricing(chaletSelect);
            updateUnavailableDates(chaletSelect.value);
            // NOTE: updateUnavailableEveningDates is NOT called here — window._eveningFp
            // is created by the inline script's DOMContentLoaded (runs after this one).
            // It is called instead from updateBookingModes() success callback.
        }
    }

    // Add event listener for Discount field to update total price
    const discountInput = document.getElementById("Discount");
    if (discountInput) {
        discountInput.addEventListener("input", function () {
            updateTotalPrice();
        });
    }

    // Admin pricing controls
    const includeDepositCheckbox = document.getElementById('IncludeSecurityDeposit');
    if (includeDepositCheckbox) {
        includeDepositCheckbox.addEventListener('change', updateTotalPrice);
    }

    const overridePricingCheckbox = document.getElementById('OverridePricing');
    if (overridePricingCheckbox) {
        // Initialize the override section visibility based on checkbox state
        // WITHOUT clearing values (since page-loaded class is already set)
        togglePriceOverride();

        // Then add the change listener for future changes
        overridePricingCheckbox.addEventListener('change', togglePriceOverride);
    }

    const overriddenPriceInput = document.getElementById('OverriddenTotalPrice');
    if (overriddenPriceInput) {
        overriddenPriceInput.addEventListener('input', updateTotalPrice);
    }

    // Initialize meal selection data BEFORE attaching listeners
    initializeMealSelectionData();

    // Add event listeners for date changes to sync meal selections
    const checkInInput = document.getElementById('Booking_CheckInDate');
    const checkOutInput = document.getElementById('Booking_CheckOutDate');

    if (checkInInput) {
        checkInInput.addEventListener('change', function () {
            syncMealSelectionsWithDates();
        });
    }

    if (checkOutInput) {
        checkOutInput.addEventListener('change', function () {
            syncMealSelectionsWithDates();
        });
    }

    // Initialize dinner options visibility and price calculation
    updateTotalPrice();

    // Guest name validation
    const guestNameInput = document.getElementById('Booking_GuestName');
    if (guestNameInput) {
        guestNameInput.addEventListener('input', function () {
            this.value = this.value.replace(/[^\p{L}'\-. ]/gu, '');
        });
    }

    // Update meal selection hidden fields before submission
    document.getElementById('bookingForm').addEventListener('submit', function (e) {
        if (mealSelectionData && mealSelectionData.dailySelections.length > 0) {
            updateHiddenFormFields();
        }
    });

    // Attach save button event
    const saveMealButton = document.getElementById('saveMealSelections');
    if (saveMealButton) {
        saveMealButton.addEventListener('click', saveMealSelections);
    }

    // Add this at the end of your DOMContentLoaded event:
    console.log('Initial override state:', {
        overridePricing: document.getElementById('OverridePricing')?.checked,
        overriddenPrice: document.getElementById('OverriddenTotalPrice')?.value,
        includeDeposit: document.getElementById('IncludeSecurityDeposit')?.checked
    });
});

// ── intl-tel-input ─────────────────────────────────────────────
const phoneVisibleInput = document.getElementById('phoneVisibleInput');
const phoneHiddenInput  = document.getElementById('Booking_GuestPhone');

const iti = window.intlTelInput(phoneVisibleInput, {
    initialCountry: 'ye',
    utilsScript: 'https://cdn.jsdelivr.net/npm/intl-tel-input@19.5.6/build/js/utils.js',
    separateDialCode: true,
    formatOnDisplay: true,
    autoPlaceholder: 'aggressive',
});

// Pre-populate from existing stored value (e.g. "+9671234567")
const existingPhone = phoneHiddenInput.value;
if (existingPhone) {
    iti.setNumber(existingPhone);
}

document.getElementById('bookingForm').addEventListener('submit', function (e) {
    if (!iti.isValidNumber()) {
        e.preventDefault();
        document.getElementById('phoneError').style.display = 'block';
        phoneVisibleInput.focus();
        return;
    }
    document.getElementById('phoneError').style.display = 'none';
    phoneHiddenInput.value = iti.getNumber();
});

phoneVisibleInput.addEventListener('input', function () {
    this.value = this.value.replace(/\D/g, '');
    document.getElementById('phoneError').style.display = 'none';
});

// New function to sync meal selections when dates change outside modal
function syncMealSelectionsWithDates() {
    const checkInDate = document.getElementById('Booking_CheckInDate').value;
    const checkOutDate = document.getElementById('Booking_CheckOutDate').value;

    // Only sync if both dates are selected and meal data is initialized
    if (checkInDate && checkOutDate && mealSelectionData.dailySelections.length > 0) {
        updateMealSelectionDates(checkInDate, checkOutDate);

        // Force UI refresh
        setTimeout(() => {
            updateMainFormSummary();
            updateTotalPrice();
        }, 100);
    }
}

// ID Image upload validation
document.getElementById("idImageUpload").addEventListener("change", function (event) {
    const file = event.target.files[0];
    const allowedTypes = ["image/jpeg", "image/png", "image/webp"];
    const maxSize = 5 * 1024 * 1024; // 5MB
    const errorMsg = document.getElementById("fileError");
    const previewContainer = document.getElementById("imagePreview");

    errorMsg.style.display = "none";
    previewContainer.innerHTML = "";

    if (file) {
        if (!allowedTypes.includes(file.type)) {
            errorMsg.innerText = "Invalid file type. Only JPEG, PNG, or WebP are allowed.";
            errorMsg.style.display = "block";
            event.target.value = "";
            return;
        }
        if (file.size > maxSize) {
            errorMsg.innerText = "File size exceeds 5MB limit.";
            errorMsg.style.display = "block";
            event.target.value = "";
            return;
        }

        const reader = new FileReader();
        reader.onload = function (e) {
            previewContainer.innerHTML = `<img src="${e.target.result}" alt="ID Preview" style="max-width: 150px; border: 1px solid #ddd; padding: 5px;">`;
        };
        reader.readAsDataURL(file);
    }
});

// Dinner Plate Count Validation
function validatePlateCount(input) {
    let value = parseInt(input.value, 10);
    let max = parseInt(input.getAttribute("max"), 10);
    let min = parseInt(input.getAttribute("min"), 10);

    if (isNaN(value) || value < min) {
        input.value = min;
    } else if (value > max) {
        input.value = max;
    }
}

// Attach event listener for dinner plate inputs
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".dinner-plate-input").forEach(input => {
        input.addEventListener("input", function () {
            validatePlateCount(this);
            updateTotalPrice();
        });
    });
});

// === MEAL SELECTION SYSTEM FOR MODIFY BOOKING ===
// Global variables for meal selection
let pendingSelections = null; // Holds unsaved modal selections until user clicks Save

// Clone dailySelections preserving Date objects (JSON.stringify would convert Dates to strings)
function cloneDailySelections(selections) {
    return selections.map(day => ({
        ...day,
        date: day.date instanceof Date ? new Date(day.date) : day.date,
        selectedAddOns: (day.selectedAddOns || []).map(a => ({ ...a }))
    }));
}
let mealSelectionData = {
    dailySelections: [],
    availableBreakfasts: [],
    availableDinners: [],
    availableAddOns: []
};

// Initialize meal selection data from ViewBag - FOR MODIFY BOOKING
function initializeMealSelectionData() {
    if (window.adminMealSelectionData) {
        mealSelectionData = {
            dailySelections: (window.adminMealSelectionData.dailySelections || []).map(day => ({
                date: new Date(day.date),
                dateKey: day.dateKey || formatDateKey(new Date(day.date)),
                dayOfWeek: day.dayOfWeek,
                formattedDate: day.formattedDate,
                selectedBreakfastId: day.selectedBreakfastId || null,
                selectedDinnerId: day.selectedDinnerId || null,
                selectedAddOns: (day.selectedAddOns || []).map(addon => ({
                    addOnId: addon.addOnId,
                    name: addon.name,
                    nameAr: addon.nameAr,
                    price: parseFloat(addon.price || 0),
                    quantity: parseInt(addon.quantity || 0)
                }))
            })),
            availableBreakfasts: window.adminMealSelectionData.availableBreakfasts || [],
            availableDinners: window.adminMealSelectionData.availableDinners || [],
            availableAddOns: window.adminMealSelectionData.availableAddOns || []
        };
        console.log('Admin meal selection data initialized:', mealSelectionData);
    } else {
        // Initialize with empty data if no server data
        mealSelectionData = {
            dailySelections: [],
            availableBreakfasts: [],
            availableDinners: [],
            availableAddOns: []
        };
    }

    // --- FIX START: FORCE SYNC WITH CURRENT DATES IMMEDIATELY ---
    // This ensures that if the server sent meals for Jan 2nd, but the inputs say Jan 7th,
    // the Jan 2nd meals are immediately stripped out before the user sees them.
    const checkInInput = document.getElementById('Booking_CheckInDate');
    const checkOutInput = document.getElementById('Booking_CheckOutDate');

    if (checkInInput && checkOutInput && checkInInput.value && checkOutInput.value) {
        // This function regenerates dailySelections based strictly on the input dates
        updateMealSelectionDates(checkInInput.value, checkOutInput.value);
    }
    // --- FIX END ---

    // For modify booking, immediately update the UI to show existing (and now validated) selections
    updateMainFormSummary();
}

// Open meal selection modal
function openMealSelectionModal() {
    const checkInDate = document.getElementById('Booking_CheckInDate').value;
    const checkOutDate = document.getElementById('Booking_CheckOutDate').value;
    const chaletId = document.getElementById('Booking_ChaletId').value;

    if (!checkInDate || !checkOutDate) {
        Swal.fire(document.documentElement.lang === 'ar' ? 'خطأ' : 'Error', document.documentElement.lang === 'ar' ? 'يرجى تحديد تاريخي الوصول والمغادرة أولاً.' : 'Please select check-in and check-out dates first.', 'error');
        return;
    }

    if (!chaletId) {
        Swal.fire(document.documentElement.lang === 'ar' ? 'خطأ' : 'Error', document.documentElement.lang === 'ar' ? 'يرجى تحديد الشاليه أولاً.' : 'Please select a chalet first.', 'error');
        return;
    }

    // Load meal data for the selected chalet if not already loaded
    loadMealDataForChalet(chaletId, checkInDate, checkOutDate, () => {
        // Update meal selection dates if booking dates changed
        updateMealSelectionDates(checkInDate, checkOutDate);

        // Snapshot current selections — modal works on this until Save is clicked
        pendingSelections = cloneDailySelections(mealSelectionData.dailySelections);

        // Populate modal content
        populateModalContent();

        // Show modal
        const modal = new bootstrap.Modal(document.getElementById('mealSelectionModal'));
        modal.show();
    });
}

// Load meal data for selected chalet
function loadMealDataForChalet(chaletId, checkInDate, checkOutDate, callback) {
    // Check if we already have meal data loaded
    if (mealSelectionData.availableBreakfasts.length > 0) {
        callback();
        return;
    }

    $.ajax({
        url: '/Booking/GetChaletMealData',
        data: {
            chaletId: chaletId,
            checkIn: checkInDate,
            checkOut: checkOutDate
        },
        success: function (response) {
            if (response.success && response.mealSelection) {
                console.log('Loaded meal data for chalet:', chaletId);

                // Update the global meal selection data
                mealSelectionData.availableBreakfasts = response.mealSelection.availableBreakfasts || [];
                mealSelectionData.availableDinners = response.mealSelection.availableDinners || [];
                mealSelectionData.availableAddOns = response.mealSelection.availableAddOns || [];

                callback();
            } else {
                console.error('Failed to load meal data:', response);
                Swal.fire(document.documentElement.lang === 'ar' ? 'خطأ' : 'Error', document.documentElement.lang === 'ar' ? 'فشل تحميل بيانات الوجبات. يرجى المحاولة مرة أخرى.' : 'Failed to load meal data. Please try again.', 'error');
            }
        },
        error: function (err) {
            console.error("Error fetching chalet meal data", err);
            Swal.fire(document.documentElement.lang === 'ar' ? 'خطأ' : 'Error', document.documentElement.lang === 'ar' ? 'خطأ في تحميل بيانات الوجبات. يرجى المحاولة مرة أخرى.' : 'Error loading meal data. Please try again.', 'error');
        }
    });
}

// Update meal selection dates to match booking dates
function updateMealSelectionDates(checkInDate, checkOutDate) {
    const startDate = new Date(checkInDate);
    const endDate = new Date(checkOutDate);
    const newDailySelections = [];

    // Generate new daily selections based on booking dates
    for (let d = new Date(startDate); d < endDate; d.setDate(d.getDate() + 1)) {
        const dateKey = formatDateKey(d);

        // Find existing selection for this date
        const existingSelection = Array.isArray(mealSelectionData.dailySelections)
            ? mealSelectionData.dailySelections.find(s => s.dateKey === dateKey)
            : null;

        newDailySelections.push({
            date: new Date(d),
            dateKey: dateKey,
            dayOfWeek: d.toLocaleDateString('en-US', { weekday: 'long' }),
            formattedDate: d.toLocaleDateString(),
            selectedBreakfastId: existingSelection?.selectedBreakfastId || null,
            selectedDinnerId: existingSelection?.selectedDinnerId || null,
            selectedAddOns: existingSelection?.selectedAddOns || []
        });
    }

    mealSelectionData.dailySelections = newDailySelections;

    // Update the main form summary and pricing immediately
    updateMainFormSummary();
    updateTotalPrice();
}

// Format date for consistent key generation
function formatDateKey(date) {
    return date.toISOString().split('T')[0];
}

// Format day and date display
function formatDayAndDate(dateString) {
    const date = new Date(dateString);
    const dayName = date.toLocaleDateString('en-US', { weekday: 'long' });
    const day = String(date.getDate()).padStart(2, "0");
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const year = date.getFullYear();
    const formattedDate = `${day}/${month}/${year}`;
    return `${dayName} - ${formattedDate}`;
}

// Populate modal with meal selection content
function populateModalContent() {
    const container = document.getElementById('modalMealDays');
    container.innerHTML = '';

    pendingSelections.forEach((day, index) => {
        const dayCard = createDayCard(day, index);
        container.appendChild(dayCard);
    });
}

// Create individual day card for modal
function createDayCard(day, index) {
    const card = document.createElement('div');
    card.className = 'accordion-item';

    const isEveningMode = parseInt(document.getElementById('Booking_BookingMode')?.value) === 1;
    const breakfastColStyle = isEveningMode ? 'style="display:none"' : '';
    const dinnerColClass = isEveningMode ? 'col-md-12' : 'col-md-6';

    card.innerHTML = `
        <h2 class="accordion-header">
            <button class="accordion-button ${index === 0 ? '' : 'collapsed'}" type="button"
                    data-bs-toggle="collapse" data-bs-target="#day${index}"
                    aria-expanded="${index === 0}" aria-controls="day${index}">
                <i class="bi bi-calendar-day me-2"></i>
                ${formatDayAndDate(day.date)}
                <span class="badge bg-success ms-auto me-2 ${getSelectionCount(day) > 0 ? '' : 'd-none'}" id="dayBadge${index}">
                    ${getSelectionCount(day)} selected
                </span>
            </button>
        </h2>
        <div id="day${index}" class="accordion-collapse collapse ${index === 0 ? 'show' : ''}"
             data-bs-parent="#modalMealDays">
            <div class="accordion-body">
                <div class="row">
                    <div class="col-md-6" ${breakfastColStyle}>
                        <h6 class="border-bottom pb-2 mb-3">
                            <i class="bi bi-sunrise"></i> Breakfast Options
                        </h6>
                        <div id="breakfastOptions${index}">
                            ${createMealOptions('breakfast', day, index)}
                        </div>
                    </div>
                    <div class="${dinnerColClass}">
                        <h6 class="border-bottom pb-2 mb-3">
                            <i class="bi bi-moon"></i> Dinner Options
                        </h6>
                        <div id="dinnerOptions${index}">
                            ${createMealOptions('dinner', day, index)}
                        </div>
                    </div>
                </div>
                <div class="row mt-4">
                    <div class="col-12">
                        <h6 class="border-bottom pb-2 mb-3">
                            <i class="bi bi-plus-circle"></i> Add-ons (Optional)
                        </h6>
                        <div id="addOnOptions${index}">
                            ${createAddOnOptions(day, index)}
                        </div>
                    </div>
                </div>
                <div class="day-summary mt-3">
                    <h6>Day Summary:</h6>
                    <div id="daySummary${index}">
                        ${createDaySummary(day)}
                    </div>
                </div>
            </div>
        </div>
    `;
    return card;
}

// Helper function to get the correct Localization
function getLocalizedDescription(item) {
    if (!item) return '';
    return window.isArabic && item.descriptionAr ? item.descriptionAr : item.description;
}

function getLocalizedName(item) {
    if (!item) return '';
    return window.isArabic && item.nameAr ? item.nameAr : item.name;
}

// Create meal options HTML
function createMealOptions(type, day, dayIndex) {
    const meals = type === 'breakfast' ? mealSelectionData.availableBreakfasts : mealSelectionData.availableDinners;

    if (!Array.isArray(meals)) {
        console.error(`${type} meals is not an array:`, meals);
        return `<p class="text-danger">Error loading ${type} options. Please refresh the page and try again.</p>`;
    }

    const selectedId = type === 'breakfast' ? day.selectedBreakfastId : day.selectedDinnerId;
    let html = '';

    // None option
    const noneLabel = window.isArabic ? `لا ${type === 'breakfast' ? 'فطور' : 'عشاء'}` : `No ${type.charAt(0).toUpperCase() + type.slice(1)}`;
    const skipLabel = window.isArabic ? `تخطي ${type === 'breakfast' ? 'الفطور' : 'العشاء'} ليوم واحد` : `Skip ${type} for this day`;

    html += `
        <div class="meal-modal-card ${selectedId === null ? 'selected' : ''}" onclick="selectMeal(${dayIndex}, '${type}', null)">
            <div class="meal-card-content">
                <div class="meal-info-row">
                    <div class="form-check">
                        <input type="radio" class="form-check-input" name="${type}${dayIndex}" data-meal-id="null" ${selectedId === null ? 'checked' : ''}>
                    </div>
                    <div class="meal-details">
                        <div class="meal-name">${noneLabel}</div>
                        <div class="meal-description">${skipLabel}</div>
                    </div>
                </div>
            </div>
        </div>
    `;

    // Meal options
    meals.forEach(meal => {
        const mealName = getLocalizedName(meal);
        const mealDescription = getLocalizedDescription(meal);

        html += `
            <div class="meal-modal-card ${selectedId === meal.id ? 'selected' : ''}" onclick="selectMeal(${dayIndex}, '${type}', ${meal.id})">
                <div class="meal-card-content">
                    <div class="meal-info-row">
                        <div class="form-check">
                            <input type="radio" class="form-check-input" name="${type}${dayIndex}" data-meal-id="${meal.id}" ${selectedId === meal.id ? 'checked' : ''}>
                        </div>
                        ${meal.imageUrl ? `<img src="${meal.imageUrl}" alt="${mealName}" class="meal-image">` : ''}
                        <div class="meal-details">
                            <div class="meal-name">${mealName}</div>
                            ${mealDescription ? `<div class="meal-description">${mealDescription}</div>` : ''}
                            <div class="meal-meta">
                                <div class="meal-price-badge">${meal.price.toFixed(2)} OMR</div>
                                <span class="badge source-badge bg-${meal.source === 'restaurant' ? 'primary' : 'success'}">
                                    ${meal.source === 'restaurant' ? '🏪' : '👩‍🍳'} ${meal.source}
                                </span>
                                ${meal.servingSize ? `<small class="serving-size">(${meal.servingSize} persons)</small>` : ''}
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;
    });
    return html;
}

// Create add-on options HTML
function createAddOnOptions(day, dayIndex) {
    if (!Array.isArray(mealSelectionData.availableAddOns)) {
        console.error('availableAddOns is not an array:', mealSelectionData.availableAddOns);
        return '<div class="row"><div class="col-12"><p class="text-danger">Error loading add-on options.</p></div></div>';
    }

    let html = '<div class="row">';

    mealSelectionData.availableAddOns.forEach(addon => {
        const selectedAddon = day.selectedAddOns.find(a => a.addOnId === addon.id);
        const quantity = selectedAddon ? selectedAddon.quantity : 0;
        const addonName = getLocalizedName(addon);

        html += `
            <div class="col-sm-6 col-lg-4 mb-2">
                <div class="addon-card">
                    <div class="addon-content">
                        ${addon.imageUrl ? `<img src="${addon.imageUrl}" alt="${addonName}" class="addon-image">` : ''}
                        <div class="addon-info">
                            <div class="addon-name">${addonName}</div>
                            <div class="addon-price">${addon.price.toFixed(2)} OMR</div>
                        </div>
                        <div class="addon-qty-control">
                            <button type="button" class="addon-qty-btn" onclick="adjustAddonQuantity(${dayIndex}, ${addon.id}, -1)">
                                <i class="bi bi-dash"></i>
                            </button>
                            <input type="number" class="addon-qty-input" value="${quantity}" min="0" max="10"
                                   id="addon${dayIndex}_${addon.id}" onchange="setAddonQuantity(${dayIndex}, ${addon.id}, this.value)">
                            <button type="button" class="addon-qty-btn" onclick="adjustAddonQuantity(${dayIndex}, ${addon.id}, 1)">
                                <i class="bi bi-plus"></i>
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        `;
    });

    html += '</div>';
    return html;
}

// Select meal function
function selectMeal(dayIndex, type, mealId) {
    const day = pendingSelections[dayIndex];

    if (type === 'breakfast') {
        day.selectedBreakfastId = mealId;
    } else {
        day.selectedDinnerId = mealId;
    }

    // Find and check the correct radio button
    const accordionItem = document.querySelector(`#modalMealDays .accordion-item:nth-child(${dayIndex + 1})`);
    const radioButtons = accordionItem.querySelectorAll(`input[name="${type}${dayIndex}"]`);

    radioButtons.forEach(radio => {
        const mealIdAttr = radio.getAttribute('data-meal-id');
        if ((mealId === null && mealIdAttr === 'null') ||
            (mealId !== null && mealIdAttr === String(mealId))) {
            radio.checked = true;
        } else {
            radio.checked = false;
        }
    });

    updateDayUI(dayIndex);
}

// Adjust add-on quantity
function adjustAddonQuantity(dayIndex, addonId, change) {
    const input = document.getElementById(`addon${dayIndex}_${addonId}`);
    const currentValue = parseInt(input.value) || 0;
    const newValue = Math.max(0, Math.min(10, currentValue + change));
    input.value = newValue;
    setAddonQuantity(dayIndex, addonId, newValue);
}

// Set add-on quantity
function setAddonQuantity(dayIndex, addonId, quantity) {
    const day = pendingSelections[dayIndex];
    const qty = Math.max(0, parseInt(quantity) || 0);

    // Remove existing add-on
    day.selectedAddOns = day.selectedAddOns.filter(a => a.addOnId !== addonId);

    // Add new add-on if quantity > 0
    if (qty > 0) {
        const addon = mealSelectionData.availableAddOns.find(a => a.id === addonId);
        if (addon) {
            day.selectedAddOns.push({
                addOnId: addon.id,
                name: addon.name,
                nameAr: addon.nameAr,
                price: addon.price,
                quantity: qty,
                source: addon.source
            });
        }
    }

    updateDayUI(dayIndex);
}

// Update day UI after selection changes (operates on pendingSelections — not committed yet)
function updateDayUI(dayIndex) {
    const day = pendingSelections[dayIndex];

    // Update selection highlighting
    document.querySelectorAll(`#modalMealDays .accordion-item:nth-child(${dayIndex + 1}) .meal-modal-card`).forEach(card => {
        card.classList.remove('selected');
    });

    // Highlight selected meals
    document.querySelectorAll(`#modalMealDays .accordion-item:nth-child(${dayIndex + 1}) .meal-modal-card`).forEach(card => {
        const radio = card.querySelector('input[type="radio"]');
        if (radio && radio.checked) {
            card.classList.add('selected');
        }
    });

    // Update day summary
    document.getElementById(`daySummary${dayIndex}`).innerHTML = createDaySummary(day);

    // Update badge
    const badge = document.getElementById(`dayBadge${dayIndex}`);
    const count = getSelectionCount(day);
    if (count > 0) {
        badge.textContent = `${count} selected`;
        badge.classList.remove('d-none');
    } else {
        badge.classList.add('d-none');
    }

    // Note: main form summary is NOT updated here — only on Save
}

// Get selection count for a day
function getSelectionCount(day) {
    let count = 0;
    if (day.selectedBreakfastId) count++;
    if (day.selectedDinnerId) count++;
    count += day.selectedAddOns.length;
    return count;
}

// Create day summary HTML
function createDaySummary(day) {
    let html = '';
    let totalPrice = 0;

    // Breakfast
    if (day.selectedBreakfastId) {
        const breakfast = mealSelectionData.availableBreakfasts.find(m => m.id === day.selectedBreakfastId);
        if (breakfast) {
            const breakfastName = getLocalizedName(breakfast);
            html += `
                <div class="meal-summary-item">
                    <span><strong>${window.isArabic ? 'فطور الصباح:' : 'Breakfast:'}</strong> ${breakfastName}</span>
                    <span class="meal-price-badge">${breakfast.price.toFixed(2)} OMR</span>
                </div>
            `;
            totalPrice += breakfast.price;
        }
    }

    // Dinner
    if (day.selectedDinnerId) {
        const dinner = mealSelectionData.availableDinners.find(m => m.id === day.selectedDinnerId);
        if (dinner) {
            const dinnerName = getLocalizedName(dinner);
            html += `
                <div class="meal-summary-item">
                    <span><strong>${window.isArabic ? 'العشاء:' : 'Dinner:'}</strong> ${dinnerName}</span>
                    <span class="meal-price-badge">${dinner.price.toFixed(2)} OMR</span>
                </div>
            `;
            totalPrice += dinner.price;
        }
    }

    // Add-ons
    day.selectedAddOns.forEach(addon => {
        const addonItem = mealSelectionData.availableAddOns.find(a => a.id === addon.addOnId);
        const addonName = addonItem ? getLocalizedName(addonItem) : addon.name;
        const subtotal = addon.price * addon.quantity;
        html += `
            <div class="meal-summary-item">
                <span><strong>${window.isArabic ? 'إضافة:' : 'Add-on:'}</strong> ${addonName} (x${addon.quantity})</span>
                <span class="meal-price-badge">${subtotal.toFixed(2)} OMR</span>
            </div>
        `;
        totalPrice += subtotal;
    });

    if (html) {
        html += `
            <div class="meal-summary-item border-top pt-2 mt-2">
                <span><strong>${window.isArabic ? 'إجمالي اليوم:' : 'Day Total:'}</strong></span>
                <span class="meal-price-badge bg-success">${totalPrice.toFixed(2)} OMR</span>
            </div>
        `;
    } else {
        html = `<p class="text-muted mb-0">${window.isArabic ? 'لا توجد وجبات مختارة لهذا اليوم' : 'No meals selected for this day'}</p>`;
    }

    return html;
}

// Update the main form summary display
function updateMainFormSummary() {
    const summaryContainer = document.getElementById('selectedMealsSummary');
    if (!summaryContainer) {
        console.log('Summary container not found');
        return;
    }

    const hasSelections = mealSelectionData.dailySelections.some(day => {
        const hasBreakfast = day.selectedBreakfastId !== null && day.selectedBreakfastId !== undefined;
        const hasDinner = day.selectedDinnerId !== null && day.selectedDinnerId !== undefined;
        const hasAddons = day.selectedAddOns && day.selectedAddOns.length > 0;
        return hasBreakfast || hasDinner || hasAddons;
    });

    if (!hasSelections) {
        summaryContainer.innerHTML = `
            <div class="alert alert-info text-center">
                <i class="bi bi-info-circle"></i>
                ${window.isArabic ? 'انقر على "تحديد الوجبات" لاختيار فطور الصباح والعشاء والإضافات لكل يوم' : 'Click "Select Meals" to choose your breakfast, dinner, and add-ons for each day'}
            </div>
        `;
        window.selectedMealsTotalPrice = 0;
        return;
    }

    let totalMealPrice = 0;
    let summaryHTML = '';

    mealSelectionData.dailySelections.forEach((day, index) => {
        const dayMeals = [];
        let dayTotal = 0;

        // Add breakfast if selected
        if (day.selectedBreakfastId) {
            const breakfast = mealSelectionData.availableBreakfasts.find(m => m.id === day.selectedBreakfastId);
            if (breakfast) {
                const breakfastName = getLocalizedName(breakfast);
                dayMeals.push({
                    type: 'breakfast',
                    name: breakfastName,
                    price: breakfast.price,
                    id: breakfast.id
                });
                dayTotal += breakfast.price;
            }
        }

        // Add dinner if selected
        if (day.selectedDinnerId) {
            const dinner = mealSelectionData.availableDinners.find(m => m.id === day.selectedDinnerId);
            if (dinner) {
                const dinnerName = getLocalizedName(dinner);
                dayMeals.push({
                    type: 'dinner',
                    name: dinnerName,
                    price: dinner.price,
                    id: dinner.id
                });
                dayTotal += dinner.price;
            }
        }

        // Add add-ons
        day.selectedAddOns.forEach(addon => {
            const addonItem = mealSelectionData.availableAddOns.find(a => a.id === addon.addOnId);
            const addonName = addonItem ? getLocalizedName(addonItem) : '';
            const subtotal = addon.price * addon.quantity;
            dayMeals.push({
                type: 'addon',
                name: `${addonName} (x${addon.quantity})`,
                price: subtotal,
                id: addon.addOnId,
                quantity: addon.quantity
            });
            dayTotal += subtotal;
        });

        if (dayMeals.length > 0) {
            summaryHTML += createDaySummaryCard(day, dayMeals, dayTotal, index);
            totalMealPrice += dayTotal;
        }
    });

    if (summaryHTML) {
        summaryHTML += `
            <div class="total-meals-summary mb-2">
                <div class="d-flex justify-content-between align-items-center">
                    <h6 class="mb-0"><i class="bi bi-calculator"></i> ${window.isArabic ? 'إجمالي سعر الوجبات:' : 'Total Meal Price:'}</h6>
                    <h5 class="mb-0 text-success">${totalMealPrice.toFixed(2)} OMR</h5>
                </div>
            </div>
        `;
    }

    summaryContainer.innerHTML = summaryHTML;
    window.selectedMealsTotalPrice = totalMealPrice;
}

// Create day summary card for main form
function createDaySummaryCard(day, dayMeals, dayTotal, dayIndex) {
    return `
        <div class="meal-day-summary">
            <div class="meal-day-header">
                <i class="bi bi-calendar-day"></i>
                ${formatDayAndDate(day.date)}
            </div>
            <div class="meal-items">
                ${dayMeals.map((meal, mealIndex) => {
        const typeLabel = meal.type.charAt(0).toUpperCase() + meal.type.slice(1);
        return `
                        <div class="meal-item">
                            <div class="meal-item-info">
                                <span class="meal-type-badge ${meal.type}">${typeLabel}</span>
                                <span class="meal-name">${meal.name}</span>
                            </div>
                            <div class="d-flex align-items-center gap-2">
                                <span class="meal-price">${meal.price.toFixed(2)} OMR</span>
                                <button type="button" class="remove-meal-btn" 
                                        onclick="removeMealFromDay(${dayIndex}, '${meal.type}', ${meal.id}, ${meal.quantity || 0})"
                                        title="Remove this meal">
                                    <i class="bi bi-x"></i>
                                </button>
                            </div>
                        </div>
                    `;
    }).join('')}
            </div>
            <div class="day-total">
                Day Total: ${dayTotal.toFixed(2)} OMR
            </div>
        </div>
    `;
}

// Remove meal from day
function removeMealFromDay(dayIndex, mealType, mealId, quantity = 0) {
    const day = mealSelectionData.dailySelections[dayIndex];

    if (mealType === 'breakfast') {
        day.selectedBreakfastId = null;
    } else if (mealType === 'dinner') {
        day.selectedDinnerId = null;
    } else if (mealType === 'addon') {
        day.selectedAddOns = day.selectedAddOns.filter(addon => addon.addOnId !== mealId);
    }

    updateMainFormSummary();
    updateTotalPrice();
    showMealSelectionSuccess(`${mealType.charAt(0).toUpperCase() + mealType.slice(1)} removed successfully`);
}

// Show success message
function showMealSelectionSuccess(message) {
    if (!message) {
        message = 'Meal selections saved successfully!';
    }

    let successEl = document.getElementById('mealSelectionSuccess');
    if (!successEl) {
        successEl = document.createElement('div');
        successEl.id = 'mealSelectionSuccess';
        successEl.className = 'alert alert-success alert-dismissible fade show mt-3';
        successEl.innerHTML = `
            <i class="bi bi-check-circle"></i>
            <span id="successMessage">${message}</span>
            <button type="button" class="btn-close" onclick="this.parentElement.remove()"></button>
        `;

        const mealSection = document.querySelector('.new-meal-section');
        if (mealSection) {
            mealSection.appendChild(successEl);
        }
    } else {
        document.getElementById('successMessage').textContent = message;
    }

    setTimeout(() => {
        if (successEl && successEl.parentElement) {
            successEl.style.opacity = '0';
            setTimeout(() => successEl.remove(), 500);
        }
    }, 3000);
}

// Get total selected meal price for pricing calculation
function getSelectedMealsTotal() {
    return window.selectedMealsTotalPrice || 0;
}

// Save meal selections and close modal
function saveMealSelections() {
    // Commit pending selections to live data
    mealSelectionData.dailySelections = cloneDailySelections(pendingSelections);
    pendingSelections = null;

    // Update hidden form fields
    updateHiddenFormFields();

    // Update main form display
    updateMainFormSummary();

    // Update total price calculation
    updateTotalPrice();

    // Close modal
    const modal = bootstrap.Modal.getInstance(document.getElementById('mealSelectionModal'));
    modal.hide();

    // Show success message
    showMealSelectionSuccess();
}

// Update hidden form fields for submission
function updateHiddenFormFields() {
    const container = document.getElementById('mealSelectionHiddenFields');
    container.innerHTML = '';

    // Use new meal system flag
    const usesNewSystemInput = document.createElement('input');
    usesNewSystemInput.type = 'hidden';
    usesNewSystemInput.name = 'MealSelection.UseNewMealSystem';
    usesNewSystemInput.value = 'true';
    container.appendChild(usesNewSystemInput);

    // Create hidden fields for each day's selections
    mealSelectionData.dailySelections.forEach((day, index) => {
        // Date
        const dateInput = document.createElement('input');
        dateInput.type = 'hidden';
        dateInput.name = `MealSelection.DailySelections[${index}].Date`;
        dateInput.value = day.date.toISOString().split('T')[0];
        container.appendChild(dateInput);

        // Breakfast selection
        const breakfastInput = document.createElement('input');
        breakfastInput.type = 'hidden';
        breakfastInput.name = `MealSelection.DailySelections[${index}].SelectedBreakfastId`;
        breakfastInput.value = day.selectedBreakfastId || '';
        container.appendChild(breakfastInput);

        // Dinner selection
        const dinnerInput = document.createElement('input');
        dinnerInput.type = 'hidden';
        dinnerInput.name = `MealSelection.DailySelections[${index}].SelectedDinnerId`;
        dinnerInput.value = day.selectedDinnerId || '';
        container.appendChild(dinnerInput);

        // Add-ons
        day.selectedAddOns.forEach((addon, addonIndex) => {
            const addonIdInput = document.createElement('input');
            addonIdInput.type = 'hidden';
            addonIdInput.name = `MealSelection.DailySelections[${index}].SelectedAddOns[${addonIndex}].AddOnId`;
            addonIdInput.value = addon.addOnId;
            container.appendChild(addonIdInput);

            const addonQtyInput = document.createElement('input');
            addonQtyInput.type = 'hidden';
            addonQtyInput.name = `MealSelection.DailySelections[${index}].SelectedAddOns[${addonIndex}].Quantity`;
            addonQtyInput.value = addon.quantity;
            container.appendChild(addonQtyInput);

            const addonNameInput = document.createElement('input');
            addonNameInput.type = 'hidden';
            addonNameInput.name = `MealSelection.DailySelections[${index}].SelectedAddOns[${addonIndex}].Name`;
            addonNameInput.value = addon.name || '';
            container.appendChild(addonNameInput);
        });
    });
}