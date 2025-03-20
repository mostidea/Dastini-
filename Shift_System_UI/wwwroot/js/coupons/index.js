
$(document).ready(function () {
	$("#assignModuleForm").submit(function (e) {
		e.preventDefault(); // Sayfanın yenilenmesini engelle

		Swal.fire({
			title: "Onay",
			text: "Tüm kullanıcılara kupon eklemek istediğinizden emin misiniz?",
			icon: "question",
			showCancelButton: true,
			confirmButtonText: "Evet, Kuponları Ata",
			cancelButtonText: "İptal"
		}).then((result) => {
			if (result.isConfirmed) {
				let btn = $("#assignCouponBtn");
				btn.html('<i class="las la-spinner fa-spin"></i> Kuponlar Tanımlanıyor...');
				btn.prop("disabled", true);

				$.ajax({
					url: '/Panel/Coupons/AddCouponMulti', // Controller yolu
					type: 'POST',
					data: {
						name: $("#couponName").val(),
						day: $("#couponDuration").val(),
						price: $("#couponPrice").val()
					},
					success: function (response) {
						Swal.fire({
							text: response.message,
							icon: response.success ? "success" : "error",
							confirmButtonText: "Tamam"
						}).then(() => {
							if (response.success) window.location.reload();
						});
					},
					error: function () {
						Swal.fire({
							text: "Beklenmeyen bir hata oluştu.",
							icon: "error",
							confirmButtonText: "Tamam"
						});
					},
					complete: function () {
						btn.html('<i class="las la-plus"></i> Kupon Ata');
						btn.prop("disabled", false);
						$("#assignModuleModal").modal("hide"); // Modalı kapat
					}
				});
			}
		});
	});
});