$(document).ready(function () {
  $("#btnSendContact").on("click", function () {
    let name = $("#exampleFormControlInput").val().trim();
    let surname = $("#exampleFormControlInput1").val().trim();
    let email = $("#exampleFormControlInput2").val().trim();
    let phone = $("#exampleFormControlInput3").val().trim();
    let message = $("#exampleFormControlTextarea").val().trim();

    let emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!name || !surname || !email || !phone || !message) {
      Swal.fire({
        icon: "warning",
        text: "Lütfen tüm alanları eksiksiz doldurunuz!",
        confirmButtonText: "Tamam"
      });
      return;
    }

    if (!emailRegex.test(email)) {
      Swal.fire({ icon: "warning", text: "Lütfen geçerli bir e-posta adresi giriniz!", confirmButtonText: "Tamam" });
      return;
    }

    let dto = { NameSurname: name + " " + surname, EMail: email, Phone: phone, Subject: "Contact Form", Message: message };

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
          Swal.fire({ icon: "success", text: "Mesajınız başarıyla gönderildi!", confirmButtonText: "Tamam" });
          $("#exampleFormControlInput, #exampleFormControlInput1, #exampleFormControlInput2, #exampleFormControlInput3, #exampleFormControlTextarea").val('');
        } else {
          Swal.fire({ icon: "error", text: "Bir hata oluştu, lütfen tekrar deneyin.", confirmButtonText: "Tamam" });
        }
      },
      error: function () {
        Swal.fire({ icon: "error", text: "Sunucuya ulaşılamadı!", confirmButtonText: "Tamam" });
      },
      complete: function () {
        $btn.prop("disabled", false).text(originalText);
      }
    });
  });
});
