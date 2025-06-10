$(document).ready(function () {
  $("#addTicketForm").submit(function (e) {
    e.preventDefault();
    var formData = new FormData(this);
    $.ajax({
      url: "/Panel/Ticket/AddTicket",
      type: "POST",
      data: formData,
      contentType: false,
      processData: false,
      success: function (response) {
        if (response.success) {
          Swal.fire({ title: "Başarılı!", text: response.message, icon: "success" }).then(() => { location.reload(); });
          $("#addTicketModal").modal("hide");
        } else {
          Swal.fire({ title: "Hata!", text: response.message, icon: "error" });
        }
      },
      error: function () {
        Swal.fire({ title: "Hata!", text: "Bir hata oluştu, lütfen tekrar deneyin.", icon: "error" });
      }
    });
  });
});