$("#campaignForm").on("submit", function (e) {
    e.preventDefault();

    var formData = new FormData(this);

    $(".subCategoryCheckbox:checked").each(function () {
        formData.append("SubCategoryIds", $(this).val());
    });

    $("#campaignForm button[type=submit]").prop("disabled", true);

    $.ajax({
        url: '/Panel/Campaigns/Create',
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        beforeSend: function () {
            Swal.fire({
                title: 'Kaydediliyor...',
                allowOutsideClick: false,
                didOpen: () => Swal.showLoading()
            });
        },
        success: function (res) {
            Swal.close();
            if (res.success) {
                Swal.fire("Başarılı", res.message, "success").then(() => {
                    location.reload();
                });
            } else {
                Swal.fire("Hata", res.message, "error");
                $("#campaignForm button[type=submit]").prop("disabled", false);
            }
        },
        error: function () {
            Swal.close();
            Swal.fire("Hata", "Bir hata oluştu.", "error");
            $("#campaignForm button[type=submit]").prop("disabled", false);
        }
    });
});
