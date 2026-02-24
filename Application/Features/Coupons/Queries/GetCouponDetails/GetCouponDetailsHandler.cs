using Application.Common.Dtos;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Coupons;
using Mapster;
using MediatR;

namespace Application.Features.Coupons.Queries.GetCouponDetails
{
    public class GetCouponDetailsHandler : IRequestHandler<GetCouponDetailsQuery, CouponDetailsDto>
    {
        private readonly ICouponRepository _couponRepository;

        public GetCouponDetailsHandler(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        public async Task<CouponDetailsDto> Handle(GetCouponDetailsQuery request, CancellationToken ct)
        {
            var spec = new CouponWithDetailsSpec(request.CouponId, request.CustomerId);
            var coupon = await _couponRepository.FirstOrDefaultAsync(spec, ct);

            if (coupon == null)
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Coupon)));

            return coupon.Adapt<CouponDetailsDto>();
        }
    }
}
