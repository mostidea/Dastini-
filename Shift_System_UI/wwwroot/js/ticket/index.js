$(document).ready(function () {
	$("#addTicketForm").submit(function (e) {
		e.preventDefault(); // Sayfanın yenilenmesini önle

		var formData = new FormData(this);

		$.ajax({
			url: "/Panel/Ticket/AddTicket", // Controller Action Endpoint
			type: "POST",
			data: formData,
			contentType: false,
			processData: false,
			success: function (response) {
				if (response.success) {
					Swal.fire({
						title: "Başarılı!",
						text: response.message,
						icon: "success"
					}).then(() => {
						location.reload(); // 🔥 Sayfayı yenile
					});

					// Modalı kapat (sayfa yenilenmeden kapatmak istersen)
					$("#addTicketModal").modal("hide");

				} else {
					Swal.fire({
						title: "Hata!",
						text: response.message,
						icon: "error"
					});
				}
			},
			error: function () {
				Swal.fire({
					title: "Hata!",
					text: "Bir hata oluştu, lütfen tekrar deneyin.",
					icon: "error"
				});
			}
		});
	});
});