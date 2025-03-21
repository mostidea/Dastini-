// Kullanıcı Bilgileri Güncelleme
$("#userEditForm").submit(function (e) {
  e.preventDefault();

  const $btn = $(this).find('button[type="submit"]');
  const originalHtml = $btn.html();

  // Butonu loading'e çevir
  $btn
    .prop("disabled", true)
    .html('<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span> Lütfen bekleyiniz...');

  $.post(this.action, $(this).serialize(), function (response) {
    Swal.fire({
      title: response.success ? "Başarılı!" : "Uyarı!",
      text: response.message,
      icon: response.success ? "success" : "warning"
    }).then(() => {
      if (response.success) {
        location.reload();
      } else {
        // Buton eski haline döner
        $btn.prop("disabled", false).html(originalHtml);
      }
    });
  }).fail(() => {
    Swal.fire("Hata!", "Lütfen tekrar deneyin.", "error");
    $btn.prop("disabled", false).html(originalHtml);
  });
});

// Kullanıcı Rolleri Güncelleme
$("#updateRolesBtn").click(function (e) {
  e.preventDefault();
  updateUserRoles();
});

function updateUserRoles() {
  var selectedRoles = [];
  $(".role-checkbox:checked").each(function () {
    selectedRoles.push($(this).val());
  });

  const $btn = $("#updateRolesBtn");
  const originalHtml = $btn.html();

  // Butonu loading'e çevir
  $btn.prop("disabled", true)
    .html('<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span> Lütfen bekleyiniz...');

  $.post("/Panel/Admin/UpdateUserRoles", {
    UserId: $("input[name='Id']").val(),
    Roles: selectedRoles
  }, function (response) {
    Swal.fire({
      title: response.success ? "Bilgi" : "Uyarı",
      text: response.message,
      icon: response.success ? "success" : "warning"
    }).then(() => {
      if (response.success) {
        location.reload();
      } else {
        $btn.prop("disabled", false).html(originalHtml);
      }
    });
  }).fail(() => {
    Swal.fire("Hata!", "Lütfen tekrar deneyin.", "error");
    $btn.prop("disabled", false).html(originalHtml);
  });
}

function unlockUser(userId) {
  Swal.fire({
    title: "Onay",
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
            title: data.succeeded ? "Bilgi" : "Uyarı",
            icon: data.succeeded ? "success" : "warning",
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