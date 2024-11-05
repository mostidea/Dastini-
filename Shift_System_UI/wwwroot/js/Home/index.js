let originalData = []; // Tüm verileri saklamak için

// Shifts veri yükleme fonksiyonu
async function loadShifts(pageNumber = 1) {
    const pageSize = document.getElementById("pageSize").value;

    try {
        // API çağrısı
        const response = await fetch(`/Home/GetShiftsWithPagination?pageNumber=${pageNumber}&pageSize=${pageSize}`);
        // Hata kontrolü
        if (!response.ok) {

            throw new Error('Veri çekme sırasında hata oluştu');
        }
        const data = await response.json();
        originalData = data.data;

        document.getElementById('totalCount').textContent = `Toplam kayıt sayısı : ${data.totalCount}`;

        if (originalData && originalData.length > 0) {
            renderTable(originalData); // Tabloyu çiz
            renderPagination(data.currentPage, data.totalPages); // Sayfalamayı oluştur
        } else {
            document.querySelector("#shiftsTable tbody").innerHTML = "<tr><td colspan='3'>Kayıt yok</td></tr>";
        }

    } catch (error) {

    }
}

// Seçili öğelerin ID'lerini al ve silme işlemi yap
function deleteforSelected(tableId) {
    const selectedIds = [];
    const checkboxes = document.querySelectorAll(`#${tableId} tbody input[type="checkbox"]:checked`);

    checkboxes.forEach(checkbox => {
        selectedIds.push(checkbox.dataset.id); // Checkbox'a veri-id özelliği ekliyoruz
    });

    if (selectedIds.length === 0) {
        swal({
            title: "Uyarı!",
            text: "Lütfen silmek için en az bir kayıt seçin.",
            icon: "warning",
            button: "Tamam"
        });
        return;
    }

    // Seçili kayıt sayısını belirtmek için swal çağrısı
    swal({
        title: "Onayla",
        text: `${selectedIds.length} adet kaydı silmek istediğinizden emin misiniz?`,
        icon: "warning",
        buttons: ["İptal", "Evet, Sil"],
        dangerMode: true
    }).then((isConfirmed) => {
        if (isConfirmed) {
            fetch('/home/deleteforselected', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(selectedIds)
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error('Toplu silme işlemi sırasında hata oluştu');
                    }
                    return response.json();
                })
                .then(() => {
                    swal({
                        title: "Başarılı!",
                        text: "Seçili kayıtlar başarıyla silindi.",
                        icon: "success",
                        button: "Tamam"
                    });
                    loadShifts(); // Tabloyu yeniden yükle
                })
                .catch(() => {
                    swal({
                        title: "Hata!",
                        text: "Bir hata oluştu. Lütfen tekrar deneyin.",
                        icon: "error",
                        button: "Tamam"
                    });
                });
        }
    });
}

// Checkbox'a veri-id özelliği eklenmeli
function renderTable(data) {
    const tableBody = document.querySelector("#shiftsTable tbody");

    if (data.length > 0) {
        tableBody.innerHTML = data.map(row => `
            <tr>
                <td class="align-middle text-center">
                    <input type="checkbox" class="form-check-input" style="font-size:x-large" data-id="${row.id}" />
                </td>
                <td class="align-middle">${row.shift_Name}</td>
                <td class="align-middle">${row.status}</td>
                <td class="align-middle">${row.isDeleted}</td>
                <td class="align-middle">${new Date(row.createdDate).toLocaleDateString()}</td>
                <td class="align-middle">
                    <div class="d-flex">
                        <button class="btn btn-primary btn-icon" onclick="editShift('${row.id}')">
                            <i class="fas fa-pen"></i>
                        </button> 
                        &nbsp; 
                        &nbsp; 
                        <button class="btn btn-danger btn-icon" onclick="deleteShift('${row.id}')">
                            <i class="fas fa-trash"></i>
                        </button>
                                               
                    </div>
                </td>
            </tr>
        `).join('');
    } else {
        tableBody.innerHTML = "<tr><td colspan='6'>Kayıt yok</td></tr>";
    }
}

// Sayfalama butonlarını oluşturma
function renderPagination(currentPage, totalPages) {
    const paginationDiv = document.getElementById("pagination");
    paginationDiv.innerHTML = '';

    for (let i = 1; i <= totalPages; i++) {
        paginationDiv.innerHTML += `<button class="btn ${i === currentPage ? 'btn-primary' : 'btn-light'}" onclick="loadShifts(${i})">${i}</button>`;
    }
}

// Tabloda filtreleme fonksiyonu
function filterTable() {
    const filterInput = document.getElementById("filterInput").value.toLowerCase();
    const filteredData = originalData.filter(row => {
        return row.shift_Name.toLowerCase().includes(filterInput) ||
            new Date(row.createdDate).toLocaleDateString().includes(filterInput);
    });

    // Tabloyu filtrelenmiş verilerle yeniden çiz
    renderTable(filteredData);

    // Eğer hiçbir satır görünmezse "Kayıt bulunamadı" mesajını göster
    if (filteredData.length === 0) {
        document.querySelector("#shiftsTable tbody").innerHTML = "<tr><td colspan='3'>Kayıt bulunamadı</td></tr>";
    }
}

// Düzenleme işlemi için yönlendirme
function editShift(id) {
    window.location.href = `/home/edit-shift/${id}`;
}

// Silme işlemi için ConfirmSwal ile onay al ve isteği gönder
function deleteShift(id) {
    ConfirmationSwal().then((isConfirmed) => {
        if (isConfirmed) {
            // Silme işlemini gerçekleştirme
            fetch(`/home/deleteshift/${id}`, { method: 'GET' })
                .then(response => {
                    if (!response.ok) {

                        throw new Error('Silme işlemi sırasında hata oluştu');
                    }
                    return response.json();
                })
                .then(() => {
                    SuccessSwal(); // Başarılı mesajı göster
                    loadShifts(); // Tablonun yeniden yüklenmesi
                })
                .catch((error) => {

                    ErrorSwal(); // Hata mesajı göster
                });
        }
    });
}

window.onload = function () {
    loadShifts(); // Verileri yükler 
};

TableFilter('shiftsTable', 'shiftsTablefilter');

//site.js tableSorting
setupTableSorting("sortDropdown", "shiftsTable", 4);



// Tüm checkbox'ları seçen veya seçimi kaldıran fonksiyon
function toggleSelectAll(source) {
    const checkboxes = document.querySelectorAll('#shiftsTable tbody input[type="checkbox"]');
    checkboxes.forEach(checkbox => {
        checkbox.checked = source.checked;
    });
}



// Düzenleme işlemi için modalı aç ve verileri yükle
function editShift(id) {
    fetch(`/home/getshift/${id}`)
        .then(response => {
            if (!response.ok) {
                throw new Error('Veri getirme sırasında hata oluştu');
            }
            return response.json();
        })
        .then(data => {
            // Modal içini doldur
            document.getElementById('shiftId').value = data.id;
            document.getElementById('shiftName').value = data.shift_Name;
            document.getElementById('shiftStatus').value = data.status;

            // Modalı göster
            new bootstrap.Modal(document.getElementById('editShiftModal')).show();
        })
        .catch(() => {
            swal({
                title: "Hata!",
                text: "Vardiya bilgileri alınırken hata oluştu.",
                icon: "error",
                button: "Tamam"
            });
        });
}

// Güncelleme formu submit işlemi
document.getElementById('editShiftForm').addEventListener('submit', function (e) {
    e.preventDefault();

    const shiftId = document.getElementById('shiftId').value;
    const shiftName = document.getElementById('shiftName').value;
    const shiftStatus = document.getElementById('shiftStatus').value === 'true';

    const command = {
        id: shiftId,
        shift_Name: shiftName,
        status: shiftStatus
    };

    fetch('/home/updateshift', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(command)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Güncelleme sırasında hata oluştu');
            }
            return response.json();
        })
        .then(() => {
            swal({
                title: "Başarılı!",
                text: "Vardiya başarıyla güncellendi.",
                icon: "success",
                button: "Tamam"
            }).then(() => {
                // Sayfayı yenile
                document.getElementById('editShiftForm').reset();
                $('#editShiftModal').modal('hide'); // Modalı gizle
                loadShifts(); // Tabloyu yeniden yükle
            });
        })
        .catch(() => {
            swal({
                title: "Hata!",
                text: "Güncelleme işlemi sırasında hata oluştu.",
                icon: "error",
                button: "Tamam"
            });
        });
});

// Yeni kayıt ekleme formunu dinleyip gönderme işlemi
document.getElementById('addShiftForm').addEventListener('submit', function (e) {
    e.preventDefault();

    const shiftName = document.getElementById('newShiftName').value;
    const shiftStatus = document.getElementById('newShiftStatus').value === 'true';

    const command = {
        shift_Name: shiftName,
        status: shiftStatus
    };

    fetch('/home/addshift', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(command)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Kayıt ekleme sırasında hata oluştu');
            }
            return response.json();
        })
        .then(() => {
            swal({
                title: "Başarılı!",
                text: "Yeni kayıt başarıyla eklendi.",
                icon: "success",
                button: "Tamam"
            }).then(() => {
                // Sayfayı yenile
                document.getElementById('addShiftForm').reset();
                $('#addShiftModal').modal('hide'); // Modalı gizle
                loadShifts(); // Tabloyu yeniden yükle
            });
        })
        .catch(() => {
            swal({
                title: "Hata!",
                text: "Kayıt ekleme işlemi sırasında hata oluştu.",
                icon: "error",
                button: "Tamam"
            });
        });
});





// Fonksiyonu tanımla
function toggleCheckboxOnInputChange() {
    const inputField = document.getElementById('shiftsTablefilter');
    const selectAllCheckbox = document.getElementById('selectAll');
    // Input alanına bir şeyler yazılmışsa checkbox'ı pasif yap
    if (inputField.value.trim().length > 0) {
        selectAllCheckbox.disabled = true;
    } else {
        selectAllCheckbox.disabled = false;
    }
}

// "shiftsTablefilter" input alanına change event listener ekle
document.getElementById('shiftsTablefilter').addEventListener('change', toggleCheckboxOnInputChange);

