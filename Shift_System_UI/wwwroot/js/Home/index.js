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
                <td class="align-middle">${row.shift_Name}</td>
                <td class="align-middle">${row.shift_Name}</td>
                <td class="align-middle">${row.status}</td>
                <td class="align-middle">${row.isDeleted}</td>
                <td class="align-middle">${new Date(row.createdDate).toLocaleDateString()}</td>
                <td class="align-middle">
                    <div class="d-flex">
                        <button class="btn btn-primary me-2" onclick="editShift('${row.id}')">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button class="btn btn-danger" onclick="deleteShift('${row.id}')">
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
