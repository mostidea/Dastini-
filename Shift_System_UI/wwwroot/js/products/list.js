$(document).ready(function () {

    // Sepete ekle butonuna tıklandığında AJAX isteği gönder
    $('.add-to-basket').on('click', function (e) {
        e.preventDefault(); // Sayfa yenilenmesini engelle
        var productId = $(this).data('product-id');
        var productName = $(this).data('product-name');
        var productCode = $(this).data('product-code');
        var productPrice = $(this).data('product-price');
        var productPrice = $(this).data('product-price');
        var productImage = $(this).data('imageurl');
        $.ajax({
            url: '/Basket/AddToBasket',
            type: 'POST',
            data: {
                productCode: productCode,
                productimage: productImage,
                productId: productId,
                productName: productName,
                price: productPrice,
                quantity: 1
            },
            success: function (response) {
                if (response.success) {
                    Swal.fire("Bilgi", "Ürün Sepete Eklendi!", "success");
                } else {
                    Swal.fire({
                        icon: 'error',
                        title: 'Hata!',
                        text: 'Ürün sepete eklenemedi.',
                        confirmButtonText: 'Tamam'
                    });
                }
            },
            error: function () {
                Swal.fire({
                    icon: 'error',
                    title: 'Hata!',
                    text: 'Bir hata oluştu, lütfen tekrar deneyin.',
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});
