using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using MediatR;

namespace Application.Features.Offers.Commands.DeleteOffer
{
    public class DeleteOfferCommandHandler : IRequestHandler<DeleteOfferCommand>
    {
        private readonly IOfferRepository _offerRepository;

        public DeleteOfferCommandHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task Handle(DeleteOfferCommand request, CancellationToken cancellationToken)
        {
            var spec = new OfferWithInventorySpec(request.OfferId);
            var offer = await _offerRepository.FirstOrDefaultAsync(spec, cancellationToken);

            if (offer == null)
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));

            if (offer.MerchantId != request.MerchantId)
                throw new UnauthorizedAccessException(DomainErrors.Offer.DeleteOfferPermission);

            offer.EnsureCanDelete();

            await _offerRepository.SoftDeleteAsync(request.OfferId, cancellationToken);
        }
    }
}
