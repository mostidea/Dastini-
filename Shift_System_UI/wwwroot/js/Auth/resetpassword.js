$("#resetPasswordForm").submit(function (e) {
  e.preventDefault();

  var formData = {
    UserId: $('input[name="UserId"]').val(),
    Token: $('input[name="Token"]').val(),
    NewPassword: $('#NewPassword').val()
  };

  $.ajax({
    url: '/Panel/Auth/ResetPassword',
    type: 'POST',
    contentType: "application/json", // JSON gönderimi
    data: JSON.stringify(formData),
    dataType: "json",
    success: function (res) {
      Swal.fire({
        icon: res.success ? "success" : "error",
        //title: res.success ? "Başarılı" : "Hata",
        text: res.message,
        confirmButtonText: "Tamam"
      }).then((result) => {
        if (res.success && result.isConfirmed) {
          window.location.href = "/Panel/Account/Login"; // Başarılıysa login sayfasına yönlendir
        }
      });
    },
    error: function (xhr, status, error) {
      console.log("AJAX Hata: ", xhr.responseText);
      Swal.fire({
        icon: "error",
        title: "Hata",
        text: "Bir hata oluştu, lütfen tekrar deneyiniz.",
        confirmButtonText: "Tamam"
      });
    }
  });
});
