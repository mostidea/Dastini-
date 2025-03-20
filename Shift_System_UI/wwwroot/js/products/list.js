$(document).ready(function () {
    let pageSize = 50; // Varsayılan sayfa boyutu
    loadProducts();

    function loadProducts(page = 1, searchQuery = "") {
        pageSize = parseInt($("#pageSizeSelect").val()) || 50;
        $.ajax({
            url: "/Panel/Products/GetProducts",
            type: "GET",
            data: { searchQuery: searchQuery, page: page, pageSize: pageSize, sortColumn: "Name", sortOrder: "asc" },
            success: function (response) {
                let tbody = $("#tblprods tbody");
                tbody.empty();

                if (response.success && response.data.length > 0) {
                    $.each(response.data, function (index, product) {
                        let imageUrl = product.ImageUrl ? `/uploads/productimages/${product.ImageUrl}` : '/images/no-image.png';

                        let row = `<tr>
                                       <td><img src="${imageUrl}" width="40" height="40" /></td>
                            <td>${product.Name}</td>
                                                                                  <td>
                                <button type="button" class="btn btn-info btn-sm view-details" data-product-id="${product.Id}">
                                    <i class="las la-eye"></i> Görüntüle
                                </button>
                            </td>
                          
                        </tr>`;
                        tbody.append(row);
                    });

                    paginate(response.totalCount, page);
                } else {
                    tbody.append(`<tr><td colspan="7" class="text-center text-danger fw-bold">Aradığınız kriterlere uygun ürün bulunamadı.</td></tr>`);
                    $("#pagination").empty();
                }
            }
        });
    }

    function paginate(totalCount, currentPage) {
        let pageCount = Math.ceil(totalCount / pageSize);
        let pagination = $("#pagination");
        pagination.empty();

        if (pageCount > 1) {
            pagination.append(`<li class="page-item ${currentPage === 1 ? 'disabled' : ''}">
            <a class="page-link" href="#" data-page="${currentPage - 1}">«</a>
        </li>`);

            for (let i = 1; i <= pageCount; i++) {
                pagination.append(`<li class="page-item ${i === currentPage ? 'bg-info text-white' : ''}">
                <a class="page-link ${i === currentPage ? 'bg-info text-white' : ''}" href="#" data-page="${i}">${i}</a>
            </li>`);
            }

            pagination.append(`<li class="page-item ${currentPage === pageCount ? 'disabled' : ''}">
            <a class="page-link" href="#" data-page="${currentPage + 1}">»</a>
        </li>`);
        }

        $(".page-link").click(function (e) {
            e.preventDefault();
            let page = parseInt($(this).data("page"));
            if (!isNaN(page)) {
                loadProducts(page, $("#search").val());
            }
        });
    }


    // Enter tuşuna basınca arama yap
    $("#search").keypress(function (e) {
        if (e.which === 13) {
            loadProducts(1, $(this).val());
        }
    });

    // Arama kutusu boşaltıldığında liste otomatik yenilensin
    $("#search").on("input", function () {
        if ($(this).val().trim() === "") {
            loadProducts(1, "");
        }
    });

    // Sayfa boyutu değiştiğinde ürünleri tekrar yükle
    $("#pageSizeSelect").change(function () {
        loadProducts(1, $("#search").val());
    });

    $(document).on("click", ".add-variant-to-basket, .add-to-basket", function () {
        let productId = $(this).data("product-id");
        let productVariantId = $(this).data("variant-id") || null;
        let productName = $(this).data("product-name");
        let productCode = $(this).data("product-code");
        let size = $(this).data("variant-size");
        let color = $(this).data("variant-color");
        let price = parseFloat($(this).data("product-price"));

        // 🔹 Ürün görselini al (ilk gelen görseli kullan)
        let productImage = $("#productImagesContainer img:first").attr("src") || "/images/no-image.png";

        $.post("/Panel/Basket/AddToBasket", { productId, productVariantId, size, color, productName, productCode, price, productImage }, function (response) {
            Swal.fire("Bilgi", response.message, "info");
            updateBasketItemCount();
        });
    });

    $(document).on("click", ".view-details", function () {
        let productId = $(this).data("product-id");
        $.ajax({
            url: "/Panel/Products/GetProductDetails",
            type: "GET",
            data: { productId: productId },
            success: function (response) {
                if (response.success) {
                    $("#productModalLabel").text(response.product.Name + " Detaylar");
                    $("#productCode").text(response.product.Code);
                    $("#productDescription").text(response.product.Description);

                    // 📌 Ürün görsellerini göster
                    let imagesContainer = $("#productImagesContainer");
                    imagesContainer.empty();

                    if (response.images && response.images.length > 0) {
                        $.each(response.images, function (index, imageUrl) {
                            let fullUrl = `/uploads/productimages/${imageUrl}`;
                            imagesContainer.append(`<img src="${fullUrl}" class="img-thumbnail product-image zoom-image" width="100" height="100">`);
                        });
                    } else {
                        imagesContainer.append(`<img src="/images/no-image.png" class="img-thumbnail product-image" width="100" height="100">`);
                    }

                    // 📌 Ürün varyantlarını göster
                    let variantList = $("#variantList");
                    variantList.empty();
                    if (response.variants.length > 0) {
                        $.each(response.variants, function (index, variant) {
                            let qrCodeImageUrl = variant.QRCodeImage ? `/uploads/qrcodes/${variant.QRCodeImage}` : "/images/no-image.png";
                            let barcodeImageUrl = variant.BarcodeImage ? `/uploads/barcodes/${variant.BarcodeImage}` : "/images/no-image.png";

                            variantList.append(`<tr>
                            <td><img src="${qrCodeImageUrl}" width="30" height="30" alt="QR Code" class="zoom-image"></td>
                            <td><img src="${barcodeImageUrl}" width="30" height="30" alt="Barcode" class="zoom-image"></td>
                            <td>${variant.Code}</td>
                            <td>${variant.Size}</td>
                            <td>${variant.Color}</td>
                            <td>${variant.Stock}</td>
                            <td>${variant.Price.toFixed(2)} ₺</td>
                            <td>
                                <button class="btn btn-info btn-sm add-variant-to-basket"
                                    data-product-id="${response.product.Id}"
                                    data-variant-id="${variant.Id}"
                                    data-variant-size="${variant.Size}"
                                    data-variant-color="${variant.Color}"
                                    data-product-name="${response.product.Name}"
                                    data-product-code="${variant.Code}"
                                    data-product-price="${variant.Price}">
                                    Sepete Ekle  <i class="las la-shopping-bag"></i>
                                </button>
                            </td>
                        </tr>`);
                        });
                    } else {
                        variantList.append(`<tr><td colspan="7" class="text-center">Bu ürüne ait varyant bulunmamaktadır.</td></tr>`);
                    }

                    $("#productModal").modal("show");
                } else {
                    alert("Hata oluştu: " + response.message);
                }
            }
        });
    });

    // 🖼️ Ürün, QR ve Barkod üzerine gelince büyütme efekti ekleyelim
    $(document).on("mouseenter", ".zoom-image", function () {
        let imageUrl = $(this).attr("src");

        // Önizleme kutusu ekleyelim
        $("body").append(`
    <div id="imagePreview" style="position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%);
        background: white; padding: 10px; border: 2px solid #ddd; box-shadow: 0px 0px 10px rgba(0,0,0,0.5);
        z-index: 10000;">
        <img src="${imageUrl}" style="max-width: 300px; max-height: 300px;">
    </div>`);
    });

    // 🚀 Fare çıkınca önizlemeyi kapatalım
    $(document).on("mouseleave", ".zoom-image", function () {
        $("#imagePreview").remove();
    });

});





function updateBasketItemCount() {
    $.ajax({
        url: "/Panel/Basket/GetBasketItemCount",
        type: "GET",
        success: function (response) {
            if (response.success) {
                let basketItemCount = $("#basketItemCount");
                if (response.count > 0) {
                    basketItemCount.text(response.count).show();
                } else {
                    basketItemCount.hide();
                }
            }
        }
    });
}

