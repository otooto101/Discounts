using Application.Common.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Coupons.Queries.GetMyCoupons
{
    public record GetMyCouponsQuery(int CustomerId, CouponStatus Tab = CouponStatus.Active, int PageNumber = 1, int PageSize = 10)
            : IRequest<MyCouponsDto>;
}
