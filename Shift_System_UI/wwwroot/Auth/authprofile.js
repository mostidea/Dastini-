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






$(document).ready(function () {
    // Kullanıcı bilgilerini sayfa yüklendiğinde getir
    getUserInfo();
    // Form submit işlemi
    $('#userInfoForm').on('submit', function (e) {
        e.preventDefault(); // Sayfanın yeniden yüklenmesini engelle
        updateUserInfo();
    });
});

// Kullanıcı bilgilerini getirme fonksiyonu
function getUserInfo() {
    $.ajax({
        url: '/Auth/GetUserInfo',
        type: 'GET',
        success: function (response) {
            if (response.success) {
                const data = response.data;
                $('#firstName').val(data.firstName);
                $('#lastName').val(data.lastName);
                $('#email').val(data.email);
                $('#phone').val(data.phoneNumber);
            } else {
                swal("Hata", response.message, "error");
            }
        },
        error: function () {
            swal("Hata", "Kullanıcı bilgileri getirilemedi.", "error");
        }
    });
}

// Kullanıcı bilgilerini güncelleme fonksiyonu
function updateUserInfo() {
    const userInfo = {
        firstName: $('#firstName').val(),
        lastName: $('#lastName').val(),
        email: $('#email').val(),
        phoneNumber: $('#phone').val()
    };

    $.ajax({
        url: '/Auth/UpdateUserInfo',
        type: 'POST',
        data: userInfo,
        success: function (response) {
            if (response.success) {
                swal("Başarılı", response.message, "success");
            } else {
                swal("Hata", response.message, "error");
            }
        },
        error: function () {
            swal("Hata", "Bilgiler güncellenemedi.", "error");
        }
    });
}


