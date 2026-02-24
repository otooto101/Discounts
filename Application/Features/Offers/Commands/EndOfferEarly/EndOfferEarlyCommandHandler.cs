using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Offers.Commands.EndOfferEarly
{
    public class EndOfferEarlyCommandHandler : IRequestHandler<EndOfferEarlyCommand>
    {
        private readonly IOfferRepository _offerRepository;

        public EndOfferEarlyCommandHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task Handle(EndOfferEarlyCommand request, CancellationToken cancellationToken)
        {
            var offer = await _offerRepository.GetByIdAsync(request.OfferId, cancellationToken);

            if (offer == null)
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));

            if (offer.MerchantId != request.MerchantId)
                throw new UnauthorizedAccessException(DomainErrors.Offer.DeleteOfferPermission);

            offer.EnsureCanEndEarly();

            await _offerRepository.EndEarlyAsync(request.OfferId, cancellationToken);
        }
    }
}
