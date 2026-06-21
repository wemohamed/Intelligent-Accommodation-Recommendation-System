var dataTable;
var currencyFormat;

$(document).ready(function () {
    // Initialize currency format based on culture
    currencyFormat = new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'OMR',
        minimumFractionDigits: 0,
        maximumFractionDigits: 3
    });

    loadDataTable();

    // Apply filters when button is clicked
    $('#applyDateFilter').click(function () {
        refreshData();
    });

    // Apply filters when select boxes change
    $('#filterDinnerOption, #filterChalet').change(function () {
        refreshData();
    });
});

function refreshData() {
    if (dataTable) {
        dataTable.ajax.reload(null, false); // Don't reset paging position
    } else {
        console.error("DataTable not initialized yet in refreshData.");
    }
}

function updateSummaryCards(json) {
    // Validate JSON response before attempting to use it
    if (!json || typeof json.totalExpenseAmount === 'undefined' ||
        typeof json.thisMonthExpenses === 'undefined' ||
        typeof json.thisMonthPrices === 'undefined' ||
        typeof json.totalPriceAmount === 'undefined') {

        // Set summary cards to a default state (0) if data is bad
        const defaultFormat = currencyFormat;
        $('#totalDinnerExpenses').text(defaultFormat.format(0));
        $('#thisMonthDinnerExpenses').text(defaultFormat.format(0));
        $('#thisMonthPrices').text(defaultFormat.format(0));
        $('#totalPriceAmount').text(defaultFormat.format(0));
        $('#tableTotalAmount').text(defaultFormat.format(0));
        return;
    }

    // Update summary cards with data from the JSON response
    $('#totalDinnerExpenses').text(currencyFormat.format(json.totalExpenseAmount));
    $('#thisMonthDinnerExpenses').text(currencyFormat.format(json.thisMonthExpenses));
    $('#thisMonthPrices').text(currencyFormat.format(json.thisMonthPrices));
    $('#totalPriceAmount').text(currencyFormat.format(json.totalPriceAmount));

    // Update table footer total
    $('#tableTotalAmount').text(currencyFormat.format(json.totalExpenseAmount));
}

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Admin/DinnerExpense/GetAll",
            "type": "POST",
            "data": function (d) {
                // Add custom filter parameters
                d.startDate = $('#startDate').val();
                d.endDate = $('#endDate').val();
                d.dinnerOptionId = $('#filterDinnerOption').val();
                d.chaletId = $('#filterChalet').val();

                // Add search term parameter from DataTables search
                d.searchValue = d.search.value;

                // Map DataTables sorting to our backend
                if (d.order && d.order.length > 0) {
                    const columnIndex = d.order[0].column;
                    d.sortDirection = d.order[0].dir;
                    d.sortColumn = d.columns[columnIndex].data;
                }
            },
            "dataSrc": function (json) {
                updateSummaryCards(json);
                return json.data;
            },
            "error": function (xhr, error, thrown) {
                console.error("DataTables AJAX error:", error, thrown);
                alert("Error loading dinner expense data. Please try again later.");
                updateSummaryCards(null);
                $('#tblData tbody').empty().append('<tr><td colspan="9" class="text-center">Error loading data.</td></tr>');
            }
        },
        "columns": [
            { "data": "id", "width": "5%" },
            { "data": "checkoutDate", "width": "10%" },
            { "data": "guestName", "width": "10%" },
            { "data": "chaletName", "width": "10%" },
            { "data": "dinnerName", "width": "10%" },
            { "data": "plateCount", "width": "5%", "className": "text-center" },
            {
                "data": "totalPrice",
                "width": "10%",
                "className": "text-end",
                "render": function (data) {
                    return currencyFormat.format(data);
                }
            },
            {
                "data": "totalExpense",
                "width": "10%",
                "className": "text-end",
                "render": function (data) {
                    return currencyFormat.format(data);
                }
            },
            {
                "data": "isPaid",
                "width": "10%",
                "render": function (data, type, row) {
                    if (data) {
                        return `<span class="badge bg-success">${currentCulture === 'ar' ? 'مدفوع' : 'Paid'}</span>
                                <br/><small>${row.paymentDate}</small>`;
                    } else {
                        return `<span class="badge bg-danger">${currentCulture === 'ar' ? 'غير مدفوع' : 'Unpaid'}</span>`;
                    }
                }
            }
        ],
        "order": [[1, "desc"]],
        "responsive": true,
        "scrollX": true
    });
}