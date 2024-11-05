document.getElementById('userEditRolesForm').addEventListener('submit', function (e) {
    e.preventDefault();
    var form = $(this);
    $.ajax({
        url: form.attr('action'),
        type: 'POST',
        data: form.serialize(),
        success: function (response) {
            if (response.success) {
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
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
        }
    });
});

function loadUserEditRolesModal(userId) {
    $.ajax({
        url: `/Admin/UserEditRoles/${userId}`,
        type: 'GET',
        success: function (data) {
            $('#rolesContainer').html('');
            $('#UserId').val(data.userId);
            data.roles.forEach(function (role, index) {
                var checked = role.isSelected ? 'checked' : '';

                $('#rolesContainer').append(`
    <div class="d-flex align-items-center mb-2">
        <input style="font-size:x-large" type="checkbox" class="form-check-input me-2"
               name="Roles[${index}].IsSelected" value="true" ${checked} 
               ${role.roleName === 'Admin' || role.roleName === 'SuperAdmin' ? 'disabled' : ''} />
        <label class="form-check-label me-2" style="margin-bottom: 0; ${role.roleName === 'Admin' || role.roleName === 'SuperAdmin' ? 'text-decoration: line-through; color: red !important;' : ''}">${role.roleName}</label>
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


$(document).ready(function () {
    $('#usersTable').DataTable({
    });
});


function toggleStatus(userId, status) {
    $.ajax({
        url: `/Admin/ToggleUserStatus`, // Bu endpoint'i controller'da oluşturmalısınız
        type: 'POST',
        data: {
            id: userId,
            status: status
        },
        success: function (response) {
            if (response.success) {
                swal({
                    title: "Başarılı!",
                    text: "Kullanıcı durumu güncellendi.",
                    icon: "success",
                    button: "Tamam"
                }).then(() => {
                    window.location.reload();
                });
            } else {
                swal({
                    title: "Hata!",
                    text: 'Durum güncellenemedi: ' + response.message,
                    icon: "error",
                    button: "Tamam"
                });
            }
        },
        error: function () {
            swal({
                title: "Uyarı!",
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
        }
    });
}

