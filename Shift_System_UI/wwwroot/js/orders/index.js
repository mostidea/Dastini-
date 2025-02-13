$(document).ready(function () {
    let currentPage = 1;
    let currentSortColumn = "CreatedDate"; // Varsayılan sıralama sütunu
    let currentSortOrder = "desc"; // Varsayılan sıralama yönü

    function loadOrders() {
        let dateFilter = $("#dateFilter").val();
        let pageSize = $("#pageSize").val();
        let searchQuery = $("#searchInput").val().trim();

        if (searchQuery.length > 0) {
            searchOrders(searchQuery);
            return;
        }

        $.ajax({
            url: "/Panel/Orders/GetOrders",
            type: "GET",
            data: {
                dateFilter: dateFilter,
                page: currentPage,
                pageSize: pageSize,
                sortColumn: currentSortColumn,
                sortOrder: currentSortOrder
            },
            success: function (response) {
                if (response.success) {
                    renderTable(response.data);
                    renderPagination(response.totalCount, pageSize);
                    updateTotalRecords(response.totalCount);
                    updateSortIcons(); // Sıralama ikonlarını güncelle
                } else {
                    alert("Siparişler yüklenirken hata oluştu.");
                }
            },
            error: function () {
                alert("Bağlantı hatası!");
            }
        });
    }

    function searchOrders(query) {
        if (query.length === 0) {
            $("#orderTableBody").html("<tr><td colspan='7' class='text-center'>Lütfen bir filtre seçin.</td></tr>");
            return;
        }

        $.ajax({
            url: "/Panel/Orders/SearchOrders",
            type: "GET",
            data: {
                orderNumber: query,
                sortColumn: currentSortColumn, // Sıralama ekledi
                sortOrder: currentSortOrder
            },
            success: function (response) {
                if (response.success) {
                    renderTable(response.data);
                    updateTotalRecords(response.data.length);
                    updateSortIcons(); // İkonları güncelle
                } else {
                    $("#orderTableBody").html("<tr><td colspan='7' class='text-center'>Sonuç bulunamadı.</td></tr>");
                }
            },
            error: function () {
                alert("Bağlantı hatası!");
            }
        });
    }

    function renderTable(orders) {
        let html = "";
        orders.forEach(item => {
            let totalPrice = parseFloat(item.TotalPrice.toString().replace(',', '.')) || 0;

            html += `
                <tr>
                    <td>${item.OrderNumber}</td>
                    <td>₺${totalPrice.toFixed(2)}</td>
                    <td><button class="btn btn-sm ${getStatusClass(item.OperationTypeName)}">${item.OperationTypeName}</button></td>
                    <td>${new Date(item.CreatedDate).toLocaleDateString()}</td>
                    <td>${item.Description}</td>
                    <td><button class="btn btn-sm ${item.IsPaid ? 'btn-info' : 'btn-warning'}">${item.IsPaid ? 'Tamamlandı' : 'Beklemede'}</button></td>
                    <td><a href="/Panel/Orders/DetailsById/${item.Id}" class="btn btn-sm btn-info"><i class="fas fa-edit"></i> Detay</a></td>
                </tr>
            `;
        });
        $("#orderTableBody").html(html);
    }

    function getStatusClass(status) {
        switch (status) {
            case "Sipariş Tamamlandı":
                return "btn-success";
            case "Sipariş Reddedildi":
                return "btn-danger";
            case "Beklemede":
                return "btn-warning";
            default:
                return "btn-info";
        }
    }

    function updateTotalRecords(count) {
        $("#totalRecordsText").text(`Toplam Kayıt: ${count}`);
    }

    function renderPagination(total, pageSize) {
        let totalPages = Math.ceil(total / pageSize);
        let paginationHtml = `<nav><ul class="pagination justify-content-center flex-wrap">`;

        paginationHtml += `<li class="page-item ${currentPage === 1 ? 'disabled' : ''}">
        <a class="page-link" href="#" data-page="${currentPage - 1}">«</a>
    </li>`;

        for (let i = 1; i <= totalPages; i++) {
            paginationHtml += `<li class="page-item ${i === currentPage ? 'bg-info text-white' : ''}">
            <a class="page-link ${i === currentPage ? 'bg-info text-white' : ''}" href="#" data-page="${i}">${i}</a>
        </li>`;
        }

        paginationHtml += `<li class="page-item ${currentPage === totalPages ? 'disabled' : ''}">
        <a class="page-link" href="#" data-page="${currentPage + 1}">»</a>
    </li>`;

        paginationHtml += `</ul></nav>`;

        $("#pagination").html(paginationHtml);

        $(".page-link").click(function (e) {
            e.preventDefault();
            let selectedPage = parseInt($(this).attr("data-page"));
            if (selectedPage !== currentPage && selectedPage > 0 && selectedPage <= totalPages) {
                currentPage = selectedPage;
                loadOrders();
            }
        });
    }


    function updateSortIcons() {
        $(".sortable .sort-icon").html(""); // Tüm ikonları temizle

        $(".sortable").each(function () {
            let column = $(this).data("column");

            if (column === currentSortColumn) {
                let icon = currentSortOrder === "asc" ? "▲" : "▼";
                $(this).find(".sort-icon").html(icon);
            }
        });
    }

    $(".sortable").click(function () {
        let column = $(this).data("column");
        if (currentSortColumn === column) {
            currentSortOrder = currentSortOrder === "asc" ? "desc" : "asc";
        } else {
            currentSortColumn = column;
            currentSortOrder = "asc";
        }
        loadOrders();
    });

    $(".sortable").hover(
        function () {
            $(this).css("background-color", "#f8f9fa"); // Hover rengi
            $(this).css("cursor", "pointer"); // El işareti
        },
        function () {
            $(this).css("background-color", ""); // Eski rengine dön
        }
    );

    $("#dateFilter, #pageSize").change(function () {
        currentPage = 1;
        loadOrders();
    });

    $("#searchInput").keypress(function (e) {
        if (e.which === 13) { // Enter tuşuna basıldığında
            let searchQuery = $(this).val().trim();
            if (searchQuery.length > 0) {
                searchOrders(searchQuery);
            } else {
                $("#orderTableBody").html("<tr><td colspan='7' class='text-center'>Lütfen bir filtre seçin.</td></tr>");
            }
        }
    });

    loadOrders(); // Sayfa yüklendiğinde siparişleri getir
});
