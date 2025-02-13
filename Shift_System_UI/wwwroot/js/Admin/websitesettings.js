function saveSetting(id, inputType) {
    var formData = new FormData();
    formData.append("id", id);

    if (inputType === "file") {
        var fileInput = document.getElementById(`fileInput-${id}`);
        if (fileInput.files.length > 0) {
            formData.append("file", fileInput.files[0]);
        } else {
            Swal.fire({
                title: "Hata!",
                text: "Lütfen bir dosya seçin.",
                icon: "error",
                button: "Tamam"
            });
            return;
        }
    } else if (inputType === "text") {
        var textInput = document.getElementById(`textInput-${id}`);
        formData.append("value", textInput.value);
    }

    fetch('/Panel/Admin/WebSiteSettingSave', {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                Swal.fire({
                    title: "Başarılı!",
                    text: data.message,
                    icon: "success",
                    button: "Tamam"
                }).then(() => {
                    location.reload();
                });
            } else {
                Swal.fire({
                    title: "Hata!",
                    text: data.message,
                    icon: "error",
                    button: "Tamam"
                });
            }
        })
        .catch(error => {
            Swal.fire({
                title: "Hata!",
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
            console.error("Hata:", error);
        });
}


function showImagePreview(imageUrl) {
    $("#modalPreviewImage").attr("src", imageUrl);
    $("#imagePreviewModal").modal("show");
}
