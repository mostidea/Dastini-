using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Shift_System.Application.Extensions;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Queries
{
    public record GetAllProductsQueryWithPagination : IRequest<PaginatedResult<GetAllProductsDto>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public GetAllProductsQueryWithPagination() { }

        public GetAllProductsQueryWithPagination(int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

    }
    internal class GetAllProductsQueryWithPaginationHandler : IRequestHandler<GetAllProductsQueryWithPagination, PaginatedResult<GetAllProductsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllProductsQueryWithPaginationHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<GetAllProductsDto>> Handle(GetAllProductsQueryWithPagination query, CancellationToken cancellationToken)
        {
            var _shifts = await _unitOfWork.Repository<Product>().Entities
        .OrderBy(x => x.CreatedDate)
        .ProjectTo<GetAllProductsDto>(_mapper.ConfigurationProvider)
        .ToPaginatedListAsync(query.PageNumber, query.PageSize, cancellationToken);

            return PaginatedResult<GetAllProductsDto>.SuccessAsync(
                _shifts.Data,
                _shifts.TotalCount,
                _shifts.CurrentPage,
                _shifts.PageSize,
                Messages.Teams_Listed_TR
            );
        }

    }

}
