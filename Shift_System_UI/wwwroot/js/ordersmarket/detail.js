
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






function createShipmentMNG(orderId) {
    Swal.fire({
        title: "Onay",
        text: "DHL Kargo gönderisi başlatılacaktır. Barkod oluşturulsun mu?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet, Oluştur",
        cancelButtonText: "Vazgeç"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: "/Panel/OrdersMarket/CreateMNGBarcode",
                type: "POST",
                contentType: "application/json",
                data: JSON.stringify(orderId),
                success: function (data) {
                    console.log("YANIT:", data);
                    try {
                        const parsed = typeof data === "string" ? JSON.parse(data) : data;
                        if (parsed.success === false && parsed.response) {
                            const errorObj = JSON.parse(parsed.response);
                            Swal.fire({
                                title: "Hata",
                                icon: "error",
                                html: `
                                    <strong>Kod:</strong> ${errorObj.error?.Code || 'Bilinmiyor'}<br/>
                                    <strong>Mesaj:</strong> ${errorObj.error?.Message || '-'}<br/>
                                    <strong>Açıklama:</strong> ${errorObj.error?.Description || '-'}
                                `,
                                confirmButtonText: "Tamam"
                            });
                            return;
                        }
                        let html = `<p><strong>Referans:</strong> ${parsed.referenceId}</p>`;
                        html += `<p><strong>Fatura:</strong> ${parsed.invoiceId}</p>`;
                        html += `<p><strong>Shipment ID:</strong> ${parsed.shipmentId}</p>`;
                        html += `<hr/><h5>Barkodlar:</h5><ul class='list-group'>`;
                        if (parsed.barcodes && parsed.barcodes.length > 0) {
                            parsed.barcodes.forEach(x => {
                                html += `<li class='list-group-item d-flex justify-content-between'>
                                            <span>Parça ${x.pieceNumber}</span>
                                            <code>${x.value}</code>
                                         </li>`;
                            });
                        } else {
                            html += `<div class='alert alert-warning'>Barkod verisi yok.</div>`;
                        }
                        html += "</ul>";
                        $("#barcodeResult").html(html);
                        $("#barcodeModal").modal("show");
                    } catch (e) {
                        Swal.fire("Hatalı dönüş", data, "error");
                    }
                },
                error: function (xhr) {
                    Swal.fire("İşlem Hatası", xhr.responseText || "Bilinmeyen bir hata oluştu.", "error");
                }
            });
        }
    });
}
