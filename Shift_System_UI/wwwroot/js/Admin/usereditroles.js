document.getElementById('userEditRolesForm').addEventListener('submit', function (e) {
    e.preventDefault();
    var form = $(this);
    $.ajax({
        url: '@Url.Action("UserEditRoles")',
        type: 'POST',
        data: form.serialize(),
        success: function (response) {
            if (response.success) {
                swal({
                    title: "Başarılı!",
                    text: response.message,
                    icon: "success",
                    button: "Tamam"
                }).then(() => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Hata!",
                    text: response.message,
                    icon: "error",
                    button: "Tamam"
                });
            }
        },
        error: function () {
            swal({
                title: "Hata!",
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
        }
    });
});