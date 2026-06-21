var dataTable;

$(document).ready(function () {
    loadDataTables();
});

function loadDataTables() {
    var isAdmin = $('#tblData').data('is-admin') === "True";

    dataTable = $('#tblData').DataTable({
        "ajax": {
            url: '/Admin/Chalet/GetChalets',
            type: 'GET',
            dataSrc: 'data'
        },
        "columns": [
            { data: 'name', "width": "20%" },
            { data: 'nameAr', "width": "20%" },
            { data: 'weekdayPrice', "width": "10%" },
            { data: 'area', "width": "10%" },
            { data: 'capacity', "width": "15%" },
            {
                data: 'id',
                "render": function (data) {
                    if (isAdmin) {
                        return `<div class="w-100 btn-group" role="group">
                                <a href="/Admin/Chalet/Upsert?id=${data}" class="btn btn-outline-primary btn-sm mx-2"><i class="bi bi-pencil-square"></i></a>
                                <a onClick=Delete('/Admin/Chalet/Delete?id=${data}') class="btn btn-outline-danger btn-sm mx-2"><i class="bi bi-trash-fill"></i></a>
                            </div>`;
                    }
                    else {
                        return `<div>
                                </div>`;
                    }
                },
                "width": "25%"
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
