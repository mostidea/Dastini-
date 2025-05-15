$("#registerBtn").on("click", function () {

  // Gizlilik sözleşmesi onayını kontrol et
  if (!$("#privacyCheck").is(":checked")) {
    Swal.fire("", "Kayıt olmadan önce gizlilik sözleşmesini onaylamanız gerekmektedir.", "warning");
    return;
  }

  // Şifrelerin eşleşmesini kontrol et
  if ($("#password").val() !== $("#confirmPassword").val()) {
    Swal.fire("", "Şifreler eşleşmiyor!", "error");
    return;
  }

  document.getElementById("registerBtn").disabled = true;
  document.getElementById("spinnerregister").style.display = "block";

  let _data = {
    Name: $("#name").val(),
    Surname: $("#surname").val(),
    Email: $("#email").val(),
    PhoneNumber: $("#phoneNumber").val(),
    Password: $("#password").val()
  };

  $.ajax({
    type: "POST",
    url: "/Panel/Auth/Register",
    data: _data,
    success: function (response) {
      if (response.success) {
        Swal.fire("", response.message, "success");
      } else {
        Swal.fire("", response.message, "warning");
      }
      document.getElementById("spinnerregister").style.display = "none";
      document.getElementById("registerBtn").disabled = false;
    },
    error: function () {
      Swal.fire("Kayıt sırasında hata oluştu!", "", "error");
      document.getElementById("spinnerregister").style.display = "none";
      document.getElementById("registerBtn").disabled = false;
    }
  });
});