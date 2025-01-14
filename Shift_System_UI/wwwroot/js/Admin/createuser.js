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
    $('#submitButton').on('click', function (e) {
        e.preventDefault();
        var isStore = $('#IsStore').val();
        var isValid = true;
        if (isStore === 'true') {
            $('#storeDetails input').each(function () {
                if (!$(this).val()) {
                    isValid = false;
                    $(this).addClass('is-invalid');
                } else {
                    $(this).removeClass('is-invalid');
                }
            });
        }
        if (!isValid) {
            swal({
                title: "Hata!",
                text: "Lütfen tüm zorunlu alanları doldurun.",
                icon: "error",
                button: "Tamam"
            });
            return;
        }
        var formData = $('#createUserForm').serialize();
        $.ajax({
            url: '/Admin/CreateUser',
            type: 'POST',
            data: formData,
            success: function (response) {
                if (response.success) {
                    swal({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        window.location.reload();
                    });
                } else {
                    swal({
                        title: "Hata!",
                        text: response.message,
                        icon: "error",
                        button: "Tamam"
                    });
                }
            },
            error: function () {
                swal({
                    title: "Hata!",
                    text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                    icon: "error",
                    button: "Tamam"
                });
            }
        });
    });
});
