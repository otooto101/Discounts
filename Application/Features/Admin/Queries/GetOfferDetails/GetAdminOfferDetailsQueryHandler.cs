using Application.Common.Dtos;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Admin.Queries.GetOfferDetails
{
    public class GetAdminOfferDetailsQueryHandler : IRequestHandler<GetAdminOfferDetailsQuery, AdminOfferDetailsDto>
    {
        private readonly IOfferRepository _offerRepository;

        public GetAdminOfferDetailsQueryHandler(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public async Task<AdminOfferDetailsDto> Handle(GetAdminOfferDetailsQuery request, CancellationToken ct)
        {
            var spec = new OfferWithDetailsSpecification(request.OfferId);

            var offer = await _offerRepository.FirstOrDefaultAsync(spec, ct);

            if (offer == null)
            {
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));
            }

            return offer.Adapt<AdminOfferDetailsDto>();
        }
    }
}
