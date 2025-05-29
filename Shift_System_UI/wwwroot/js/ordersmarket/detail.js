
$(document).ready(function () {
    $(".assignStoreBtn").click(function () {
        var orderMarketId = $("#orderMarketId").val();
        var storeId = $(this).data("store-id");

        Swal.fire({ title: "Onay", text: "Bu siparişi seçilen mağazaya atamak istiyor musunuz?", icon: "question", showCancelButton: true, confirmButtonText: "Evet!", cancelButtonText: "İptal" }).then((result) => {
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




///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
function getOrderId() {
    return $("#orderMarketId").val();
}

$("#createYurticiBtn").click(function () {
    const orderId = getOrderId();
    if (!orderId) return;

    Swal.fire({
        title: 'Onay',
        text: 'Yurtiçi gönderi oluşturulacak, emin misiniz?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Evet, oluştur!',
        cancelButtonText: 'İptal'
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({
                title: 'Gönderi Oluşturuluyor...',
                text: 'Lütfen bekleyiniz...',
                allowOutsideClick: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

            $.ajax({
                url: `/Panel/OrdersMarket/YurticiCreateShipmentRaw?orderid=${orderId}`,
                type: "POST",
                success: function (res) {
                    Swal.close();
                    console.log("Gönderi Oluşturma:", res);
                    if (res.success === true) {
                        Swal.fire("Başarılı", res.message, "success").then(() => location.reload());
                    } else {
                        Swal.fire("Hata", res.message || "Gönderi oluşturulamadı.", "error");
                    }
                },
                error: function (xhr) {
                    Swal.close();
                    console.error("Gönderi Oluşturma Hatası:", xhr.responseText);
                    Swal.fire("Hata", "Bir hata oluştu.", "error");
                }
            });
        }
    });
});


$("#cancelYurticiBtn").click(function () {
    const orderId = getOrderId();
    if (!orderId) return;

    Swal.fire({
        title: 'Onay',
        text: 'Yurtiçi gönderi iptal edilecek, emin misiniz?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Evet, iptal et!',
        cancelButtonText: 'İptal'
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({
                title: 'Gönderi İptal Ediliyor...',
                text: 'Lütfen bekleyiniz...',
                allowOutsideClick: false,
                didOpen: () => {
                    Swal.showLoading();
                }
            });

            $.ajax({
                url: `/Panel/OrdersMarket/YurticiCancelShipmentRaw?orderid=${orderId}`,
                type: "POST",
                success: function (res) {
                    Swal.close();
                    console.log("Gönderi İptal:", res);
                    if (res.success === true) {
                        Swal.fire("Başarılı", res.message, "success").then(() => location.reload());
                    } else {
                        Swal.fire("Hata", res.message || "İptal edilemedi.", "error");
                    }
                },
                error: function (xhr) {
                    Swal.close();
                    console.error("İptal Hatası:", xhr.responseText);
                    Swal.fire("Hata", "Sunucu hatası oluştu.", "error");
                }
            });
        }
    });
});


$("#queryYurticiBtn").click(function () {
    const orderId = $("#orderMarketId").val();
    if (!orderId) return;

    $("#yurticiQueryModalBody").html('<div class="text-muted text-center">Veriler yükleniyor, lütfen bekleyiniz...</div>');
    $("#yurticiQueryModal").modal("show");

    $.ajax({
        url: `/Panel/OrdersMarket/YurticiQueryShipmentRaw?orderid=${orderId}`,
        type: "POST",
        success: function (res) {
            if (res.success === true && res.data) {
                let html = `
                <div class="table-responsive">
                  <table class="table table-bordered table-striped">
                    <thead class="table-light">
                      <tr>
                        <th>CargoKey</th>
                        <th>InvoiceKey</th>
                        <th>Durum</th>
                        <th>Mesaj</th>
                        <th>JobId</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td>${res.data.cargoKey || "-"}</td>
                        <td>${res.data.invoiceKey || "-"}</td>
                        <td>${res.data.operationStatus || "-"}</td>
                        <td>${res.data.operationMessage || "-"}</td>
                        <td>${res.data.jobId || "-"}</td>
                      </tr>
                    </tbody>
                  </table>
                </div>`;

                if (res.data.itemDetails && res.data.itemDetails.length > 0) {
                    html += `
                    <h6 class="mb-2 text-dark">Gönderi İşlem Geçmişi</h6>
                    <div class="table-responsive">
                      <table class="table table-bordered table-striped">
                        <thead class="table-light">
                          <tr>
                            <th>Tarih</th>
                            <th>Durum</th>
                            <th>Açıklama</th>
                          </tr>
                        </thead>
                        <tbody>`;
                    res.data.itemDetails.forEach(function (item) {
                        html += `
                        <tr>
                          <td>${item.operationDate || "-"}</td>
                          <td>${item.operationStatus || "-"}</td>
                          <td>${item.operationMessage || "-"}</td>
                        </tr>`;
                    });
                    html += `</tbody></table></div>`;
                }

                $("#yurticiQueryModalBody").html(html);
            } else {
                $("#yurticiQueryModalBody").html(`<div class="alert alert-warning">${res.message || "Sorgulama sonucu alınamadı."}</div>`);
            }
        },
        error: function (xhr) {
            $("#yurticiQueryModalBody").html(`<div class="alert alert-danger">Hata oluştu: ${xhr.responseText}</div>`);
        }
    });
});


//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

function dhlBarcode(orderId, existingZplJson) {
    if (existingZplJson && existingZplJson.length > 10) {
        // ✅ ZPL zaten varsa modal göster (parse et)
        try {
            const data = JSON.parse(existingZplJson);
            showBarcodeModal(data);
        } catch (e) {
            Swal.fire("Hata", "Barkod verisi çözümlenemedi.", "error");
        }
        return;
    }

    // 🔁 İlk defa oluşturulacaksa onay al
    Swal.fire({
        title: "Onay",
        text: "Bu gönderi için barkod oluşturulacak. Devam etmek istiyor musunuz?",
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
            url: '/Panel/OrdersMarket/GetDHLBarcodes?orderId=' + orderId,
            type: 'GET',
            success: function (data) {
                Swal.close();
                if (data && Array.isArray(data)) {
                    Swal.fire("Başarılı", "Barkod başarıyla oluşturuldu.", "success")
                        .then(() => location.reload());
                } else {
                    Swal.fire("Hata", "Barkod oluşturulamadı.", "error");
                }
            },
            error: function () {
                Swal.close();
                Swal.fire("Hata", "Sunucu hatası oluştu.", "error");
            }
        });
    });
}


function showBarcodeModal(data) {
    $("#zplModalBody").empty();
    data.forEach((item) => {
        item.barcodes.forEach((b) => {
            const encodedZpl = encodeURIComponent(b.value);
            const imgUrl = `https://api.labelary.com/v1/printers/8dpmm/labels/4x6/0/${encodedZpl}`;
            $("#zplModalBody").append(`
         <button onclick="printSingleLabel('${imgUrl}')" class="btn btn-primary w-100 mt-2">
            <i class="las la-print"></i> Yazdır
          </button>      
      <div class="mb-4">
          <strong>Parça ${b.pieceNumber}</strong> - Barkod: <code>${b.barcode}</code><br/>
          <img src="${imgUrl}" style="max-width:100%; border:1px solid #ccc;" class="mt-2 rounded shadow" />
          <br/>
            </div>
      `);
        });
    });
    $("#zplModalLabel").text("DHL Kargo Barkodları");
    $("#zplModal").modal("show");
}

function printSingleLabel(imgUrl) {
    const printWindow = window.open('', '_blank');
    printWindow.document.write(`
    <html>
      <head><title>Yazdır</title></head>
      <body style="margin:0; padding:0;">
        <img src="${imgUrl}" style="width:100%;"/>
        <script>
          window.onload = function() {
            window.print();
            window.onafterprint = window.close;
          };
        </script>
      </body>
    </html>
  `);
    printWindow.document.close();
}


function createShipmentDHL(orderId) {
    Swal.fire({
        title: "Onay",
        text: "DHL Kargo gönderisi başlatılacaktır. Devam etmek istiyor musunuz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet, Oluştur",
        cancelButtonText: "Vazgeç"
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({
                title: "Lütfen bekleyin...",
                text: "Talebiniz DHL kargoya iletiliyor, lütfen bekleyin.",
                allowOutsideClick: false,
                didOpen: () => Swal.showLoading()
            });

            $.ajax({
                url: "/Panel/OrdersMarket/CreateDHLBarcode",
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
    $("#DHLTrackingModal").modal("show");

    $.ajax({
        url: "/Panel/OrdersMarket/TrackDHLShipment?referenceId=" + referenceId,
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

function cancelDHLShipment(orderId) {
    Swal.fire({
        title: "Kargo İptali", text: "Bu gönderiyi DHL Kargo sisteminden iptal etmek istiyor musunuz?", icon: "warning", showCancelButton: true,
        confirmButtonText: "Evet, İptal Et",
        cancelButtonText: "Vazgeç"
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({ title: "İptal ediliyor...", allowOutsideClick: false, didOpen: () => Swal.showLoading() });

            $.ajax({
                url: "/Panel/OrdersMarket/CancelDHLShipment",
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

function cancelDHLBarcode(orderId) {
    Swal.fire({
        title: "Onay",
        text: "Bu gönderiye ait DHL barkodu iptal edilecek. Devam edilsin mi?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Evet, İptal Et",
        cancelButtonText: "Vazgeç"
    }).then((result) => {
        if (!result.isConfirmed) return;
        Swal.fire({ title: "İşlem Yapılıyor...", text: "Barkod iptal ediliyor, lütfen bekleyin.", allowOutsideClick: false, didOpen: () => Swal.showLoading() });
        $.ajax({
            url: "/Panel/OrdersMarket/CancelDHLBarcode",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(orderId),
            success: function (res) {
                Swal.close();
                Swal.fire("Başarılı", res.message, "success").then(() => location.reload());
            },
            error: function () {
                Swal.close();
                Swal.fire("Hata", "Barkod iptal işlemi başarısız oldu.", "error");
            }
        });
    });
}

