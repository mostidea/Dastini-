$(document).ready(function () {

  // 🔃 Tümünü Aç / Kapat
  const toggleBtn = document.getElementById("toggleAllBtn");
  const openText = toggleBtn.getAttribute("data-open");
  const closeText = toggleBtn.getAttribute("data-close");
  let collapsed = false;

  toggleBtn.addEventListener("click", function () {
    document.querySelectorAll(".collapse").forEach(el => {
      if (collapsed) {
        new bootstrap.Collapse(el, { show: true });
      } else {
        new bootstrap.Collapse(el, { toggle: false }).hide();
      }
    });

    collapsed = !collapsed;
    toggleBtn.innerHTML = collapsed
      ? `<i class="las la-expand"></i> ${openText}`
      : `<i class="las la-compress"></i> ${closeText}`;
  });

  // 🔹 Ana Kategori Ekle
  $('#mainCategoryForm').on('submit', function (e) {
    e.preventDefault();
    const name = $('#mainCategoryName').val().trim();
    if (!name) {
      Swal.fire("Uyarı", "Ana kategori adı boş olamaz!", "warning");
      return;
    }

    $.ajax({
      url: '/Panel/Category/AddMainCategory',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ Name: name }),
      success: function (res) {
        if (res.success) {
          Swal.fire("Başarılı", "Ana kategori eklendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", res.message || "Eklenemedi.", "error");
        }
      }
    });
  });

  // 🔹 Kategori Ekle
  $('#categoryForm').on('submit', function (e) {
    e.preventDefault();
    const name = $('#categoryName').val().trim();
    const mainCategoryId = $('#mainCategoryId').val();

    if (!name || !mainCategoryId) {
      Swal.fire("Uyarı", "Kategori adı ve ana kategori seçimi zorunludur.", "warning");
      return;
    }

    $.ajax({
      url: '/Panel/Category/AddCategory',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ Name: name, MainCategoryId: mainCategoryId }),
      success: function (res) {
        if (res.success) {
          Swal.fire("Başarılı", "Kategori eklendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", res.message || "Eklenemedi.", "error");
        }
      }
    });
  });

  // 🔹 Alt Kategori Ekle
  $('#subCategoryForm').on('submit', function (e) {
    e.preventDefault();
    const name = $('#subCategoryName').val().trim();
    const categoryId = $('#categoryId').val();

    if (!name || !categoryId) {
      Swal.fire("Uyarı", "Alt kategori adı ve kategori seçimi zorunludur.", "warning");
      return;
    }

    $.ajax({
      url: '/Panel/Category/AddSubCategory',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ Name: name, CategoryId: categoryId }),
      success: function (res) {
        if (res.success) {
          Swal.fire("Başarılı", "Alt kategori eklendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", res.message || "Eklenemedi.", "error");
        }
      }
    });
  });

  // 🔄 Ana Kategori Durumu
  $('.main-status-toggle').on('change', function () {
    const id = $(this).data('main-id');
    const status = $(this).is(':checked');

    $.ajax({
      url: '/Panel/Category/ToggleMainCategoryStatus',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ id: id, status: status }),
      success: function (res) {
        if (res.success) {
          Swal.fire("Başarılı", "Durum güncellendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", res.message, "error");
        }
      }
    });
  });

  // 🔄 Kategori Durumu
  $('.category-status-toggle').on('change', function () {
    const id = $(this).data('category-id');
    const status = $(this).is(':checked');

    $.ajax({
      url: '/Panel/Category/ToggleCategoryStatus',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ id: id, status: status }),
      success: function (res) {
        if (res.success) {
          Swal.fire("Başarılı", "Durum güncellendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", res.message, "error");
        }
      }
    });
  });

  // 🔄 Alt Kategori Durumu
  $('.subcategory-status-toggle').on('change', function () {
    const id = $(this).data('subcategory-id');
    const status = $(this).is(':checked');

    $.ajax({
      url: '/Panel/Category/ToggleSubCategoryStatus',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ id: id, status: status }),
      success: function (res) {
        if (res.success) {
          Swal.fire("Başarılı", "Durum güncellendi.", "success").then(() => location.reload());
        } else {
          Swal.fire("Hata", res.message, "error");
        }
      }
    });
  });

});
