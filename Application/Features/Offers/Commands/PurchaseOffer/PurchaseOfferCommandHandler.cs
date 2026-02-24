using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using MediatR;

namespace Application.Features.Offers.Commands.PurchaseOffer
{
    public class PurchaseOfferCommandHandler : IRequestHandler<PurchaseOfferCommand, string>
    {
        private readonly IReservationCache _cache;
        private readonly IReservationRepository _reservationRepo;
        private readonly ICouponRepository _couponRepo;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IHashIdService _hashIdService;

        public PurchaseOfferCommandHandler(
            IReservationCache cache,
            IReservationRepository reservationRepo,
            ICouponRepository couponRepo,
            IDiscountsUnitOfWork unitOfWork,
            IHashIdService hashIdService)
        {
            _cache = cache;
            _reservationRepo = reservationRepo;
            _couponRepo = couponRepo;
            _unitOfWork = unitOfWork;
            _hashIdService = hashIdService;
        }

        public async Task<string> Handle(PurchaseOfferCommand request, CancellationToken ct)
        {
            if (!await _cache.HasActiveReservationAsync(request.CustomerId, request.OfferId))
            {
                throw new DomainValidationException(DomainErrors.Reservation.Expired);
            }

            var spec = new ReservationByCustomerAndOfferSpec(request.CustomerId, request.OfferId);
            var reservation = await _reservationRepo.FirstOrDefaultAsync(spec, ct);

            if (reservation == null)
            {
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Reservation)));
            }

            var coupon = new Coupon(request.CustomerId, request.OfferId);
            await _couponRepo.AddAsync(coupon, ct);

            _reservationRepo.Delete(reservation);
            await _unitOfWork.SaveChangesAsync(ct);
            await _cache.RemoveReservationAsync(request.CustomerId, request.OfferId);

            return _hashIdService.Encode(coupon.CouponId);
        }
    }
}