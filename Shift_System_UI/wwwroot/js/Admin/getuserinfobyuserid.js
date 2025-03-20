// Kullanıcı Bilgileri Güncelleme
$("#userEditForm").submit(function (e) {
	e.preventDefault();
	$.post(this.action, $(this).serialize(), function (response) {
		Swal.fire({
			title: response.success ? "Başarılı!" : "Uyarı!",
			text: response.message,
			icon: response.success ? "success" : "warning"
		}).then(() => response.success && location.reload());
	}).fail(() => Swal.fire("Hata!", "Lütfen tekrar deneyin.", "error"));
});

// Kullanıcı Rolleri Güncelleme
$("#updateRolesBtn").click(function (e) {
	e.preventDefault();
	updateUserRoles();
});

function updateUserRoles() {
	var selectedRoles = [];
	$(".role-checkbox:checked").each(function () {
		selectedRoles.push($(this).val());
	});

	$.post("/Panel/Admin/UpdateUserRoles", {
		UserId: $("input[name='Id']").val(),
		Roles: selectedRoles
	}, function (response) {
		Swal.fire({
			title: response.success ? "Bilgi" : "Uyarı",
			text: response.message,
			icon: response.success ? "success" : "warning"
		}).then(() => response.success && location.reload());
	}).fail(() => Swal.fire("Hata!", "Lütfen tekrar deneyin.", "error"));
}

