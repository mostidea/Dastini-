// Sipariş detaylarını aç/kapat
document.querySelectorAll(".toggle-detail").forEach(function (btn) {
  btn.addEventListener("click", function () {
    const detailBox = btn.closest(".order-box").querySelector(".order-details-content");
    detailBox.classList.toggle("d-none");
  });
});


// --- Ekleme için şehir -> ilçe -> mahalle ---
function getDistrictsForAdd(cityId) {
  if (!cityId) return;
  $.get(`/User/GetDistrictsByCityId?cityId=${cityId}`, function (data) {
    const district = $('#districtId');
    district.empty().append('<option selected disabled>İlçe seçiniz</option>');
    data.forEach(d => district.append(`<option value="${d.id}">${d.name}</option>`));
    $('#neighbourhoodId').empty().append('<option selected disabled>Mahalle seçiniz</option>');
  });
}

function getNeighbourhoodsForAdd(districtId) {
  if (!districtId) return;
  $.get(`/User/GetNeighbourhoodsByDistrictId?districtId=${districtId}`, function (res) {
    const neighbourhood = $('#neighbourhoodId');
    neighbourhood.empty().append('<option selected disabled>Mahalle seçiniz</option>');
    res.data.forEach(n => neighbourhood.append(`<option value="${n.id}">${n.name}</option>`));
  });
}

// --- Güncelleme için şehir -> ilçe -> mahalle ---
function getDistrictsForEdit(cityId) {
  if (!cityId) return;
  $.get(`/User/GetDistrictsByCityId?cityId=${cityId}`, function (data) {
    const district = $('#edit-districtId');
    district.empty().append('<option selected disabled>İlçe seçiniz</option>');
    data.forEach(d => district.append(`<option value="${d.id}">${d.name}</option>`));
    $('#edit-neighbourhoodId').empty().append('<option selected disabled>Mahalle seçiniz</option>');
  });
}

function getNeighbourhoodsForEdit(districtId) {
  if (!districtId) return;
  $.get(`/User/GetNeighbourhoodsByDistrictId?districtId=${districtId}`, function (res) {
    const neighbourhood = $('#edit-neighbourhoodId');
    neighbourhood.empty().append('<option selected disabled>Mahalle seçiniz</option>');
    res.data.forEach(n => neighbourhood.append(`<option value="${n.id}">${n.name}</option>`));
  });
}



// --- Güncelleme modalı aç ---
function openEditModal(id) {
  $.get(`/User/GetById?id=${id}`, function (res) {
    if (!res.success) {
      return Swal.fire('Hata', res.message, 'error');
    }

    $('#edit-id').val(res.id);
    $('#edit-name').val(res.name);
    $('#edit-addressLine1').val(res.addressLine1);
    $('#edit-postalCode').val(res.postalCode);
    $('#edit-cityId').val(res.cityId);

    getDistrictsForEdit(res.cityId);
    setTimeout(() => {
      $('#edit-districtId').val(res.districtId);
      getNeighbourhoodsForEdit(res.districtId);
      setTimeout(() => {
        $('#edit-neighbourhoodId').val(res.neighbourhoodId);
        $('#edit-address-modal').modal('show');
      }, 300);
    }, 300);
  });
}


function submitAddress() {
  const data = {
    Name: $('#name').val(),
    AddressLine1: $('#addressLine1').val(),
    PostalCode: $('#postalCode').val(),
    CityId: $('#cityId').val(),
    DistrictId: $('#districtId').val(),
    NeighbourhoodId: $('#neighbourhoodId').val()
  };

  $('#add-address').modal('hide');

  Swal.fire({
    title: 'Onay',
    text: 'Bu adresi eklemek istiyor musunuz?',
    icon: 'question',
    showCancelButton: true,
    confirmButtonText: 'Ekle',
    cancelButtonText: 'Vazgeç'
  }).then((result) => {
    if (result.isConfirmed) {
      fetch('/User/AddAddress', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
      })
        .then(res => res.json())
        .then(res => {
          Swal.fire({
            text: res.message,
            icon: res.success ? 'success' : 'warning',
            confirmButtonText: 'Tamam'
          }).then(() => {
            if (res.success) window.location.reload();
          });
        })
        .catch(() => {
          Swal.fire({
            text: 'Beklenmeyen bir hata oluştu.',
            icon: 'error',
            confirmButtonText: 'Tamam'
          });
        });
    }
  });
}


function submitEditAddress() {
  const data = {
    Id: $('#edit-id').val(),
    Name: $('#edit-name').val(),
    AddressLine1: $('#edit-addressLine1').val(),
    PostalCode: $('#edit-postalCode').val(),
    CityId: $('#edit-cityId').val(),
    DistrictId: $('#edit-districtId').val(),
    NeighbourhoodId: $('#edit-neighbourhoodId').val()
  };

  $('#edit-address-modal').modal('hide');

  Swal.fire({
    title: 'Onay',
    text: 'Bu adresi güncellemek istiyor musunuz?',
    icon: 'question',
    showCancelButton: true,
    confirmButtonText: 'Güncelle',
    cancelButtonText: 'Vazgeç'
  }).then((result) => {
    if (result.isConfirmed) {
      fetch('/User/UpdateAddress', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
      })
        .then(res => res.json())
        .then(res => {
          Swal.fire({
            text: res.message,
            icon: res.success ? 'success' : 'warning',
            confirmButtonText: 'Tamam'
          }).then(() => {
            if (res.success) window.location.reload();
          });
        })
        .catch(() => {
          Swal.fire({
            text: 'Beklenmeyen bir hata oluştu.',
            icon: 'error',
            confirmButtonText: 'Tamam'
          });
        });
    }
  });
}



//---------------------------------------------------------------------------------------------------

document.addEventListener("DOMContentLoaded", function () {
  document.querySelectorAll("button[id^='btn-rate-']").forEach(button => {
    button.addEventListener("click", function () {
      const productId = this.getAttribute("data-productid");
      const productName = this.getAttribute("data-productname");

      // Form resetle
      document.getElementById("productId").value = productId;
      document.getElementById("comment").value = "";
      document.getElementById("ratingValue").value = "";

      // Yıldızları temizle
      document.querySelectorAll(".star-icon").forEach(star => {
        star.classList.remove("text-warning");
      });

      // Modal başlığını güncelle
      document.getElementById("ratingModalTitle").innerText = productName + " için puan ver & yorum yap";

      // Modalı aç
      const modal = new bootstrap.Modal(document.getElementById("ratingCommentModal"));
      modal.show();
    });
  });

  // Yıldız puanlama işlemi
  document.querySelectorAll(".star-icon").forEach(star => {
    star.addEventListener("click", function () {
      const value = this.getAttribute("data-value");
      document.getElementById("ratingValue").value = value;

      document.querySelectorAll(".star-icon").forEach(s => {
        s.classList.remove("text-warning");
        if (s.getAttribute("data-value") <= value) {
          s.classList.add("text-warning");
        }
      });
    });
  });
});
document.addEventListener("DOMContentLoaded", function () {
  // Kargom Nerede butonlarına tıklanınca modal aç
  document.querySelectorAll(".btn-tracking").forEach(button => {
    button.addEventListener("click", function () {
      const orderId = this.getAttribute("data-orderid");
      const trackingContent = document.getElementById("trackingContent");

      // Yükleniyor mesajı
      trackingContent.innerHTML = `
          <i class="fa-solid fa-truck fs-1 mb-3 d-block"></i>
          <p class="text-muted">Kargo takip bilgisi yükleniyor...</p>
        `;

      // Modalı göster
      const modal = new bootstrap.Modal(document.getElementById("trackingModal"));
      modal.show();

      // AJAX ile takip bilgisi getir
      fetch(`/User/GetTrackingInfo?id=${orderId}`)
        .then(response => response.json())
        .then(data => {
          if (data.success) {
            trackingContent.innerHTML = `
                <h5 class="mb-3">Takip No: ${data.trackingNumber}</h5>
                <p>Kargo Firması: ${data.cargoCompany}</p>
                <a href="${data.trackingUrl}" target="_blank" class="btn btn-sm btn-info mt-3">
                  Takip Sayfasına Git
                </a>
              `;
          } else {
            trackingContent.innerHTML = `<p class="text-danger">${data.message}</p>`;
          }
        })
        .catch(() => {
          trackingContent.innerHTML = `<p class="text-danger">Takip bilgisi alınamadı.</p>`;
        });
    });
  });
});


function submitRating() {
  const productId = document.getElementById("productId").value;
  const rating = document.getElementById("ratingValue").value;
  const comment = document.getElementById("comment").value;

  if (!productId || !rating) {
    Swal.fire({
      icon: "warning",
      title: "Eksik Bilgi",
      text: "Lütfen puan veriniz.",
      confirmButtonText: "Tamam"
    });
    return;
  }

  fetch('/User/SubmitRating', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({
      productId: productId,
      rating: parseInt(rating),
      comment: comment
    })
  })
    .then(response => response.json())
    .then(data => {
      Swal.fire({
        icon: data.success ? "success" : "warning",
        title: data.success ? "Teşekkürler!" : "Uyarı",
        text: data.message,
        confirmButtonText: "Tamam"
      }).then(() => {
        if (data.success) {
          const modal = bootstrap.Modal.getInstance(document.getElementById("ratingCommentModal"));
          modal.hide();
          // istersen burada location.reload() da atabilirim
        }
      });
    })
    .catch(() => {
      Swal.fire({
        icon: "error",
        title: "Hata Oluştu",
        text: "Yorum kaydedilirken beklenmeyen bir hata oluştu.",
        confirmButtonText: "Tamam"
      });
    });
}



document.addEventListener("DOMContentLoaded", function () {
  const allTrackingButtons = document.querySelectorAll("button[id^='btn-tracking-']");
  allTrackingButtons.forEach(function (btn) {
    btn.addEventListener("click", function () {
      const referenceId = btn.getAttribute("data-referenceid");
      showTrackingModal(referenceId);
    });
  });
});

function showTrackingModal(referenceId) {
  const container = document.getElementById("trackingContent");
  const modal = new bootstrap.Modal(document.getElementById("trackingModal"));

  container.innerHTML = `<div class="text-muted text-center">Yükleniyor...</div>`;
  modal.show();

  $.ajax({
    url: "/User/DHLQueryShipment?referenceId=" + referenceId,
    type: "GET",
    success: function (res) {
      if (res && Array.isArray(res)) {
        let html = "<ul class='list-group'>";
        res.forEach(item => {
          html += `
            <li class="list-group-item">
              <strong>${item.eventDateTime}</strong> - ${item.eventStatus} (${item.location})<br>
              <small class="text-muted">${item.locationAddress} - ${item.locationPhone}</small>
            </li>`;
        });
        html += "</ul>";
        container.innerHTML = html;
      } else {
        container.innerHTML = `<div class="alert alert-warning">Takip bilgisi bulunamadı.</div>`;
      }
    },
    error: function () {
      container.innerHTML = `<div class="alert alert-danger">Takip bilgisi alınamadı.</div>`;
    }
  });
}




$("#yurticiTrackBtn").click(function () {
  const orderId = $(this).data("orderid");
  if (!orderId) return;

  $("#yurticiTrackingModalBody").html('<div class="text-muted text-center">Veriler yükleniyor...</div>');
  $("#yurticiTrackingModal").modal("show");

  $.ajax({
    url: `/User/YurticiQueryShipment?orderid=${orderId}`,
    type: "GET",
    success: function (res) {
      if (res.success === true && res.data) {
        let html = `
          <div class="table-responsive mb-3">
            <table class="table table-bordered table-striped">
              <thead class="table-light">
                <tr>
                  <th>CargoKey</th>
                  <th>InvoiceKey</th>
                  <th>Durum</th>
                  <th>Mesaj</th>
                  <th>JobId</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td>${res.data.cargoKey || "-"}</td>
                  <td>${res.data.invoiceKey || "-"}</td>
                  <td>${res.data.operationStatus || "-"}</td>
                  <td>${res.data.operationMessage || "-"}</td>
                  <td>${res.data.jobId || "-"}</td>
                </tr>
              </tbody>
            </table>
          </div>`;

        if (res.data.itemDetails && res.data.itemDetails.length > 0) {
          html += `
            <h6 class="mb-2 text-dark">Gönderi İşlem Geçmişi</h6>
            <div class="table-responsive">
              <table class="table table-bordered table-striped">
                <thead class="table-light">
                  <tr>
                    <th>Tarih</th>
                    <th>Durum</th>
                    <th>Açıklama</th>
                  </tr>
                </thead>
                <tbody>`;
          res.data.itemDetails.forEach(function (item) {
            html += `
              <tr>
                <td>${item.operationDate || "-"}</td>
                <td>${item.operationStatus || "-"}</td>
                <td>${item.operationMessage || "-"}</td>
              </tr>`;
          });
          html += `</tbody></table></div>`;
        }

        $("#yurticiTrackingModalBody").html(html);
      } else {
        $("#yurticiTrackingModalBody").html(`<div class="alert alert-warning">${res.message || "Sorgulama sonucu alınamadı."}</div>`);
      }
    },
    error: function (xhr) {
      $("#yurticiTrackingModalBody").html(`<div class="alert alert-danger">Hata oluştu: ${xhr.responseText}</div>`);
    }
  });
});

