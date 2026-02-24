using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Specifications.Coupons;
using Domain.Specifications.Coupons.SpecParams;
using Mapster;
using MediatR;

namespace Application.Features.Merchants.Queries.GetSalesHistory
{
    public class GetSalesHistoryQueryHandler : IRequestHandler<GetSalesHistoryQuery, PaginatedList<SalesHistoryItemDto>>
    {
        private readonly ICouponRepository _couponRepository;

        public GetSalesHistoryQueryHandler(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        public async Task<PaginatedList<SalesHistoryItemDto>> Handle(GetSalesHistoryQuery request, CancellationToken ct)
        {
            var specParams = request.Adapt<SalesHistorySpecParams>();

            var spec = new MerchantSalesSpecification(specParams);

            var pagedCoupons = await _couponRepository.GetPaginatedAsync(
                request.PageNumber,
                request.PageSize,
                spec,
                ct);


            var dtos = pagedCoupons.Items
                .Select(coupon => coupon.Adapt<SalesHistoryItemDto>())
                .ToList();

            return new PaginatedList<SalesHistoryItemDto>(
                dtos,
                pagedCoupons.TotalCount,
                request.PageNumber,
                request.PageSize);
        }
    }
}
