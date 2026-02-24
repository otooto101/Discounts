using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using MediatR;

namespace Application.Features.Offers.Commands.ReserveOffer
{
    public class ReserveOfferCommandHandler : IRequestHandler<ReserveOfferCommand, string>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IReservationCache _cache;
        private readonly IReservationRepository _reservationRepository;
        private readonly IGlobalSettingsRepository _settingsRepository;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IHashIdService _hashIdService;

        public ReserveOfferCommandHandler(
            IOfferRepository offerRepository,
            IReservationCache cache,
            IReservationRepository reservationRepository,
            IGlobalSettingsRepository settingsRepository,
            IDiscountsUnitOfWork unitOfWork,
            IHashIdService hashIdService)
        {
            _offerRepository = offerRepository;
            _cache = cache;
            _reservationRepository = reservationRepository;
            _settingsRepository = settingsRepository;
            _unitOfWork = unitOfWork;
            _hashIdService = hashIdService;
        }

        public async Task<string> Handle(ReserveOfferCommand request, CancellationToken ct)
        {
            // Fast Redis Check Prevent spamming
            if (await _cache.HasActiveReservationAsync(request.CustomerId, request.OfferId))
            {
                throw new DomainValidationException(DomainErrors.Reservation.AlreadyReserved);
            }

            // Fetch Offer & Check Stock
            var offer = await _offerRepository.FirstOrDefaultAsync(new OfferWithInventorySpec(request.OfferId), ct);
            if (offer == null)
            {
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));
            }

            offer.ReserveCoupon();

            var settings = (await _settingsRepository.ListAsync(x => true, ct)).FirstOrDefault();
            int durationMinutes = settings?.BookingDurationMinutes ?? 30;


            var reservation = new Reservation(request.CustomerId, request.OfferId, durationMinutes);
            await _reservationRepository.AddAsync(reservation, ct);

            // Commit SQL transaction (Stock goes down, Reservation saved)
            await _unitOfWork.SaveChangesAsync(ct);

            // Save to Redis for the countdown timer
            await _cache.SetReservationAsync(request.CustomerId, request.OfferId, durationMinutes);

            return _hashIdService.Encode(offer.OfferId);
        }
    }
}
