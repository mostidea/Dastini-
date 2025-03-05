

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
                        updateSummary(0, 0);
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
                    <td><button class="btn btn-brand-1-xl-bold remove-item" data-product-id="${item.productVariantId}"><i class="fas fa-times"></i> Sil </button></td>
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
                updateBasketCount();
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
                Swal.fire("", response.message, "success");
            } else {
                Swal.fire("Hata", response.message, "error");
            }
        });
    });

    $(document).ready(function () {
        function checkCheckoutAvailability() {
            let userLoggedIn = $('#selectedAddress').length > 0;
            let isValid = false;

            if (userLoggedIn) {
                isValid = $('#selectedAddress').val().trim() !== "";
            } else {
                isValid =
                    $('#city').val().trim() !== "" &&
                    $('#district').val().trim() !== "" &&
                    $('#neighbourhood').val().trim() !== "" &&
                    $('#addressLine1').val().trim() !== "" &&
                    $('#postalCode').val().trim() !== "" &&
                    $('#firstName').val().trim() !== "" &&
                    $('#lastName').val().trim() !== "" &&
                    $('#email').val().trim() !== "" &&
                    $('#phone').val().trim() !== "";
            }

            $("#btnCheckout").prop("disabled", !isValid);
        }

        // Adres ve kullanıcı bilgileri değiştiğinde kontrolü güncelle
        $('#selectedAddress, #city, #district, #neighbourhood, #addressLine1, #postalCode, #firstName, #lastName, #email, #phone').on('input change', checkCheckoutAvailability);

        $('#btnCheckout').on('click', function () {
            let requestData;
            let userLoggedIn = $('#selectedAddress').length > 0;

            if (userLoggedIn) {
                let addressId = $('#selectedAddress').val();
                requestData = { addressId: addressId };
            } else {
                requestData = {
                    cityId: $('#city').val(),
                    districtId: $('#district').val(),
                    neighbourhoodId: $('#neighbourhood').val(),
                    addressLine1: $('#addressLine1').val(),
                    postalCode: $('#postalCode').val(),
                    fullName: $('#firstName').val() + " " + $('#lastName').val(),
                    email: $('#email').val(),
                    phone: $('#phone').val()
                };
            }

            // Butonu devre dışı bırak ve spinner ekle
            $('#btnCheckout')
                .prop("disabled", true)
                .html('<span class="spinner-border spinner-border-sm"></span> Lütfen bekleyin...');

            $.post('/Basket/AddOrder', requestData, function (response) {
                if (response.success) {
                    Swal.fire("Başarılı", "Siparişiniz oluşturuldu!", "success").then(() => {
                        window.location.href = `/Basket/OrderConfirmation?orderId=${response.orderId}`;
                    });
                } else {
                    Swal.fire("", response.message, "warning");
                    $('#btnCheckout').prop("disabled", false).text("Siparişi Onayla ve Ödeme Yap");
                }
            }).fail(function () {
                Swal.fire("Hata", "İşlem sırasında bir hata oluştu.", "error");
                $('#btnCheckout').prop("disabled", false).text("Siparişi Onayla ve Ödeme Yap");
            });
        });

        // Sayfa yüklendiğinde buton durumunu kontrol et
        checkCheckoutAvailability();
    });


});


$(document).ready(function () {
    $('#city').change(function () {
        var cityId = $(this).val();
        if (cityId) {
            $.ajax({
                url: '/Basket/GetDistrictsByCityId',
                type: 'GET',
                data: { cityId: cityId },
                dataType: 'json',
                success: function (response) {
                    if (response.length > 0) {
                        $('#district').html('<option value="">İlçe Seçiniz</option>');
                        $.each(response, function (index, item) {
                            $('#district').append(`<option value="${item.id}">${item.name}</option>`);
                        });
                    } else {
                        $('#district').html('<option value="">Bu şehre ait ilçe bulunamadı.</option>');
                    }
                },
                error: function () {
                    Swal.fire("Hata", "İlçeler yüklenirken bir hata oluştu.", "error");
                }
            });
        } else {
            $('#district').html('<option value="">Önce Şehir Seçiniz</option>');
            $('#neighbourhood').html('<option value="">Önce İlçe Seçiniz</option>');
        }
    });

});


$(document).ready(function () {
    $('#district').change(function () {
        var districtId = $(this).val();
        if (districtId) {
            $.ajax({
                url: '/Basket/GetNeighbourhoodsByDistrictId',
                type: 'GET',
                data: { districtId: districtId },
                dataType: 'json',
                success: function (response) {
                    if (response.success && response.data.length > 0) {
                        $('#neighbourhood').html('<option value="">Mahalle Seçiniz</option>');
                        $.each(response.data, function (index, item) {
                            $('#neighbourhood').append(`<option value="${item.id}">${item.name}</option>`);
                        });
                    } else {
                        $('#neighbourhood').html('<option value="">Bu ilçeye ait mahalle bulunamadı.</option>');
                    }
                },
                error: function () {
                    Swal.fire("Hata", "Mahalleler yüklenirken bir hata oluştu.", "error");
                }
            });
        } else {
            $('#neighbourhood').html('<option value="">Önce İlçe Seçiniz</option>');
        }
    });
});



function updateBasketCount() {
    $.ajax({
        url: "/Basket/GetBasketItemCount",
        type: "GET",
        success: function (response) {
            if (response.success) {
                let basketCount = response.count;
                let basketBadge = $("#basketItemCount");

                if (basketCount > 0) {
                    basketBadge.text(basketCount).show();
                } else {
                    basketBadge.hide();
                }
            }
        },
        error: function () {
            console.error("Sepet sayısını alırken hata oluştu.");
        }
    });
}
