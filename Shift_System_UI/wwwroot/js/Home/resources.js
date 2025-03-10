$(document).ready(function () {
  // ✅ Key Güncelleme (Kaydetme) İşlemi
  $(".btn-save").on("click", function () {
    let key = $(this).data("key");
    let values = {};

    // Mevcut tüm diller için değerleri al
    $(".resource-value[data-key='" + key + "']").each(function () {
      let culture = $(this).data("culture");
      let value = $(this).val().trim();
      values[culture] = value;
    });

    if (Object.keys(values).length === 0) {
      Swal.fire("Uyarı!", "Güncellenecek veri bulunamadı.", "warning");
      return;
    }

    $.ajax({
      url: "/Panel/Home/UpdateResource",
      type: "POST",
      contentType: "application/json",
      data: JSON.stringify({ key: key, values: values }),
      success: function (response) {
        Swal.fire("Başarılı!", response.message, "success").then(() => location.reload());
      },
      error: function (xhr) {
        Swal.fire("Hata!", xhr.responseText, "error");
      }
    });
  });

  // ✅ Dinamik Key Ekleme
  $("#btnAddResource").on("click", function () {
    let key = $("#newKey").val().trim();
    let values = {};

    $(".new-resource-value").each(function () {
      let culture = $(this).data("culture");
      let value = $(this).val().trim();
      values[culture] = value;
    });

    if (key === "" || Object.values(values).some(val => val === "")) {
      Swal.fire("Uyarı!", "Lütfen tüm alanları doldurun.", "warning");
      return;
    }

    $.ajax({
      url: "/Panel/Home/AddResource",
      type: "POST",
      contentType: "application/json",
      data: JSON.stringify({ key: key, values: values }),
      success: function (response) {
        Swal.fire("Başarılı!", response.message, "success").then(() => location.reload());
      },
      error: function (xhr) {
        Swal.fire("Hata!", xhr.responseText, "error");
      }
    });
  });

  // ✅ Key Silme
  $(".btn-delete").on("click", function () {
    let key = $(this).data("key");

    Swal.fire({
      title: "Emin misiniz?",
      text: "Bu işlemi geri alamazsınız!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonText: "Evet, sil!",
      cancelButtonText: "İptal"
    }).then((result) => {
      if (result.isConfirmed) {
        $.ajax({
          url: "/Panel/Home/DeleteResource",
          type: "POST",
          contentType: "application/json",
          data: JSON.stringify({ Key: key }),
          success: function (response) {
            Swal.fire("Başarılı!", response.message, "success").then(() => location.reload());
          },
          error: function (xhr) {
            Swal.fire("Hata!", xhr.responseText, "error");
          }
        });
      }
    });
  });

  // ✅ Dil Silme
  $(".btn-delete-language").on("click", function () {
    let langCode = $(this).data("code");

    Swal.fire({
      title: "Dili Silmek İstediğinizden Emin misiniz?",
      text: "Bu işlemi geri alamazsınız!",
      icon: "warning",
      showCancelButton: true,
      confirmButtonText: "Evet, Sil!",
      cancelButtonText: "İptal"
    }).then((result) => {
      if (result.isConfirmed) {
        $.ajax({
          url: "/Panel/Home/DeleteLanguage",
          type: "POST",
          contentType: "application/json",
          data: JSON.stringify({ Code: langCode }),
          success: function (response) {
            Swal.fire("Başarılı!", response.message, "success").then(() => location.reload());
          },
          error: function (xhr) {
            Swal.fire("Hata!", xhr.responseText, "error");
          }
        });
      }
    });
  });
});
