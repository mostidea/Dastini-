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
                    swal({
                        icon: 'success',
                        title: 'Başarılı!',
                        text: response.message,
                        confirmButtonText: 'Tamam'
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