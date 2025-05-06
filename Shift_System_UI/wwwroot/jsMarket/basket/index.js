
$(document).ready(function () {

  // Sepeti tamamen temizleme işlemi
  $('#clear-basket').on('click', function () {
    $.post('/Basket/ClearBasket', function (response) {
      if (response.success) {
        loadBasket();
        Swal.fire("", response.message, "success");
      } else {
        Swal.fire("Hata", response.message, "error");
      }
    });
  });

  function checkCheckoutAvailability() {
    let selectedAddress = $('input[name="selectedAddress"]:checked').val();
    let userLoggedIn = selectedAddress !== undefined && selectedAddress !== "";

    let isValid = false;

    if (userLoggedIn) {
      isValid = true;
    } else {
      isValid =
        $('#city').val().trim() !== "" &&
        $('#district').val().trim() !== "" &&
        $('#neighbourhood').val().trim() !== "" &&
        $('#addressLine1').val().trim() !== "" &&
        $('#postalCode').val().trim() !== "" &&
        $('#firstName').val().trim() !== "" &&
        $('#lastName').val().trim() !== "" &&
        $('#email').val().trim() !== "" &&
        $('#phone').val().trim() !== "";
    }

    $("#btnCheckout").prop("disabled", !isValid);
  }

  // Adres ve kullanıcı bilgileri değiştiğinde kontrolü güncelle
  $('#selectedAddress, #city, #district, #neighbourhood, #addressLine1, #postalCode, #firstName, #lastName, #email, #phone').on('input change', checkCheckoutAvailability);

  $('#btnCheckout').on('click', function () {
    let requestData;
    let selectedAddress = $('input[name="selectedAddress"]:checked').val();
    let userLoggedIn = selectedAddress !== undefined && selectedAddress !== "";

    if (userLoggedIn) {
      requestData = {
        addressId: selectedAddress
      };
    } else {
      requestData = {
        cityId: $('#city').val(),
        districtId: $('#district').val(),
        neighbourhoodId: $('#neighbourhood').val(),
        addressLine1: $('#addressLine1').val(),
        postalCode: $('#postalCode').val(),
        fullName: $('#firstName').val() + " " + $('#lastName').val(),
        email: $('#email').val(),
        phone: $('#phone').val()
      };
    }

    $('#btnCheckout')
      .prop("disabled", true)
      .html('<span class="spinner-border spinner-border-sm"></span> Lütfen bekleyin...');

    $.post('/Basket/AddOrder', requestData, function (response) {
      if (response.success) {
        Swal.fire("Başarılı", "Siparişiniz oluşturuldu!", "success").then(() => {
          window.location.href = `/Basket/OrderConfirmation?orderId=${response.orderId}`;
        });
      } else {
        Swal.fire("", response.message, "warning");
        $('#btnCheckout').prop("disabled", false).text("Siparişi Onayla ve Ödeme Yap");
      }
    }).fail(function () {
      Swal.fire("Hata", "İşlem sırasında bir hata oluştu.", "error");
      $('#btnCheckout').prop("disabled", false).text("Siparişi Onayla ve Ödeme Yap");
    });
  });

  // Sayfa yüklendiğinde buton durumunu kontrol et
  checkCheckoutAvailability();

});

function updateBasketCount() {
  $.ajax({
    url: "/Basket/GetBasketItemCount",
    type: "GET",
    success: function (response) {
      if (response.success) {
        let basketCount = response.count;
        let basketBadge = $("#basketItemCount");

        if (basketCount > 0) {
          basketBadge.text(basketCount).show();
        } else {
          basketBadge.hide();
        }
      }
    },
    error: function () {
      console.error("Sepet sayısını alırken hata oluştu.");
    }
  });
}

$(document).ready(function () {
  $('#city').change(function () {
    var cityId = $(this).val();
    if (cityId) {
      $.ajax({
        url: '/Basket/GetDistrictsByCityId',
        type: 'GET',
        data: { cityId: cityId },
        dataType: 'json',
        success: function (response) {
          if (response.length > 0) {
            $('#district').html('<option value="">İlçe Seçiniz</option>');
            $.each(response, function (index, item) {
              $('#district').append(`<option value="${item.id}">${item.name}</option>`);
            });
          } else {
            $('#district').html('<option value="">Bu şehre ait ilçe bulunamadı.</option>');
          }
        },
        error: function () {
          Swal.fire("Hata", "İlçeler yüklenirken bir hata oluştu.", "error");
        }
      });
    } else {
      $('#district').html('<option value="">Önce Şehir Seçiniz</option>');
      $('#neighbourhood').html('<option value="">Önce İlçe Seçiniz</option>');
    }
  });
});

$(document).ready(function () {
  $('#district').change(function () {
    var districtId = $(this).val();
    if (districtId) {
      $.ajax({
        url: '/Basket/GetNeighbourhoodsByDistrictId',
        type: 'GET',
        data: { districtId: districtId },
        dataType: 'json',
        success: function (response) {
          if (response.success && response.data.length > 0) {
            $('#neighbourhood').html('<option value="">Mahalle Seçiniz</option>');
            $.each(response.data, function (index, item) {
              $('#neighbourhood').append(`<option value="${item.id}">${item.name}</option>`);
            });
          } else {
            $('#neighbourhood').html('<option value="">Bu ilçeye ait mahalle bulunamadı.</option>');
          }
        },
        error: function () {
          Swal.fire("Hata", "Mahalleler yüklenirken bir hata oluştu.", "error");
        }
      });
    } else {
      $('#neighbourhood').html('<option value="">Önce İlçe Seçiniz</option>');
    }
  });
});





//ödeme işlemleri
//ödeme işlemleri

$(document).ready(function () {

  $("#btnPay").click(function () {

    $("#otpModalBody").html("İşlem yapılıyor, lütfen bekleyin...");
    var otpModal = new bootstrap.Modal(document.getElementById('otpModal'));
    otpModal.show();

    // Step 1: 3D Başlat
    $.ajax({
      url: "/Home/StartThreeD/",
      type: "POST",
      success: function (data) {

        var threeDSessionId = data.threeDSessionId;

        // Step 2: Kart Gönder
        $.ajax({
          url: "/Home/ProcessCard/",
          type: "POST",
          contentType: "application/json",
          data: JSON.stringify(threeDSessionId),
          success: function (responseContent) {

            if (responseContent.startsWith("http")) {

              // URL döndü (iframe)
              $("#otpModalBody").html('<iframe style="width:100%; height:600px; border:none;" src="' + responseContent + '"></iframe>');

            } else {

              // HTML döndü (popup aç)
              var newWindow = window.open("", "_blank");
              newWindow.document.open();
              newWindow.document.write(responseContent);
              newWindow.document.close();

              otpModal.hide();
            }

            // 3D işlemi bitince sonucu sorgula (3 dakika sonra sorgulayalım)
            setTimeout(function () {
              checkThreeDResult(threeDSessionId);
            }, 180000); // 3 dakika
          },
          error: function () {
            $("#otpModalBody").html("<span style='color:red;'>Kart gönderme işlemi sırasında hata oluştu.</span>");
          }
        });
      },
      error: function () {
        $("#otpModalBody").html("<span style='color:red;'>3D başlatılırken hata oluştu.</span>");
      }
    });
  });

  function checkThreeDResult(threeDSessionId) {
    $.ajax({
      url: "/Home/CheckThreeDResult/",
      type: "POST",
      contentType: "application/json",
      data: JSON.stringify(threeDSessionId),
      success: function (result) {

        $("#otpModalBody").html('<pre>' + JSON.stringify(result, null, 2) + '</pre>');

      },
      error: function () {
        $("#otpModalBody").html("<span style='color:red;'>3D Sonucu sorgulama sırasında hata oluştu.</span>");
      }
    });
  }

});

