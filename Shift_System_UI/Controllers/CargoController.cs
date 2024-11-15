using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;

namespace Shift_System_UI.Controllers
{
    public class CargoController : Controller
    {
        private readonly ICargoService _cargoService;

        public CargoController(ICargoService cargoService)
        {
            _cargoService = cargoService;
        }

        [HttpGet("{orderDetailId}/cargo-status")]
        public async Task<IActionResult> GetCargoStatus(Guid orderDetailId)
        {
            // OrderDetail kaydını ve kargo takip numarası ile kargo firmasını al
            //var orderDetail = await _orderDetailRepository.GetByIdAsync(orderDetailId);
            //if (orderDetail == null || string.IsNullOrEmpty(orderDetail.CargoTrackingNo))
            return Json("Kargo takibi bulunamadı.");

            // Kargo durumu sorgula
            //var cargoStatus = await _cargoService.GetCargoStatusAsync(orderDetail.CargoTrackingNo, orderDetail.Carrier.Code);

            //return Ok(cargoStatus);
        }
    }
}
