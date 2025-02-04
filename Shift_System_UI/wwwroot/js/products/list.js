$(document).ready(function () {
    let pageSize = 50; // Varsayılan sayfa boyutu
    loadProducts();

    function loadProducts(page = 1, searchQuery = "") {
        pageSize = parseInt($("#pageSizeSelect").val()) || 50;
        $.ajax({
            url: "/Products/GetProducts",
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
                            <td>${product.Code}</td>
                                                       <td>
                                <button type="button" class="btn btn-info btn-sm view-details" data-product-id="${product.Id}">
                                    <i class="fas fa-eye"></i> Görüntüle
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
                pagination.append(`<li class="page-item ${i === currentPage ? 'active' : ''}">
                    <a class="page-link" href="#" data-page="${i}">${i}</a>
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

    $(document).on("click", ".view-details", function () {
        let productId = $(this).data("product-id");
        $.ajax({
            url: "/Products/GetProductDetails",
            type: "GET",
            data: { productId: productId },
            success: function (response) {
                if (response.success) {
                    $("#productModalLabel").text(response.product.Name + " Detaylar");

                    let imageUrl = response.product.ImageUrl ? `/uploads/productimages/${response.product.ImageUrl}` : "/images/no-image.png";
                    let QRCodeImage = response.product.ImageUrl ? `/uploads/qrcodes/${response.product.QRCodeImage}` : "/images/no-image.png";

                    $("#productImage").attr("src", imageUrl);
                    $("#productQRCodeImage").attr("src", QRCodeImage);

                    $("#productImage").data("image-url", imageUrl); 
                    $("#productCode").text(response.product.Code);
                    $("#productDescription").text(response.product.Description);

                    let variantList = $("#variantList");
                    variantList.empty();
                    if (response.variants.length > 0) {
                        $.each(response.variants, function (index, variant) {
                            variantList.append(`<tr>
                                <td>${variant.Size}</td>
                                <td>${variant.Color}</td>
                                <td>${variant.Stock}</td>
                                <td>${variant.Price.toFixed(2)} ₺</td>
                                <td><button class="btn btn-info btn-sm add-variant-to-basket"
                                    data-product-id="${response.product.Id}"
                                    data-variant-id="${variant.Id}"
                                    data-variant-size="${variant.Size}"
                                    data-variant-color="${variant.Color}"
                                    data-product-name="${response.product.Name}"
                                    data-product-code="${response.product.Code}"
                                    data-product-price="${variant.Price}" >
                                    Sepete Ekle  <i class="fas fa-shopping-bag"></i>   </button></td>
                            </tr>`);
                        });
                    } else {
                        variantList.append(`<tr><td colspan="5" class="text-center">Bu ürüne ait varyant bulunmamaktadır.</td></tr>`);
                    }

                    $("#productModal").modal("show");
                } else {
                    alert("Hata oluştu: " + response.message);
                }
            }
        });
    });

    $(document).on("click", ".add-variant-to-basket, .add-to-basket", function () {
        let productId = $(this).data("product-id");
        let productVariantId = $(this).data("variant-id") || null;
        let productName = $(this).data("product-name");
        let productCode = $(this).data("product-code");
        let size = $(this).data("variant-size");
        let color = $(this).data("variant-color");
        let price = parseFloat($(this).data("product-price"));
        //let imageUrl = $("#productImage").attr("src") || "/images/no-image.png";
        //let imageUrl = $("#productImage").data("image-url") || "/images/no-image.png";
        let productImage = $("#productImage").attr("src") || "/images/no-image.png";

        $.post("/Basket/AddToBasket", { productId, productVariantId, size, color, productName, productCode, price, productImage }, function (response) {
            //alert(response.message);
            Swal.fire("Bilgi", response.message, "info")
        });
    });

});
