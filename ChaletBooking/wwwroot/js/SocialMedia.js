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
                    if (data.success) {
                        location.reload();
                        toastr.success(data.message);
                    } else {
                        toastr.error(data.message);
                    }
                }
            })
        }
    });
}