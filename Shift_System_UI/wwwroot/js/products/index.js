
$(document).ready(function () {
    // DataTable Başlatma
    $('#productsTable').DataTable();
});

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
                        icon: 'warning',
                        title: 'Hata!',
                        text: response.message,
                        confirmButtonText: 'Tamam'
                    });
                }
            },
            error: function (response) {
                swal({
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
    const url = button.getAttribute("data-url"); // Silme URL'sini al

    swal({
        title: "Onayla",
        text: "Bu resmi silmek istediğinizden emin misiniz?",
        icon: "warning",
        buttons: ["İptal", "Evet, Sil"],
        dangerMode: true
    }).then((isConfirmed) => {
        if (isConfirmed) {
            // Kullanıcı onay verdiyse AJAX isteğini gönder
            fetch(url, {
                method: 'GET'
            })
                .then(response => response.json())
                .then(data => {
                    if (data.succeeded) {
                        swal({
                            title: "Bilgi",
                            text: data.message,
                            icon: "success",
                            button: "Tamam"
                        }).then(() => {
                            window.location.reload();
                        });
                    } else {
                        swal({
                            title: "Hata!",
                            text: "Resim silinirken bir hata oluştu: " + data.message,
                            icon: "error",
                            button: "Tamam"
                        });
                    }
                })
                .catch(error => {
                    console.error('Hata:', error);
                    swal({
                        title: "Hata!",
                        text: "Beklenmeyen bir hata oluştu.",
                        icon: "error",
                        button: "Tamam"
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
                    swal({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        window.location.reload(); // Sayfayı yenile
                    });
                } else {
                    swal({
                        icon: 'warning',
                        title: 'Hata!',
                        text: response.message,
                        button: 'Tamam'
                    });
                }
            },
            error: function (response) {
                swal({
                    icon: 'error',
                    title: 'Hata!',
                    text: "Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin.",
                    button: 'Tamam'
                });
            }
        });
    });
});






function setShowCaseImage(button) {
    const url = button.getAttribute("data-url"); // Silme URL'sini al

    swal({
        title: "Onayla",
        text: "Bu resmi vitrin görseli yapmak istiyor musunuz?",
        icon: "warning",
        buttons: ["İptal", "Evet"],
        dangerMode: false
    }).then((isConfirmed) => {
        if (isConfirmed) {
            // Kullanıcı onay verdiyse AJAX isteğini gönder
            fetch(url, {
                method: 'GET'
            })
                .then(response => response.json())
                .then(data => {
                    if (data.succeeded) {
                        swal({
                            title: "Bilgi",
                            text: data.message,
                            icon: "success",
                            button: "Tamam"
                        }).then(() => {
                            window.location.reload();
                        });
                    } else {
                        swal({
                            title: "Hata!",
                            text: "Resim silinirken bir hata oluştu: " + data.message,
                            icon: "error",
                            button: "Tamam"
                        });
                    }
                })
                .catch(error => {
                    console.error('Hata:', error);
                    swal({
                        title: "Hata!",
                        text: "Beklenmeyen bir hata oluştu.",
                        icon: "error",
                        button: "Tamam"
                    });
                });
        }
    });
}

