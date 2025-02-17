document.getElementById("uploadButton").addEventListener("click", function () {
    let formData = new FormData();
    let name = document.getElementById("brandName").value;
    let file = document.getElementById("brandLogo").files[0];

    if (!name || !file) {
        Swal.fire({
            title: "Uyarı!",
            text: "Lütfen marka adı ve logo seçin.",
            icon: "warning",
            confirmButtonText: "Tamam"
        });
        return;
    }

    formData.append("Name", name);
    formData.append("LogoFile", file);

    fetch("/Panel/Brands/AddBrand", {
        method: "POST",
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                Swal.fire({
                    title: "Başarılı!",
                    text: "Marka başarıyla eklendi.",
                    icon: "success",
                    confirmButtonText: "Tamam"
                }).then(() => {
                    location.reload(); // Sayfayı yenile
                });
            } else {
                Swal.fire({
                    title: "Hata!",
                    text: data.message,
                    icon: "error",
                    confirmButtonText: "Tamam"
                });
            }
        })
        .catch(error => {
            Swal.fire({
                title: "Hata!",
                text: "Beklenmeyen bir hata oluştu.",
                icon: "error",
                confirmButtonText: "Tamam"
            });
            console.error("Hata:", error);
        });
});
