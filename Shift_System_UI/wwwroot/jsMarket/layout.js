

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



$(document).ready(function () {
    // 🔹 Sepet sayısını güncelleyen fonksiyon
    function updateBasketCount() {
        $.ajax({
            url: "/Basket/GetBasketItemCount",
            type: "GET",
            success: function (response) {
                if (response.success) {
                    let basketCount = response.count;
                    let basketBadge = $("#basketItemCount");

                    if (basketCount > 0) {
                        basketBadge.text(basketCount).show();
                    } else {
                        basketBadge.hide();
                    }
                }
            },
            error: function () {
                console.error("Sepet sayısını alırken hata oluştu.");
            }
        });
    }

    // 🔹 Sayfa açıldığında sepet sayısını güncelle
    updateBasketCount();

});
