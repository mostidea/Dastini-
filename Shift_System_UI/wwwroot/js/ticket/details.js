$(document).ready(function () {

	$("#closeTicketBtn").click(function () {
		var ticketId = $(this).data("ticket-id");

		Swal.fire({
			title: "Emin misiniz?",
			text: "Bu talebi kapattığınızda artık yanıt eklenemeyecek!",
			icon: "warning",
			showCancelButton: true,
			confirmButtonText: "Evet, Kapat!",
			cancelButtonText: "İptal"
		}).then((result) => {
			if (result.isConfirmed) {
				$.ajax({
					url: "/Panel/Ticket/CloseTicket",
					type: "POST",
					data: { ticketId: ticketId },
					success: function (response) {
						if (response.success) {
							Swal.fire({
								title: "Başarılı!",
								text: response.message,
								icon: "success"
							}).then(() => {
								location.reload(); // 🔥 Sayfayı yenile
							});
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
			}
		});
	});

	// YANIT EKLEME FORMU
	$("#addAnswerForm").submit(function (e) {
		e.preventDefault();

		var ticketId = $("#ticketId").val();
		var message = $("#answerMessage").val();

		$.ajax({
			url: "/Panel/Ticket/AddTicketAnswer",
			type: "POST",
			data: { TicketId: ticketId, Message: message },
			success: function (response) {
				if (response.success) {
					Swal.fire({
						title: "Başarılı!",
						text: response.message,
						icon: "success"
					}).then(() => {
						location.reload(); // 🔥 Sayfayı yenile
					});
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