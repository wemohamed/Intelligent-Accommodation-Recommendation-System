$(document).ready(function () {
    // Create dynamic snowflakes on page load
    function createChaletSnowflakes() {
        const snowflakesContainer = document.querySelector('.chalet-snowflakes');
        if (snowflakesContainer) {
            for (let i = 0; i < 10; i++) {
                const snowflake = document.createElement('div');
                snowflake.className = 'chalet-snowflake';
                snowflake.innerHTML = '❄';
                snowflake.style.left = Math.random() * 100 + '%';
                snowflake.style.animationDuration = (Math.random() * 5 + 3) + 's';
                snowflake.style.animationDelay = Math.random() * 3 + 's';
                snowflake.style.fontSize = (Math.random() * 10 + 8) + 'px';
                snowflakesContainer.appendChild(snowflake);
            }
        }
    }

    // Initialize snowflakes
    createChaletSnowflakes();

    // Your existing spinner functions - keep these as they are
    function showSpinner() {
        $('#global-spinner').removeClass('d-none');
    }

    function hideSpinner() {
        $('#global-spinner').addClass('d-none');
    }

    $('form').on('submit', function (e) {
        if ($(this).hasClass('no-spinner')) return;
        // If the form is invalid, do not show the spinner
        if (!this.checkValidity()) {
            // Allow the browser to display validation messages
            // Make sure the spinner remains hidden
            hideSpinner();
            return;
        }
        // If the form is valid, show the spinner
        showSpinner();
    });

    // Keep your existing event handling for links and browser unload
    $('a').on('click', function () {
        var link = $(this).attr('href');
        // Ignore tel: and mailto: links
        if (link && (link.startsWith('tel:') || link.startsWith('mailto:'))) {
            showSpinner();
            setTimeout(hideSpinner, 500);
            return;
        }
        // Existing conditions for triggering spinner
        if (link && link.charAt(0) !== '#' && !$(this).hasClass('no-spinner') && !link.startsWith('http')) {
            showSpinner();
            setTimeout(hideSpinner, 7000);
            return;
        }
    });

    $(window).on('beforeunload', function () {
        showSpinner();
    });
});

 // for the decimal separator in ar culture
document.addEventListener('DOMContentLoaded', function () {
    // Correct initial values on page load
    document.querySelectorAll('input[type="number"]').forEach(function (input) {
        input.value = input.value.replace(/,/g, '.');
    });

    // Real-time replacement on input
    document.querySelectorAll('input[type="number"]').forEach(function (input) {
        input.addEventListener('input', function () {
            this.value = this.value.replace(/,/g, '.'); // Replace all commas
        });
    });

    // Ensure correct format before form submission
    document.querySelectorAll('form').forEach(function (form) {
        form.addEventListener('submit', function () {
            this.querySelectorAll('input[type="number"]').forEach(function (input) {
                input.value = input.value.replace(/,/g, '.'); // Final cleanup
            });
        });
    });
});