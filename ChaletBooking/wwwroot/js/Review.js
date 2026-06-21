var dataTable;

$(document).ready(function () {
    loadDataTables('');

    $('#filterStatus').on('change', function () {
        dataTable.destroy();
        loadDataTables(this.value);
    });
});

function loadDataTables(status) {
    const isAr = document.documentElement.lang === 'ar';

    var url = '/Admin/Review/GetAll';
    if (status) url += '?status=' + encodeURIComponent(status);

    dataTable = $('#tblData').DataTable({
        ajax: { url: url, type: 'GET', dataSrc: 'data' },
        columns: [
            {
                data: 'chaletName',
                render: function (data, type, row) { return isAr ? row.chaletNameAr : row.chaletName; }
            },
            { data: 'guestName' },
            {
                data: 'rating',
                render: function (data) {
                    let stars = '';
                    for (let i = 1; i <= 5; i++) {
                        stars += i <= data
                            ? '<i class="bi bi-star-fill text-warning"></i>'
                            : '<i class="bi bi-star text-muted"></i>';
                    }
                    return stars;
                }
            },
            { data: 'reviewText' },
            {
                data: 'sentimentLabel',
                render: function (data) {
                    if (!data) return '<span class="text-muted">—</span>';
                    const cls = data === 'Positive' ? 'bg-success' : data === 'Negative' ? 'bg-danger' : 'bg-secondary';
                    return `<span class="badge ${cls}">${data}</span>`;
                }
            },
            {
                data: 'status',
                render: function (data) {
                    const cls = data === 'Approved' ? 'bg-success' : data === 'Rejected' ? 'bg-danger' : 'bg-warning text-dark';
                    return `<span class="badge ${cls}">${data}</span>`;
                }
            },
            { data: 'createdAt' },
            {
                data: 'id',
                render: function (data) {
                    return `<a href="/Admin/Review/Details?id=${data}" class="btn btn-outline-primary btn-sm">
                                <i class="bi bi-eye"></i>
                            </a>
                            <a onclick="deleteReview('/Admin/Review/Delete?id=${data}')" class="btn btn-outline-danger btn-sm">
                                <i class="bi bi-trash-fill"></i>
                            </a>`;
                },
                orderable: false
            }
        ],
        order: [[6, 'desc']]
    });
}

function deleteReview(url) {
    const isAr = document.documentElement.lang === 'ar';
    Swal.fire({
        title: isAr ? 'هل أنت متأكد؟' : 'Are you sure?',
        text: isAr ? 'سيتم حذف المراجعة نهائياً.' : 'This review will be permanently deleted.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#ef4444',
        confirmButtonText: isAr ? 'نعم، احذفها!' : 'Yes, delete it!',
        cancelButtonText: isAr ? 'إلغاء' : 'Cancel'
    }).then(result => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (data) {
                    dataTable.ajax.reload();
                    toastr.success(data.message);
                },
                error: function () {
                    toastr.error(isAr ? 'فشل الحذف.' : 'Delete failed.');
                }
            });
        }
    });
}
