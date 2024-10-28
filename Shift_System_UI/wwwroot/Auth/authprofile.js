// Şifre değiştirme formunun submit olayı
$(document).ready(function () {
    $('#passwordChangeForm').on('submit', function (e) {
        e.preventDefault(); // Sayfanın yeniden yüklenmesini engelle

        const currentPassword = $('#currentPassword').val();
        const newPassword = $('#newPassword').val();
        const confirmPassword = $('#confirmPassword').val();

        // Şifrelerin aynı olup olmadığını kontrol et
        if (newPassword !== confirmPassword) {
            swal({
                title: "Hata!",
                text: "Yeni şifreler eşleşmiyor.",
                icon: "error",
                button: "Tamam"
            });
            return;
        }

        // AJAX isteği gönder
        $.ajax({
            url: '/Auth/ChangePassword', // Controller'daki ChangePassword metoduna ulaş
            type: 'POST',
            data: {
                currentPassword: currentPassword,
                newPassword: newPassword
            },
            success: function (response) {
                if (response.success) {
                    swal({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        // Modal'ı kapat ve formu sıfırla
                        $('#passwordChangeModal').modal('hide');
                        $('#passwordChangeForm')[0].reset();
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
                    text: "Beklenmeyen bir hata oluştu.",
                    icon: "error",
                    button: "Tamam"
                });
            }
        });
    });
});


