$(document).ready(function () {
    $('#submitButton').on('click', function () {
        var formData = $('#createUserForm').serialize();
        $.ajax({
            url: '/Admin/CreateUser', // Backend URL
            type: 'POST',
            data: formData,
            success: function (response) {
                if (response.success) {
                    swal({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        window.location.reload();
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
});