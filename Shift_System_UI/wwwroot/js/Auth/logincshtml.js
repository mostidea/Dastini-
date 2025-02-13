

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
            if (response == true) {
                window.location.href = "/Panel/Store/Dashboard/";
            } else {
                //Hata mesajını swal ile göster
                //Swal.fire(response, "Uyarı", {
                //    icon: "warning",
                //    buttons: {
                //        confirm: {
                //            className: "btn btn-warning",
                //        },
                //    },
                //});
                Swal.fire(response, "", "warning");
                document.getElementById("spinnerlogin").style.display = "none";
                document.getElementById("loginBtn").disabled = false;
            }
        },
        error: function (xhr, textStatus, errorThrown) {
            Swal.fire(errorThrown, "", {
                icon: "warning",
                buttons: {
                    confirm: {
                        className: "btn btn-warning",
                    },
                },
            });
            document.getElementById("spinnerlogin").style.display = "none";
            document.getElementById("loginBtn").disabled = false;
        }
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

