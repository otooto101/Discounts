using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Coupons;
using MediatR;

namespace Application.Features.Coupons.Commands.RedeemCoupon
{
    public class RedeemCouponCommandHandler : IRequestHandler<RedeemCouponCommand, bool>
    {
        private readonly ICouponRepository _couponRepository;

        public RedeemCouponCommandHandler(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        public async Task<bool> Handle(RedeemCouponCommand request, CancellationToken ct)
        {
            var spec = new CouponWithOfferByIdSpecification(request.CouponId, request.MerchantId);
            var coupon = await _couponRepository.FirstOrDefaultAsync(spec, ct);

            if (coupon == null)
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Coupon)));

            coupon.Redeem();

            bool wasUpdated = await _couponRepository.RedeemCouponAtomicallyAsync(coupon.CouponId, ct);

            if (!wasUpdated)
                throw new DomainValidationException(
                    string.Format(DomainErrors.Coupon.AlreadyRedeemedTemplate, coupon.CouponId, DateTime.UtcNow));

            return true;
        }
    }
}
