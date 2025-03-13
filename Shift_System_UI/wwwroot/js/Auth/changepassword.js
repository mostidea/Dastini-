$('#passwordChangeForm').on('submit', function (e) {
	e.preventDefault(); // Sayfanın yeniden yüklenmesini engelle
	const currentPassword = $('#currentPassword').val();
	const newPassword = $('#newPassword').val();
	const confirmPassword = $('#confirmPassword').val();
	if (newPassword !== confirmPassword) {
		Swal.fire("Uyarı", "Şifreler Eşleşmedi!", "warning");
		return;
	}

	$.ajax({
		url: '/Panel/Auth/ChangePassword',
		type: 'POST',
		data: { currentPassword, newPassword },
		success: function (response) {
			if (response.success) {
				Swal.fire("Bilgi", response.message, "success").then(() => {
					window.location.href = '/Store/Dashboard'; // Başarılıysa ana sayfaya yönlendir
				});
			} else {
				Swal.fire("Uyarı", response.message, "warning");
			}
		},
		error: function () {
			Swal.fire("Hata", "Şifre değiştirme sırasında bir hata oluştu.", "error");
		}
	});
});