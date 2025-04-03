$(document).ready(function () {
	$("#btnSendContact").on("click", function () {
		let name = $("#exampleFormControlInput").val().trim();
		let surname = $("#exampleFormControlInput1").val().trim();
		let email = $("#exampleFormControlInput2").val().trim();
		let phone = $("#exampleFormControlInput3").val().trim();
		let message = $("#exampleFormControlTextarea").val().trim();
		if (!name || !surname || !email || !phone || !message) {
			$.notify({
				icon: "fa fa-exclamation-triangle",
				message: "Lütfen tüm alanları eksiksiz doldurunuz!"
			}, { type: "warning" });
			return;
		}

		let dto = {
			NameSurname: name + " " + surname,
			EMail: email,
			Phone: phone,
			Subject: "Contact Form",
			Message: message
		};

		let $btn = $(this);
		let originalText = $btn.text();
		$btn.prop("disabled", true).text("Gönderiliyor...");
		$.ajax({
			url: "/Home/AddContact",
			type: "POST",
			data: JSON.stringify(dto),
			contentType: "application/json; charset=utf-8",
			success: function (res) {
				if (res === true) {
					$.notify({ icon: "fa fa-check", message: "Mesajınız başarıyla gönderildi!" }, { type: "success" });
					$("#exampleFormControlInput, #exampleFormControlInput1, #exampleFormControlInput2, #exampleFormControlInput3, #exampleFormControlTextarea").val('');
				} else {
					$.notify({ icon: "fa fa-times", message: "Bir hata oluştu, lütfen tekrar deneyin." }, { type: "danger" });
				}
			},
			error: function () {
				$.notify({ icon: "fa fa-times", message: "Sunucuya ulaşılamadı!" }, { type: "danger" });
			},
			complete: function () {
				$btn.prop("disabled", false).text(originalText);
			}
		});
	});
});