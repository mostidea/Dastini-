document.getElementById('userEditRolesForm').addEventListener('submit', function (e) {
    e.preventDefault();
    var form = $(this);
    $.ajax({
        url: form.attr('action'),
        type: 'POST',
        data: form.serialize(),
        success: function (response) {
            if (response.success) {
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
                    title: "Hata!",
                    text: response.message,
                    icon: "error",
                    button: "Tamam"
                });
            }
        },
        error: function () {
            Swal.fire({
                title: "Hata!",
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
        }
    });
});

function loadUserEditRolesModal(userId) {
    $.ajax({
        url: `/Panel/Admin/UserEditRoles/${userId}`,
        type: 'GET',
        success: function (data) {
            $('#rolesContainer').html('');
            $('#UserId').val(data.userId);
            data.roles.forEach(function (role, index) {
                var checked = role.isSelected ? 'checked' : '';

                $('#rolesContainer').append(`
    <div class="d-flex align-items-center mb-2">
        <input   type="checkbox" class="form-check-input me-2"
               name="Roles[${index}].IsSelected" value="true" ${checked} />
        <label class="form-check-label me-2" style="margin-bottom: 0;">${role.roleName}</label>
        <input type="hidden" name="Roles[${index}].RoleName" value="${role.roleName}" />
    </div>
`);
            });
        },
        error: function () {
            alert('Bir hata oluştu, lütfen tekrar deneyin.');
        }
    });
}





function toggleStatus(userId, status) {
    $.ajax({
        url: `/Panel/Admin/ToggleUserStatus`, // Bu endpoint'i controller'da oluşturmalısınız
        type: 'POST',
        data: {
            id: userId,
            status: status
        },
        success: function (response) {
            if (response.success) {
                Swal.fire({
                    title: "Başarılı!",
                    text: "Kullanıcı durumu güncellendi.",
                    icon: "success",
                    button: "Tamam"
                }).then(() => {
                    window.location.reload();
                });
            } else {
                Swal.fire({
                    title: "Hata!",
                    text: 'Durum güncellenemedi: ' + response.message,
                    icon: "error",
                    button: "Tamam"
                });
            }
        },
        error: function () {
            Swal.fire({
                title: "Uyarı!",
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
        }
    });
}

function unlockUser(userId) {
    Swal.fire({
        text: "Bu kullanıcının yasağını kaldırmak istediğinizden emin misiniz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet, Kaldır",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/Panel/Admin/UnlockUser?userId=${userId}`, { method: 'POST' })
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
