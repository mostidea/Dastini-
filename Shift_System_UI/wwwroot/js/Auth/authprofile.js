$(document).ready(function () {
    // Sayfa yüklendiğinde kullanıcı bilgilerini getir
    getUserInfo();

    // Şifre değiştirme işlemi
    $('#passwordChangeForm').on('submit', function (e) {
        e.preventDefault(); // Sayfanın yeniden yüklenmesini engelle

        const currentPassword = $('#currentPassword').val();
        const newPassword = $('#newPassword').val();
        const confirmPassword = $('#confirmPassword').val();

        // Yeni şifrelerin aynı olup olmadığını kontrol et
        if (newPassword !== confirmPassword) {
            swal({
                title: "Hata!",
                text: "Yeni şifreler eşleşmiyor.",
                icon: "error",
                button: "Tamam"
            });
            return;
        }

        // Şifre değiştirme isteği gönder
        $.ajax({
            url: '/Auth/ChangePassword',
            type: 'POST',
            data: { currentPassword, newPassword },
            success: function (response) {
                if (response.success) {
                    swal("Başarılı!", response.message, "success")
                        .then(() => {
                            $('#passwordChangeModal').modal('hide');
                            $('#passwordChangeForm')[0].reset();
                            location.reload();
                        });
                } else {
                    swal("Hata!", response.message, "error");
                }
            },
            error: function () {
                swal("Hata!", "Beklenmeyen bir hata oluştu.", "error");
            }
        });
    });

    // Kullanıcı bilgilerini güncelleme formu submit işlemi
    $('#userInfoForm').on('submit', function (e) {
        e.preventDefault();
        updateUserInfo();
    });

    // Resim yükleme işlemi
    $('#uploadForm').on('submit', function (e) {
        e.preventDefault();
        const formData = new FormData(this);

        $.ajax({
            url: '/Auth/UploadUserPicture',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.success) {
                    $('#profilePicture').attr('src', response.path);
                    $('#deletePicture').prop('disabled', false);
                    swal("Başarılı", response.message, "success");
                } else {
                    swal("Hata", response.message, "error");
                }
            },
            error: function () {
                swal("Hata", "Resim yükleme işlemi başarısız oldu.", "error");
            }
        });
    });

    // Resim silme işlemi
    $('#deletePicture').on('click', function () {
        $.ajax({
            url: '/Auth/DeleteUserPicture',
            type: 'POST',
            success: function (response) {
                if (response.success) {
                    $('#profilePicture').attr('src', 'https://www.shutterstock.com/image-vector/picture-icon-vector-photo-gallery-260nw-1908594850.jpg');
                    $('#deletePicture').prop('disabled', true);
                    swal("Başarılı", response.message, "success");
                } else {
                    swal("Hata", response.message, "error");
                }
            },
            error: function () {
                swal("Hata", "Resim silme işlemi başarısız oldu.", "error");
            }
        });
    });
});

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
                swal("Başarılı", response.message, "success")
                    .then(() => {
                        location.reload(); // Sayfa yenile
                    });
            } else {
                swal("Hata", response.message, "error");
            }
        },
        error: function () {
            swal("Hata", "Bilgiler güncellenemedi.", "error");
        }
    });
}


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

                if (data.picture) {
                    $('#profilePicture').attr('src', data.picture);
                    $('#deletePicture').prop('disabled', false);
                } else {
                    $('#profilePicture').attr('src', 'https://www.shutterstock.com/image-vector/picture-icon-vector-photo-gallery-260nw-1908594850.jpg');
                }
            } else {
                swal("Hata", response.message, "error");
            }
        },
        error: function () {
            swal("Hata", "Kullanıcı bilgileri getirilemedi.", "error");
        }
    });
}
