$(document).ready(function () {
    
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

    $(document).ready(function () {
        // Admin kullanıcıları tabloya yükle
        $.getJSON('/Admin/GetAdminUsers', function (data) {
            var adminUserTable = $('#adminUserTable');
            adminUserTable.empty();
            $.each(data, function (index, user) {
                adminUserTable.append(`
                <tr>
                    <td><input type="radio" name="adminUser" value="${user.id}"></td>
                    <td>${user.userName}</td>
                </tr>
            `);
            });
        });

        // Normal kullanıcıları tabloya yükle
        $.getJSON('/Admin/GetUsersWithoutCreatedBy', function (data) {
            var normalUserTable = $('#normalUserTable');
            normalUserTable.empty();
            $.each(data, function (index, user) {
                normalUserTable.append(`
                <tr>
                    <td><input type="radio" name="targetUser" value="${user.id}"></td>
                    <td>${user.userName}</td>
                </tr>
            `);
            });
        });

        // Atama yapma işlemi
        $('#assignAdminBtn').on('click', function () {
            var adminUserId = $('input[name="adminUser"]:checked').val();
            var targetUserId = $('input[name="targetUser"]:checked').val();

            if (!adminUserId || !targetUserId) {
                Swal.fire("Hata!", "Lütfen her iki kullanıcıyı da seçiniz.", "error");
                return;
            }

            if (adminUserId == targetUserId) {
                Swal.fire("Uyarı!", "Kullanıcıya kendisi atanamaz", "warning"); 
                return;
            }

            Swal.fire({
                title: "Emin misiniz?",
                text: "Bu kullanıcıya seçilen Admin atanacak.",
                icon: "warning",
                buttons: ["İptal", "Evet, ata!"],
                dangerMode: true,
            }).then((willAssign) => {
                if (willAssign) {
                    $.ajax({
                        url: '/Panel/Admin/AssignAdminToUser',
                        type: 'POST',
                        data: { adminUserId: adminUserId, targetUserId: targetUserId },
                        success: function (response) {
                            if (response.success) {
                                Swal.fire("Başarılı!", response.message, "success");
                                $('input[name="targetUser"]:checked').closest('tr').remove(); // Seçilen kullanıcıyı listeden kaldır
                            } else {
                                Swal.fire("Hata!", response.message, "error");
                            }
                        },
                        error: function () {
                            Swal.fire("Hata!", "Bir hata oluştu. İşlem gerçekleştirilemedi.", "error");
                        }
                    });
                }
            });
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
                    url: '/Panel/Admin/DeleteAllUserRoles',
                    type: 'POST',
                    success: function (response) {
                        if (response.success) {
                            Swal.fire("Başarılı!", "Tüm kullanıcı rolleri başarıyla silindi.", "success");
                        } else {
                            Swal.fire("Hata!", "Hata oluştu: " + response.message, "error");
                        }
                    },
                    error: function () {
                        Swal.fire("Hata!", "Bir hata oluştu. İşlem gerçekleştirilemedi.", "error");
                    }
                });
            }
        });
    });

    // Tüm kullanıcıları pasif yapma işlemi
    $('#deactivateAllUsersBtn').on('click', function () {
        Swal.fire({
            title: "Emin misiniz?",
            text: "Bu işlem tüm kullanıcıları pasif yapacaktır. Devam etmek istiyor musunuz?",
            icon: "warning",
            buttons: ["İptal", "Evet, pasif yap!"],
            dangerMode: true,
        }).then((willDeactivate) => {
            if (willDeactivate) {
                $.ajax({
                    url: '/Panel/Admin/DeactivateAllUsers',
                    type: 'POST',
                    success: function (response) {
                        if (response.success) {
                            Swal.fire("Başarılı!", "Tüm kullanıcılar başarıyla pasif yapıldı.", "success");
                        } else {
                            Swal.fire("Hata!", "Hata oluştu: " + response.message, "error");
                        }
                    },
                    error: function () {
                        Swal.fire("Hata!", "Bir hata oluştu. İşlem gerçekleştirilemedi.", "error");
                    }
                });
            }
        });
    });

    // Tek kullanıcıya e-posta gönderme işlemi
    $('#sendSingleEmailBtn').on('click', function () {
        var emailAddress = $('#singleEmailAddress').val();
        var subject = $('#singleEmailSubject').val();
        var content = $('#singleEmailContent').val();

        $.ajax({
            url: '/Panel/Admin/SendSingleEmail',
            type: 'POST',
            data: { emailAddress: emailAddress, subject: subject, content: content },
            success: function (response) {
                if (response.success) {
                    Swal.fire("Başarılı!", "E-posta başarıyla gönderildi.", "success");
                } else {
                    Swal.fire("Hata!", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata!", "Bir hata oluştu. E-posta gönderilemedi.", "error");
            }
        });
    });

    // Tüm kullanıcılara e-posta gönderme işlemi
    $('#sendAllEmailBtn').on('click', function () {
        var subject = $('#allEmailSubject').val();
        var content = $('#allEmailContent').val();

        $.ajax({
            url: '/Panel/Admin/SendAllEmails',
            type: 'POST',
            data: { subject: subject, content: content },
            success: function (response) {
                if (response.success) {
                    Swal.fire("Başarılı!", "Tüm kullanıcılara e-posta başarıyla gönderildi.", "success");
                } else {
                    Swal.fire("Hata!", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata!", "Bir hata oluştu. E-posta gönderilemedi.", "error");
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

    // Klasör izinlerini ayarlama
    $('#setFolderPermissionBtn').click(function () {
        const folderPath = $('#folderPathInput').val();
        const user = $('#userInput').val();

        if (folderPath === "" || user === "") {
            swal({
                title: "Uyarı",
                text: "Klasör yolu ve kullanıcı grubu gereklidir.",
                icon: "warning",
                button: "Tamam",
            });
            return;
        }

        $.ajax({
            url: '/Panel/Admin/SetFolderPermission/',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ user: user, folder: folderPath }),
            success: function (response) {
                swal({
                    title: "Başarılı",
                    text: response,
                    icon: "success",
                    button: "Tamam",
                });
            },
            error: function (xhr) {
                swal({
                    title: "Hata",
                    text: "Hata: " + xhr.responseText,
                    icon: "error",
                    button: "Tamam",
                });
            }
        });
    });

    // Klasör izinlerini kaldırma
    $('#removeFolderPermissionBtn').click(function () {
        const folderPath = $('#folderPathInput').val();
        const user = $('#userInput').val();

        if (folderPath === "" || user === "") {
            swal({
                title: "Uyarı",
                text: "Klasör yolu ve kullanıcı grubu gereklidir.",
                icon: "warning",
                button: "Tamam",
            });
            return;
        }

        $.ajax({
            url: '/Panel/Admin/RemoveFolderPermission/',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ user: user, folder: folderPath }),
            success: function (response) {
                swal({
                    title: "Başarılı",
                    text: response,
                    icon: "success",
                    button: "Tamam",
                });
            },
            error: function (xhr) {
                swal({
                    title: "Hata",
                    text: "Hata: " + xhr.responseText,
                    icon: "error",
                    button: "Tamam",
                });
            }
        });
    });
});


//$('#AdminKullanıcılartable').DataTable();
//$('#normalKullanıcılartable').DataTable();
