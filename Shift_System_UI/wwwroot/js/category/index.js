$(document).ready(function () {
    // Kategori Ekleme
    $('#categoryForm').on('submit', function (e) {
        e.preventDefault();
        const categoryName = $('#categoryName').val().trim();
        if (!categoryName) {
            Swal.fire("Uyarı", "Kategori adı boş olamaz!", "warning");
            return;
        }

        $.ajax({
            url: '/Panel/Category/AddCategory',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ Name: categoryName }),
            success: function (response) {
                if (response.success) {
                    //Swal.mixin({
                    //    toast: !0, position: "top-end", showConfirmButton: !1, timer: 3e3,
                    //    timerProgressBar: !0, didOpen: e => { e.addEventListener("mouseenter", Swal.stopTimer), e.addEventListener("mouseleave", Swal.resumeTimer) }
                    //}).fire({ icon: "success", title: "Kategori Eklendi" }).then(() => location.reload());

                    Swal.fire("Başarılı!", "Kategori eklendi.", "success").then(() => location.reload());
                } else {
                    Swal.fire("Hata!", response.message || "Kategori eklenemedi.", "error");
                }
            }
        });
    });

    // Alt Kategori Ekleme
    $('#subCategoryForm').on('submit', function (e) {
        e.preventDefault();
        const subCategoryName = $('#subCategoryName').val().trim();
        const categoryId = $('#categoryId').val();

        if (!subCategoryName || !categoryId) {
            Swal.fire("Uyarı", "Alt kategori adı ve kategori seçimi gereklidir!", "warning");
            return;
        }

        $.ajax({
            url: '/Panel/Category/AddSubCategory',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ Name: subCategoryName, CategoryId: categoryId }),
            success: function (response) {
                if (response.success) {
                    Swal.fire("Başarılı!", "Alt kategori eklendi.", "success").then(() => location.reload());
                } else {
                    Swal.fire("Hata!", response.message || "Alt kategori eklenemedi.", "error");
                }
            }
        });
    });

    // Kategori Durumu Güncelleme
    $('.category-status-toggle').on('change', function () {
        const categoryId = $(this).data('category-id');
        const status = $(this).is(':checked');

        $.ajax({
            url: '/Panel/Category/ToggleCategoryStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ id: categoryId, status: status }),
            success: function (response) {
                if (response.success) {
                    //Swal.fire("Başarılı!", "Kategori durumu güncellendi.", "success");
                    Swal.fire("Başarılı!", "Kategori durumu güncellendi.", "success").then(() => location.reload());
                } else {
                    Swal.fire("Hata!", response.message, "error").then(() => location.reload());
                }
            }
        });
    });

    // Alt Kategori Durumu Güncelleme
    $('.subcategory-status-toggle').on('change', function () {
        const subCategoryId = $(this).data('subcategory-id');
        const status = $(this).is(':checked');

        $.ajax({
            url: '/Panel/Category/ToggleSubCategoryStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ id: subCategoryId, status: status }),
            success: function (response) {
                if (response.success) {
                    Swal.fire("Başarılı!", "Alt kategori durumu güncellendi.", "success").then(() => location.reload());
                } else {
                    Swal.fire("Hata!", response.message, "error").then(() => location.reload());
                }
            }
        });
    });
});
