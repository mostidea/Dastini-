using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Queries
{
    public record GetAllProductsQuery : IRequest<Result<List<GetAllProductsDto>>>;

    internal class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<List<GetAllProductsDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<List<GetAllProductsDto>>> Handle(GetAllProductsQuery query, CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.Repository<Product>()
                .Entities.ProjectTo<GetAllProductsDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            // Eğer ürün listesi boşsa "Kayıt bulunamadı" mesajı döndür
            if (products == null || !products.Any())
            {
                return await Result<List<GetAllProductsDto>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            return await Result<List<GetAllProductsDto>>.SuccessAsync(products, Messages.Data_Listed);
        }
    }
}
