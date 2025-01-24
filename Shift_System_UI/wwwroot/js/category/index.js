$(document).ready(function () {
    // Kategori Ekleme
    $('#categoryForm').on('submit', function (e) {
        e.preventDefault();
        const categoryName = $('#categoryName').val();
        if (!categoryName.trim()) {
            swal('Kategori adı boş olamaz!');
            return;
        }
        $.ajax({
            url: '/Category/AddCategory',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ Name: categoryName }),
            success: function (response) {
                if (response.success) {
                    Swal.fire("Kategori başarıyla eklendi!", "", "success").then(() => {
                        // Sayfa yenileme işlemi
                        location.reload();
                    });

                } else {
                    Swal.fire(response.message || 'Bir hata oluştu!');
                }
            }
        });
    });

    // Alt Kategori Ekleme
    $('#subCategoryForm').on('submit', function (e) {
        e.preventDefault();
        const subCategoryName = $('#subCategoryName').val();
        const categoryId = $('#categoryId').val();
        if (!subCategoryName.trim() || !categoryId) {
            swal('Alt kategori adı ve kategori seçimi gereklidir!');
            return;
        }
        $.ajax({
            url: '/Category/AddSubCategory',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ Name: subCategoryName, CategoryId: categoryId }),
            success: function (response) {
                if (response.success) {
                    Swal.fire("Alt kategori başarıyla eklendi!", "", "success").then(() => {
                        // Sayfa yenileme işlemi
                        location.reload();
                    });

                } else {
                    Swal.fire(response.message || 'Bir hata oluştu!');
                }
            }
        });
    });
});


$(document).ready(function () {
    // Category Status Toggle
    $('.category-status-toggle').on('change', function () {
        const categoryId = $(this).data('category-id');
        const status = $(this).is(':checked');
        $.ajax({
            url: '/Category/ToggleCategoryStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ id: categoryId, status: status }),
            success: function (response) {
                if (response.success) {
                    Swal.fire("Kategori durumu güncellendi!", "", "success");
                } else {
                    Swal.fire("Kategori durumu güncellenemedi!", "", "error");
                }
            }
        });
    });

    // SubCategory Status Toggle
    $('.subcategory-status-toggle').on('change', function () {
        const subCategoryId = $(this).data('subcategory-id');
        const status = $(this).is(':checked');
        $.ajax({
            url: '/Category/ToggleSubCategoryStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ id: subCategoryId, status: status }),
            success: function (response) {
                if (response.success) {
                    Swal.fire("Alt kategori durumu güncellendi!", "", "success");
                } else {
                    Swal.fire("Alt kategori durumu güncellenemedi!", "", "error");
                }
            }
        });
    });
});
