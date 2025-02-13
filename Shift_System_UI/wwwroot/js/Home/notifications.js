function showFullDescription(description) {
	Swal.fire("", description, "success");
};
function deleteNotification(notificationId) {
	Swal.fire({
		title: "Emin misiniz?",
		text: "Bu bildirimi silmek istediğinize emin misiniz?",
		icon: "question",
		showCancelButton: true,
		confirmButtonText: "Evet, sil!",
		cancelButtonText: "İptal"
	}).then((result) => {
		if (result.isConfirmed) {
			$.ajax({
				url: `/Panel/Home/DeleteNotification/${notificationId}`,
				type: "GET",
				success: function (response) {
					if (response.succeeded) {
						Swal.fire("Başarılı!", response.message, "success").then(() => {
							window.location.reload();
						});
					} else {
						Swal.fire("Hata!", response.message, "error");
					}
				},
				error: function () {
					Swal.fire("Hata!", "Bir sorun oluştu, lütfen tekrar deneyin.", "error");
				}
			});
		}
	});
}
