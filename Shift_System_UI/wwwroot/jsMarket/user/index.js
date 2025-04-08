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
