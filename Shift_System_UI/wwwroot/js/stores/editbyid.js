
$(document).ready(function () {
    $("#updateStoreInfo").click(function () {
        let storeData = {
            Id: $("#storeId").val(), // ✅ Model'den null gitmesini önlemek için input'tan alıyoruz
            Name: $("#storeName").val(),
            PostalCode: $("#postalCode").val(),
            TaxNumber: $("#taxNumber").val(),
            TaxOffice: $("#taxOffice").val(),
            PhoneNumber: $("#phoneNumber").val()
        };

        $.ajax({
            url: "/Panel/Store/UpdateStore",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(storeData),
            beforeSend: function () {
                $("#updateStoreInfo").prop("disabled", true).html('<i class="las la-spinner fa-spin"></i> Kaydediliyor...');
            },
            success: function (response) {
                Swal.fire({
                    title: "Başarılı!",
                    text: response.message,
                    icon: "success",
                    confirmButtonText: "Tamam"
                }).then(() => {
                    location.reload(); // ✅ Güncelleme sonrası sayfayı yenile
                });
            },
            error: function (xhr) {
                let errorMsg = xhr.responseJSON?.message || "Güncelleme sırasında hata oluştu.";
                Swal.fire("Hata!", errorMsg, "error");
            },
            complete: function () {
                $("#updateStoreInfo").prop("disabled", false).html('<i class="las la-edit"></i> Değiştir');
            }
        });
    });
});
