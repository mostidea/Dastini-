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


$(document).ready(function () {
    // ✅ Dil Ekleme
    $("#addLanguageForm").submit(function (e) {
        e.preventDefault(); // Sayfanın yenilenmesini engelle

        let newLanguageCode = $("#newLanguageCode").val().trim();
        let newLanguageName = $("#newLanguageName").val().trim();

        if (newLanguageCode === "" || newLanguageName === "") {
            Swal.fire("Uyarı!", "Dil kodu ve adı boş olamaz!", "warning");
            return;
        }

        $.ajax({
            url: "/Panel/Home/AddLanguage",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ Code: newLanguageCode, Name: newLanguageName }),
            success: function (response) {
                Swal.fire("Başarılı!", response.message, "success").then(() => location.reload());
            },
            error: function (xhr) {
                Swal.fire("Hata!", xhr.responseText, "error");
            }
        });
    });
});






$(document).ready(function () {
    // 🔹 Dil Silme Butonu
    $("#btnDeleteLanguage").on("click", function () {
        let selectedLang = $("#languageDropdown option:selected").val()?.trim(); // Seçili dili al ve boşlukları temizle

        console.log("Silinecek Dil Kodu:", selectedLang); // Hata ayıklama için

        if (!selectedLang || selectedLang === "" || selectedLang === undefined) {
            Swal.fire("Uyarı!", "Lütfen silinecek bir dil seçin.", "warning");
            return;
        }

        Swal.fire({
            title: selectedLang + " dilini silmek istiyor musunuz?",
            text: "Bu işlem geri alınamaz!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Evet, sil!",
            cancelButtonText: "İptal"
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: "/Panel/Home/DeleteLanguage",
                    type: "POST",
                    contentType: "application/json",
                    data: JSON.stringify({ Code: selectedLang }),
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

    // 🔹 Sayfa Yüklenince Dilleri Getir
    $.ajax({
        url: "/Panel/Home/GetAvailableLanguages",
        type: "GET",
        success: function (languages) {
            let dropdown = $("#languageDropdown");
            dropdown.empty(); // Mevcut seçenekleri temizle
            dropdown.append('<option value="" disabled selected>Bir dil seçin</option>');

            $.each(languages, function (index, language) {
                dropdown.append('<option value="' + language.Code + '">' + language.Name + '</option>');
            });

            console.log("Dropdown İçeriği:", $("#languageDropdown").html()); // Hata ayıklama için
        },
        error: function () {
            Swal.fire("Hata!", "Diller yüklenemedi!", "error");
        }
    });
});
