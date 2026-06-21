// CreateBooking.js EXT file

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

let currentPriceAdjustments = [];

// Update chalet pricing
function updateChaletPricing(selectElement) {
    var chaletId = selectElement.value;
    const capacityNote = document.getElementById('chaletCapacityNote');
    const childrenInput = document.getElementById('Booking_NumberOfChildren');

    // Hide capacity note if no chalet is selected
    if (!chaletId) {
        capacityNote.style.display = 'none';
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

            // Display the capacity information
            if (data.capacity) {
                // Check if page is in RTL mode
                const isRTL = document.querySelector('html[dir="rtl"]') !== null ||
                    document.querySelector('div[dir="rtl"]') !== null;

                // Display appropriate language capacity
                const capacityText = isRTL ? "هذه الشاليه مخصصة " + data.capacityAr : "This chalet is for " + data.capacity;
                capacityNote.textContent = capacityText;
                capacityNote.style.display = 'block';
            } else {
                capacityNote.style.display = 'none';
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
            capacityNote.style.display = 'none';
            if (childrenInput) {
                childrenInput.disabled = false;
            }
        }
    });

    // Load meal data for the selected chalet
    const checkInDate = document.getElementById('Booking_CheckInDate').value;
    const checkOutDate = document.getElementById('Booking_CheckOutDate').value;

    if (checkInDate && checkOutDate) {
        // ADD THIS CHECK - only load if we don't have existing selections
        const hasExistingSelections = mealSelectionData && mealSelectionData.dailySelections &&
            mealSelectionData.dailySelections.some(day =>
                day.selectedBreakfastId || day.selectedDinnerId ||
                (day.selectedAddOns && day.selectedAddOns.length > 0)
            );

        // Only load fresh meal data if no existing selections
        if (!hasExistingSelections) {
            $.ajax({
                url: '/Booking/GetChaletMealData',
                data: {
                    chaletId: chaletId,
                    checkIn: checkInDate,
                    checkOut: checkOutDate
                },
                success: function (response) {
                    if (response.success && response.mealSelection) {

                        // Update the global meal selection data
                        mealSelectionData = {
                            dailySelections: response.mealSelection.dailySelections.map(day => ({
                                date: new Date(day.date),
                                dateKey: day.dateKey,
                                dayOfWeek: day.dayOfWeek,
                                formattedDate: day.formattedDate,
                                selectedBreakfastId: day.selectedBreakfastId || null,
                                selectedDinnerId: day.selectedDinnerId || null,
                                selectedAddOns: day.selectedAddOns || []
                            })),
                            availableBreakfasts: response.mealSelection.availableBreakfasts || [],
                            availableDinners: response.mealSelection.availableDinners || [],
                            availableAddOns: response.mealSelection.availableAddOns || []
                        };

                        // Update the main form summary display
                        updateMainFormSummary();
                    }
                },
                error: function (err) {
                    console.error("Error fetching chalet meal data", err);
                }
            });
        } else {
            // console.log('Skipping AJAX call - existing selections found');
        }
    }
}

// Update total price calculation
// Check if the page is in RTL mode
const isRTL = document.querySelector('html[dir="rtl"]') !== null ||
    document.querySelector('div[dir="rtl"]') !== null;

// Format price according to direction
function formatPrice(price) {
    if (isRTL) {
        return `${price.toFixed(2)} ر.ع`;
    } else {
        return `OMR ${price.toFixed(2)}`;
    }
}

// Variable to store the currently applied coupon details
let currentAppliedCoupon = null;

// Fixed updateTotalPrice function with proper DOM handling
function updateTotalPrice() {
    let dinnerTotal = 0;

    // Old dinner system (keep for backward compatibility)
    if (document.getElementById("IncludeDinner") && document.getElementById("IncludeDinner").checked) {
        document.querySelectorAll('input[data-price]').forEach(input => {
            const price = parseFloat(input.dataset.price);
            const quantity = parseInt(input.value) || 0;
            dinnerTotal += price * quantity;
        });
    }

    // New meal system
    const newMealTotal = getSelectedMealsTotal();

    document.getElementById('mealsTotal').textContent = formatPrice(newMealTotal);

    const weekdayPrice = parseFloat(document.getElementById("chaletWeekdayPrice")?.value) || 0;
    const weekendPrice = parseFloat(document.getElementById("chaletWeekendPrice")?.value) || 0;
    const securityDepositAmount = parseFloat(document.getElementById("securityDepositAmount")?.value) || 0;

    document.getElementById('securityDepositAmount').textContent = formatPrice(securityDepositAmount);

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

                // Apply price adjustments
                const dailyAdjustment = currentPriceAdjustments
                    .filter(adj => d >= adj.start && d <= adj.end)
                    .reduce((sum, adj) => sum + adj.amount, 0);

                chaletPrice += basePrice + dailyAdjustment;
            }
        }
    }

    document.getElementById('chaletPrice').textContent = formatPrice(chaletPrice);

    // Total includes both old and new meal systems
    const totalMealPrice = dinnerTotal + newMealTotal;
    const subTotal = chaletPrice + totalMealPrice + securityDepositAmount;
    let discountValue = 0;

    if (currentAppliedCoupon && chaletPrice > 0) {
        const couponVal = parseFloat(currentAppliedCoupon.value) || 0;

        if (currentAppliedCoupon.type === 'FixedAmount') {
            discountValue = Math.min(couponVal, chaletPrice);
        } else if (currentAppliedCoupon.type === 'Percentage') {
            discountValue = (couponVal / 100) * chaletPrice;
        }

        document.getElementById('discountLabel').classList.remove('d-none');
        document.getElementById('discountAmount').classList.remove('d-none');
        document.getElementById('discountAmount').textContent = `- ${formatPrice(discountValue)}`;
    } else {
        document.getElementById('discountLabel').classList.add('d-none');
        document.getElementById('discountAmount').classList.add('d-none');
        document.getElementById('discountAmount').textContent = '';
    }

    const totalPrice = Math.max(0, subTotal - discountValue);
    document.getElementById('totalPrice').textContent = formatPrice(totalPrice);

    updateCouponUI();
}


// Function to handle applying the coupon
async function applyCouponHandler() {
    const couponInput = document.getElementById('couponCode');
    const code = couponInput.value.trim().toUpperCase();

    if (!code) {
        swal.fire('Error', 'Please enter a coupon code.', 'Error');
        return;
    }

    const checkInDateInput = document.getElementById('Booking_CheckInDate');
    const checkInDate = checkInDateInput ? checkInDateInput.value : null;
    if (!checkInDate) {
        const isAr = document.documentElement.lang === 'ar';
        showFeedback('error', isAr ? 'يرجى تحديد تاريخ الوصول قبل تطبيق القسيمة.' : 'Please select a check-in date before applying a coupon.');
        return;
    }

    const chaletPrice = parseFloat(document.getElementById('chaletPrice').textContent.replace(/[^0-9.]/g, '')) || 0;
    const mealsTotal = parseFloat(document.getElementById('mealsTotal').textContent.replace(/[^0-9.]/g, '')) || 0;

    try {
        const applyBtn = document.getElementById('applyCoupon');
        const originalBtnText = applyBtn.textContent;
        applyBtn.textContent = 'Validating...';
        applyBtn.disabled = true;

        const response = await fetch('/Booking/ValidateCoupon', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({
                Code: code,
                ChaletPrice: chaletPrice,
                DinnerPrice: mealsTotal,
                BookingDate: checkInDate
            })
        });

        const result = await response.json();

        applyBtn.textContent = originalBtnText;
        applyBtn.disabled = false;

        if (result.success) {
            currentAppliedCoupon = result.coupon;
            document.getElementById('hiddenCouponCode').value = currentAppliedCoupon.code; // Set the hidden field
            couponInput.value = '';
            updateTotalPrice();
            showFeedback('success', `Coupon "${code}" applied successfully!`);
        } else {
            showFeedback('error', result.message || "Invalid coupon code.");
            couponInput.value = '';
        }
    } catch (error) {
        console.error("Error applying coupon:", error);
        showFeedback('error', "An error occurred. Please try again.");
        applyBtn.textContent = originalBtnText;
        applyBtn.disabled = false;
    }
}

// Function to handle removing the coupon
function removeCouponHandler() {
    currentAppliedCoupon = null;
    document.getElementById('hiddenCouponCode').value = ''; // Clear the hidden field
    updateTotalPrice();
    showFeedback('info', "Coupon removed");
}

// Function to handle toggling the coupon section visibility
function toggleCouponSection() {
    const showCouponCheckbox = document.getElementById('showCouponSection');
    const couponSection = document.getElementById('couponSection');

    if (showCouponCheckbox.checked) {
        couponSection.classList.remove('d-none');
    } else {
        // Only hide if no coupon is applied
        if (!currentAppliedCoupon) {
            couponSection.classList.add('d-none');
        } else {
            // If there's a coupon applied, keep the checkbox checked
            showCouponCheckbox.checked = true;
        }
    }
}

// Function to update the Coupon UI elements (visibility of form/badge)
function updateCouponUI() {
    const couponForm = document.getElementById('couponForm');
    const activeCouponDiv = document.getElementById('activeCoupon');
    const couponNameSpan = document.getElementById('couponName');
    const couponSection = document.getElementById('couponSection');
    const showCouponCheckbox = document.getElementById('showCouponSection');

    if (currentAppliedCoupon) {
        // Make sure coupon section is visible and checkbox is checked
        couponSection.classList.remove('d-none');
        showCouponCheckbox.checked = true;

        // Update coupon UI elements
        couponForm.classList.add('d-none'); // Hide input form
        activeCouponDiv.classList.remove('d-none'); // Show active badge
        couponNameSpan.textContent = `${currentAppliedCoupon.description} (${currentAppliedCoupon.code})`;
    } else {
        // Show input form, hide badge
        couponForm.classList.remove('d-none');
        activeCouponDiv.classList.add('d-none');
        couponNameSpan.textContent = '';

        // If checkbox is unchecked, hide the section
        if (!showCouponCheckbox.checked) {
            couponSection.classList.add('d-none');
        }
    }
}

// Function to show feedback to the user
function showFeedback(type, message) {
    // Create or get feedback element
    let feedbackEl = document.getElementById('couponFeedback');
    if (!feedbackEl) {
        feedbackEl = document.createElement('div');
        feedbackEl.id = 'couponFeedback';
        feedbackEl.classList.add('mt-2');

        // Insert in the coupon section
        const couponSection = document.getElementById('couponSection');
        couponSection.appendChild(feedbackEl);
    }

    // Set appropriate class based on type
    feedbackEl.className = 'mt-2 alert';
    switch (type) {
        case 'success':
            feedbackEl.classList.add('alert-success');
            break;
        case 'error':
            feedbackEl.classList.add('alert-danger');
            break;
        case 'info':
            feedbackEl.classList.add('alert-info');
            break;
        default:
            feedbackEl.classList.add('alert-secondary');
    }

    feedbackEl.textContent = message;

    // Auto-hide after 5 seconds
    setTimeout(() => {
        feedbackEl.style.opacity = '0';
        setTimeout(() => feedbackEl.remove(), 500);
    }, 5000);

    // Add fade-out transition
    feedbackEl.style.transition = 'opacity 0.5s ease-out';
}

// --- Event Listeners Setup ---
// Ensure the DOM is fully loaded before adding listeners
document.addEventListener('DOMContentLoaded', () => {
    // Coupon listeners
    const applyBtn = document.getElementById('applyCoupon');
    const removeBtn = document.getElementById('removeCoupon');
    const showCouponCheckbox = document.getElementById('showCouponSection');

    if (applyBtn) applyBtn.addEventListener('click', applyCouponHandler);
    if (removeBtn) removeBtn.addEventListener('click', removeCouponHandler);
    if (showCouponCheckbox) showCouponCheckbox.addEventListener('change', toggleCouponSection);

    // Add listeners to recalculate price whenever relevant inputs change
    const checkInDate = document.getElementById('Booking_CheckInDate');
    const checkOutDate = document.getElementById('Booking_CheckOutDate');
    const includeDinner = document.getElementById('IncludeDinner');

    if (checkInDate) checkInDate.addEventListener('change', updateTotalPrice);
    if (checkOutDate) checkOutDate.addEventListener('change', updateTotalPrice);
    if (includeDinner) includeDinner.addEventListener('change', updateTotalPrice);

    document.querySelectorAll('input[data-price]').forEach(input => {
        input.addEventListener('input', updateTotalPrice);
    });

    // Check for pre-applied coupon from server (for edit mode)
    const preAppliedCode = document.getElementById('hiddenCouponCode')?.value;
    if (preAppliedCode && preAppliedCode.trim() !== '') {
        console.log("Found pre-applied coupon code:", preAppliedCode);

        // Show coupon section and check the checkbox
        document.getElementById('couponSection').classList.remove('d-none');
        document.getElementById('showCouponSection').checked = true;

        // Get current prices for the validation request
        const chaletPrice = parseFloat(document.getElementById('chaletPrice').textContent.replace(/[^0-9.]/g, '')) || 0;
        const mealsTotal = parseFloat(document.getElementById('mealsTotal').textContent.replace(/[^0-9.]/g, '')) || 0;

        // Fetch coupon details from server and apply if valid
        const preAppliedCheckInDate = document.getElementById('Booking_CheckInDate')?.value || null;
        fetch('/Booking/ValidateCoupon', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({
                Code: preAppliedCode,
                ChaletPrice: chaletPrice,
                DinnerPrice: mealsTotal,
                BookingDate: preAppliedCheckInDate
            })
        })
            .then(response => response.json())
            .then(result => {
                console.log("Coupon validation result:", result);
                if (result.success) {
                    currentAppliedCoupon = result.coupon;
                    console.log("Applied coupon:", currentAppliedCoupon);
                    updateTotalPrice();
                } else {
                    console.warn("Coupon validation failed:", result.message);
                }
            })
            .catch(error => console.error("Error fetching pre-applied coupon:", error));
    }

    // Initial calculation on page load
    updateTotalPrice();
});

// Add event listener to run after DOM is fully loaded
document.addEventListener('DOMContentLoaded', function () {
    // Initialize price display properly
    updateTotalPrice();

    // Apply RTL-specific adjustments
    if (isRTL) {
        // Fix icon directions if needed
        document.querySelectorAll('.bi').forEach(icon => {
            icon.style.display = 'inline-block';
        });
    }
});

// Make sure the function runs when check-in/check-out dates are changed
document.addEventListener('DOMContentLoaded', function () {
    const checkInInput = document.getElementById("Booking_CheckInDate");
    const checkOutInput = document.getElementById("Booking_CheckOutDate");

    if (checkInInput) {
        checkInInput.addEventListener('change', updateTotalPrice);
    }

    if (checkOutInput) {
        checkOutInput.addEventListener('change', updateTotalPrice);
    }
});

let checkInPicker;
let checkOutPicker;

function initializeDatePickers() {
    const commonConfig = {
        enableTime: false,
        dateFormat: "Y-m-d",
        minDate: "today",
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
                const isEdit = document.getElementById("isEdit")?.value === "true";
                if (!isEdit) {
                    autoUpdateCheckOutDate(); // Only for new bookings
                }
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

    const isEdit = document.getElementById("isEdit")?.value === "true";
    if (!isEdit) {
        autoUpdateCheckOutDate(); // Only run for new bookings
    }

    // Clear DateTime.MinValue dates ("0001-xx-xx") left by server-side model defaults.
    // These pass the HTML5 required check (non-empty) but would fail server validation
    // and can cause jQuery Validation to scroll to the date field while the spinner hides the error.
    const ciVal = document.getElementById("Booking_CheckInDate").value;
    const coVal = document.getElementById("Booking_CheckOutDate").value;
    if (ciVal && ciVal.startsWith("0001")) {
        document.getElementById("Booking_CheckInDate").value = "";
        if (checkInPicker) checkInPicker.clear();
    }
    if (coVal && coVal.startsWith("0001")) {
        document.getElementById("Booking_CheckOutDate").value = "";
        if (checkOutPicker) checkOutPicker.clear();
    }
}

// Update unavailable dates (unchanged)
function updateUnavailableDates(chaletId) {
    if (!chaletId) return;

    $.ajax({
        url: '/Booking/GetUnavailableDates',
        data: { chaletId: chaletId },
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

// Initialize everything once the DOM is loaded
document.addEventListener("DOMContentLoaded", function () {
    initializeDatePickers();

    // Fix: hide the global spinner whenever jQuery Validation rejects the form.
    // Without this, site.js shows the spinner on submit (HTML5 checkValidity passes),
    // but if jQuery Validation then finds an error it calls e.preventDefault() and
    // the spinner stays on top, hiding the error message from the user.
    const bookingValidator = $('#bookingForm').data('validator');
    if (bookingValidator) {
        bookingValidator.settings.invalidHandler = function () {
            $('#global-spinner').addClass('d-none');
        };
    }

    const chaletSelect = document.getElementById('Booking_ChaletId');
    if (chaletSelect) {
        new TomSelect(chaletSelect, {
            allowEmptyOption: true,
            create: false,
            render: {
                option: function (data, escape) {
                    if (!data.value) {
                        return '<div class="ts-chalet-opt ts-chalet-opt--placeholder">' + escape(data.text) + '</div>';
                    }
                    return '<div class="ts-chalet-opt"><i class="bi bi-house-heart-fill ts-chalet-opt-icon"></i><span>' + escape(data.text) + '</span></div>';
                },
                item: function (data, escape) {
                    if (!data.value) {
                        return '<div class="ts-chalet-item--placeholder">' + escape(data.text) + '</div>';
                    }
                    return '<div class="ts-chalet-item"><i class="bi bi-house-heart-fill ts-chalet-item-icon"></i><span>' + escape(data.text) + '</span></div>';
                }
            }
        });
        chaletSelect.addEventListener('change', function () {
            updateChaletPricing(this);
            updateUnavailableDates(this.value);
        });
        initializeMealSelectionData();

        if (chaletSelect && chaletSelect.value) {
            updateChaletPricing(chaletSelect);
            updateUnavailableDates(chaletSelect.value);
        }
    }

    // Initialize dinner options visibility and price calculation
    updateTotalPrice();
});

// Guest Info Validations
// For names: Use input event with permissive validation
document.getElementById('Booking_GuestName').addEventListener('input', function () {
    // Allow letters from any script, spaces, and common name punctuation
    // Remove any other characters that don't match
    this.value = this.value.replace(/[^\p{L}'\-. ]/gu, '');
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

// Pre-populate when editing an existing booking
const existingPhone = phoneHiddenInput.value;
if (existingPhone) {
    iti.setNumber(existingPhone);
}

document.getElementById('bookingForm').addEventListener('submit', function (e) {
    if (!iti.isValidNumber()) {
        e.preventDefault();
        $('#global-spinner').addClass('d-none'); // hide spinner so the error is visible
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

document.getElementById("idImageUpload").addEventListener("change", function (event) {
    const file = event.target.files[0];
    const allowedTypes = ["image/jpeg", "image/png", "image/webp"];
    const maxSize = 5 * 1024 * 1024; // 5MB
    const errorMsg = document.getElementById("fileError");
    const previewContainer = document.getElementById("imagePreview");
    // Reset previous errors and previews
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
        // Image preview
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
        input.value = min; // Set to min if invalid
    } else if (value > max) {
        input.value = max; // Enforce max limit
    }
}

// Attach event listener after DOM loads
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".dinner-plate-input").forEach(input => {
        input.addEventListener("input", function () {
            validatePlateCount(this);
        });
    });
});


// Main Form Summary Functions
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

    /*const hasSelections = mealSelectionData.dailySelections.some(day =>
        day.selectedBreakfastId || day.selectedDinnerId || day.selectedAddOns.length > 0
    );*/

    if (!hasSelections) {
        const infoText = window.isArabic ?
            'اضغط على "اختر الوجبات" لاختيار الإفطار والعشاء والإضافات لكل يوم' :
            'Click "Select Meals" to choose your breakfast, dinner, and add-ons for each day';

        summaryContainer.innerHTML = `
            <div class="alert alert-info text-center">
                <i class="bi bi-info-circle"></i>
                ${infoText}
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
                const breakfastName = window.isArabic ? (breakfast.nameAr || breakfast.name) : breakfast.name;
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
                const dinnerName = window.isArabic ? (dinner.nameAr || dinner.name) : dinner.name;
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
            const subtotal = addon.price * addon.quantity;
            const addonName = window.isArabic ? (addon.nameAr || addon.name) : addon.name;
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
        const totalLabel = window.localizedStrings?.totalMealPrice || 'Total Meal Price:';
        const currency = window.localizedStrings?.currency || 'OMR';

        summaryHTML += `
            <div class="total-meals-summary mb-2">
                <div class="d-flex justify-content-between align-items-center">
                    <h6 class="mb-0"><i class="bi bi-calculator"></i> ${totalLabel}</h6>
                    <h5 class="mb-0 text-success">${totalMealPrice.toFixed(2)} ${currency}</h5>
                </div>
            </div>
        `;
    }

    summaryContainer.innerHTML = summaryHTML;
    window.selectedMealsTotalPrice = totalMealPrice;
}

function createDaySummaryCard(day, dayMeals, dayTotal, dayIndex) {
    const currency = window.localizedStrings?.currency || 'OMR';
    const dayTotalLabel = window.localizedStrings?.dayTotal || 'Day Total';

    return `
        <div class="meal-day-summary">
            <div class="meal-day-header">
                <i class="bi bi-calendar-day"></i>
                ${formatDayAndDate(day.date)}
            </div>
            <div class="meal-items">
                ${dayMeals.map((meal, mealIndex) => {
        const typeLabel = getLocalizedMealType(meal.type);
        return `
                        <div class="meal-item">
                            <div class="meal-item-info">
                                <span class="meal-type-badge ${meal.type}">${typeLabel}</span>
                                <span class="meal-name">${meal.name}</span>
                            </div>
                            <div class="d-flex align-items-center gap-2">
                                <span class="meal-price">${meal.price.toFixed(2)} ${currency}</span>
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
                ${dayTotalLabel}: ${dayTotal.toFixed(2)} ${currency}
            </div>
        </div>
    `;
}

// Helper function for meal type localization
function getLocalizedMealType(type) {
    if (window.isArabic) {
        switch (type) {
            case 'breakfast': return 'إفطار';
            case 'dinner': return 'عشاء';
            case 'addon': return 'إضافة';
            default: return type;
        }
    } else {
        return type.charAt(0).toUpperCase() + type.slice(1);
    }
}

// Updated removeMealFromDay with localization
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

    const typeLabel = getLocalizedMealType(mealType);
    const removedText = window.localizedStrings?.mealRemoved || 'removed successfully';
    showMealSelectionSuccess(`${typeLabel} ${removedText}`);
}

// Updated showMealSelectionSuccess with localization
function showMealSelectionSuccess(message) {
    if (!message) {
        message = window.localizedStrings?.mealSelectionsSuccess || 'Meal selections saved successfully!';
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

// Initialize meal data from server model (to be called from the main page)
function setMealSelectionModelData(modelData) {
    if (modelData) {
        mealSelectionData = {
            dailySelections: (modelData.dailySelections || []).map(day => ({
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
            availableBreakfasts: modelData.availableBreakfasts || [],
            availableDinners: modelData.availableDinners || [],
            availableAddOns: modelData.availableAddOns || []
        };

        // Update UI immediately for edit mode
        updateMainFormSummary();
    }
}

// Get total selected meal price for pricing calculation
function getSelectedMealsTotal() {
    return window.selectedMealsTotalPrice || 0;
}
function formatDayAndDate(dateString) {
    const date = new Date(dateString);
    const isArabic = window.isArabic; // Already a boolean

    // Pick day name from localized list
    const dayName = isArabic
        ? window.dayNames.ar[date.getDay()]
        : window.dayNames.en[date.getDay()];

    // Manual formatting to ensure dd/mm/yyyy format in both cultures
    const day = String(date.getDate()).padStart(2, "0");
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const year = date.getFullYear();

    const formattedDate = `${day}/${month}/${year}`;

    return `${dayName} - ${formattedDate}`;
}