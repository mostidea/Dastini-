$(document).ready(function () {
    console.log("Settings page loaded.");

    // Admin kullanıcıları dropdown'a yükle
    $.getJSON('/Admin/GetAdminUsers', function (data) {
        var adminDropdown = $('#adminUserDropdown');
        adminDropdown.empty();
        adminDropdown.append('<option value="">Seçiniz</option>');
        $.each(data, function (index, user) {
            adminDropdown.append('<option value="' + user.id + '">' + user.userName + '</option>');
        });
    });

    // CreatedBy Null olan kullanıcıları dropdown'a yükle
    $.getJSON('/Admin/GetUsersWithoutCreatedBy', function (data) {
        var targetDropdown = $('#targetUserDropdown');
        targetDropdown.empty();
        targetDropdown.append('<option value="">Seçiniz</option>');
        $.each(data, function (index, user) {
            targetDropdown.append('<option value="' + user.id + '">' + user.userName + '</option>');
        });
    });

    // Atama yapma işlemi
    $('#assignAdminBtn').on('click', function () {
        var adminUserId = $('#adminUserDropdown').val();
        var targetUserId = $('#targetUserDropdown').val();

        if (adminUserId === "" || targetUserId === "") {
            swal("Hata!", "Lütfen her iki kullanıcıyı da seçiniz.", "error");
            return;
        }

        swal({
            title: "Emin misiniz?",
            text: "Bu kullanıcıya seçilen Admin atanacak.",
            icon: "warning",
            buttons: ["İptal", "Evet, ata!"],
            dangerMode: true,
        }).then((willAssign) => {
            if (willAssign) {
                $.ajax({
                    url: '/Admin/AssignAdminToUser',
                    type: 'POST',
                    data: { adminUserId: adminUserId, targetUserId: targetUserId },
                    success: function (response) {
                        if (response.success) {
                            swal("Başarılı!", response.message, "success");
                            $('#targetUserDropdown').find('option:selected').remove(); // Atama yapılan kullanıcıyı listeden kaldır
                        } else {
                            swal("Hata!", response.message, "error");
                        }
                    },
                    error: function () {
                        swal("Hata!", "Bir hata oluştu. İşlem gerçekleştirilemedi.", "error");
                    }
                });
            }
        });
    });

    // Tüm UserRoles kayıtlarını silme işlemi
    $('#deleteUserRolesBtn').on('click', function () {
        swal({
            title: "Emin misiniz?",
            text: "Bu işlem geri alınamaz. Tüm kullanıcı rolleri silinsin mi?",
            icon: "warning",
            buttons: ["İptal", "Evet, sil!"],
            dangerMode: true,
        }).then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    url: '/Admin/DeleteAllUserRoles',
                    type: 'POST',
                    success: function (response) {
                        if (response.success) {
                            swal("Başarılı!", "Tüm kullanıcı rolleri başarıyla silindi.", "success");
                        } else {
                            swal("Hata!", "Hata oluştu: " + response.message, "error");
                        }
                    },
                    error: function () {
                        swal("Hata!", "Bir hata oluştu. İşlem gerçekleştirilemedi.", "error");
                    }
                });
            }
        });
    });

    // Tüm kullanıcıları pasif yapma işlemi
    $('#deactivateAllUsersBtn').on('click', function () {
        swal({
            title: "Emin misiniz?",
            text: "Bu işlem tüm kullanıcıları pasif yapacaktır. Devam etmek istiyor musunuz?",
            icon: "warning",
            buttons: ["İptal", "Evet, pasif yap!"],
            dangerMode: true,
        }).then((willDeactivate) => {
            if (willDeactivate) {
                $.ajax({
                    url: '/Admin/DeactivateAllUsers',
                    type: 'POST',
                    success: function (response) {
                        if (response.success) {
                            swal("Başarılı!", "Tüm kullanıcılar başarıyla pasif yapıldı.", "success");
                        } else {
                            swal("Hata!", "Hata oluştu: " + response.message, "error");
                        }
                    },
                    error: function () {
                        swal("Hata!", "Bir hata oluştu. İşlem gerçekleştirilemedi.", "error");
                    }
                });
            }
        });
    });
});

$(document).ready(function () {
    // Kullanıcı İşlemleri sekmesindeyken Kaydet butonunu gizle
    $('#pills-tab-without-border a').on('shown.bs.tab', function (event) {
        if ($(event.target).attr('id') === 'pills-roles-tab-nobd') {
            $('#saveSettingsBtn').hide();
        } else {
            $('#saveSettingsBtn').show();
        }
    });
});
