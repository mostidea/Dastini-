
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









function dhlBarcode(orderId) {
  Swal.fire({
    title: "Onay",
    text: "Bu gönderi için barkod oluşturulacak. Barkod oluşturulan gönderiler iptal edilemez. Devam etmek istiyor musunuz?",
    icon: "warning",
    showCancelButton: true,
    confirmButtonText: "Evet, Oluştur",
    cancelButtonText: "Vazgeç"
  }).then((result) => {
    if (!result.isConfirmed) return;

    Swal.fire({
      title: "Etiket Alınıyor...",
      text: "Barkod görseli hazırlanıyor, lütfen bekleyin.",
      allowOutsideClick: false,
      didOpen: () => Swal.showLoading()
    });

    $.ajax({
      url: '/Panel/OrdersMarket/GetMNGBarcodes?orderId=' + orderId,
      type: 'GET',
      success: function (data) {
        Swal.close();
        if (data && Array.isArray(data)) {
          $("#zplModalBody").empty(); // ✅ sadece barkod modalı temizlenir
          data.forEach((item) => {
            item.barcodes.forEach((b) => {
              const encodedZpl = encodeURIComponent(b.value);
              const imgUrl = `https://api.labelary.com/v1/printers/8dpmm/labels/4x6/0/${encodedZpl}`;
              $("#zplModalBody").append(`
                <div class="mb-4">
                  <strong>Parça ${b.pieceNumber}</strong> - Barkod: <code>${b.barcode}</code><br/>
                  <img src="${imgUrl}" style="max-width:100%; border:1px solid #ccc;" class="mt-2 rounded shadow" />
                  <br/>
                  <a href="${imgUrl}" target="_blank" download="etiket-${b.barcode}.png" class="btn btn-sm btn-outline-primary mt-2">
                    <i class="las la-download"></i> İndir
                  </a>
                </div>
              `);
            });
          });
          $("#zplModalLabel").text("MNG Kargo Barkodları");
          $("#zplModal").modal("show");
        } else {
          Swal.fire("Hata", "Etiket verisi alınamadı.", "error");
        }
      },
      error: function (xhr) {
        Swal.close();
        Swal.fire("Hata", xhr.responseText || "Etiket görüntülenemedi.", "error");
      }
    });
  });
}

function createShipmentMNG(orderId) {
  Swal.fire({
    title: "Onay",
    text: "MNG Kargo gönderisi başlatılacaktır. Barkod oluşturulsun mu?",
    icon: "question",
    showCancelButton: true,
    confirmButtonText: "Evet, Oluştur",
    cancelButtonText: "Vazgeç"
  }).then((result) => {
    if (result.isConfirmed) {

      Swal.fire({
        title: "İşleniyor...",
        text: "Sipariş kargoya iletiliyor, lütfen bekleyin.",
        allowOutsideClick: false,
        didOpen: () => Swal.showLoading()
      });

      $.ajax({
        url: "/Panel/OrdersMarket/CreateMNGBarcode",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(orderId),
        success: function (res) {
          Swal.close();
          if (res.success) {
            Swal.fire({
              icon: "success",
              title: "Başarılı",
              html: `
                Referans ID: <b>${res.referenceId}</b><br>
                Fatura ID: <b>${res.invoiceId}</b><br>
                Şube Kodu: <b>${res.branch}</b>
              `
            }).then(() => {
              location.reload();
            });
          } else {
            Swal.fire("Hata", res.message || "Gönderi başlatılamadı.", "error");
          }
        },
        error: function () {
          Swal.close();
          Swal.fire("Hata", "Sunucu hatası oluştu.", "error");
        }
      });
    }
  });
}


function showTracking(referenceId) {
  $("#trackingInfoContainer").html(`<div class="text-center text-muted">Takip bilgileri yükleniyor...</div>`);
  $("#mngTrackingModal").modal("show");

  $.ajax({
    url: "/Panel/OrdersMarket/TrackMNGShipment?referenceId=" + referenceId,
    method: "GET",
    success: function (res) {
      if (res && Array.isArray(res) && res.length > 0) {
        let html = `
          <div class="table-responsive">
            <table class="table table-bordered table-striped">
              <thead class="table-light">
                <tr>
                  <th scope="col">Tarih / Saat</th>
                  <th scope="col">Durum</th>
                  <th scope="col">Lokasyon</th>
                  <th scope="col">Adres</th>
                  <th scope="col">Telefon</th>
                </tr>
              </thead>
              <tbody>
        `;

        res.forEach(item => {
          html += `
            <tr>
              <td>${item.eventDateTime}</td>
              <td>${item.eventStatus}</td>
              <td>${item.location}</td>
              <td>${item.locationAddress}</td>
              <td>${item.locationPhone}</td>
            </tr>
          `;
        });

        html += `
              </tbody>
            </table>
          </div>
        `;

        $("#trackingInfoContainer").html(html);
      } else {
        $("#trackingInfoContainer").html(`<div class="alert alert-warning">Takip bilgisi bulunamadı.</div>`);
      }
    },
    error: function () {
      $("#trackingInfoContainer").html(`<div class="alert alert-danger">Takip bilgisi alınırken hata oluştu.</div>`);
    }
  });
}



function cancelMNGShipment(orderId) {
  Swal.fire({
    title: "Kargo İptali",
    text: "Bu gönderiyi MNG Kargo sisteminden iptal etmek istiyor musunuz?",
    icon: "warning",
    showCancelButton: true,
    confirmButtonText: "Evet, İptal Et",
    cancelButtonText: "Vazgeç"
  }).then((result) => {
    if (result.isConfirmed) {
      Swal.fire({
        title: "İptal ediliyor...",
        allowOutsideClick: false,
        didOpen: () => Swal.showLoading()
      });

      $.ajax({
        url: "/Panel/OrdersMarket/CancelMNGShipment",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(orderId),
        success: function (res) {
          Swal.close();
          Swal.fire("Başarılı", res.message, "success").then(() => location.reload());
        },
        error: function (xhr) {
          Swal.close();
          Swal.fire("Hata", xhr.responseText || "İptal işlemi başarısız oldu.", "error");
        }
      });
    }
  });
}
