$(document).ready(function () {
    function toggleStoreDetails(isStore) {
        if (isStore === 'true') {
            $('#storeDetails input').each(function () {
                $(this).attr('required', true);
            });
            $('#storeDetails').show();
        } else {
            $('#storeDetails input').each(function () {
                $(this).removeAttr('required');
                $(this).val('');
            });
            $('#storeDetails').hide();
        }
    }

    toggleStoreDetails($('#IsStore').val());
    $('#IsStore').on('change', function () {
        toggleStoreDetails($(this).val());
    });

    $('#RoleName').on('change', function () {
        var selectedRole = $(this).val();
        if (selectedRole.toLowerCase() === 'dealer') {
            $('#IsStore').val('true').trigger('change'); // "Evet" yap ve değişiklik olayını tetikle
        }
    });

    $('#submitButton').on('click', function (e) {
        e.preventDefault();

        var isStore = $('#IsStore').val();
        var selectedRole = $('#RoleName').val();
        var isValid = true;

        // Mağaza seçimi yapıldıysa gerekli alanların kontrolü
        if (isStore === 'true') {
            $('#storeDetails input').each(function () {
                if (!$(this).val()) {
                    isValid = false;
                    $(this).addClass('is-invalid');
                } else {
                    $(this).removeClass('is-invalid');
                }
            });

            // Mağaza seçildi ama rol "Admin" değilse uyarı
            if (selectedRole.toLowerCase() !== 'dealer') {
                isValid = false;
                Swal.fire("Uyarı", "Mağaza için kullanıcı oluştururken rol seçimi 'Dealer' olmalıdır.", "warning");
                return;
            }
        }

        // Genel form doğrulama
        if (!isValid) {
            Swal.fire("Uyarı", "Lütfen eksik alanları doldurun.", "warning");
            return;
        }

        // Form verilerini al ve gönder
        var formData = $('#createUserForm').serialize();
        $.ajax({
            url: '/Panel/Admin/CreateUser',
            type: 'POST',
            data: formData,
            success: function (response) {
                if (response.success) {
                    Swal.fire("Bilgi", response.message, "success").then(() => {
                        window.location.reload();
                    });
                } else {
                    Swal.fire("Uyarı", response.message, "warning");
                }
            },
            error: function () {
                Swal.fire("Hata", "Bir sorun oluştu, lütfen tekrar deneyin.", "error");
            }
        });
    });
});



$(document).ready(function () {
    // İl seçildiğinde ilgili ilçeleri getir
    $('#City').on('change', function () {
        var cityId = $(this).val();
        $('#District').html('<option value="">Önce İl Seçin</option>');
        $('#Neighbourhood').html('<option value="">Önce İlçe Seçin</option>');

        if (cityId) {
            $.ajax({
                url: '/Panel/Admin/GetDistricts',
                type: 'GET',
                data: { cityId: cityId },
                success: function (data) {
                    $('#District').html('<option value="">İlçe Seçin</option>');
                    $.each(data, function (i, district) {
                        $('#District').append('<option value="' + district.id + '">' + district.name + '</option>');
                    });
                },
                error: function () {
                    Swal.fire("Hata", "İlçeler yüklenirken bir hata oluştu.", "error");
                }
            });
        }
    });

    // İlçe seçildiğinde ilgili mahalleleri getir
    $('#District').on('change', function () {
        var districtId = $(this).val();
        $('#Neighbourhood').html('<option value="">Önce İlçe Seçin</option>');

        if (districtId) {
            $.ajax({
                url: '/Panel/Admin/GetNeighbourhoods',
                type: 'GET',
                data: { districtId: districtId },
                success: function (data) {
                    $('#Neighbourhood').html('<option value="">Mahalle Seçin</option>');
                    $.each(data, function (i, neighbourhood) {
                        $('#Neighbourhood').append('<option value="' + neighbourhood.id + '">' + neighbourhood.name + '</option>');
                    });
                },
                error: function () {
                    Swal.fire("Hata", "Mahalleler yüklenirken bir hata oluştu.", "error");
                }
            });
        }
    });
});
