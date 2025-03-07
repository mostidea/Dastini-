// 🖼️ Resme tıklayınca büyütme efekti
$(document).on("click", ".zoom-image", function () {
	let imageUrl = $(this).attr("src");

	// Önizleme kutusunu oluştur
	if ($("#imagePreview").length === 0) {
		$("body").append(`
										<div id="imagePreview" style="
												position: fixed; top: 50%; left: 50%; transform: translate(-50%, -50%);
												background: white; padding: 10px; border: 2px solid #ddd; 
												box-shadow: 0px 0px 10px rgba(0,0,0,0.5); z-index: 10000;">
												<img src="${imageUrl}" style="max-width: 400px; max-height: 400px;">
										</div>`);
	}
});

// 🚀 Kullanıcı herhangi bir yere tıkladığında önizlemeyi kapat
$(document).on("click", function (e) {
	if (!$(e.target).closest("#imagePreview, .zoom-image").length) {
		$("#imagePreview").remove();
	}
});

$(document).on("click", ".btn-add-variant", function () {
	let productVariantId = $(this).data("variant-id");
	$.post("/Panel/Basket/AddToBasket", { productVariantId }, function (response) {
		Swal.fire("Bilgi", response.message, "info");
		updateBasketItemCount();
	});
});
