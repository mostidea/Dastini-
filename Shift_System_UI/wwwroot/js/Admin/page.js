
document.getElementById('userEditRolesForm').addEventListener('submit', function (e) {
    e.preventDefault();
    var form = $(this);
    $.ajax({
        url: form.attr('action'),
        type: 'POST',
        data: form.serialize(),
        success: function (response) {
            if (response.success) {
                Swal.fire("Bilgi", response.message, "success");
            } else {
                Swal.fire("Uyarı", response.message, "warning");
            }
        },
        error: function () {
            Swal.fire("Hata", response.message, "error");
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
                                       name="Roles[${index}].IsSelected" value="true" ${checked} />
                                <label class="form-check-label me-2" style="margin-bottom: 0;">${role.roleName}</label>
                                <input type="hidden" name="Roles[${index}].RoleName" value="${role.roleName}" />
                            </div>
                        `);
            });
        },
        error: function () {
            Swal.fire("Hata", "Lütfen tekrar deneyin", "error");
        }
    });
}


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
                Swal.fire("Bilgi", response.message, "success");
            } else {
                Swal.fire("Uyarı", response.message, "warning");
            }
        },
        error: function () {
            Swal.fire("Hata", "Lütfen tekrar deneyin", "error");
        }
    });
}



