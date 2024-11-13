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
                        $('#basket-content').html('<p>Sepetiniz boş</p>');
                        $('#basket-actions').hide();
                    } else {
                        renderBasketTable(response.data);
                        $('#basket-actions').show();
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
        let html = `
                                    <table class="table">
                                        <thead>
                                            <tr>
                                                <th>Ürün</th>
                                                <th>Fiyat</th>
                                                <th>Adet</th>
                                                <th>Ara Toplam</th>
                                                <th>İşlemler</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                `;

        let total = 0;
        items.forEach(item => {
            let subTotal = item.price * item.quantity;
            total += subTotal;

            html += `
                                        <tr>
                                            <td class="shoping__cart__item">
                                                        <img src="${item.imageUrl || ''}" alt="${item.productName}" class="rounded" width="50" height="50" style="margin-right: 10px;">
                                                <span>${item.productName}</span>
                                            </td>
                                            <td class="shoping__cart__price">
                                                ₺${item.price.toFixed(2)}
                                            </td>
                                            <td class="shoping__cart__quantity">
                                                <div class="quantity">
                                                    <input type="number" value="${item.quantity}" min="1" class="form-control form-control-sm update-quantity" style="width: 70px;" data-product-id="${item.productId}">
                                                </div>
                                            </td>
                                            <td class="shoping__cart__total">
                                                ₺${subTotal.toFixed(2)}
                                            </td>
                                            <td class="shoping__cart__item__close">
                                                <button class="btn btn-danger btn-sm remove-item" data-product-id="${item.productId}">Sil</button>
                                            </td>
                                        </tr>
                                    `;
        });

        html += `
                                        </tbody>
                                    </table>
                                    <div class="shoping__checkout">
                                        <h5>Ödeme Özeti</h5>
                                        <ul>
                                            <li>Alt Toplam <span>₺${total.toFixed(2)}</span></li>
                                            <li>Tutar <span>₺${total.toFixed(2)}</span></li>
                                        </ul>
                                        <a href="#" class="primary-btn">Ödemeyi Tamamla</a>
                                    </div>
                                `;

        $('#basket-content').html(html);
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
                    swal('Başarılı', response.message, 'success');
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
                    swal('Başarılı', response.message, 'success');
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
                    swal('Başarılı', response.message, 'success');
                    loadBasket();
                } else {
                    swal('Hata', response.message, 'error');
                }
            },
            error: function () {
                swal('Hata', 'Sepet temizlenemedi. Lütfen tekrar deneyin.', 'error');
            }
        });
    });
});