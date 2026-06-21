var dataTable;

$(document).ready(function () {
    loadDataTables();
});

function loadDataTables() {
    const isAr = document.documentElement.lang === 'ar';
    dataTable = $('#tblData').DataTable({
        "ajax": { url: '/Admin/MainAmenity/Getall' },

        "columns": [
            { data: 'id', "width": "10%" },
            {
                data: 'name', "width": "25%",
                "render": function (data, type, row) { return isAr ? row.nameAr : row.name; }
            },
            {
                data: 'nameAr', "width": "20%",
                "render": function (data, type, row) { return isAr ? row.name : row.nameAr; }
            },
            {
                data: 'iconClass', "width": "20%",
                "render": function (data) {
                    if (!data) return '<span class="text-muted">—</span>';
                    return `<i class="${data}" title="${data}"></i> <small class="text-muted ms-1">${data}</small>`;
                }
            },
            {
                data: 'id',
                "render": function (data) {
                    return `<div class="w-100 btn-group" role="group">
                                <a href="/Admin/mainamenity/upsert?id=${data}" class="btn btn-outline-primary btn-sm mx-2"><i class="bi bi-pencil-square"></i></a>
                                <a onClick=Delete('/Admin/mainamenity/delete?id=${data}') class="btn btn-outline-danger btn-sm mx-2"><i class="bi bi-trash-fill"></i></a>
                            </div>`
                },
                "width": "20%"
            }
        ]
    });
}


function Delete(url) {
    const isAr = document.documentElement.lang === 'ar';
    Swal.fire({
        title: isAr ? "هل أنت متأكد؟" : "Are you sure?",
        text: isAr ? "لن تتمكن من التراجع عن هذا!" : "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: isAr ? "نعم، احذفه!" : "Yes, delete it!",
        cancelButtonText: isAr ? "إلغاء" : "Cancel"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (data) {
                    dataTable.ajax.reload();
                    toastr.success(data.message);
                }
            })
        }
    });
}
