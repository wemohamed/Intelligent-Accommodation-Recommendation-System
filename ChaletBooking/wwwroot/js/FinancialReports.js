let trendsChart = null;

$(document).ready(function () {
    // Set default date range (current month)
    const now = new Date();
    const firstDayOfMonth = new Date(now.getFullYear(), now.getMonth(), 1);
    const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());

    $('#startDate').val(formatDateForInput(firstDayOfMonth));
    $('#endDate').val(formatDateForInput(today));

    // Initial load
    loadFinancialData();

    // Apply filters button
    $('#applyFilters').click(function () {
        loadFinancialData();
    });

    // Category filter for expense details
    $('#filterCategory').change(function () {
        loadExpenseDetails();
    });

    // Load revenue details when tab is shown
    $('#revenue-tab').on('shown.bs.tab', function () {
        loadRevenueDetails();
    });

    // Load expense details when tab is shown
    $('#expenses-tab').on('shown.bs.tab', function () {
        loadExpenseDetails();
    });

    // Load trends when tab is shown
    $('#trends-tab').on('shown.bs.tab', function () {
        if (trendsChart) {
            trendsChart.update();
        }
    });
});

function formatDateForInput(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

function loadFinancialData() {
    const startDate = $('#startDate').val();
    const endDate = $('#endDate').val();
    const chaletId = $('#filterChalet').val();

    // Show loading indicators
    showLoading();

    $.ajax({
        url: '/Admin/FinancialReports/GetFinancialStats',
        type: 'GET',
        data: { startDate, endDate, chaletId },
        success: function (response) {
            if (response.success) {
                updateSummaryCards(response);
                updateOverviewTables(response);
                updateTrendsChart(response.monthlyData);
                updatePeriodDisplay(response.periodStart, response.periodEnd);
            } else {
                showError(response.error || 'Error loading financial data');
            }
        },
        error: function (xhr, status, error) {
            console.error('Error loading financial data:', error);
            showError('An error occurred while loading financial data');
        }
    });
}

function showLoading() {
    $('#totalRevenue, #totalExpenses, #netProfit, #averageBooking').html('<i class="fas fa-spinner fa-spin"></i>');
}

function updateSummaryCards(data) {
    // Update main summary cards
    $('#totalRevenue').text(formatCurrency(data.totalRevenue));
    $('#totalBookings').text(data.totalBookings + (currentCulture === 'ar' ? ' حجز' : ' Bookings'));

    $('#totalExpenses').text(formatCurrency(data.totalExpenses));
    $('#totalExpenseItems').text(data.totalExpenseItems + (currentCulture === 'ar' ? ' بند' : ' Items'));

    $('#netProfit').text(formatCurrency(data.netProfit));
    $('#profitMargin').text(data.profitMargin.toFixed(1) + (currentCulture === 'ar' ? '٪ هامش' : '% Margin'));

    $('#averageBooking').text(formatCurrency(data.averageBookingValue));
}

function updateOverviewTables(data) {
    // Revenue by Chalet
    let revenueByChaletHtml = '';
    if (data.revenueByChalet && data.revenueByChalet.length > 0) {
        data.revenueByChalet.forEach(item => {
            revenueByChaletHtml += `
                <tr>
                    <td>${item.chaletName}</td>
                    <td class="text-end fw-bold">${formatCurrency(item.revenue)}</td>
                    <td class="text-end">${item.bookingCount}</td>
                </tr>
            `;
        });
    } else {
        revenueByChaletHtml = `
            <tr>
                <td colspan="3" class="text-center text-muted">
                    ${currentCulture === 'ar' ? 'لا توجد بيانات' : 'No data available'}
                </td>
            </tr>
        `;
    }
    $('#revenueByChaletBody').html(revenueByChaletHtml);

    // Expenses by Category
    let expensesByCategoryHtml = '';
    if (data.expensesByCategory && data.expensesByCategory.length > 0) {
        data.expensesByCategory.forEach(item => {
            expensesByCategoryHtml += `
                <tr>
                    <td>${item.categoryName}</td>
                    <td class="text-end fw-bold">${formatCurrency(item.amount)}</td>
                    <td class="text-end">${item.itemCount}</td>
                </tr>
            `;
        });
    } else {
        expensesByCategoryHtml = `
            <tr>
                <td colspan="3" class="text-center text-muted">
                    ${currentCulture === 'ar' ? 'لا توجد بيانات' : 'No data available'}
                </td>
            </tr>
        `;
    }
    $('#expensesByCategoryBody').html(expensesByCategoryHtml);

    // Expenses by Chalet
    $('#generalExpensesAmount').text(formatCurrency(data.generalExpenses));
    $('#generalExpensesItems').text(data.generalExpenseItems);

    let expensesByChaletHtml = '';
    if (data.expensesByChalet && data.expensesByChalet.length > 0) {
        data.expensesByChalet.forEach(item => {
            expensesByChaletHtml += `
                <tr>
                    <td>${item.chaletName}</td>
                    <td class="text-end fw-bold">${formatCurrency(item.amount)}</td>
                    <td class="text-end">${item.itemCount}</td>
                </tr>
            `;
        });
    } else {
        expensesByChaletHtml = `
            <tr>
                <td colspan="3" class="text-center text-muted">
                    ${currentCulture === 'ar' ? 'لا توجد بيانات' : 'No data available'}
                </td>
            </tr>
        `;
    }
    $('#expensesByChaletBody').html(expensesByChaletHtml);
}

function updateTrendsChart(monthlyData) {
    const ctx = document.getElementById('trendsChart');

    if (!monthlyData || monthlyData.length === 0) {
        return;
    }

    const labels = monthlyData.map(d => d.month);
    const revenueData = monthlyData.map(d => d.revenue);
    const expenseData = monthlyData.map(d => d.expenses);
    const profitData = monthlyData.map(d => d.profit);

    // Destroy previous chart if exists
    if (trendsChart) {
        trendsChart.destroy();
    }

    trendsChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [
                {
                    label: currentCulture === 'ar' ? 'الإيرادات' : 'Revenue',
                    data: revenueData,
                    borderColor: 'rgb(75, 192, 192)',
                    backgroundColor: 'rgba(75, 192, 192, 0.1)',
                    tension: 0.4,
                    fill: true
                },
                {
                    label: currentCulture === 'ar' ? 'المصروفات' : 'Expenses',
                    data: expenseData,
                    borderColor: 'rgb(255, 99, 132)',
                    backgroundColor: 'rgba(255, 99, 132, 0.1)',
                    tension: 0.4,
                    fill: true
                },
                {
                    label: currentCulture === 'ar' ? 'صافي الربح' : 'Net Profit',
                    data: profitData,
                    borderColor: 'rgb(54, 162, 235)',
                    backgroundColor: 'rgba(54, 162, 235, 0.1)',
                    tension: 0.4,
                    fill: true
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                legend: {
                    position: 'top',
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            let label = context.dataset.label || '';
                            if (label) {
                                label += ': ';
                            }
                            label += formatCurrency(context.parsed.y);
                            return label;
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: function (value) {
                            return 'OMR ' + value.toFixed(0);
                        }
                    }
                }
            }
        }
    });
}

function loadRevenueDetails() {
    const startDate = $('#startDate').val();
    const endDate = $('#endDate').val();
    const chaletId = $('#filterChalet').val();

    $('#revenueDetailsBody').html(`
        <tr>
            <td colspan="9" class="text-center text-muted">
                <i class="fas fa-spinner fa-spin me-2"></i>
                ${currentCulture === 'ar' ? 'جاري التحميل...' : 'Loading...'}
            </td>
        </tr>
    `);

    $.ajax({
        url: '/Admin/FinancialReports/GetRevenueBreakdown',
        type: 'GET',
        data: { startDate, endDate, chaletId },
        success: function (response) {
            if (response.success) {
                let html = '';
                if (response.data && response.data.length > 0) {
                    response.data.forEach(item => {
                        html += `
                            <tr>
                                <td>${item.id}</td>
                                <td>${item.chaletName}</td>
                                <td>${item.guestName}</td>
                                <td>${item.checkInDate}</td>
                                <td>${item.checkOutDate}</td>
                                <td class="text-center">${item.nights}</td>
                                <td class="text-end">${formatCurrency(item.totalPrice)}</td>
                                <td class="text-end">${formatCurrency(item.securityDeposit)}</td>
                                <td class="text-end fw-bold">${formatCurrency(item.netRevenue)}</td>
                            </tr>
                        `;
                    });
                } else {
                    html = `
                        <tr>
                            <td colspan="9" class="text-center text-muted">
                                ${currentCulture === 'ar' ? 'لا توجد بيانات' : 'No data available'}
                            </td>
                        </tr>
                    `;
                }
                $('#revenueDetailsBody').html(html);
                $('#revenueDetailsTotal').text(formatCurrency(response.totalRevenue));
            }
        },
        error: function (xhr, status, error) {
            console.error('Error loading revenue details:', error);
            $('#revenueDetailsBody').html(`
                <tr>
                    <td colspan="9" class="text-center text-danger">
                        ${currentCulture === 'ar' ? 'حدث خطأ أثناء تحميل البيانات' : 'Error loading data'}
                    </td>
                </tr>
            `);
        }
    });
}

function loadExpenseDetails() {
    const startDate = $('#startDate').val();
    const endDate = $('#endDate').val();
    const chaletId = $('#filterChalet').val();
    const categoryId = $('#filterCategory').val();

    $('#expenseDetailsBody').html(`
        <tr>
            <td colspan="7" class="text-center text-muted">
                <i class="fas fa-spinner fa-spin me-2"></i>
                ${currentCulture === 'ar' ? 'جاري التحميل...' : 'Loading...'}
            </td>
        </tr>
    `);

    $.ajax({
        url: '/Admin/FinancialReports/GetExpenseBreakdown',
        type: 'GET',
        data: { startDate, endDate, chaletId, categoryId },
        success: function (response) {
            if (response.success) {
                let html = '';
                if (response.data && response.data.length > 0) {
                    response.data.forEach(item => {
                        html += `
                            <tr>
                                <td>${item.date}</td>
                                <td class="text-end fw-bold">${formatCurrency(item.amount)}</td>
                                <td>${item.categoryName}</td>
                                <td>${item.chaletName}</td>
                                <td>${item.description || '-'}</td>
                                <td>${item.paymentMethod}</td>
                                <td>${item.addedBy}</td>
                            </tr>
                        `;
                    });
                } else {
                    html = `
                        <tr>
                            <td colspan="7" class="text-center text-muted">
                                ${currentCulture === 'ar' ? 'لا توجد بيانات' : 'No data available'}
                            </td>
                        </tr>
                    `;
                }
                $('#expenseDetailsBody').html(html);
                $('#expenseDetailsTotal').text(formatCurrency(response.totalExpenses));
            }
        },
        error: function (xhr, status, error) {
            console.error('Error loading expense details:', error);
            $('#expenseDetailsBody').html(`
                <tr>
                    <td colspan="7" class="text-center text-danger">
                        ${currentCulture === 'ar' ? 'حدث خطأ أثناء تحميل البيانات' : 'Error loading data'}
                    </td>
                </tr>
            `);
        }
    });
}

function updatePeriodDisplay(startDate, endDate) {
    $('#periodDisplay').text(`${startDate} - ${endDate}`);
}

function formatCurrency(amount) {
    return 'OMR ' + parseFloat(amount).toFixed(2);
}

function showError(message) {
    Swal.fire({
        icon: 'error',
        title: currentCulture === 'ar' ? 'خطأ' : 'Error',
        text: message
    });
}