
var _passwordapi = $("#passwordapi").val();

$("#logoutbtn").click(function () {
  $.ajax({
    type: "GET",
    url: "/Panel/Auth/Logout", // Logout action
    success: function (data) {
      if (data === true) {
        window.location.href = "/Panel/Account/Login/";
      }
    },
    error: function (err) {
      console.error("Logout failed: ", err);
    }
  });
});

$("#apiBtn").click(function () {
  swal({
    title: "Lütfen Şifrenizi Girin",
    content: {
      element: "input",
      attributes: {
        placeholder: "Şifrenizi Girin",
        type: "password",
        id: "passwordapi",
        value: "De*1wrlCRo04Y@Ph==R?T",
        className: "form-control",
      },
    },
    buttons: {
      cancel: {
        visible: true,
        text: "İptal",
        className: "btn btn-danger",
      },
      confirm: {
        text: "Giriş Yap",
        className: "btn btn-success",
        closeModal: false // SweetAlert'in kapanmasını engeller
      },
    },
    closeOnClickOutside: false,
  }).then(function (value) {
    if (value === null) {
      swal.close(); // SweetAlert kutusunu kapat
      return;
    }

    var _passwordapi = $("#passwordapi").val(); // Şifreyi input'tan alın
    if (!_passwordapi) {
      Swal.fire("Hata", "Şifre girilmedi!", "error");
      return;
    }

    // Input ve butonları devre dışı bırak
    $("#passwordapi").attr("disabled", true);
    $(".swal-button--confirm").attr("disabled", true);
    $(".swal-button--cancel").attr("disabled", true);

    // Spinner'ı SweetAlert içeriğine butonların altına ekle
    var spinnerHtml = `
    <div id="spinner-container" style="text-align: center; margin-top: 10px;">
        <div id="spinnerloginapi" class="spinner-border text-primary" role="status" style="width: 3rem; height: 3rem;">
            <span class="sr-only">Loading...</span>
        </div>
    </div>`;

    $(".swal-content").append(spinnerHtml); // Spinner HTML'ini butonların altına ekle

    // Spinner'ı göster
    $("#spinnerloginapi").show();

    $.ajax({
      type: "POST",
      url: "/Panel/Auth/ApiLogin",
      data: { password: _passwordapi }, // Şifreyi gönderin
      success: function (response) {
        // Spinner'ı gizle
        $("#spinnerloginapi").hide();

        // Input ve butonları tekrar etkinleştir
        $("#passwordapi").attr("disabled", false);
        $(".swal-button--confirm").attr("disabled", false);
        $(".swal-button--cancel").attr("disabled", false);

        if (response.success) {
          // "Bağlantı Başarılı" mesajını göster ve ardından sayfayı yenile
          swal(response.message, {
            icon: "success",
            buttons: {
              confirm: {
                className: "btn btn-success",
              },
            },
          }).then(() => {
            window.location.reload(); // SweetAlert kapandıktan sonra sayfayı yenile
          });
        } else {
          Swal.fire("Hata", response.message, "warning");
        }
      },
      error: function (response) {
        // Spinner'ı gizle
        $("#spinnerloginapi").hide();

        // Input ve butonları tekrar etkinleştir
        $("#passwordapi").attr("disabled", false);
        $(".swal-button--confirm").attr("disabled", false);
        $(".swal-button--cancel").attr("disabled", false);

        Swal.fire("Hata", "Bir hata oluştu.", "error");
      }
    });
  });
});




$(document).ready(function () {
  // Kullanıcının ilk girişinde şifre değiştirme kontrolü
  $.ajax({
    url: '/Panel/Home/CheckFirstLogin', // API'ye GET isteği at
    type: 'GET',
    success: function (response) {
      if (response === true) {
        // Eğer kullanıcı Home/ChangePassword sayfasında değilse yönlendir
        if (window.location.pathname !== "/Panel/Home/ChangePassword") {
          window.location.href = "/Panel/Home/ChangePassword"; // Sayfayı yönlendir
        }
      }
    },
    error: function () {
      console.error("CheckFirstLogin isteğinde hata oluştu.");
    }
  });

  // ✅ Sepet sayısını güncelleyen fonksiyon
  updateBasketItemCount();

  // ✅ Bildirim sayısını güncelleyen fonksiyon
  function updateNotificationCount() {
    $.ajax({
      url: '/Panel/Home/GetUnReadNotificationCount', // API çağrısı yaparak bildirim sayısını al
      type: 'GET',
      success: function (count) {
        let notificationBadge = $("#notificationBadge"); // Bildirim badge'ini seç
        if (count > 0) {
          notificationBadge.text(count).show(); // Eğer 0'dan büyükse göster
        } else {
          notificationBadge.hide(); // Eğer 0 ise badge gizlenir
        }
      },
      error: function () {
        console.error("Bildirim sayısı güncellenirken hata oluştu.");
      }
    });
  }

  // ✅ Sayfa yüklendiğinde bildirimi güncelle
  updateNotificationCount();

  // ✅ SignalR Bağlantısı Kuruluyor
  const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub").build();

  // ✅ Bildirim alındığında çalışacak event
  connection.on("ReceiveNotification", function (message) {
    console.log("Yeni bildirim alındı:", message);

    // ✅ Bildirimi ekrana yazdır
    const notificationDiv = $(".notification");
    notificationDiv.html(`
            <div style="font-size:medium;" class="alert alert-warning shadow-sm border-theme-white-2 blink" role="alert">
                <div class="d-inline-flex justify-content-center align-items-center thumb-md bg-warning rounded-circle mx-auto me-1">
                    <i class="fas fa-bell align-self-center mb-0 text-white"></i>
                </div>
                <strong>Yeni Bildirim!</strong> <br /> <br /> ${message}
            </div>
        `);

    // ✅ 5 saniye sonra yanıp sönme efektini kaldır
    setTimeout(() => {
      notificationDiv.find(".blink").removeClass("blink");
    }, 5000);

    // ✅ Bildirim sayısını güncelle
    updateNotificationCount();
  });

  // ✅ SignalR bağlantısını başlat
  connection.start().then(() => console.log("SignalR bağlantısı kuruldu."))
    .catch(err => console.error("SignalR bağlantı hatası:", err.toString()));
});




function updateBasketItemCount() {
  $.ajax({
    url: "/Panel/Basket/GetBasketItemCount",
    type: "GET",
    success: function (response) {
      if (response.success) {
        let basketItemCount = $("#basketItemCount");
        if (response.count > 0) {
          basketItemCount.text(response.count).show();
        } else {
          basketItemCount.hide();
        }
      }
    }
  });
}




$(document).ready(function () {
    console.log("🔹 Sayfa yüklendi, diller yükleniyor...");

    // ✅ Mevcut dilleri API'den çek
    $.ajax({
        url: "/Panel/Home/GetAvailableLanguages",
        type: "GET",
        dataType: "json",
        success: function (languages) {
            let dropdown = $("#languageDropdown");
            dropdown.empty(); // Önce eski verileri temizle

            if (!languages || languages.length === 0) {
                dropdown.append('<span class="dropdown-item text-muted">Dil bulunamadı</span>');
                return;
            }

            languages.forEach(lang => {
                let flagPath = `/rizztheme/assets/images/flags/${lang.code}.png`;

                let langItem = `
                    <a class="dropdown-item language-change" data-culture="${lang.code}" href="#">
                        <img src="${flagPath}" alt="${lang.name}" height="20" class="me-2">
                        ${lang.name}
                    </a>
                `;
                dropdown.append(langItem);
            });

            console.log("✅ Diller başarıyla yüklendi:", languages);
        },
        error: function (xhr, status, error) {
            console.error("❌ Diller yüklenirken hata oluştu:", error);
            $("#languageDropdown").append('<span class="dropdown-item text-danger">Dil yüklenemedi</span>');
        }
    });

    // ✅ Dil değiştir
    $(document).on("click", ".language-change", function (e) {
        e.preventDefault();
        let selectedCulture = $(this).data("culture");

        console.log("🔹 Seçilen Dil:", selectedCulture);

        if (!selectedCulture) {
            Swal.fire("Hata!", "Dil kodu bulunamadı.", "error");
            return;
        }

        $.post("/Panel/Home/SetLanguage", { culture: selectedCulture })
            .done(function () {
                console.log("✅ Dil değiştirildi, sayfa yenileniyor...");
                location.reload();
            })
            .fail(function () {
                Swal.fire("Hata", "Dil değiştirilemedi!", "error");
            });
    });
});







//$(document).ready(function () {

//    //const connection = new signalR.HubConnectionBuilder()
//    //    .withUrl("/notificationHub")
//    //    .build();

//    //connection.on("ReceiveNotification", function (message) {
//    //    //Swal.fire(message, "", "warning"); // Kullanıcıya bildirimi göster
//    //    Swal.fire("Yeni Bildirim!", message, "warning").then(() => { window.location.reload(); });
//    //});

//    //connection.start()
//    //    .then(() => console.log("SignalR bağlantısı kuruldu."))
//    //    .catch(err => console.error("SignalR bağlantı hatası:", err.toString()));
//    /////////////////////////

//    //// Sayfa yüklendiğinde AJAX isteği yap
//    //$.ajax({
//    //    type: "GET",
//    //    url: "/Auth/ApiConnectionStatus", // API metoduna istek
//    //    success: function (response) {
//    //        if (response.success) {
//    //            // JWT Token mevcutsa, menü öğesini "Bağlanıldı" olarak değiştir ve check ikonu ekle
//    //            $("#apiBtn")
//    //                .html('<i class="fas fa-check"></i><p>Servis Bağlantısı : Bağlı</p>')
//    //                .removeAttr('href') // Bağlantıyı kaldır
//    //                .css('cursor', 'default') // Farenin üzerine gelince göstergeyi değiştir
//    //                .off('click'); // Tıklama olayını kaldır
//    //        } else {
//    //            // JWT Token yoksa, menü öğesi "Servise Bağlan" olarak kalır
//    //            $("#apiBtn")
//    //                .html('<i class="fas fa-link"></i><p>Servise Bağlan</p><span class="badge badge-secondary">1</span>')
//    //                .attr('href', '#') // Bağlantıyı tekrar ekle
//    //                .css('cursor', 'pointer'); // Farenin üzerine gelince göstergeyi değiştir
//    //        }
//    //    },
//    //    error: function () {
//    //        // AJAX hatası durumunda menü öğesi "Servise Bağlan" olarak kalır
//    //        $("#apiBtn")
//    //            .html('<i class="fas fa-link"></i><p>Servise Bağlan</p><span class="badge badge-secondary">1</span>')
//    //            .attr('href', '#') // Bağlantıyı tekrar ekle
//    //            .css('cursor', 'pointer'); // Farenin üzerine gelince göstergeyi değiştir
//    //    }
//    //});
//    //$(".changeSideBarColor").on("click", function () {
//    //    if ($(this).attr("data-color") == "default") {
//    //        $(".sidebar").removeAttr("data-background-color");
//    //    } else {
//    //        $(".sidebar").attr("data-background-color", $(this).attr("data-color"));
//    //    }
//    //    $(this).parent().find(".changeSideBarColor").removeClass("selected");
//    //    $(this).addClass("selected");
//    //    layoutsColors();
//    //    getCheckmark();
//    //});
//});
//document.addEventListener("DOMContentLoaded", function () {
//});
