using Shift_System.Application.DTOs;

namespace Shift_System.Application.Interfaces
{
    public interface ICargoService
    {
        Task<CargoStatusDto> GetCargoStatusAsync(string trackingNumber, string carrierCode);
    }
}
