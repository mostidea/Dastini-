
$(document).on("click", ".add-to-cart-btn", function () {
  var variantId = $(this).attr("data-variantid");
  if (!variantId || variantId === "" || variantId === "undefined") {
    Swal.fire("Uyarı!", "Bu ürün için varyant bulunamadı!", "warning");
    return;
  }
  $.ajax({
    url: "/Basket/AddToBasket",
    type: "POST",
    data: {
      productVariantId: variantId
    },
    success: function (response) {
      //$.notify(  { icon: 'fa ' + (response.success ? 'fa-check' : 'fa-times'), message: response.message }, { type: response.success ? 'success' : 'danger' } );
      Swal.fire("", response.message, response.success ? "success" : "error");
      updateBasketCount();
    },
    error: function () {
      Swal.fire("Hata!", "Bir hata oluştu!", "error");
    }
  });
});



// Favorilere ekleme butonuna tıklama olayı
$(document).on("click", ".add-to-favourite-btn", function () {
  var variantId = $(this).data("variantid");

  if (!variantId) {
    Swal.fire({
      icon: "warning",
      text: "Varyant bulunamadı!",
      confirmButtonText: "Tamam"
    });
    return;
  }

  $.ajax({
    url: "/Products/AddFavourite?ProductVariantId=" + variantId,
    type: "POST",
    success: function (response) {
      Swal.fire({
        icon: response.success ? "success" : "warning",
        text: response.message
      });
    },
    error: function () {
      Swal.fire({
        icon: "error",
        title: "Bağlantı Hatası!",
        text: "Lütfen tekrar deneyin.",
        confirmButtonText: "Tamam"
      });
    }
  });
});
