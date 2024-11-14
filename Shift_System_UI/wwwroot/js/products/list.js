$(document).ready(function () {
    // Sepete ekle butonuna tıklandığında AJAX isteği gönder
    $('.add-to-basket').on('click', function (e) {
        e.preventDefault(); // Sayfa yenilenmesini engelle

        // Ürün bilgilerini butondan al
        var productId = $(this).data('product-id');
        var productName = $(this).data('product-name');
        var productPrice = $(this).data('product-price');
        var productPrice = $(this).data('product-price');
        var productImage = $(this).data('imageurl');

        $.ajax({
            url: '/Basket/AddToBasket',
            type: 'POST',
            data: {
                productimage: productImage,
                productId: productId,
                productName: productName,
                price: productPrice,
                quantity: 1
            },
            success: function (response) {
                if (response.success) {
                    // SweetAlert ile başarı mesajını göster
                    //swal({
                    //    icon: 'success',
                    //    title: 'Başarılı!',
                    //    text: response.message,
                    //    confirmButtonText: 'Tamam'
                    //});
                    // Bildirimin görünüm ayarları:
                    var placementFrom = "top"; // "top" veya "bottom" konumlandırma
                    var placementAlign = "center"; // "left", "center", veya "right" hizalama
                    var state = "success"; // Bildirim türü: "default", "primary", "secondary", "info", "success", "warning", "danger"
                    var style = "withicon"; // Bildirim stili: "plain" (ikonsuz) veya "withicon" (ikonlu)

                    var content = {
                        title: "Ürün Sepete Eklendi!", // Bildirim başlığı
                        message: "Sepete gitmek için lütfen tıklayın.", // Bildirim mesajı
                        icon: style == "withicon" ? "fa fa-check" : "none", // İkon (yalnızca "withicon" seçiliyse gösterilir)
                        url: "/Basket/Index/", // Tıklanabilir URL (isteğe bağlı)
                        target: "_blank" // URL hedefi (isteğe bağlı)
                    };

                    // Örnek bildirim gösterimi
                    $.notify(content, {
                        type: state,
                        placement: {
                            from: placementFrom,
                            align: placementAlign,
                        },
                        time: 5000, // Bildirim görünür kalma süresi (milisaniye cinsinden)
                        delay: 5000, // Gecikme süresi, bildirim ne kadar süre sonra otomatik kaybolacak
                    });
                } else {
                    // Başarısız durumlarda uyarı ver
                    swal({
                        icon: 'error',
                        title: 'Hata!',
                        text: 'Ürün sepete eklenemedi.',
                        confirmButtonText: 'Tamam'
                    });
                }
            },
            error: function () {
                swal({
                    icon: 'error',
                    title: 'Hata!',
                    text: 'Bir hata oluştu, lütfen tekrar deneyin.',
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});