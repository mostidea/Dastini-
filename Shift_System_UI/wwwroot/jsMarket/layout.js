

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
                            <a href="/Products/Detail?id=${product.slug}"> <img width="45" height="45" src="/uploads/productimages/${product.imageUrl}" >
                                <span>${product.name}</span> </a>`;
          });
          $("#searchResults").html(html).show();
        } else {
          $("#searchResults").html('<div style="font-size:large;color:red;" class="no-results">Sonuç bulunamadı</div>').show();
        }
      }
    });
  });

  $(document).click(function (e) {
    if (!$(e.target).closest(".box-formsearch").length) {
      $("#searchResults").hide();
    }
  });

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
        window.location.href = "/";
      }
    }
  });
});


function updateBasketCount() {
  $.ajax({
    url: "/Basket/GetBasketItemCount",
    type: "GET",
    success: function (response) {
      if (response.success) {
        let basketCount = parseInt(response.count, 10); // 🔥 Sayıya çevir
        let basketBadge = $("#basketItemCount");

        if (basketCount > 0) {
          basketBadge.text(basketCount).show();
        } else {
          basketBadge.text("").hide(); // 🔥 0 ise tamamen temizle ve gizle
        }
      }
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
  fetch("/Home/GetCategoriesHtml")
    .then(response => response.text())
    .then(html => {
      const categoryList = document.querySelector(".category-list");
      if (categoryList) {
        categoryList.innerHTML = html;
      }
    })
    .catch(error => console.error("Kategorileri alırken hata oluştu:", error));
});







$(document).ready(function () {
  $.ajax({
    url: '/Home/Announcements',
    method: 'GET',
    success: function (descriptions) {
      const area = $('#announcementArea');
      area.empty();
      descriptions.forEach(function (desc) {
        const html = `
                        <div>
                            <div class="timer-notification">
                                <h5>${desc}</h6>
                            </div>
                        </div>
                    `;
        area.append(html);
      });
      if (area.hasClass('slick-initialized')) {
        area.slick('unslick');
      }
      area.slick({ autoplay: true, autoplaySpeed: 2500, speed: 750, infinite: true, arrows: false, dots: false, slidesToShow: 1 });
    },
    error: function () {
      console.error("Duyurular alınırken hata oluştu.");
    }
  });
});
