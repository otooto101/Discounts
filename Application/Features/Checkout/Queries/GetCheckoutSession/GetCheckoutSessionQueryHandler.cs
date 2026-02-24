using Application.Common.Dtos;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Checkout.Queries.GetCheckoutSession
{
    public class GetCheckoutSessionQueryHandler : IRequestHandler<GetCheckoutSessionQuery, CheckoutSessionDto>
    {
        private readonly IOfferRepository _repository;
        private readonly IReservationCache _cache;

        public GetCheckoutSessionQueryHandler(IOfferRepository repository, IReservationCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<CheckoutSessionDto> Handle(GetCheckoutSessionQuery request, CancellationToken ct)
        {
            var spec = new OfferWithDetailsSpecification(request.OfferId);
            var offer = await _repository.FirstOrDefaultAsync(spec, ct);

            if (offer == null) throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));

            var timeLeft = await _cache.GetRemainingTimeAsync(request.CustomerId, request.OfferId);

            return new CheckoutSessionDto
            {
                Offer = offer.Adapt<OfferDetailsDto>(),
                HasActiveReservation = timeLeft.HasValue && timeLeft.Value.TotalSeconds > 0,
                ReservationSecondsLeft = timeLeft.HasValue ? (int)timeLeft.Value.TotalSeconds : 0
            };
        }
    }
}
