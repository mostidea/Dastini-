$(document).ready(function () {
    // Yeni Modül Atama
    $("#assignModuleForm").submit(function (e) {
        e.preventDefault();
        let formData = {
            storeId: $("input[name='storeId']").val(),
            moduleId: $("select[name='moduleId']").val(),
            duration: $("input[name='duration']").val()
        };
        $.ajax({
            type: "POST",
            url: "/Panel/Store/AssignModule",
            data: formData,
            success: function (response) {
                if (response.success) {
                    Swal.fire("Başarılı!", response.message, "success").then(() => {
                        location.reload();
                    });
                } else {
                    Swal.fire("Hata!", response.message, "error");
                }
            },
            error: function () {
                Swal.fire("Hata!", "Bir hata oluştu, tekrar deneyin.", "error");
            }
        });
    });

    // Modül Süresi Uzatma (Kullanıcıdan Gün Alarak)
    window.extendModule = function (moduleId) {
        Swal.fire({
            title: "Modül Süresini Uzat",
            text: "Kaç gün uzatmak istiyorsunuz?",
            icon: "question",
            input: "number",
            inputAttributes: {
                min: 1,
                step: 1
            },
            showCancelButton: true,
            confirmButtonText: "Evet, uzat",
            cancelButtonText: "İptal",
            inputValidator: (value) => {
                if (!value || value < 1) {
                    return "Lütfen geçerli bir gün sayısı girin!";
                }
            }
        }).then((result) => {
            if (result.isConfirmed) {
                let duration = result.value; // Kullanıcının girdiği gün sayısı

                $.ajax({
                    type: "POST",
                    url: "/Panel/Store/ExtendModule",
                    data: { moduleId: moduleId, duration: duration },
                    success: function (response) {
                        if (response.success) {
                            Swal.fire("Başarılı!", response.message, "success").then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire("Hata!", response.message, "error");
                        }
                    },
                    error: function () {
                        Swal.fire("Hata!", "Bir hata oluştu, tekrar deneyin.", "error");
                    }
                });
            }
        });
    };

    // Modül Durdurma
    window.stopModule = function (moduleId) {
        Swal.fire({
            title: "Modülü Devre Dışı Bırak",
            text: "Bu modülü devre dışı bırakmak istediğinize emin misiniz?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Evet, durdur",
            cancelButtonText: "İptal"
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    type: "POST",
                    url: "/Panel/Store/StopModule",
                    data: { moduleId: moduleId },
                    success: function (response) {
                        if (response.success) {
                            Swal.fire("Başarılı!", response.message, "success").then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire("Hata!", response.message, "error");
                        }
                    },
                    error: function () {
                        Swal.fire("Hata!", "Bir hata oluştu, tekrar deneyin.", "error");
                    }
                });
            }
        });
    };
});
