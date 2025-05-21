
$(document).ready(function () {
  $(".assignStoreBtn").click(function () {
    var orderMarketId = $("#orderMarketId").val();
    var storeId = $(this).data("store-id");

    Swal.fire({
      title: "Onay",
      text: "Bu siparişi seçilen mağazaya atamak istiyor musunuz?",
      icon: "question",
      showCancelButton: true,
      confirmButtonText: "Evet!",
      cancelButtonText: "İptal"
    }).then((result) => {
      if (result.isConfirmed) {
        $.ajax({
          url: "/Panel/OrdersMarket/AssignStoreToOrderMarket",
          type: "POST",
          contentType: "application/json",
          data: JSON.stringify({
            OrderMarketId: orderMarketId,
            StoreId: storeId
          }),
          success: function (response) {
            Swal.fire("Başarılı", "Sipariş mağazaya atandı.", "success").then(() => {
              $("#assignStoreModal").modal("hide"); // Modalı kapat
              location.reload(); // Sayfayı yenile
            });
          },
          error: function () {
            Swal.fire("Hata", "Bir hata oluştu, tekrar deneyin.", "error");
          }
        });
      }
    });
  });
});


function printOrder() {
  window.print();
}


function createShipmentZincirli() {
  $.ajax({
    type: "POST",
    url: "/Panel/OrdersMarket/CreateShipmentZincirli",
    success: function (data) {
      $("#result").text(JSON.stringify(data, null, 2));
    },
    error: function (xhr) {
      $("#result").text("Hata: " + xhr.responseText);
    }
  });
}

function queryShipmentStatus(cargoKey) {
  $.ajax({
    url: '/Panel/OrdersMarket/QueryShipment',
    type: 'POST',
    data: { cargoKey: cargoKey },
    success: function (result) {
      let output = '';
      //output += `
      //  <p><strong>Durum:</strong> ${result.outResult || 'Bilinmiyor'}</p>
      //  <p><strong>Müşteri Kodu:</strong> ${result.senderCustId || '-'}</p>
      //`;
      const detailList = result.shipmentDeliveryDetailVOField || result.shipmentDeliveryDetailVO;
      if (detailList?.length > 0) {
        output += `<hr/><h6>İşlem Detayı:</h6>`;
        detailList.forEach(item => {
          output += `
            <p>
              <strong> İşlem : </strong> ${item.operationMessage || 'Yok'} <br/>
              <strong> Job ID : </strong> ${item.jobId || '-'} <br/>
              <strong> Fatura No : </strong> ${item.invoiceKey || '-'}
            </p>`;
        });
      } else {
        output += "<p class='text-muted'>📭 Henüz kargo işlemi yapılmamış.</p>";
      }
      $('#shipment-status').html(output);
    },
    error: function () {
      $('#shipment-status').html('<p class="text-danger">Sorgulama sırasında bir hata oluştu.</p>');
    }
  });
}




function sendShipment(orderId) {
  var cargoCompany = parseInt($("#cargoCompanySelector").val());
  let kargoAdi = cargoCompany === 1 ? "MNG Kargo" : "Yurtiçi Kargo";

  Swal.fire({
    title: kargoAdi,
    text: `Siparişi ${kargoAdi} ile göndermek istiyor musunuz?`,
    icon: "question",
    showCancelButton: true,
    confirmButtonText: "Evet, Gönder",
    cancelButtonText: "İptal"
  }).then((result) => {
    if (result.isConfirmed) {
      const $btn = $(`[onclick="sendShipment('${orderId}')"]`);
      const originalText = $btn.html();

      $btn.prop("disabled", true).html('<i class="fas fa-spinner fa-spin"></i> İşleniyor. Lütfen bekleyin...');

      $.ajax({
        url: '/Panel/OrdersMarket/CreateShipment',
        type: 'POST',
        data: { orderId: orderId, cargoCompany: cargoCompany },
        success: function (res) {
          Swal.fire({
            title: "Bilgi",
            text: res.message || "Kargo oluşturuldu.",
            icon: "success"
          }).then(() => {
            location.reload();
          });
        },
        error: function (xhr) {
          let message = "İşlem sırasında bir hata oluştu.";
          try {
            message = xhr.responseText;
          } catch (e) { }

          // 🔥 JSON değilse hata yerine warning göstermek için kontrol
          Swal.fire({
            title: "Uyarı",
            text: message,
            icon: "warning"
          });

          $btn.prop("disabled", false).html(originalText);
        }
      });
    }
  });
}




function getZpl(orderId) {
  $.ajax({
    url: '/Panel/OrdersMarket/GetZplContent',
    type: 'POST',
    data: { orderId: orderId },
    success: function (res) {
      // Hem raw ZPL'yi göster, hem de barkodu görselleştir
      $("#zplContent").text(res.zpl);

      // Barkod görselini al (Labelary kullanılarak)
      $.ajax({
        url: 'https://api.labelary.com/v1/printers/8dpmm/labels/4x6/0/',
        type: 'POST',
        data: res.zpl,
        contentType: 'application/x-www-form-urlencoded',
        xhrFields: {
          responseType: 'blob'
        },
        success: function (data) {
          var url = window.URL.createObjectURL(data);
          $('#zplPreviewImage').attr('src', url).show();
        },
        error: function () {
          Swal.fire("Hata", "Barkod görseli oluşturulamadı.", "error");
        }
      });

      $("#zplModal").modal('show');
    },
    error: function () {
      Swal.fire("Hata", "ZPL verisi alınamadı.", "error");
    }
  });
}

function printZpl() {
  var img = document.getElementById('zplPreviewImage');
  if (img && img.src) {
    var printWindow = window.open('', '_blank');
    printWindow.document.write('<html><head><title>Barkod</title></head><body>');
    printWindow.document.write('<img src="' + img.src + '" style="width:100%;max-width:500px;"/>');
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    printWindow.print();
  } else {
    Swal.fire("Uyarı", "Yazdırılacak barkod bulunamadı.", "warning");
  }
}
