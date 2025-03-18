

$(document).ready(function () {
  $("#searchInput").on("input", function () {
    let searchTerm = $(this).val().trim();
    if (searchTerm.length < 2) {
      $("#searchResults").hide(); // 🔥 2 karakterden azsa dropdown kapanacak
      return;
    }
    $.ajax({
      url: "/Products/SearchSuggestions",
      type: "GET",
      data: { searchTerm: searchTerm },
      success: function (response) {
        if (response.success && response.data.length > 0) {
          let html = "";
          response.data.forEach(product => {
            html += `
                            <a href="/Products/Detail?productId=${product.id}">
                                <img src="/uploads/productimages/${product.imageUrl}" alt="${product.name}">
                                <span>${product.name}</span>
                            </a>`;
          });
          $("#searchResults").html(html).show();
        } else {
          $("#searchResults").html('<div style="font-size:large;color:red;" class="no-results">Sonuç bulunamadı</div>').show();
        }
      },
      error: function () {
        $("#searchResults").hide();
      }
    });
  });

  // 🔥 Kullanıcı inputtan çıkınca dropdown'ı gizle
  $(document).click(function (e) {
    if (!$(e.target).closest(".box-formsearch").length) {
      $("#searchResults").hide();
    }
  });

  // 🔥 Input genişliği değişirse dropdown genişliği de güncellensin
  $(window).resize(function () {
    $("#searchResults").css("width", $("#searchInput").outerWidth());
  });

  updateBasketCount();
});


$("#logoutbtn").click(function () {
  $.ajax({
    type: "GET",
    url: "/Panel/Auth/Logout", // Logout action
    success: function (data) {
      if (data === true) {
        window.location.href = "/Home/Index/";
      }
    },
    error: function (err) {
      console.error("Logout failed: ", err);
    }
  });
});


function updateBasketCount() {
  $.ajax({
    url: "/Basket/GetBasketItemCount",
    type: "GET",
    success: function (response) {
      console.log("Sepet API Yanıtı:", response); // 🔥 Gelen yanıtı konsola yaz
      if (response.success) {
        let basketCount = parseInt(response.count, 10); // 🔥 Sayıya çevir
        let basketBadge = $("#basketItemCount");

        if (basketCount > 0) {
          basketBadge.text(basketCount).show();
        } else {
          basketBadge.text("").hide(); // 🔥 0 ise tamamen temizle ve gizle
        }
      }
    },
    error: function (xhr, status, error) {
      console.error("Sepet sayısını alırken hata oluştu:", error);
    }
  });
}


document.querySelectorAll('.language-change').forEach(item => {
  item.addEventListener('click', function () {
    var culture = this.getAttribute('data-culture');
    fetch('/Home/ChangeLanguage?culture=' + culture, { method: 'POST' })
      .then(response => location.reload()); // Sayfayı yenileyerek değişikliği uygula
  });
});




document.addEventListener("DOMContentLoaded", function () {
  loadCategories();

  function loadCategories() {
    fetch("/Home/GetCategoriesHtml")
      .then(response => response.text())
      .then(html => {
        let menusMenu = document.querySelector("#categoryMenu .has-mega-menu:nth-child(2)"); // "Menus" menüsünü hedefle

        if (menusMenu) {
          let existingSubMenu = menusMenu.querySelector(".sub-menu");

          if (!existingSubMenu) {
            // Eğer daha önce bir alt menü yoksa, oluştur
            menusMenu.insertAdjacentHTML("beforeend", html);
          } else {
            // Eğer zaten alt menü var ise, içeriği güncelle
            existingSubMenu.innerHTML = html;
          }
        } else {
          console.error("'Menus' menüsü bulunamadı!");
        }
      })
      .catch(error => console.error("Kategorileri alırken hata oluştu:", error));
  }
});
