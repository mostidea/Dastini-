$(document).ready(function () {
  // Sayfa yüklendiğinde kullanıcı bilgilerini getir
  getUserInfo();

  // Kullanıcı bilgilerini güncelleme formu submit işlemi
  $('#userInfoForm').on('submit', function (e) {
    e.preventDefault();
    updateUserInfo();
  });

  // Resim yükleme işlemi
  $('#uploadForm').on('submit', function (e) {
    e.preventDefault();
    const formData = new FormData(this);
    $.ajax({
      url: '/Panel/Auth/UploadUserPicture',
      type: 'POST',
      data: formData,
      processData: false,
      contentType: false,
      success: function (response) {
        if (response.success) {
          $('#profilePicture').attr('src', response.path);
          $('#deletePicture').prop('disabled', false);
          Swal.fire("Bilgi", response.message, "success");
        } else {
          Swal.fire("Uyarı", response.message, "warning");
        }
      },
      error: function () {
        Swal.fire("Hata", response.message, "error");
      }
    });
  });

  // Resim silme işlemi
  $('#deletePicture').on('click', function () {
    $.ajax({
      url: '/Panel/Auth/DeleteUserPicture',
      type: 'POST',
      success: function (response) {
        if (response.success) {
          $('#profilePicture').attr('src', 'https://www.shutterstock.com/image-vector/picture-icon-vector-photo-gallery-260nw-1908594850.jpg');
          $('#deletePicture').prop('disabled', true);
          Swal.fire("Bilgi", response.message, "success");
        } else {
          Swal.fire("Uyarı", response.message, "warning");
        }
      },
      error: function () {
        Swal.fire("Hata", response.message, "error");
      }
    });
  });
});

// Kullanıcı bilgilerini güncelleme fonksiyonu
function updateUserInfo() {
  const userInfo = {
    firstName: $('#firstName').val(),
    lastName: $('#lastName').val(),
    email: $('#email').val(),
    phoneNumber: $('#phone').val()
  };

  $.ajax({
    url: '/Panel/Auth/UpdateUserInfo',
    type: 'POST',
    data: userInfo,
    success: function (response) {
      if (response.success) {
        Swal.fire("Bilgi", response.message, "success");
      } else {
        Swal.fire("Uyarı", response.message, "warning");
      }
    },
    error: function () {
      Swal.fire("Hata", response.message, "error");
    }
  });
}


// Kullanıcı bilgilerini getirme fonksiyonu
function getUserInfo() {
  $.ajax({
    url: '/Panel/Auth/GetUserInfo',
    type: 'GET',
    success: function (response) {
      if (response.success) {
        const data = response.data;
        $('#firstName').val(data.firstName);
        $('#lastName').val(data.lastName);
        $('#email').val(data.email);
        $('#phone').val(data.phoneNumber);

        if (data.picture) {
          $('#profilePicture').attr('src', data.picture);
          $('#deletePicture').prop('disabled', false);
        } else {
          $('#profilePicture').attr('src', 'https://www.shutterstock.com/image-vector/picture-icon-vector-photo-gallery-260nw-1908594850.jpg');
        }
      } else {
        Swal.fire("Uyarı", response.message, "warning");
      }
    },
    error: function () {
      Swal.fire("Hata", response.message, "error");
    }
  });
}


function updatePostalCode() {
  var postalcode = $("#postalcode").val(); // jQuery ile input değerini al
  $.ajax({
    url: '/Panel/Store/StorePostalCodeUpdate?postalcode=' + postalcode, // API URL
    type: 'POST', // HTTP method
    contentType: 'application/json', // JSON formatında gönderim
    success: function (data) {
      if (data.success) {
        Swal.fire("Bilgi", data.message, "success");
      } else {
        Swal.fire("Uyarı", data.message, "warning");
      }
    },
    error: function (xhr, status, error) {
      Swal.fire("Hata", data.message, "error");
    }
  });
}


$("#btnResetpassword").click(function () {
  var email = $("#email").val().trim();

  if (!email) {
    Swal.fire("Hata!", "Lütfen e-posta adresinizi girin!", "error");
    return;
  }

  Swal.fire({
    title: "Şifre Sıfırlama",
    text: "Kayıtlı e-posta adresinize şifre sıfırlama bağlantısı göndermek istiyor musunuz?",
    icon: "warning",
    showCancelButton: true,
    confirmButtonText: "Evet, gönder!",
    cancelButtonText: "İptal"
  }).then((result) => {
    if (result.isConfirmed) {
      $.post("/Panel/Auth/ForgotPassword", { email: email }, function (data) {
        Swal.fire(data.success ? "Başarılı!" : "Uyarı!", data.message, data.success ? "success" : "warning");
      }).fail(() => {
        Swal.fire("Hata!", "Bir hata oluştu, lütfen tekrar deneyin.", "error");
      });
    }
  });
});