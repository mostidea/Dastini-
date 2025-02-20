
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

$(document).ready(function () {
    // Slider Silme Butonuna Tıklama Olayı
    $('#btnDeleteSlider').click(function () {
        var sliderId = $(this).data('id'); // Silinecek slider'ın ID'si
        var url = '/Panel/BannerSlider/DeleteSlider?id=' + sliderId;

        Swal.fire({
            text: "Bu sliderı silmek istediğinizden emin misiniz?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Evet, Sil",
            cancelButtonText: "İptal"
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(url, { method: 'GET' })
                    .then(response => response.json())
                    .then(data => {
                        Swal.fire({
                            text: data.message,
                            icon: data.succeeded ? "success" : "error",
                            confirmButtonText: "Tamam"
                        }).then(() => {
                            if (data.succeeded) window.location.reload();
                        });
                    })
                    .catch(() => {
                        Swal.fire({
                            text: "Beklenmeyen bir hata oluştu.",
                            icon: "error",
                            confirmButtonText: "Tamam"
                        });
                    });
            }
        });
    });

    // Banner Silme Butonuna Tıklama Olayı
    $('#btnDeleteBanner').click(function () {
        var bannerId = $(this).data('id'); // Silinecek banner'ın ID'si
        var url = '/Panel/BannerSlider/DeleteBanner?id=' + bannerId;

        Swal.fire({
            text: "Bu bannerı ve bağlı sliderları silmek istediğinizden emin misiniz?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Evet, Sil",
            cancelButtonText: "İptal"
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(url, { method: 'GET' })
                    .then(response => response.json())
                    .then(data => {
                        Swal.fire({
                            text: data.message,
                            icon: data.succeeded ? "success" : "error",
                            confirmButtonText: "Tamam"
                        }).then(() => {
                            if (data.succeeded) window.location.reload();
                        });
                    })
                    .catch(() => {
                        Swal.fire({
                            text: "Beklenmeyen bir hata oluştu.",
                            icon: "error",
                            confirmButtonText: "Tamam"
                        });
                    });
            }
        });
    });
});

