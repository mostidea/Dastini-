


$(document).ready(function () {
    $('#addProductForm').submit(function (e) {
        e.preventDefault(); // Sayfa yenilemesini engelle
        var formData = new FormData(this);
        $.ajax({
            url: '/Products/AddProduct',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    $('#addProductModal').modal('hide'); // Modalı kapat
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
                        icon: 'warning',
                        title: 'Hata!',
                        text: response.message,
                        confirmButtonText: 'Tamam'
                    });
                }
            },
            error: function (response) {
                Swal.fire({
                    icon: 'error',
                    title: 'Hata!',
                    text: response,
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});

function deleteProduct(id) {
    swal({
        title: "Onayla",
        text: "Bu kaydı silmek istediğinizden emin misiniz?",
        icon: "warning",
        buttons: ["İptal", "Evet, Sil"],
        dangerMode: true
    }).then((isConfirmed) => {
        if (isConfirmed) {
            $.ajax({
                url: `/Products/DeleteProduct?id=${id}`, // id route parametresi olarak gönderiliyor
                type: 'get',
                contentType: 'application/json',
                success: function (data) {
                    if (data.succeeded) {
                        swal({
                            title: "Başarılı!",
                            text: data.message,
                            icon: "success",
                            button: "Tamam"
                        }).then(() => {
                            window.location.reload(); // Sayfayı yenile
                        });
                    } else {
                        swal({
                            title: "Hata!",
                            text: data.message,
                            icon: "error",
                            button: "Tamam"
                        });
                    }
                },
                error: function (data) {
                    swal({
                        title: "Hata!",
                        text: data.message,
                        icon: "error",
                        button: "Tamam"
                    });
                }
            });
        }
    });
}

function deleteImage(button) {
    const url = button.getAttribute("data-url");

    Swal.fire({
        text: "Bu resmi silmek istediğinizden emin misiniz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet, Sil",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(url, { method: 'GET' })
                .then(response => response.json())
                .then(data => {
                    Swal.fire({
                        text: data.succeeded ? data.message : "Resim silinirken bir hata oluştu: " + data.message,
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
}



$(document).ready(function () {
    $('#productUpdateForm').submit(function (e) {
        e.preventDefault(); // Sayfa yenilemesini engelle
        var formData = new FormData(this);
        $.ajax({
            url: '/Products/UpdateProduct', // Güncelleme işlemi için URL
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    Swal.fire("Bilgi!", response.message, "success").then(() => location.reload());
                } else {
                    Swal.fire("Uyarı!", response.message, "warning");
                }
            },
            error: function (response) {
                Swal.fire("Hata!", "Lütfen tekrar deneyin", "error");
            }
        });
    });
});





function setShowCaseImage(button) {
    const url = button.getAttribute("data-url");
    Swal.fire({
        text: "Bu resmi vitrin görseli yapmak istiyor musunuz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(url, { method: 'GET' })
                .then(response => response.json())
                .then(data => {
                    Swal.fire({
                        text: data.succeeded ? data.message : "İşlem sırasında bir hata oluştu: " + data.message,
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
}

