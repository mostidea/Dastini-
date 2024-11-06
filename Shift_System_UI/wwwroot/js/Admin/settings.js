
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
                            $('#targetUserDropdown').find('option:selected').remove();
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

    // Belirli sekmelerde Kaydet butonunu göster/gizle
    $('#pills-tab-without-border a').on('shown.bs.tab', function (event) {
        const visibleTabs = ['pills-home-tab-nobd', 'pills-profile-tab-nobd', 'pills-email-template-tab-nobd'];
        const currentTab = $(event.target).attr('id');

        if (visibleTabs.includes(currentTab)) {
            $('#saveSettingsBtn').show();
        } else {
            $('#saveSettingsBtn').hide();
        }
    });

    // Tek kullanıcıya e-posta gönderme işlemi
    $('#sendSingleEmailBtn').on('click', function () {
        var emailAddress = $('#singleEmailAddress').val();
        var subject = $('#singleEmailSubject').val();
        var content = $('#singleEmailContent').val();

        $.ajax({
            url: '/Admin/SendSingleEmail',
            type: 'POST',
            data: { emailAddress: emailAddress, subject: subject, content: content },
            success: function (response) {
                if (response.success) {
                    swal("Başarılı!", "E-posta başarıyla gönderildi.", "success");
                } else {
                    swal("Hata!", response.message, "error");
                }
            },
            error: function () {
                swal("Hata!", "Bir hata oluştu. E-posta gönderilemedi.", "error");
            }
        });
    });

    // Tüm kullanıcılara e-posta gönderme işlemi
    $('#sendAllEmailBtn').on('click', function () {
        var subject = $('#allEmailSubject').val();
        var content = $('#allEmailContent').val();

        $.ajax({
            url: '/Admin/SendAllEmails',
            type: 'POST',
            data: { subject: subject, content: content },
            success: function (response) {
                if (response.success) {
                    swal("Başarılı!", "Tüm kullanıcılara e-posta başarıyla gönderildi.", "success");
                } else {
                    swal("Hata!", response.message, "error");
                }
            },
            error: function () {
                swal("Hata!", "Bir hata oluştu. E-posta gönderilemedi.", "error");
            }
        });
    });

    // Önizleme butonuna tıklanınca modal içeriğini ayarla ve göster
    $('#previewEmailTemplateBtn').on('click', function () {
        var emailTemplateContent = $('#emailTemplateContent').val();

        // Modal içeriğini ayarla
        $('#emailTemplatePreviewContent').html(emailTemplateContent);

        // Modal'ı aç
        $('#emailTemplatePreviewModal').modal('show');
    });
});


