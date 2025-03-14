function confirmPay(button) {
	const url = button.getAttribute("data-url");
	Swal.fire({
		title: "Onay",
		text: "Bu siparişin ödeme kaydını tamamlamak istiyor musunuz?",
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
						icon: data.success ? "success" : "error",
						confirmButtonText: "Tamam"
					}).then(() => {
						if (data.success) window.location.reload();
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

function confirmOrder(button) {
	const url = button.getAttribute("data-url");
	Swal.fire({
		title: "Onay",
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
		title: "Siparişi Reddet",
		text: "Lütfen reddetme sebebini yazınız:",
		input: "textarea",
		inputAttributes: {
			autocapitalize: "off",
			//placeholder: "........"
		},
		icon: "warning",
		showCancelButton: true,
		confirmButtonText: "Evet, Reddet",
		cancelButtonText: "İptal",
		showLoaderOnConfirm: true,
		preConfirm: (description) => {
			if (!description) {
				Swal.showValidationMessage("Reddetme sebebi zorunludur.");
				return false;
			}
			return fetch(`${url}?rejectedAnswer=${encodeURIComponent(description)}`)
				.then(response => {
					if (!response.ok) {
						throw new Error("Bir hata oluştu.");
					}
					return response.json();
				})
				.catch(error => {
					Swal.showValidationMessage("Beklenmeyen bir hata oluştu.");
				});
		}
	}).then((result) => {
		if (result.isConfirmed && result.value) {
			const data = result.value;
			Swal.fire({
				text: data.message,
				icon: data.success ? "success" : "error",
				confirmButtonText: "Tamam"
			}).then(() => {
				if (data.success) {
					window.location.reload();
				}
			});
		}
	});
}


function printOrder() {
	window.print();
}