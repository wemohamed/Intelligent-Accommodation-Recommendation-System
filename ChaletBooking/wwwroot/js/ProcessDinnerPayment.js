document.addEventListener('DOMContentLoaded', function () {
    // Receipt image preview functionality
    const receiptImageInput = document.getElementById('receiptImage');
    const receiptPreview = document.getElementById('receiptPreview');
    const noImageMessage = document.getElementById('noImageMessage');

    if (receiptImageInput) {
        receiptImageInput.addEventListener('change', function (e) {
            if (e.target.files && e.target.files[0]) {
                const reader = new FileReader();

                reader.onload = function (e) {
                    receiptPreview.setAttribute('src', e.target.result);
                    receiptPreview.style.display = 'block';
                    noImageMessage.style.display = 'none';
                }

                reader.readAsDataURL(e.target.files[0]);
            } else {
                resetImagePreview();
            }
        });
    }

    // Reset the image preview if cancel button is clicked
    function resetImagePreview() {
        receiptPreview.setAttribute('src', '/images/no-image.png');
        receiptPreview.style.display = 'none';
        noImageMessage.style.display = 'block';
    }

    // Form validation
    const form = document.querySelector('form');
    if (form) {
        form.addEventListener('submit', function (e) {
            // Prevent default submit first to handle validation
            e.preventDefault();

            // Get all required inputs
            const requiredInputs = form.querySelectorAll('[required]');
            let isValid = true;

            // Check each required input
            requiredInputs.forEach(input => {
                if (!input.value.trim()) {
                    isValid = false;
                    // Add error class if not already added by ASP.NET validation
                    if (!input.classList.contains('input-validation-error')) {
                        input.classList.add('is-invalid');
                    }
                } else {
                    // Remove error class if validation passes
                    input.classList.remove('is-invalid');
                }
            });

            // Validate payment amount is positive
            const amountInput = document.querySelector('[name="TotalAmount"]');
            if (amountInput && parseFloat(amountInput.value) <= 0) {
                isValid = false;
                amountInput.classList.add('is-invalid');

                // Display custom error message if not already shown
                let errorSpan = amountInput.parentElement.querySelector('.text-danger');
                if (!errorSpan) {
                    errorSpan = document.createElement('span');
                    errorSpan.classList.add('text-danger');
                    amountInput.parentElement.appendChild(errorSpan);
                }
                errorSpan.textContent = 'Payment amount must be greater than 0';
            }

            // If validation passes, submit the form
            if (isValid) {
                form.submit();
            } else {
                // Scroll to the first error
                const firstError = form.querySelector('.is-invalid, .input-validation-error');
                if (firstError) {
                    firstError.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    firstError.focus();
                }
            }
        });
    }

    // Format currency values
    function formatCurrency(amount, cultureName) {
        // Default to US currency format
        let currencyFormatter = new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD'
        });

        // If Arabic, use OMR
        if (cultureName === 'ar') {
            currencyFormatter = new Intl.NumberFormat('ar-SA', {
                style: 'currency',
                currency: 'OMR'
            });
        }

        return currencyFormatter.format(amount);
    }

    // Initialize the page with currency formatting
    function initializeCurrencyFormatting() {
        const currentCulture = document.documentElement.lang || 'en';

        // Get all elements with currency values and format them
        document.querySelectorAll('.currency-value').forEach(el => {
            const value = parseFloat(el.dataset.value || el.textContent);
            if (!isNaN(value)) {
                el.textContent = formatCurrency(value, currentCulture);
            }
        });
    }

    // Optional: call this if you have elements with class 'currency-value'
    // initializeCurrencyFormatting();
});