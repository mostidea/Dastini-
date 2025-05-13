$("#campaignForm").on("submit", function (e) {
  e.preventDefault();

  var formData = new FormData(this);

  $(".subCategoryCheckbox:checked").each(function () {
    formData.append("SubCategoryIds", $(this).val());
  });

  $(".brandCheckbox:checked").each(function () {
    formData.append("BrandIds", $(this).val());
  });

  $("#campaignForm button[type=submit]").prop("disabled", true);

  $.ajax({
    url: '/Panel/Campaigns/Create',
    type: 'POST',
    data: formData,
    processData: false,
    contentType: false,
    beforeSend: function () {
      Swal.fire({
        title: 'Kaydediliyor...',
        allowOutsideClick: false,
        didOpen: () => Swal.showLoading()
      });
    },
    success: function (res) {
      Swal.close();
      if (res.success) {
        Swal.fire("Başarılı", res.message, "success").then(() => {
          location.reload();
        });
      } else {
        Swal.fire("Hata", res.message, "error");
        $("#campaignForm button[type=submit]").prop("disabled", false);
      }
    },
    error: function () {
      Swal.close();
      Swal.fire("Hata", "Bir hata oluştu.", "error");
      $("#campaignForm button[type=submit]").prop("disabled", false);
    }
  });
});


function DeleteCampaign(button) {
  const url = button.getAttribute("data-url");
  Swal.fire({
    title: "Onay",
    text: "Bu kampanyayı kalıcı olarak silmek üzeresiniz. Devam etmek istiyor musunuz?",
    icon: "warning",
    showCancelButton: true,
    confirmButtonText: "Evet, Sil",
    cancelButtonText: "Vazgeç"
  }).then((result) => {
    if (result.isConfirmed) {
      $.ajax({
        url: url,
        type: 'GET',
        success: function (data) {
          Swal.fire({
            title: data.success ? "Başarılı" : "Hata",
            text: data.message,
            icon: data.success ? "success" : "error",
            confirmButtonText: "Tamam"
          }).then(() => {
            if (data.success) window.location.reload();
          });
        }
      });
    }
  });
}


function saveCampaign(button) {
  const row = $(button).closest('tr');
  const id = $(button).data('url').split('/').pop();
  const name = row.find('input[type="text"]').val();
  const discountRate = row.find('input[type="number"]').val();

  if (!name || discountRate === "") {
    Swal.fire("Uyarı", "Kampanya adı ve indirim oranı boş olamaz!", "warning");
    return;
  }

  $.ajax({
    url: '/Panel/Campaigns/Update',
    type: 'POST',
    data: {
      Id: id,
      Name: name,
      DiscountRate: discountRate
    },
    beforeSend: function () {
      Swal.fire({
        title: 'Güncelleniyor...',
        allowOutsideClick: false,
        didOpen: () => Swal.showLoading()
      });
    },
    success: function (res) {
      Swal.close();
      Swal.fire({
        icon: res.success ? "success" : "error",
        text: res.message
      }).then(() => {
        if (res.success) location.reload();
      });
    },
    error: function () {
      Swal.close();
      Swal.fire("Hata", "Bir hata oluştu.", "error");
    }
  });
}
$(document).on('input', '.discount-input', e => e.target.value = Math.min(100, Math.max(0, e.target.value)));
