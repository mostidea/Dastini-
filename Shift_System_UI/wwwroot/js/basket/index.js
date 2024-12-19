
$(document).ready(function () {
    loadBasket();
    // Sepeti yükleyen fonksiyon
    function loadBasket() {
        $.ajax({
            url: '/Basket/GetBasket',
            type: 'GET',
            success: function (response) {
                if (response.success) {
                    if (response.data.length === 0) {
                        $('#basket-content').html('<tr><td colspan="5">Sepetiniz boş</td></tr>');
                        //$('#basket-actions').hide();
                    } else {
                        renderBasketTable(response.data);
                        //$('#basket-actions').show();
                    }
                }
            },
            error: function () {
                swal('Hata', 'Sepet yüklenemedi. Lütfen tekrar deneyin.', 'error');
            }
        });
    }

    // Sepet içeriğini tabloda gösteren fonksiyon
    function renderBasketTable(items) {
        let html = '';
        let total = 0;
        items.forEach(item => {
            let subTotal = item.price * item.quantity;
            total += subTotal;
            html += `
                <tr>
                    <td class="shoping__cart__item">
                        <img src="${item.imageUrl || ''}" alt="${item.productName}" class="rounded" width="50" height="50" style="margin-right: 10px;">
                    
                    </td>
                       <td class="shoping__cart__price">
                        <a style="color:black;" href="/Products/Details/${item.productId}">${item.productName}</a>
                    </td>
                       
                    <td class="shoping__cart__price">
                        ₺${item.price.toFixed(2)}
                    </td>
                    <td class="shoping__cart__quantity">
                        <div class="quantity">
                            <input type="number" value="${item.quantity}" min="1" class="form-control update-quantity" style="width: 70px;" data-product-id="${item.productId}">
                        </div>
                    </td>
                    <td class="shoping__cart__total">
                        ₺${subTotal.toFixed(2)}
                    </td>
                    <td class="shoping__cart__item__close">
                        <button class="btn btn-danger remove-item" data-product-id="${item.productId}">  <i class="fas fa-times"></i>   </button>
                    </td>
                </tr>
            `;
        });
        // Tablodaki verileri güncelle
        $('#basket-content').html(html);
        // Ödeme özetini güncelle
        $('#subtotal').text(`₺${total.toFixed(2)}`);
        $('#total').text(`₺${total.toFixed(2)}`);
    }

    // Miktarı güncelleme işlemi
    $(document).on('change', '.update-quantity', function () {
        let productId = $(this).data('product-id');
        let quantity = parseInt($(this).val());
        $.ajax({
            url: '/Basket/UpdateQuantity',
            type: 'POST',
            data: { productId: productId, quantity: quantity },
            success: function (response) {
                if (response.success) {
                    //swal('Başarılı', response.message, 'success');
                    loadBasket();
                } else {
                    swal('Hata', response.message, 'error');
                }
            },
            error: function () {
                swal('Hata', 'Miktar güncellenemedi. Lütfen tekrar deneyin.', 'error');
            }
        });
    });

    // Ürünü sepetten kaldırma işlemi
    $(document).on('click', '.remove-item', function () {
        let productId = $(this).data('product-id');
        $.ajax({
            url: '/Basket/RemoveFromBasket',
            type: 'POST',
            data: { productId: productId },
            success: function (response) {
                if (response.success) {
                    //swal('Başarılı', response.message, 'success');
                    loadBasket();
                } else {
                    swal('Hata', response.message, 'error');
                }
            },
            error: function () {
                swal('Hata', 'Ürün kaldırılamadı. Lütfen tekrar deneyin.', 'error');
            }
        });
    });

    // Sepeti tamamen temizleme işlemi
    $('#clear-basket').on('click', function () {
        $.ajax({
            url: '/Basket/ClearBasket',
            type: 'POST',
            success: function (response) {
                if (response.success) {
                    //swal('Başarılı', response.message, 'success');
                    loadBasket();
                    swal("Temizlendi!");
                } else {
                    swal('Hata', response.message, 'error');
                }
            },
            error: function () {
                swal('Hata', 'Sepet temizlenemedi. Lütfen tekrar deneyin.', 'error');
            }
        });
    });

    // Ödeme tamamlama butonuna tıklama işlemi
    $('#btnPayment').on('click', function (e) {
        e.preventDefault();
        // Toplam tutarı al
        const totalAmount = $('#total').text().replace('₺', '').trim();
        var _addressId = $("input[name='usage']:checked").val();
        if (!_addressId) {
            swal("Lütfen bir adres seçiniz!","");
            return;
        }

        // AJAX isteği ile Payment aksiyonunu çağır
        $.ajax({
            url: '/Home/Payment',
            type: 'GET',
            data: { total: totalAmount, addressId: _addressId }, // toplam tutarı ve adres ID'sini gönder
            success: function (response) {
                if (response.succeeded === false) {
                    //swal('Uyarı', response.message, 'warning');
                    swal(response.message, "", {
                        icon: "warning",
                        buttons: {
                            confirm: {
                                className: "btn btn-warning",
                            },
                        },
                    });
                }
                else if (response.succeeded === true) {
                    // Dönen iframe URL'sini modal içindeki iframe'e yerleştir
                    //$('#paymentIframe').attr('src', response.paymentUrl);
                    //$('#paymentModal').modal('show');
                    loadBasket();
                    location.href = "/Home/PaymentSuccess/";
                    //swal(response.message, "", {
                    //    icon: "success",
                    //    buttons: {
                    //        confirm: {
                    //            className: "btn btn-warning",
                    //        },
                    //    },
                    //});
                } else {
                    //swal('Hata', 'Ödeme işlemi başlatılamadı. Lütfen tekrar deneyin.', 'error');
                    location.href = "/Home/PaymentFailed/";
                }
            },
            error: function () {
                //swal('Hata', 'Ödeme işlemi sırasında bir hata oluştu. Lütfen tekrar deneyin.', 'error');
                location.href = "/Home/PaymentFailed/";
            }
        });
    });
});



$(document).ready(function () {
    //// Bildirimin görünüm ayarları:
    //var placementFrom = "top"; // "top" veya "bottom" konumlandırma
    //var placementAlign = "center"; // "left", "center", veya "right" hizalama
    //var state = "success"; // Bildirim türü: "default", "primary", "secondary", "info", "success", "warning", "danger"
    //var style = "withicon"; // Bildirim stili: "plain" (ikonsuz) veya "withicon" (ikonlu)

    //var content = {
    //    title: "Ürün Sepete Eklendi!", // Bildirim başlığı
    //    message: "Sepete gitmek için lütfen tıklayın.", // Bildirim mesajı
    //    icon: style == "withicon" ? "fa fa-check" : "none", // İkon (yalnızca "withicon" seçiliyse gösterilir)
    //    url: "/Basket/Index/", // Tıklanabilir URL (isteğe bağlı)
    //    target: "_blank" // URL hedefi (isteğe bağlı)
    //};

    //// Örnek bildirim gösterimi
    //$.notify(content, {
    //    type: state,
    //    placement: {
    //        from: placementFrom,
    //        align: placementAlign,
    //    },
    //    time: 5000, // Bildirim görünür kalma süresi (milisaniye cinsinden)
    //    delay: 5000, // Gecikme süresi, bildirim ne kadar süre sonra otomatik kaybolacak
    //});
});


