$(document).ready(function () {
    $(".assignStoreBtn").click(function () {
        var orderMarketId = $("#orderMarketId").val();
        var storeId = $(this).data("store-id");

        Swal.fire({
            title: "Emin misiniz?",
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