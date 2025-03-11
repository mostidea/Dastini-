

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

  // ✅ Dinamik Key Ekleme (Güvenli)
  $("#btnAddResource").on("click", function () {
    let key = $("#newKey").val().trim();
    let values = {};

    $(".new-resource-value").each(function () {
      let culture = $(this).attr("data-culture"); // özellikle attr kullanımı daha güvenli olur
      let value = $(this).val().trim();
      values[culture] = value;
    });

    console.log({ key, values }); // Önce bunu test et!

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
          url: "/Panel/Home/DeleteResource?key=" + key,
          type: "POST",
          contentType: "application/json",
          //data: JSON.stringify({ Key: key }),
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




$(document).ready(function () {
  $('#searchInput').on('keyup', function () {
    var value = $(this).val().toLowerCase();
    $('#resourceTableBody tr').filter(function () {
      $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
    });
  });
});