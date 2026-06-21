$(document).ready(function () {
    var dataTable;

    loadPaymentHistory();

    // Apply date filter button click
    $("#applyDateFilter").click(function () {
        dataTable.ajax.reload();
    });

    // Initialize DataTable with server-side processing
    function loadPaymentHistory() {
        if (dataTable) {
            dataTable.destroy();
        }

        dataTable = $('#tblData').DataTable({
            "processing": true,
            "serverSide": true,
            "ajax": {
                "url": "/Admin/DinnerExpense/GetPaymentHistory",
                "type": "GET",
                "data": function (d) {
                    d.startDate = $("#startDate").val();
                    d.endDate = $("#endDate").val();
                    d.dinnerOptionId = $("#filterDinnerOption").val();
                    d.chaletId = $("#filterChalet").val();
                    // Let DataTables handle pagination
                    d.page = (d.start / d.length) + 1;
                    d.pageSize = d.length;
                }
            },
            "columns": [
                {
                    "data": null,
                    "render": function (data, type, row, meta) {
                        return meta.row + meta.settings._iDisplayStart + 1;
                    },
                    "width": "5%"
                },
                {
                    "data": "payment.paymentDate",
                    "width": "12%"
                },
                {
                    "data": "payment.paymentMethod",
                    "width": "15%"
                },
                {
                    "data": "payment.paymentAmount",
                    "render": function (data) {
                        return formatCurrency(data);
                    },
                    "width": "12%"
                },
                {
                    "data": "totalDinnerCount",
                    "width": "10%"
                },
                {
                    "data": "totalPlateCount",
                    "width": "10%"
                },
                {
                    "data": "payment.addedBy",
                    "width": "12%"
                },
                {
                    "data": null,
                    "render": function (data) {
                        return `
                        <div class="btn-group" role="group">
                            <button class="btn btn-primary" onclick="viewPaymentDetails(${data.payment.id})">
                                <i class="bi bi-eye"></i> ${getLocalizedText('View')}
                            </button>
                            ${data.payment.receiptImagePath ?
                                `<button class="btn btn-info" onclick="viewReceipt('${data.payment.receiptImagePath}')">
                                    <i class="bi bi-file-earmark-image"></i> ${getLocalizedText('Receipt')}
                                </button>` : ''}
                        </div>`;
                    },
                    "width": "24%"
                }
            ],
            "language": getDataTableLocalization(),
            "responsive": true,
            "lengthMenu": [[10, 25, 50, 100], [10, 25, 50, 100]],
            "pageLength": 10,
            "order": [[1, "desc"]], // Order by payment date descending
            "dom": '<"top"lf>rt<"bottom"ip><"clear">'
        });
    }

    // DataTable language localization
    function getDataTableLocalization() {
        if (currentCulture === 'ar') {
            return {
                "emptyTable": "لا توجد بيانات متاحة في الجدول",
                "info": "عرض _START_ إلى _END_ من أصل _TOTAL_ مدخل",
                "infoEmpty": "عرض 0 إلى 0 من أصل 0 مدخل",
                "infoFiltered": "(منتقاة من مجموع _MAX_ مدخل)",
                "lengthMenu": "أظهر _MENU_ مدخلات",
                "loadingRecords": "جارٍ التحميل...",
                "processing": "جارٍ التحميل...",
                "search": "ابحث:",
                "zeroRecords": "لم يعثر على أية سجلات",
                "paginate": {
                    "first": "الأول",
                    "last": "الأخير",
                    "next": "التالي",
                    "previous": "السابق"
                },
                "aria": {
                    "sortAscending": ": تفعيل لترتيب العمود تصاعدياً",
                    "sortDescending": ": تفعيل لترتيب العمود تنازلياً"
                }
            };
        } else {
            return {
                "emptyTable": "No data available in table",
                "info": "Showing _START_ to _END_ of _TOTAL_ entries",
                "infoEmpty": "Showing 0 to 0 of 0 entries",
                "infoFiltered": "(filtered from _MAX_ total entries)",
                "lengthMenu": "Show _MENU_ entries",
                "loadingRecords": "Loading...",
                "processing": "Processing...",
                "search": "Search:",
                "zeroRecords": "No matching records found",
                "paginate": {
                    "first": "First",
                    "last": "Last",
                    "next": "Next",
                    "previous": "Previous"
                },
                "aria": {
                    "sortAscending": ": activate to sort column ascending",
                    "sortDescending": ": activate to sort column descending"
                }
            };
        }
    }
});

// View payment details modal
function viewPaymentDetails(paymentId) {
    $.ajax({
        url: `/Admin/DinnerExpense/GetPaymentDetails?paymentId=${paymentId}`,
        type: 'GET',
        dataType: 'json',
        success: function (data) {
            // Create modal dynamically
            let modalHtml = `
            <div class="modal fade" id="paymentDetailsModal" tabindex="-1" aria-labelledby="paymentDetailsModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-xl">
                    <div class="modal-content">
                        <div class="modal-header bg-primary text-white">
                            <h5 class="modal-title" id="paymentDetailsModalLabel">${getLocalizedText('Payment Details')}</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div class="row mb-4">
                                <div class="col-md-6">
                                    <h5>${getLocalizedText('Payment Information')}</h5>
                                    <table class="table table-bordered">
                                        <tbody>
                                            <tr>
                                                <th>${getLocalizedText('Payment Date')}</th>
                                                <td>${data.payment.paymentDate}</td>
                                            </tr>
                                            <tr>
                                                <th>${getLocalizedText('Payment Method')}</th>
                                                <td>${data.payment.paymentMethod || '-'}</td>
                                            </tr>
                                            <tr>
                                                <th>${getLocalizedText('Payment Amount')}</th>
                                                <td>${formatCurrency(data.payment.paymentAmount)}</td>
                                            </tr>
                                            <tr>
                                                <th>${getLocalizedText('Added By')}</th>
                                                <td>${data.payment.addedBy || '-'}</td>
                                            </tr>
                                            <tr>
                                                <th>${getLocalizedText('Payment Notes')}</th>
                                                <td>${data.payment.paymentNotes || '-'}</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>

                                <div class="col-md-6">
                                    <h5>${getLocalizedText('Summary')}</h5>
                                    <table class="table table-bordered">
                                        <tbody>
                                            <tr>
                                                <th>${getLocalizedText('Total Dinner Count')}</th>
                                                <td>${data.totalDinnerCount}</td>
                                            </tr>
                                            <tr>
                                                <th>${getLocalizedText('Total Items Count')}</th>
                                                <td>${data.totalPlateCount}</td>
                                            </tr>
                                            ${data.payment.receiptImagePath ?
                    `<tr>
                                                    <th>${getLocalizedText('Receipt')}</th>
                                                    <td>
                                                        <button class="btn btn-sm btn-info" onclick="viewReceipt('${data.payment.receiptImagePath}')">
                                                            <i class="bi bi-file-earmark-image"></i> ${getLocalizedText('View Receipt')}
                                                        </button>
                                                    </td>
                                                </tr>` : ''}
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            
                            <h5>${getLocalizedText('Dinner Expenses')}</h5>
                            <div class="table-responsive">
                                <table class="table table-striped table-bordered">
                                    <thead class="table-dark">
                                        <tr>
                                            <th>#</th>
                                            <th>${getLocalizedText('Dinner Option')}</th>
                                            <th>${getLocalizedText('Chalet')}</th>
                                            <th>${getLocalizedText('Guest')}</th>
                                            <th>${getLocalizedText('Items')}</th>
                                            <th>${getLocalizedText('Expense')}</th>
                                            <th>${getLocalizedText('Date')}</th>
                                        </tr>
                                    </thead>
                                    <tbody>`;

            data.dinnerExpenses.forEach((expense, index) => {
                modalHtml += `
                <tr>
                    <td>${index + 1}</td>
                    <td>${expense.dinnerName}</td>
                    <td>${expense.chaletName}</td>
                    <td>${expense.guestName}</td>
                    <td>${expense.plateCount}</td>
                    <td>${formatCurrency(expense.totalExpense)}</td>
                    <td>${expense.checkoutDate}</td>
                </tr>`;
            });

            modalHtml += `
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">${getLocalizedText('Close')}</button>
                            <button type="button" class="btn btn-danger" onclick="window.print()">
                                <i class="bi bi-printer"></i> ${getLocalizedText('Print')}
                            </button>
                        </div>
                    </div>
                </div>
            </div>`;

            // Remove any existing modal
            $("#paymentDetailsModal").remove();

            // Add modal to body
            $("body").append(modalHtml);

            // Show modal
            var modal = new bootstrap.Modal(document.getElementById('paymentDetailsModal'));
            modal.show();
        },
        error: function (xhr, status, error) {
            console.error("Error fetching payment details:", error);
            alert("Error loading payment details. Please try again.");
        }
    });
}

// View receipt image
function viewReceipt(imageUrl) {
    // Create modal dynamically
    let modalHtml = `
    <div class="modal fade" id="receiptImageModal" tabindex="-1" aria-labelledby="receiptImageModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="receiptImageModalLabel">${getLocalizedText('Receipt Image')}</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body text-center">
                    <img src="${imageUrl}" class="img-fluid" alt="Receipt Image">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">${getLocalizedText('Close')}</button>
                </div>
            </div>
        </div>
    </div>`;

    // Remove any existing modal
    $("#receiptImageModal").remove();

    // Add modal to body
    $("body").append(modalHtml);

    // Show modal
    var modal = new bootstrap.Modal(document.getElementById('receiptImageModal'));
    modal.show();
}

// For translating outside of document ready
function getLocalizedText(text) {
    if (currentCulture === 'ar') {
        const translations = {
            'View': 'عرض',
            'Receipt': 'إيصال',
            'Close': 'إغلاق',
            'Payment Details': 'تفاصيل الدفع',
            'Payment Information': 'معلومات الدفع',
            'Payment Date': 'تاريخ الدفع',
            'Payment Method': 'طريقة الدفع',
            'Added By': 'تمت الإضافة بواسطة',
            'Payment Amount': 'مبلغ الدفع',
            'Payment Notes': 'ملاحظات الدفع',
            'Summary': 'ملخص',
            'Total Dinner Count': 'إجمالي عدد الوجبات',
            'Total Items Count': 'إجمالي عدد الأصناف',
            'View Receipt': 'عرض الإيصال',
            'Receipt Image': 'صورة الإيصال',
            'Dinner Option': 'خيار العشاء',
            'Chalet': 'شاليه',
            'Guest': 'ضيف',
            'Items': 'أصناف',
            'Expense': 'تكلفة',
            'Date': 'تاريخ',
            'Dinner Expenses': 'نفقات العشاء',
            'Print': 'طباعة',
            'All': 'الكل'
        };
        return translations[text] || text;
    }
    return text;
}

// Format currency function outside document ready
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'OMR',
        minimumFractionDigits: 2
    }).format(amount);
}