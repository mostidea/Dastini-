
$(document).ready(function () {

    loadBasket();

    function loadBasket() {
        $.ajax({
            url: '/Panel/Basket/GetBasket',
            type: 'GET',
            success: function (response) {
                if (response.success) {
                    if (response.data.length === 0) {
                        //$('#basket-content').html('<tr><td class="text-center" colspan="9">Sepetiniz boş</td></tr>');
                        updateSummary(0); // Eğer sepet boşsa toplamı sıfırla
                    } else {
                        renderBasketTable(response.data);
                    }
                }
            },
            error: function () {
                Swal.fire("Hata", "Sepet yüklenemedi. Lütfen tekrar deneyin", "error");
            }
        });
    }

    function renderBasketTable(items) {
        let html = '';
        let total = calculateTotal(items);
        let totalWithTax = calculateTotalWithTax(total, 18); // %18 KDV

        items.forEach(item => {
            let subTotal = item.price * item.quantity;
            html += `
                <tr>
                    <td><img src="${item.imageUrl || ''}"  class="rounded" width="50" height="50"></td>
                    <td><a style="color:black;">${item.productName}</a></td>
                    <td>${item.code}</td>
                    <td>${item.size}</td>
                    <td>${item.color}</td>
                    <td>₺${item.price.toFixed(2)}</td>
                    <td><input type="number" value="${item.quantity}" min="1" class="form-control update-quantity" data-product-id="${item.productVariantId}" style="width: 80px;"></td>
                    <td>₺${subTotal.toFixed(2)}</td>
                    <td><button class="btn btn-danger btn-sm remove-item" data-product-id="${item.productVariantId}"><i class="las la-times"></i></button></td>
                </tr>
            `;
        });

        $('#basket-content').html(html);
        updateSummary(total, totalWithTax);
    }

    function calculateTotal(items) {
        return items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    }

    function calculateTotalWithTax(total, taxRate) {
        return total + (total * taxRate / 100);
    }

    function updateSummary(total, totalWithTax) {
        let taxAmount = totalWithTax - total;
        $('#subtotal').text(`₺${total.toFixed(2)}`);
        $('#tax').text(`₺${taxAmount.toFixed(2)}`);
        $('#total').text(`₺${totalWithTax.toFixed(2)}`);
    }

    // Miktarı güncelleme işlemi
    $(document).on('change', '.update-quantity', function () {
        let productId = $(this).data('product-id');
        let quantity = parseInt($(this).val());
        $.ajax({
            url: '/Panel/Basket/UpdateQuantity',
            type: 'POST',
            data: { productId: productId, quantity: quantity },
            success: function (response) {
                if (response.success) {
                    loadBasket();
                } else {
                    Swal.fire("Hata", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata", "Miktar güncellenemedi. Lütfen tekrar deneyin", "error");
            }
        });
    });

    // Ürünü sepetten kaldırma işlemi
    $(document).on('click', '.remove-item', function () {
        let productId = $(this).data('product-id');
        $.ajax({
            url: '/Panel/Basket/RemoveFromBasket',
            type: 'POST',
            data: { productId: productId },
            success: function (response) {
                if (response.success) {
                    loadBasket();
                } else {
                    Swal.fire("Hata", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata", "Ürün kaldırılamadı. Lütfen tekrar deneyin", "error");
            }
        });
    });

    // Sepeti tamamen temizleme işlemi
    $('#clear-basket').on('click', function () {
        $.ajax({
            url: '/Panel/Basket/ClearBasket',
            type: 'POST',
            success: function (response) {
                if (response.success) {
                    //swal('Başarılı', response.message, 'success');
                    loadBasket();
                    Swal.fire("Temizlendi!");
                } else {
                    Swal.fire("Hata", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata", "Sepet temizlenemedi. Lütfen tekrar deneyin", "error");
            }
        });
    });

    // Ödeme tamamlama butonuna tıklama işlemi
    $('#btnPayment').on('click', function (e) {
        e.preventDefault();
        var description = $('#description').val();
        $.ajax({
            url: '/Panel/Orders/AddOrder',
            type: 'GET',
            data: { _description: description }, // Açıklama değerini gönder
            success: function (response) {
                if (response.succeeded === false) {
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
                    loadBasket();
                    $('#description').val("");
                    updateSummary(0, 0);
                    Swal.fire("Bilgi", response.message, "success");
                  
                } else {
                    Swal.fire("Hata", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata", "İşlem sırasında bir hata oluştu. Lütfen tekrar deneyin", "error");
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


