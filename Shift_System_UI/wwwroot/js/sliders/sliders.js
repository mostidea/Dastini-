

$(document).ready(function () {
    $('#addSliderForm').on('submit', function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        $.ajax({
            url: '/Panel/BannerSlider/AddSlider', // Backend'deki action
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    Swal.fire({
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
                Swal.fire({
                    icon: 'warning',
                    title: 'Hata!',
                    text: response.message,
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});


$(document).ready(function () {
    // Silme butonuna tıklama olayı
    $('#btnDeleteSlider').click(function () {
        var sliderId = $(this).data('id'); // Silinecek slider'ın ID'si

        Swal.fire({
            title: "Emin misiniz?",
            text: "Bu işlemi geri alamazsınız!",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        }).then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    url: '/Panel/BannerSlider/DeleteSlider?id=' + sliderId, // Backend'deki silme action
                    type: 'GET',
                    //data: { id: sliderId }, // Slider ID'sini gönder
                    success: function (response) {
                        if (response.succeeded) {
                            Swal.fire({
                                title: "Başarılı!",
                                text: response.message,
                                icon: "success",
                                button: "Tamam"
                            }).then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire({
                                title: "Hata!",
                                text: response.message,
                                icon: "error",
                                button: "Tamam"
                            });
                        }
                    },
                    error: function (response) {
                        Swal.fire({
                            icon: 'error',
                            title: 'Hata!',
                            text: "Bir hata oluştu. Lütfen tekrar deneyiniz.",
                            button: "Tamam"
                        });
                    }
                });
            }
        });
    });
});


$(document).ready(function () {
    // Silme butonuna tıklama olayı
    $('#btnDeleteBanner').click(function () {
        var bannerid = $(this).data('id'); // Silinecek slider'ın ID'si
        Swal.fire({
            title: "Emin misiniz?",
            text: "Banner ve bağlı sliderlar silinecektir!",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        }).then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    url: '/Panel/BannerSlider/DeleteBanner?id=' + bannerid,
                    type: 'GET',
                    success: function (response) {
                        if (response.succeeded) {
                            Swal.fire({
                                title: "Bilgi!",
                                text: response.message,
                                icon: "success",
                                button: "Tamam"
                            }).then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire({
                                title: "Uyarı!",
                                text: response.message,
                                icon: "error",
                                button: "Tamam"
                            });
                        }
                    },
                    error: function (response) {
                        Swal.fire({
                            icon: 'error',
                            title: 'Hata!',
                            text: "Bir hata oluştu. Lütfen tekrar deneyiniz.",
                            button: "Tamam"
                        });
                    }
                });
            }
        });
    });
});



$(document).ready(function () {
    $('#addBannerForm').on('submit', function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        $.ajax({
            url: '/Panel/BannerSlider/AddBanner',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    Swal.fire({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        location.reload();
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Hata!',
                        text: response.message
                    });
                }
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Hata!',
                    text: "Bir hata oluştu. Lütfen tekrar deneyiniz."
                });
            }
        });
    });

    $('#updateBannerForm').on('submit', function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        $.ajax({
            url: '/Panel/BannerSlider/UpdateBanner',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    Swal.fire({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        location.reload();
                    });
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Hata!',
                        text: response.message
                    });
                }
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Hata!',
                    text: "Bir hata oluştu. Lütfen tekrar deneyiniz."
                });
            }
        });
    });
});
