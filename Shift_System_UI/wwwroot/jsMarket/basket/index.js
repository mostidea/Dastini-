
$(document).ready(function () {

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

    function checkCheckoutAvailability() {
        let selectedAddress = $('input[name="selectedAddress"]:checked').val();
        let userLoggedIn = selectedAddress !== undefined && selectedAddress !== "";

        let isValid = false;

        if (userLoggedIn) {
            isValid = true;
        } else {
            isValid =
                $('#city').val() !== "" &&
                $('#district').val() !== "" &&
                $('#neighbourhood').val() !== "" &&
                $('#addressLine1').val() !== "" &&
                $('#postalCode').val() !== "" &&
                $('#firstName').val() !== "" &&
                $('#lastName').val() !== "" &&
                $('#email').val() !== "" &&
                $('#phone').val() !== "";
        }

        $("#btnCheckout").prop("disabled", !isValid);
    }

    // Adres ve kullanıcı bilgileri değiştiğinde kontrolü güncelle
    $('#selectedAddress, #city, #district, #neighbourhood, #addressLine1, #postalCode, #firstName, #lastName, #email, #phone').on('input change', checkCheckoutAvailability);

    $('#btnCheckout').on('click', function () {
        let requestData;
        let selectedAddress = $('input[name="selectedAddress"]:checked').val();
        let userLoggedIn = selectedAddress !== undefined && selectedAddress !== "";

        if (userLoggedIn) {
            requestData = {
                addressId: selectedAddress
            };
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

        $('#btnCheckout')
            .prop("disabled", true)
            .html('<span class="spinner-border spinner-border-sm"></span> Lütfen bekleyin...');

        $.post('/Basket/AddOrder', requestData, function (response) {
            if (response.success) {
                Swal.fire("Başarılı", "Siparişiniz oluşturuldu!", "success").then(() => {
                    window.location.href = `/Basket/OrderConfirmation?orderno=${response.orderId}`;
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





 
$(document).ready(function () {

    // Maskeleri uygula (sadece görsel amaçlı)
    $('#CardNo').inputmask("9999 9999 9999 9999", { "placeholder": "____ ____ ____ ____" });
    $('#ExpireDate').inputmask("99 / 99", { "placeholder": "MM / YY" });
    $('#Cvv').inputmask("999", { "placeholder": "___" });

    $('#paymentForm').on('submit', function (e) {
        e.preventDefault();

        var $btn = $(this).find('button[type="submit"]');
        $btn.prop('disabled', true).text('3D Sayfasına Yönlendiriliyorsunuz...');

        // Unmasked değerleri al
        var cardNo = $('#CardNo').inputmask('unmaskedvalue'); // Sadece rakamlar (5521010140829928 gibi)
        var expireRaw = $('#ExpireDate').inputmask('unmaskedvalue'); // Örn: 1229
        var cvv = $('#Cvv').inputmask('unmaskedvalue');

        // Expire Date'i düzenle → 12/29 formatına getir
        var expireDate = expireRaw.substring(0, 2) + "/" + expireRaw.substring(2);

        // Geçici hidden inputlar ekle
        $('<input>').attr({
            type: 'hidden',
            name: 'CardNo',
            value: cardNo
        }).appendTo('#paymentForm');

        $('<input>').attr({
            type: 'hidden',
            name: 'ExpireDate',
            value: expireDate
        }).appendTo('#paymentForm');

        $('<input>').attr({
            type: 'hidden',
            name: 'Cvv',
            value: cvv
        }).appendTo('#paymentForm');

        // Masklı inputların adını değiştir (POST'a gitmesin diye)
        $('#CardNo').attr('name', 'CardNo_Masked');
        $('#ExpireDate').attr('name', 'ExpireDate_Masked');
        $('#Cvv').attr('name', 'Cvv_Masked');

        var formData = $(this).serialize();

        $.ajax({
            url: '/Payment/Pay',
            type: 'POST',
            data: formData,
            success: function (html) {
                document.open();
                document.write(html);
                document.close();
            },
            error: function (xhr) {
                alert("Hata oluştu: " + xhr.statusText);
                $btn.prop('disabled', false).text('Ödemeyi Tamamla');
            }
        });
    });

});
