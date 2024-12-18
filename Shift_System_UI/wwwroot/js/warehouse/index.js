$(document).ready(function () {
    $('#addWarehouseForm').submit(function (e) {
        e.preventDefault(); // Formun sayfa yenilemesini engelle

        // Form verilerini al
        var name = $('#name').val().trim();
        var description = $('#description').val().trim();

        // Null kontrolü
        if (!name || !description) {
            swal({
                icon: 'warning',
                title: 'Eksik Bilgi',
                text: 'Lütfen tüm alanları doldurun.',
                confirmButtonText: 'Tamam'
            });
            return;
        }

        // AJAX ile formu gönder
        $.ajax({
            url: '/Warehouse/AddWarehouse',
            type: 'POST',
            data: {
                name: name,
                description: description
            },
            success: function (response) {
                if (response.success) {
                    swal({
                        icon: 'success',
                        title: 'Başarılı',
                        text: response.message,
                        confirmButtonText: 'Tamam'
                    }).then(() => {
                        location.reload();
                    });
                } else {
                    swal({
                        icon: 'error',
                        title: 'Hata',
                        text: response.message,
                        confirmButtonText: 'Tamam'
                    });
                }
            },
            error: function () {
                swal({
                    icon: 'error',
                    title: 'Hata',
                    text: 'Depo eklenirken bir hata oluştu.',
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});
