$(document).ready(function () {

    loadBasket();

    function loadBasket() {
        $.ajax({
            url: '/Basket/GetBasket',
            type: 'GET',
            success: function (response) {
                if (response.success) {
                    if (response.data.length === 0) {
                        $('#basket-content').html('<tr><td class="text-center" colspan="7">Sepetiniz boş</td></tr>');
                        updateSummary(0);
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
        let totalWithTax = calculateTotalWithTax(total, 18);

        items.forEach(item => {
            let subTotal = item.price * item.quantity;
            html += `
						<tr>
							<td><img src="${item.imageUrl || ''}" class="rounded" width="50" height="50"></td>
							<td><a style="color:black;">${item.productName}</a></td>
							<td>${item.size}</td>
							<td>${item.color}</td>
							<td>₺${item.price.toFixed(2)}</td>
							<td>
								<div class="product-quantity">
									<div class="quantity">
										<span class="icon icon-minus d-flex align-items-center update-quantity" data-product-id="${item.productVariantId}" data-change="-1">
											<svg width="24" height="24" fill="none"><path d="M17.75 11.25H6.25" stroke="currentColor" stroke-width="2"/></svg>
										</span>
										<input class="input-quantity border-0 text-center" type="text" value="${item.quantity}" min="1" data-product-id="${item.productVariantId}">
										<span class="icon icon-plus d-flex align-items-center update-quantity" data-product-id="${item.productVariantId}" data-change="1">
											<svg width="24" height="24" fill="none"><path d="M17.75 11.25H12.75V17.75H11.25V11.25H6.25" stroke="currentColor" stroke-width="2"/></svg>
										</span>
									</div>
								</div>
							</td>
							<td>₺${subTotal.toFixed(2)}</td>
							<td><button class="btn btn-danger btn-sm remove-item" data-product-id="${item.productVariantId}"><i class="fas fa-times"></i></button></td>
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
    $(document).on('click', '.update-quantity', function () {
        let productId = $(this).data('product-id');
        let change = parseInt($(this).data('change'));
        let inputField = $('input[data-product-id="' + productId + '"]');
        let newQuantity = Math.max(1, parseInt(inputField.val()) + change);

        $.post('/Basket/UpdateQuantity', { productId: productId, quantity: newQuantity }, function (response) {
            if (response.success) {
                loadBasket();
            } else {
                Swal.fire("Hata", response.message, "error");
            }
        });
    });

    // Ürünü sepetten kaldırma işlemi
    $(document).on('click', '.remove-item', function () {
        let productId = $(this).data('product-id');
        $.post('/Basket/RemoveFromBasket', { productId: productId }, function (response) {
            if (response.success) {
                loadBasket();
            } else {
                Swal.fire("Hata", response.message, "error");
            }
        });
    });

    // Sepeti tamamen temizleme işlemi
    $('#clear-basket').on('click', function () {
        $.post('/Basket/ClearBasket', function (response) {
            if (response.success) {
                loadBasket();
                Swal.fire("Temizlendi!");
            } else {
                Swal.fire("Hata", response.message, "error");
            }
        });
    });

    // Siparişi tamamlama işlemi
    $('#btnCheckout').on('click', function () {
        $.post('/Orders/AddOrder', function (response) {
            if (response.success) {
                Swal.fire("Başarılı", "Siparişiniz alındı!", "success").then(() => {
                    loadBasket();
                });
            } else {
                Swal.fire("Hata", response.message, "error");
            }
        });
    });

});




$('#btnCheckout').on('click', function () {
    let addressId = $('#selectedAddress').val();
    if (!addressId) {
        Swal.fire("Hata", "Lütfen bir adres seçiniz!", "error");
        return;
    }
    $.post('/Basket/AddOrder', { addressId: addressId }, function (response) {
        if (response.success) {
            Swal.fire("Başarılı", "Siparişiniz oluşturuldu!", "success").then(() => {
                window.location.href = "/Orders/Index";
            });
        } else {
            Swal.fire("Hata", response.message, "error");
        }
    });
});
