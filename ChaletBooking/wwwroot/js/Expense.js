var dataTable;

$(document).ready(function () {
    // Clear date inputs initially since they're optional
    $('#startDate').val('');
    $('#endDate').val('');

    // Initialize DataTable
    initializeDataTable();

    // Filter button event
    $('#applyDateFilter').click(function () {
        $(this).data('filtered', true);
        dataTable.ajax.reload(function () {
            updateSummaryCards();
        });
    });

    // Category and Chalet filter change events
    $('#filterCategory, #filterChalet').change(function () {
        dataTable.ajax.reload(function () {
            updateSummaryCards();
        });
    });

    // Export buttons
    $('#exportExcel').click(function () {
        dataTable.buttons('.buttons-excel').trigger();
    });
    $('#exportPdf').click(function () {
        dataTable.buttons('.buttons-pdf').trigger();
    });

    // Handle receipt modal
    $(document).on('click', '.view-receipt', function () {
        var receiptUrl = $(this).data('url');
        $('#receiptImage').attr('src', receiptUrl);
        $('#receiptModal').modal('show');
    });
});

var isAdmin = String($('#tblData').data('is-admin')).toLowerCase() === "true";
function initializeDataTable() {
    dataTable = $('#tblData').DataTable({
        processing: true,
        serverSide: false,
        ajax: {
            url: '/Admin/Expense/GetAll',
            type: 'GET',
            dataSrc: 'data',
            data: function (d) {
                // Pass filter parameters from the form inputs
                // Only include date filters if dates are provided and filter button was clicked
                if ($('#applyDateFilter').data('filtered') && $('#startDate').val() && $('#endDate').val()) {
                    d.startDate = $('#startDate').val();
                    d.endDate = $('#endDate').val();
                } else {
                    // Don't send date parameters for initial load or if dates are empty
                    d.startDate = null;
                    d.endDate = null;
                }
                d.categoryId = $('#filterCategory').val();
                d.chaletId = $('#filterChalet').val();
                return d;
            }
        },
        // Removed legacy dom to use DataTables 2 layout
        buttons: [
            {
                extend: 'excel',
                text: '<i class="bi bi-file-excel"></i> Excel',
                className: 'btn btn-success buttons-excel d-none',
                title: 'Expenses Report',
                exportOptions: { columns: [0, 1, 2, 3, 4, 5, 6, 7] }
            },
            {
                extend: 'pdf',
                text: '<i class="bi bi-file-pdf"></i> PDF',
                className: 'btn btn-danger buttons-pdf d-none',
                title: 'Expenses Report',
                exportOptions: { columns: [0, 1, 2, 3, 4, 5, 6, 7] }
            }
        ],
        columns: [
            {
                // Counter column (index + 1)
                data: null,
                render: function (data, type, row, meta) {
                    return meta.row + 1;
                }
            },
            {
                // Date
                data: 'date',
                render: function (data) {
                    var date = new Date(data);
                    return date.toLocaleDateString();
                }
            },
            {
                // Amount with currency
                data: 'amount',
                render: function (data) {
                    return parseFloat(data).toFixed(2) + ' OMR';
                }
            },
            {
                // Category name based on culture
                data: null,
                render: function (data) {
                    return currentCulture === 'ar' ? data.category.nameAr : data.category.name;
                }
            },
            {
                // Description
                data: null,
                render: function (data) {
                    return data.description || '';
                }
            },
            {
                // Payment Method with culture-aware display
                data: 'paymentMethod',
                render: function (data) {
                    if (currentCulture === 'ar') {
                        return data === 'Cash' ? 'نقداً' : 'بطاقة';
                    }
                    return data;
                }
            },
            {
                // Added By field
                data: 'addedBy'
            },
            {
                // Chalet name based on culture
                data: null,
                render: function (data) {
                    if (data.chalet) {
                        return currentCulture === 'ar' ? data.chalet.nameAr : data.chalet.name;
                    }
                    return currentCulture === 'ar' ? 'نفقة عامة' : 'General Expense';
                }
            },
            {
                // Receipt image
                data: 'receiptUrl',
                render: function (data) {
                    if (data) {
                        return '<button class="btn btn-sm btn-info view-receipt" data-url="' + data + '">' +
                            '<i class="bi bi-image"></i> ' + (currentCulture === 'ar' ? 'عرض الإيصال' : 'View Receipt') +
                            '</button>';
                    }
                    return '<span class="text-muted">' + (currentCulture === 'ar' ? 'لا يوجد إيصال' : 'No Receipt') + '</span>';
                }
            },
            {
                // Actions column
                data: 'id',
                render: function (data) {
                    if (isAdmin) {
                        return `
                        <div class="w-75 btn-group" role="group">
                            <a href="/Admin/Expense/Upsert?id=${data}" class="btn btn-sm btn-outline-primary mx-2">
                                <i class="bi bi-pencil-square"></i>
                            </a>
                            <a onClick="Delete('/Admin/Expense/Delete/${data}')" class="btn btn-sm btn-outline-danger mx-2">
                                <i class="bi bi-trash"></i>
                            </a>
                        </div>
                    `;
                    }
                }
            }
        ],
        initComplete: function () {
            updateSummaryCards();
        },
        footerCallback: function (row, data, start, end, display) {
            var api = this.api();

            // Calculate total of amount column
            var total = api
                .column(2, { search: 'applied' })
                .data()
                .reduce(function (a, b) {
                    return parseFloat(a) + parseFloat(b);
                }, 0);

            // Update the total in the footer
            $(api.column(2).footer()).html(total.toFixed(2) + ' OMR');
        }
    });
}

function updateSummaryCards() {
    // Get the filtered data from the table
    var filteredData = dataTable.rows({ search: 'applied' }).data().toArray();

    // Calculate total expenses
    var totalAmount = filteredData.reduce(function (sum, expense) {
        return sum + parseFloat(expense.amount);
    }, 0);

    // Calculate this month's expenses
    var now = new Date();
    var thisMonth = now.getMonth();
    var thisYear = now.getFullYear();

    var thisMonthTotal = filteredData.reduce(function (sum, expense) {
        var expenseDate = new Date(expense.date);
        if (expenseDate.getMonth() === thisMonth && expenseDate.getFullYear() === thisYear) {
            return sum + parseFloat(expense.amount);
        }
        return sum;
    }, 0);

    // Count total expense items
    var expenseCount = filteredData.length;

    // Calculate general expenses (not linked to chalets)
    var generalExpenses = filteredData.filter(function (expense) {
        return !expense.chaletId;
    }).length;

    // Update summary cards
    $('#totalExpenses').text(totalAmount.toFixed(2) + ' OMR');
    $('#thisMonthExpenses').text(thisMonthTotal.toFixed(2) + ' OMR');
    $('#expensesCount').text(expenseCount);
    $('#generalExpensesAmount').text(generalExpenses);
}

function Delete(url) {
    Swal.fire({
        title: currentCulture === 'ar' ? 'هل أنت متأكد؟' : 'Are you sure?',
        text: currentCulture === 'ar' ? 'لا يمكن التراجع عن هذا الإجراء!' : 'You won\'t be able to revert this!',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: currentCulture === 'ar' ? 'نعم، احذفه!' : 'Yes, delete it!',
        cancelButtonText: currentCulture === 'ar' ? 'إلغاء' : 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (data) {
                    if (data.success) {
                        dataTable.ajax.reload();
                        updateSummaryCards();

                        Swal.fire(
                            currentCulture === 'ar' ? 'تم الحذف!' : 'Deleted!',
                            currentCulture === 'ar' ? 'تم حذف البند بنجاح.' : 'The item has been deleted.',
                            'success'
                        );
                    } else {
                        Swal.fire(
                            currentCulture === 'ar' ? 'خطأ!' : 'Error!',
                            data.message,
                            'error'
                        );
                    }
                }
            });
        }
    });
}