function saveSetting(id, inputType) {
    var formData = new FormData();
    formData.append("id", id);

    if (inputType === "file") {
        var fileInput = document.getElementById(`fileInput-${id}`);
        if (fileInput.files.length > 0) {
            formData.append("file", fileInput.files[0]);
        } else {
            swal({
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

    fetch('/Admin/WebSiteSettingSave', {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                swal({
                    title: "Başarılı!",
                    text: data.message,
                    icon: "success",
                    button: "Tamam"
                }).then(() => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Hata!",
                    text: data.message,
                    icon: "error",
                    button: "Tamam"
                });
            }
        })
        .catch(error => {
            swal({
                title: "Hata!",
                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                icon: "error",
                button: "Tamam"
            });
            console.error("Hata:", error);
        });
}
