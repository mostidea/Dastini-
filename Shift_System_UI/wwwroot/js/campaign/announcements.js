$(document).ready(function () {
  // Yeni duyuru modalını aç
  $('#btnAddNew').on('click', function () {
    $('#announcementId').val('');
    $('#announcementText').val('');
    $('#announcementModal').modal('show');
  });

  $('#btnSaveAnnouncement').on('click', function () {
    let id = $('#announcementId').val();
    let description = $('#announcementText').val();

    if (!description.trim()) {
      Swal.fire("Uyarı", "Lütfen duyuru içeriği giriniz.", "warning");
      return;
    }

    if (id) {
      updateAnnouncement(id, description);
    } else {
      addAnnouncement(description);
    }
  });
});

function addAnnouncement(description) {
  Swal.fire({
    title: "Onayla",
    text: "Yeni duyuru eklenecek, devam edilsin mi?",
    icon: "question",
    showCancelButton: true,
    confirmButtonText: "Evet",
    cancelButtonText: "Vazgeç"
  }).then((result) => {
    if (result.isConfirmed) {
      $.post('/Panel/Campaigns/AddAnnouncement', { description: description }, function (response) {
        if (response.success) {
          Swal.fire("Başarılı", "Duyuru eklendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", "Duyuru eklenemedi.", "error");
        }
      });
    }
  });
}

function updateAnnouncementInline(id) {
  let value = $(`#input-desc-${id}`).val();

  if (!value.trim()) {
    Swal.fire("Uyarı", "Duyuru içeriği boş olamaz.", "warning");
    return;
  }

  Swal.fire({
    title: "Onayla",
    text: "Duyuru güncellenecek, emin misiniz?",
    icon: "question",
    showCancelButton: true,
    confirmButtonText: "Evet",
    cancelButtonText: "Vazgeç"
  }).then((result) => {
    if (result.isConfirmed) {
      $.post('/Panel/Campaigns/UpdateAnnouncement', {
        id: id,
        description: value
      }, function (response) {
        if (response.success) {
          Swal.fire("Bilgi", "Duyuru güncellendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", "Güncelleme başarısız.", "error");
        }
      });
    }
  });
}


// Silme işlemi
function deleteNotification(id) {
  Swal.fire({
    title: "Silmek istediğinize emin misiniz?",
    text: "Bu işlem geri alınamaz!",
    icon: "warning",
    showCancelButton: true,
    confirmButtonText: "Evet, sil!",
    cancelButtonText: "Hayır"
  }).then((result) => {
    if (result.isConfirmed) {
      $.post('/Panel/Campaigns/DeleteAnnouncement', { id: id }, function (response) {
        if (response.success) {
          Swal.fire("Bilgi", "Duyuru başarıyla silindi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", "Silme işlemi başarısız.", "error");
        }
      });
    }
  });
}