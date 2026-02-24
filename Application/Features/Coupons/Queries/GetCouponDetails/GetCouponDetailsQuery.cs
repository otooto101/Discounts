using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Coupons.Queries.GetCouponDetails
{
    public record GetCouponDetailsQuery(int CouponId, int CustomerId) : IRequest<CouponDetailsDto>;
}
