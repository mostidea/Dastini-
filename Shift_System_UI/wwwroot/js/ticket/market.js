let currentTicketId = null;

function openTicketDetail(el) {
    currentTicketId = $(el).data("id");
    const isClosed = $(el).data("status") === "Closed";

    // Alanları doldur
    $("#tdSubject").text($(el).data("subject"));
    $("#tdSlug").text($(el).data("slug"));
    $("#tdName").text($(el).data("name"));
    $("#tdEmail").text($(el).data("email"));
    $("#tdPhone").text($(el).data("phone"));
    $("#tdDate").text($(el).data("date"));
    $("#tdMessage").html($(el).data("message"));
    $("#tdAnswer").html($(el).data("description"));
    $("#tdStatus").html(
        `<span style="font-size:smaller" class="badge ${isClosed ? "bg-success" : "bg-warning"}">${isClosed ? "Kapandı" : "Açık"}</span>`
    );

    // Alanları göster/gizle
    if (isClosed) {
        $("#replyArea").addClass("d-none");
        $("#closedWarning").removeClass("d-none");
    } else {
        $("#replyArea").removeClass("d-none");
        $("#closedWarning").addClass("d-none");
    }

    // Modal aç
    new bootstrap.Modal(document.getElementById("ticketDetailModal")).show();
}


$(document).on("click", "#submitClose", function () {
    const note = $("#closeNote").val().trim();

    if (!note) {
        Swal.fire({
            text: "Lütfen açıklama girin.",
            icon: "warning",
            confirmButtonText: "Tamam"
        });
        return;
    }

    Swal.fire({
        title: "Emin misiniz?",
        text: "Bu ticket kapatılacak ve kullanıcıya mail gönderilecek.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Evet, kapat",
        cancelButtonText: "İptal"
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({
                title: "İşleniyor...",
                text: "Lütfen bekleyin",
                allowOutsideClick: false,
                didOpen: () => Swal.showLoading()
            });

            $.ajax({
                url: "/Panel/Ticket/CloseTicketMarket",
                type: "POST",
                contentType: "application/json",
                data: JSON.stringify({ id: currentTicketId, note: note }),
                success: function (res) {
                    Swal.fire({
                        text: res.message,
                        title: res.success ? "Bilgi" : "Uyarı",
                        icon: res.success ? "success" : "warning",
                        confirmButtonText: "Tamam"
                    }).then(() => {
                        if (res.success) window.location.reload();
                    });
                },
                error: function () {
                    Swal.fire({
                        text: "Sunucu hatası oluştu.",
                        icon: "error",
                        confirmButtonText: "Tamam"
                    });
                }
            });
        }
    });
});
