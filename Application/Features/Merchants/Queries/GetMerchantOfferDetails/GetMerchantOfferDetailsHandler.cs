using Application.Common.Dtos;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Merchants.Queries.GetMerchantOfferDetails
{
    public class GetMerchantOfferDetailsHandler : IRequestHandler<GetMerchantOfferDetailsQuery, MerchantOfferDetailsDto>
    {
        private readonly IOfferRepository _offerRepository;

        public GetMerchantOfferDetailsHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task<MerchantOfferDetailsDto> Handle(GetMerchantOfferDetailsQuery request, CancellationToken ct)
        {
            var spec = new OfferDetailsForMerchantSpec(request.OfferId, request.MerchantId);

            var offer = await _offerRepository.FirstOrDefaultAsync(spec, ct);

            if (offer == null) throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));

            return offer.Adapt<MerchantOfferDetailsDto>();
        }
    }
}
