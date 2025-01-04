$(document).ready(function () {
    $('#addSliderForm').on('submit', function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        $.ajax({
            url: '/BannerSlider/AddSlider', // Backend'deki action
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    swal({
                        title: "Bilgi!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        location.reload();
                    });

                } else {
                    alert(response.message);
                }
            },
            error: function (response) {
                swal({
                    icon: 'warning',
                    title: 'Hata!',
                    text: response.message,
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});