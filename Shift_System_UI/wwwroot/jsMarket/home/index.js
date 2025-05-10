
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




$(document).on("click", ".add-to-favourite-btn", function () {
  var $btn = $(this);
  var $icon = $btn.find("i");
  var variantId = $btn.data("variantid");

  if (!variantId) {
    Swal.fire({
      icon: "warning",
      text: "Varyant bulunamadı!",
      confirmButtonText: "Tamam"
    });
    return;
  }

  $.ajax({
    url: "/Products/AddFavourite", // İSİM DEĞİŞMEDİ
    type: "POST",
    data: { ProductVariantId: variantId },
    success: function (response) {
      Swal.fire({
        icon: response.success ? "success" : "warning",
        text: response.message
      });

      if (response.success) {
        if (response.isFavourite) {
          $icon.removeClass("far").addClass("fas").addClass("active");
        } else {
          $icon.removeClass("fas").addClass("far").removeClass("active");
        }
      }
    },
    error: function () {
      Swal.fire({
        icon: "error",
        title: "Bağlantı Hatası!",
        text: "Lütfen tekrar deneyin."
      });
    }
  });
});
