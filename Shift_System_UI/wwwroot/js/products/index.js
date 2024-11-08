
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
