$(document).ready(function () {
    // Initialize variables
    let dataTable;
    let selectedRows = [];

    // Format currency based on culture
    function formatCurrency(amount) {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'OMR',
            minimumFractionDigits: 2
        }).format(amount);
    }

    // Initialize DataTable
    loadDataTable();

    // Update summary cards
    updateSummaryCards();

    // Add event listeners for filter changes
    $('#filterDinnerOption, #filterChalet, #filterPaymentStatus').change(function () {
        dataTable.ajax.reload();
        updateSummaryCards();
    });

    // Apply date filter
    $('#applyDateFilter').click(function () {
        dataTable.ajax.reload();
        updateSummaryCards();
    });

    // Select all checkbox
    $('#selectAll').change(function () {
        const isChecked = $(this).prop('checked');

        // Select/deselect all checkboxes in the table
        $('.row-checkbox').prop('checked', isChecked);

        if (isChecked) {
            // If checked, add all IDs to selectedRows
            selectedRows = [];
            dataTable.rows().every(function () {
                const data = this.data();
                if (!data.isPaid) {
                    selectedRows.push(data.id);
                }
            });
        } else {
            // If unchecked, clear selectedRows
            selectedRows = [];
        }

        // Update UI based on selection
        updateSelectedUI();
    });

    // Handle row checkbox clicks for row selection
    $('#tblData tbody').on('change', '.row-checkbox', function () {
        const rowId = $(this).val();

        if ($(this).prop('checked')) {
            // Add to selected rows if not already present
            if (!selectedRows.includes(parseInt(rowId))) {
                selectedRows.push(parseInt(rowId));
            }
        } else {
            // Remove from selected rows
            selectedRows = selectedRows.filter(id => id !== parseInt(rowId));

            // Uncheck "Select All" checkbox
            $('#selectAll').prop('checked', false);
        }

        // Update UI based on selection
        updateSelectedUI();
    });

    // Process selected payments button
    $('#processSelectedPayments').click(function () {
        if (selectedRows.length > 0) {
            // Set the selected IDs in the hidden field
            $('#selectedDinnerIds').val(selectedRows.join(','));

            // Submit the form
            window.location.href = `/Admin/DinnerExpense/ProcessPayment?selectedIds=${selectedRows.join(',')}`;
        }
    });

    // Update UI based on selected rows
    function updateSelectedUI() {
        if (selectedRows.length > 0) {
            $('#processSelectedPayments').prop('disabled', false);
        } else {
            $('#processSelectedPayments').prop('disabled', true);
        }
    }

    // Load DataTable with data
    function loadDataTable() {
        dataTable = $('#tblData').DataTable({
            ajax: {
                url: '/Admin/DinnerExpense/GetUnpaidDinnerExpenses',
                data: function (d) {
                    return {
                        startDate: $('#startDate').val(),
                        endDate: $('#endDate').val(),
                        chaletId: $('#filterChalet').val(),
                        dinnerOptionId: $('#filterDinnerOption').val(),
                        paymentStatus: $('#filterPaymentStatus').val()
                    };
                },
                dataSrc: function (response) {
                    // Calculate table total
                    $('#tableTotalAmount').text(formatCurrency(response.totalExpenseAmount));

                    return response.data;
                    
                }
            },
            columnDefs: [
                { orderable: false, targets: [0] },

                { className: 'text-center', targets: [1, 6, 8] }
            ],
            columns: [
                {
                    data: 'id',
                    width: '5%',
                    render: function (data, type, row) {
                        const disabled = row.isPaid ? 'disabled' : '';
                        return `<div class="form-check">
                                    <input class="form-check-input row-checkbox" type="checkbox" value="${data}" ${disabled}>
                                </div>`;
                    }
                },
                {
                    data: null,
                    width: '5%',
                    render: function (data, type, row, meta) {
                        return meta.row + 1;
                    }
                },
                {
                    data: 'checkoutDate',
                    width: '10%',
                    render: function (data) {
                        return formatDate(data);
                    }
                },
                { data: 'guestName', width: '15%' },
                { data: 'chaletName', width: '10%' },
                { data: 'dinnerName', width: '15%' },
                { data: 'plateCount', width: '10%' },
                {
                    data: 'totalExpense',
                    width: '10%',
                    render: function (data) {
                        return formatCurrency(data);
                    }
                },
                {
                    data: 'isPaid',
                    width: '10%',
                    render: function (data, type, row) {
                        if (data) {
                            return `<span class="badge bg-success">${currentCulture === 'ar' ? 'مدفوع' : 'Paid'}</span>
                                   <br/><small>${formatDate(row.paymentDate)}</small>`;
                        } else {
                            return `<span class="badge bg-danger">${currentCulture === 'ar' ? 'غير مدفوع' : 'Unpaid'}</span>`;
                        }
                    }
                }
            ],
            language: {
                url: currentCulture === 'ar' ? '//cdn.datatables.net/plug-ins/1.13.4/i18n/ar.json' : ''
            },
            order: [[2, 'desc']], // Order by checkout date descending
            responsive: true,
            lengthMenu: [[10, 25, 50, -1], [10, 25, 50, "All"]],
            // Removed legacy dom to use DataTables 2 layout
            buttons: [
                'copy', 'csv', 'excel', 'pdf', 'print'
            ]
        });

        // Individual process payment button
        $('#tblData tbody').on('click', '.process-payment', function () {
            const id = $(this).data('id');
            window.location.href = `/Admin/DinnerExpense/ProcessPayment?selectedIds=${id}`;
        });
    }

    // Format date based on culture
    function formatDate(dateString) {
        if (!dateString) return '';

        const date = new Date(dateString);
        if (isNaN(date)) return dateString;

        return date.toLocaleDateString('en-US');
    }

    // Update summary cards with the latest data
    function updateSummaryCards() {
        $.ajax({
            url: '/Admin/DinnerExpense/GetSummary',
            data: {
                startDate: $('#startDate').val(),
                endDate: $('#endDate').val()
            },
            success: function (response) {
                // Update summary cards with the data
                $('#totalDinnerExpenses').text(formatCurrency(response.totalExpenseAmount));
                $('#totalPaidAmount').text(formatCurrency(response.totalPaidAmount));
                $('#totalUnpaidAmount').text(formatCurrency(response.totalUnpaidAmount));
                $('#paidPercentage').text(Math.round(response.paidPercentage) + '%');
            }
        });
    }
});