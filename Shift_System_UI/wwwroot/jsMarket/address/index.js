function openAddressModal() {
    $("#addressId").val('');
    $("#addressLine1").val('');
    $("#cityId").val('');
    $("#districtId").empty().append('<option value="">Önce şehir seçiniz</option>');
    $("#postalCode").val('');
    $("#addressModal").modal("show");
}

function saveAddress() {
    var data = {
        Id: $("#addressId").val() || null,
        Name: $("#addressTitle").val(),
        AddressLine1: $("#addressLine1").val(),
        CityId: $("#cityId").val(),
        DistrictId: $("#districtId").val(),
        NeighbourhoodId: $("#neighbourhoodId").val(),
        PostalCode: $("#postalCode").val()
    };

    if (!data.AddressLine1 || !data.CityId || !data.DistrictId || !data.NeighbourhoodId || !data.PostalCode) {
        Swal.fire("Uyarı!", "Lütfen tüm alanları doldurunuz.", "warning");
        return;
    }

    var url = data.Id ? "/User/UpdateAddress" : "/User/AddAddress";

    $.ajax({
        type: "POST",
        url: url,
        contentType: "application/json",
        data: JSON.stringify(data),
        success: function (response) {
            if (response.success) {
                Swal.fire("Başarılı!", response.message, "success").then(() => location.reload());
            } else {
                Swal.fire("Hata!", response.message, "error");
            }
        },
        error: function () {
            Swal.fire("Hata!", "Sunucu ile bağlantı kurulurken bir hata oluştu.", "error");
        }
    });
}


function deleteAddress(id) {
    Swal.fire({
        title: "Emin misiniz?",
        text: "Bu adresi silmek istiyor musunuz?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        cancelButtonColor: "#3085d6",
        confirmButtonText: "Evet, sil!",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST",
                url: "/User/DeleteAddress",
                contentType: "application/json",
                data: JSON.stringify(id),
                success: function (response) {
                    if (response.success) {
                        Swal.fire("Silindi!", response.message, "success").then(() => location.reload());
                    } else {
                        Swal.fire("Hata!", response.message, "error");
                    }
                },
                error: function () {
                    Swal.fire("Hata!", "Sunucu ile bağlantı kurulurken bir hata oluştu.", "error");
                }
            });
        }
    });
}


function loadDistricts() {
    var cityId = $("#cityId").val();
    if (!cityId) return;

    $.ajax({
        url: "/User/GetDistrictsByCityId?cityId=" + cityId,
        type: "GET",
        success: function (data) {
            $("#districtId").empty().append('<option value="">İlçe Seçiniz</option>');
            data.forEach(function (district) {
                $("#districtId").append(`<option value="${district.id}">${district.name}</option>`);
            });
        },
        error: function () {
            Swal.fire("Hata!", "İlçeler yüklenirken bir hata oluştu!", "error");
        }
    });
}

// 📌 İlçe seçildiğinde mahalleleri getir
$("#districtId").change(function () {
    var districtId = $(this).val();
    if (!districtId) return;

    $.ajax({
        url: "/User/GetNeighbourhoodsByDistrictId?districtId=" + districtId,
        type: "GET",
        success: function (response) {
            if (!response.success) {
                Swal.fire("Hata!", "Mahalleler yüklenirken hata oluştu!", "error");
                return;
            }
            $("#neighbourhoodId").empty().append('<option value="">Mahalle Seçiniz</option>');
            response.data.forEach(function (neighbourhood) {
                $("#neighbourhoodId").append(`<option value="${neighbourhood.id}">${neighbourhood.name}</option>`);
            });
        },
        error: function () {
            Swal.fire("Hata!", "Mahalleler yüklenirken hata oluştu!", "error");
        }
    });
});



function editAddress(id) {
    $.ajax({
        type: "GET",
        url: "/User/GetById?id=" + id,
        success: function (response) {
            if (!response.success) {
                Swal.fire("Hata!", response.message || "Adres getirilemedi.", "error");
                return;
            }
            $("#addressId").val(response.id);
            $("#addressLine1").val(response.addressLine1);
            $("#addressTitle").val(response.addressLine1);
            $("#cityId").val(response.cityId);
            loadDistrictsForEdit(response.cityId, response.districtId);
            $("#postalCode").val(response.postalCode);
            $("#addressModal").modal("show");
        },
        error: function () {
            Swal.fire("Hata!", "Adres bilgisi alınırken hata oluştu.", "error");
        }
    });
}


function loadDistrictsForEdit(cityId, selectedDistrictId) {
    $.ajax({
        type: "GET",
        url: "/User/GetDistrictsByCityId?cityId=" + cityId,
        success: function (data) {
            $("#districtId").empty().append('<option value="">İlçe Seçiniz</option>');
            data.forEach(function (district) {
                var selected = (district.id === selectedDistrictId) ? "selected" : "";
                $("#districtId").append(`<option value="${district.id}" ${selected}>${district.name}</option>`);
            });
        },
        error: function () {
            Swal.fire("Hata!", "İlçeler yüklenirken hata oluştu!", "error");
        }
    });
}

