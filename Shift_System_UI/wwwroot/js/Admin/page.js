
$("#userEditRolesForm").submit(function (e) {
  e.preventDefault();
  $.post(this.action, $(this).serialize(), function (response) {
    Swal.fire({
      title: response.success ? "Bilgi" : "Uyarı",
      text: response.message,
      icon: response.success ? "success" : "warning"
    }).then(() => response.success && location.reload());
  }).fail(() => Swal.fire("Hata", "Lütfen tekrar deneyin.", "error"));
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
                                <input type="checkbox" class="form-check-input me-2"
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
  $.post("/Panel/Admin/ToggleUserStatus", { id: userId, status: status }, function (response) {
    Swal.fire({
      title: response.success ? "Başarılı!" : "Uyarı!",
      text: response.message,
      icon: response.success ? "success" : "warning"
    }).then(() => response.success && location.reload());
  }).fail(() => Swal.fire("Hata!", "Lütfen tekrar deneyin.", "error"));
}
