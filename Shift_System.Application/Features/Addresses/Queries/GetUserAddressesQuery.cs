using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Addresses.Queries
{
    public class GetUserAddressesDto
    {
        public string? Title { get; set; } 
        public string? AddressLine1 { get; set; } 
        public string? AddressLine2 { get; set; } 
        public string? ZipCode { get; set; } 
        public string? Country { get; set; } 
        public string? City { get; set; } 
    }

    public class GetUserAddressesQuery : IRequest<Result<List<GetUserAddressesDto>>>
    {
        public Guid? UserId { get; set; }
    }

    internal class GetUserAddressesQueryHandler : IRequestHandler<GetUserAddressesQuery, Result<List<GetUserAddressesDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetUserAddressesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<List<GetUserAddressesDto>>> Handle(GetUserAddressesQuery query, CancellationToken cancellationToken)
        {
            var _addressQuery = _unitOfWork.Repository<Address>().Entities.AsQueryable();

            // Kullanıcı parametresi null değilse filtre uygula
            if (query.UserId != null)
            {
                _addressQuery = _addressQuery.Where(x => x.CreatedBy == query.UserId);
            }

            // Verileri DTO'ya projekte edip listeye çevir
            var _address = await _addressQuery
                .ProjectTo<GetUserAddressesDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return await Result<List<GetUserAddressesDto>>.SuccessAsync(_address, Messages.Data_Listed);
        }
    }
}