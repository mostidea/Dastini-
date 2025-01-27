function confirmOrder(button) {
	const url = button.getAttribute("data-url");
	Swal.fire({
		text: "Bu siparişi onaylamak istediğinizden emin misiniz?",
		icon: "question",
		showCancelButton: true,
		confirmButtonText: "Evet, Onayla",
		cancelButtonText: "İptal"
	}).then((result) => {
		if (result.isConfirmed) {
			fetch(url, { method: 'GET' })
				.then(response => response.json())
				.then(data => {
					Swal.fire({
						text: data.message,
						icon: data.succeeded ? "success" : "error",
						confirmButtonText: "Tamam"
					}).then(() => {
						if (data.succeeded) window.location.reload();
					});
				})
				.catch(() => {
					Swal.fire({
						text: "Beklenmeyen bir hata oluştu.",
						icon: "error",
						confirmButtonText: "Tamam"
					});
				});
		}
	});
}

function rejectOrder(button) {
	const url = button.getAttribute("data-url");
	Swal.fire({
		text: "Bu siparişi reddetmek istediğinizden emin misiniz?",
		icon: "warning",
		showCancelButton: true,
		confirmButtonText: "Evet, Reddet",
		cancelButtonText: "İptal"
	}).then((result) => {
		if (result.isConfirmed) {
			fetch(url, { method: 'GET' })
				.then(response => response.json())
				.then(data => {
					Swal.fire({
						text: data.message,
						icon: data.succeeded ? "success" : "error",
						confirmButtonText: "Tamam"
					}).then(() => {
						if (data.succeeded) window.location.reload();
					});
				})
				.catch(() => {
					Swal.fire({
						text: "Beklenmeyen bir hata oluştu.",
						icon: "error",
						confirmButtonText: "Tamam"
					});
				});
		}
	});
}
