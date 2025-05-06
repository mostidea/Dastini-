
$(document).ready(function () {

  $("#btnPay").click(function () {

    $("#otpModalBody").html("İşlem yapılıyor, lütfen bekleyin...");
    var otpModal = new bootstrap.Modal(document.getElementById('otpModal'));
    otpModal.show();

    // Step 1: 3D Başlat
    $.ajax({
      url: "/Home/StartThreeD/",
      type: "POST",
      success: function (data) {

        var threeDSessionId = data.threeDSessionId;

        // Step 2: Kart Gönder
        $.ajax({
          url: "/Home/ProcessCard/",
          type: "POST",
          contentType: "application/json",
          data: JSON.stringify(threeDSessionId),
          success: function (responseContent) {

            if (responseContent.startsWith("http")) {

              // URL döndü (iframe)
              $("#otpModalBody").html('<iframe style="width:100%; height:600px; border:none;" src="' + responseContent + '"></iframe>');

            } else {

              // HTML döndü (popup aç)
              var newWindow = window.open("", "_blank");
              newWindow.document.open();
              newWindow.document.write(responseContent);
              newWindow.document.close();

              otpModal.hide();
            }

            // 3D işlemi bitince sonucu sorgula (3 dakika sonra sorgulayalım)
            setTimeout(function () {
              checkThreeDResult(threeDSessionId);
            }, 180000); // 3 dakika
          },
          error: function () {
            $("#otpModalBody").html("<span style='color:red;'>Kart gönderme işlemi sırasında hata oluştu.</span>");
          }
        });
      },
      error: function () {
        $("#otpModalBody").html("<span style='color:red;'>3D başlatılırken hata oluştu.</span>");
      }
    });
  });

  function checkThreeDResult(threeDSessionId) {
    $.ajax({
      url: "/Home/CheckThreeDResult/",
      type: "POST",
      contentType: "application/json",
      data: JSON.stringify(threeDSessionId),
      success: function (result) {

        $("#otpModalBody").html('<pre>' + JSON.stringify(result, null, 2) + '</pre>');

      },
      error: function () {
        $("#otpModalBody").html("<span style='color:red;'>3D Sonucu sorgulama sırasında hata oluştu.</span>");
      }
    });
  }

});
