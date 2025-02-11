

document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("productImages").addEventListener("change", function (event) {
        let previewContainer = document.getElementById("imagePreview");
        previewContainer.innerHTML = ""; // Önceki içerikleri temizle

        if (event.target.files.length === 0) {
            previewContainer.innerHTML = "<p class='text-muted'>Görselleri seçtiğinizde burada önizleme yapılacaktır.</p>";
            return;
        }

        Array.from(event.target.files).forEach(file => {
            if (file.type.startsWith("image/")) { // Sadece görselleri işle
                let reader = new FileReader();
                reader.onload = function (e) {
                    let imgElement = document.createElement("img");
                    imgElement.src = e.target.result;
                    imgElement.className = "img-thumbnail";
                    imgElement.style.width = "80px";
                    imgElement.style.height = "80px";
                    imgElement.style.objectFit = "cover";
                    imgElement.style.borderRadius = "8px";
                    imgElement.style.cursor = "pointer";
                    imgElement.title = file.name;

                    previewContainer.appendChild(imgElement);
                };
                reader.readAsDataURL(file);
            }
        });
    });
});

$(document).ready(function () {
    let variantIndex = 1;

    // Yeni Varyant Ekleme
    $('#addVariantBtn').click(function () {
        let newVariant = `
            <div class="variantRow row mb-2">
                <div class="col-md-3">
                    <input type="text" class="form-control form-control-sm" required name="Variants[${variantIndex}].Size" placeholder="Beden">
                </div>
                <div class="col-md-3">
                    <input type="text" class="form-control form-control-sm" required name="Variants[${variantIndex}].Color" placeholder="Renk">
                </div>
                <div class="col-md-2">
                    <input type="number" class="form-control form-control-sm" required name="Variants[${variantIndex}].Stock" placeholder="Stok">
                </div>
                <div class="col-md-2">
                    <input type="number" class="form-control form-control-sm" required name="Variants[${variantIndex}].Price" placeholder="Fiyat" step="0.01">
                </div>
                <div class="col-md-2">
                    <button type="button" class="btn btn-danger w-100 btn-sm removeVariant">
                        <i class="fas fa-trash"></i> Sil
                    </button>
                </div>
            </div>`;
        $('#variantContainer').append(newVariant);
        variantIndex++;
    });

    // Varyant Silme
    $(document).on('click', '.removeVariant', function () {
        $(this).closest('.variantRow').remove();
    });

    // Ürün Ekleme Formu Gönderme
    $('#addProductForm').submit(function (e) {
        e.preventDefault();
        var formData = new FormData(this);

        $.ajax({
            url: '/Products/AddProduct',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    $('#addProductModal').modal('hide');
                    Swal.fire({
                        title: "Başarılı!",
                        text: response.message,
                        icon: "success",
                        button: "Tamam"
                    }).then(() => {
                        location.reload();
                    });
                } else {
                    Swal.fire({
                        icon: 'warning',
                        title: 'Hata!',
                        text: response.message,
                        confirmButtonText: 'Tamam'
                    });
                }
            },
            error: function (response) {
                Swal.fire({
                    icon: 'error',
                    title: 'Hata!',
                    text: "İşlem başarısız oldu.",
                    confirmButtonText: 'Tamam'
                });
            }
        });
    });
});


function deleteImage(button) {
    const url = button.getAttribute("data-url");

    Swal.fire({
        text: "Bu resmi silmek istediğinizden emin misiniz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet, Sil",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(url, { method: 'GET' })
                .then(response => response.json())
                .then(data => {
                    Swal.fire({
                        text: data.succeeded ? data.message : "Resim silinirken bir hata oluştu: " + data.message,
                        icon: data.succeeded ? "success" : "error",
                        confirmButtonText: "Tamam"
                    }).then(() => {
                        if (data.succeeded) window.location.reload();
                    });
                })
                .catch(() => {
                    Swal.fire({
                        text: "Beklenmeyen bir hata oluştu.",
                        icon: "error",
                        confirmButtonText: "Tamam"
                    });
                });
        }
    });
}



$(document).ready(function () {
    $('#productUpdateForm').submit(function (e) {
        e.preventDefault(); // Sayfa yenilemesini engelle
        var formData = new FormData(this);
        $.ajax({
            url: '/Products/UpdateProduct', // Güncelleme işlemi için URL
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.succeeded) {
                    Swal.fire("Bilgi!", response.message, "success").then(() => location.reload());
                } else {
                    Swal.fire("Uyarı!", response.message, "warning");
                }
            },
            error: function (response) {
                Swal.fire("Hata!", "Lütfen tekrar deneyin", "error");
            }
        });
    });
});





function setShowCaseImage(button) {
    const url = button.getAttribute("data-url");
    Swal.fire({
        text: "Bu resmi vitrin görseli yapmak istiyor musunuz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(url, { method: 'GET' })
                .then(response => response.json())
                .then(data => {
                    Swal.fire({
                        text: data.succeeded ? data.message : "İşlem sırasında bir hata oluştu: " + data.message,
                        icon: data.succeeded ? "success" : "error",
                        confirmButtonText: "Tamam"
                    }).then(() => {
                        if (data.succeeded) window.location.reload();
                    });
                })
                .catch(() => {
                    Swal.fire({
                        text: "Beklenmeyen bir hata oluştu.",
                        icon: "error",
                        confirmButtonText: "Tamam"
                    });
                });
        }
    });
}







function addVariant(productId) {
    let size = $('#variantSize').val();
    let color = $('#variantColor').val();
    let stock = $('#variantStock').val();
    let price = $('#variantPrice').val();

    if (!size || !color || !stock || !price) {
        Swal.fire('Uyarı', 'Lütfen tüm alanları doldurun!', 'warning');
        return;
    }

    $.ajax({
        url: '/Products/AddVariant',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            Id: productId,
            Size: size,
            Color: color,
            Stock: parseInt(stock),
            Price: parseFloat(price)
        }),
        success: function (response) {
            Swal.fire('Başarılı!', response.message, 'success').then(() => location.reload());
        },
        error: function () {
            Swal.fire('Hata!', 'Varyant eklenirken bir hata oluştu.', 'error');
        }
    });
}

function deleteVariant(variantId) {
    Swal.fire({
        title: "Onayla",
        text: "Bu varyantın durumunu değiştirmek istediğinizden emin misiniz?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Evet, Güncelle",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: `/Products/DeleteVariant/${variantId}`,
                type: 'GET',
                success: function (response) {
                    Swal.fire('Başarılı!', response.message, 'success').then(() => location.reload());
                }
            });
        }
    });
}





$(document).ready(function () {
    $("#uploadButton").click(function () {
        let excelFile = $("#excelFile")[0].files[0];
        let zipFile = $("#imageZipFile")[0].files[0];

        if (!excelFile || !zipFile) {
            Swal.fire("Uyarı", "Lütfen Excel ve ZIP dosyalarını seçin!", "warning");
            return;
        }

        let formData = new FormData();
        formData.append("ExcelFile", excelFile);
        formData.append("ImageZipFile", zipFile); // ✅ ZIP dosyasını da ekliyoruz

        $.ajax({
            url: "/Products/ImportProducts",
            type: "POST",
            data: formData,
            contentType: false,
            processData: false,
            beforeSend: function () {
                $("#uploadButton").prop("disabled", true).html('<i class="fas fa-spinner fa-spin"></i> Yükleniyor...');
            },
            success: function (response) {
                Swal.fire({
                    title: "Başarılı!",
                    text: "Ürünler başarıyla yüklendi.",
                    icon: "success",
                    confirmButtonText: "Tamam"
                }).then(() => {
                    location.reload();
                });
            },
            error: function (xhr) {
                let errorMsg = xhr.responseJSON?.message || "Yükleme sırasında hata oluştu.";
                // showMessage(errorMsg, "danger");
                Swal.fire("HATA", errorMsg, "danger");
            },
            complete: function () {
                $("#uploadButton").prop("disabled", false).html('<i class="fas fa-cloud-upload-alt"></i> Yükle');
            }
        });
    });

});