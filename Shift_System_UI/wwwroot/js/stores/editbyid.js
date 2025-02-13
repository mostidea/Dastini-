$(document).ready(function () {
    $("#updateStoreInfo").click(function () {
        let storeData = {
            Id: "@Model.Id", // Mağaza ID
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
                $("#updateStoreInfo").prop("disabled", true).html('<i class="fas fa-spinner fa-spin"></i> Kaydediliyor...');
            },
            success: function (response) {
                Swal.fire({
                    title: "Başarılı!",
                    text: response.message,
                    icon: "success",
                    confirmButtonText: "Tamam"
                }).then(() => {
                    location.reload(); // ✅ Sayfa başarılı güncellemeden sonra yenileniyor
                });
            },
            error: function (xhr) {
                let errorMsg = xhr.responseJSON?.message || "Güncelleme sırasında hata oluştu.";
                Swal.fire("Hata!", errorMsg, "error");
            },
            complete: function () {
                $("#updateStoreInfo").prop("disabled", false).html('<i class="fas fa-edit"></i> Değiştir');
            }
        });
    });
});
