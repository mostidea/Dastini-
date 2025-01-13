using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Addresses.Queries;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IMediator _Mediator;

        private readonly IAddressService _AddressService;
        public AddressController(IAddressService addressService, IMediator mediator)
        {
            _AddressService = addressService;
            _Mediator = mediator;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(CreateAndUpdateAddressDto _addressDto)
        {
            var address = new Address
            {
                Name = _addressDto.Name,
                AddressLine1 = _addressDto.AddressLine1,
                AddressLine2 = _addressDto.AddressLine2,
                CityId = _addressDto.CityId,
                DistrictId = _addressDto.DistrictId,
                CountryId = _addressDto.CountryId,
                CreatedBy = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)),
            };
            var _result = await _AddressService.AddAsync(address);
            return Ok(_result);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> Update(CreateAndUpdateAddressDto _addressDto)
        {
            var address = new Address
            {
                Id = _addressDto.Id,
                Name = _addressDto.Name,
                AddressLine1 = _addressDto.AddressLine1,
                AddressLine2 = _addressDto.AddressLine2,
                CityId = _addressDto.CityId,
                DistrictId = _addressDto.DistrictId,
                CountryId = _addressDto.CountryId,
                UpdatedDate = DateTime.UtcNow
            };
            var _result = await _AddressService.UpdateAsync(address);
            return Ok(_result);
        }

        [HttpGet("GetUserAddresses")]
        public async Task<IActionResult> GetUserAddresses()
        {
            var _UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var addressesQuery = new GetUserAddressesQuery
            {
                UserId = _UserId
            };
            var _result = await _Mediator.Send(addressesQuery);
            return Ok(_result);
        }
    }
}
