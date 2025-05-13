$(document).on("click", ".add-to-cart-btn", function () {
	var variantId = $(this).attr("data-variantid");
	if (!variantId || variantId === "" || variantId === "undefined") {
		Swal.fire("Uyarı!", "Bu ürün için varyant bulunamadı!", "warning");
		return;
	}
	$.ajax({
		url: "/Basket/AddToBasket",
		type: "POST",
		data: {
			productVariantId: variantId
		},
		success: function (response) {
			Swal.fire("", response.message, response.success ? "success" : "error");
			updateBasketCount();
		},
		error: function () {
			Swal.fire("Hata!", "Bir hata oluştu!", "error");
		}
	});
});