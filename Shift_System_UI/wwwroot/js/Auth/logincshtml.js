


$("#loginBtn").on("click", function (event) {
  document.getElementById("loginBtn").disabled = true;
  document.getElementById("spinnerlogin").style.display = "block";

  let _data = {
    username: $("#username").val(),
    password: $("#password").val()
  };

  $.ajax({
    type: "POST",
    url: "/Panel/Auth/Login/",
    data: _data,
    success: function (response) {
      if (response.success) {
        if (response.step === "verify") {
          window.location.href = "/Panel/Auth/VerifyOtp?phone=" + response.phone;
        }
        else {
          window.location.href = response.redirectUrl;
        }
      } else {
        Swal.fire("", response.message, "warning");
        document.getElementById("spinnerlogin").style.display = "none";
        document.getElementById("loginBtn").disabled = false;
      }
    }
  });
});



$('.font-13').on('click', function () {
  const url = "/Panel/Auth/ForgotPassword";

  Swal.fire({
    title: "Şifre Sıfırlama",
    text: "Lütfen şifre sıfırlama için e-posta adresinizi giriniz:",
    input: "email",
    inputAttributes: {
      autocapitalize: "off",
      placeholder: "E-posta adresiniz"
    },
    icon: "info",
    showCancelButton: true,
    confirmButtonText: "Gönder",
    cancelButtonText: "İptal",
    showLoaderOnConfirm: true,
    preConfirm: (email) => {
      if (!email || !email.includes('@')) {
        Swal.showValidationMessage("Geçerli bir e-posta adresi giriniz.");
        return false;
      }

      return $.ajax({
        url: url,
        type: "POST",
        data: { email: email },
        dataType: "json"
      }).then(response => {
        if (!response.success) {
          throw new Error(response.message);
        }
        return response;
      }).catch(error => {
        Swal.showValidationMessage(error.message || "Beklenmeyen bir hata oluştu.");
      });
    }
  }).then((result) => {
    if (result.isConfirmed && result.value) {
      Swal.fire({
        //title: result.value.success ? "Başarılı!" : "Hata!",
        text: result.value.message,
        icon: result.value.success ? "success" : "error",
        confirmButtonText: "Tamam"
      });
    }
  });
});



$("#verifyBtn").click(function () {
  let otpCode = "";
  $("#otp input").each(function () {
    otpCode += $(this).val();
  });
  if (otpCode.length != 6) {
    alert("Lütfen 6 haneli kodu giriniz.");
    return;
  }
  $.ajax({
    url: '/Panel/Auth/VerifyOtp',
    type: 'POST',
    data: {
      phone: $("#phoneNumber").val(),
      otpCode: otpCode
    },
    success: function (response) {
      if (response.success) {
        window.location.href = response.redirectUrl;
      } else {
        Swal.fire("", response.message, "warning");
      }
    }
  });
});
 

$(document).ready(function () {
  $("#otp input").on("input", function (e) {
    var input = $(this);
    var value = input.val();
    var maxLength = input.attr("maxlength");

    // Sadece rakam girilsin (istersen kaldırabilirsin)
    input.val(value.replace(/[^0-9]/g, ''));

    // Eğer değer doluysa sonraki input'a geç
    if (value.length >= maxLength) {
      input.next('input').focus();
    }
  });

  $("#otp input").on("keydown", function (e) {
    var input = $(this);

    // Geri tuşuna basıldıysa ve input boşsa, önceki input'a geç
    if (e.key === "Backspace" && input.val() === "") {
      input.prev('input').focus();
    }
  });

  // Otomatik input dolunca hepsini seçsin (kopyala yapıştır için güzel olur)
  $("#otp input").on("focus", function () {
    $(this).select();
  });
});




//$("#registerBtn").on("click", function (event) {
//    event.preventDefault();

//    let _data = {
//        Username: $("#usernamereq").val(),
//        Name: $("#name").val(),
//        Surname: $("#surname").val(),
//        Email: $("#email").val(),
//        Password: $("#passwordsignin").val(),
//        PhoneNumber: $("#phoneNumber").val() // Telefon numarası alanı
//    };

//    // Şifre doğrulama kontrolü
//    if ($("#passwordsignin").val() !== $("#confirmpassword").val()) {
//        swal("Hata!", "Şifreler uyuşmuyor!", "warning");
//        return;
//    }

//    if (!$("#agree").is(":checked")) {
//        swal("Uyarı!", "Şartlar ve koşulları kabul etmelisiniz.", "warning");
//        return;
//    }

//    $.ajax({
//        type: "POST",
//        url: "/Auth/Register/",
//        data: _data,
//        success: function (response) {
//            if (response.success) {
//                swal({
//                    title: "Başarılı!",
//                    text: response.message,
//                    icon: "success",
//                    button: "Tamam"
//                }).then(() => {
//                    window.location.href = "/Store/Dashboard/"; // Giriş sonrası yönlendirme
//                });
//            } else {
//                swal({
//                    title: "Uyarı!",
//                    text: response.message,
//                    icon: "warning",
//                    button: "Tamam"
//                });
//            }
//        },
//        error: function (xhr, textStatus, errorThrown) {
//            swal({
//                title: "Hata!",
//                text: "Bir hata oluştu. Lütfen tekrar deneyin.",
//                icon: "error",
//                button: "Tamam"
//            });
//        }
//    });
//});

