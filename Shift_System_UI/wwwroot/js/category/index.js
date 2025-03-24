$(document).ready(function () {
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




document.addEventListener("DOMContentLoaded", function () {
  const toggleBtn = document.getElementById("toggleAllBtn");
  const openText = toggleBtn.getAttribute("data-open");
  const closeText = toggleBtn.getAttribute("data-close");
  let collapsed = false;

  toggleBtn.addEventListener("click", function () {
    const allCollapsibles = document.querySelectorAll('[id^="subcategoryList-"]');
    allCollapsibles.forEach(el => {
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

  // 🔍 Gelişmiş Arama: Kategori + Alt Kategori
  const searchInput = document.getElementById("categorySearchInput");
  searchInput.addEventListener("input", function () {
    const filter = this.value.toLowerCase().trim();
    const categoryCards = document.querySelectorAll(".col-md-4");

    categoryCards.forEach(card => {
      const categoryName = card.querySelector(".card-header span").textContent.toLowerCase();

      // Alt kategorileri topla
      const subCategoryElements = card.querySelectorAll("ul li span");
      let subCategoryMatch = false;

      subCategoryElements.forEach(span => {
        if (span.textContent.toLowerCase().includes(filter)) {
          subCategoryMatch = true;
        }
      });

      // Eşleşme varsa göster
      if (categoryName.includes(filter) || subCategoryMatch) {
        card.style.display = "block";
      } else {
        card.style.display = "none";
      }
    });
  });
});
