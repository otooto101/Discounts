using Application.Common.Dtos;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Offers.Queries.GetOfferDetails
{
    public class GetOfferDetailsQueryHandler : IRequestHandler<GetOfferDetailsQuery, OfferDetailsDto>
    {
        private readonly IOfferRepository _repository;

        public GetOfferDetailsQueryHandler(IOfferRepository repository)
        {
            _repository = repository;
        }

        public async Task<OfferDetailsDto> Handle(GetOfferDetailsQuery request, CancellationToken ct)
        {
            var spec = new OfferWithDetailsSpecification(request.Id);

            var offer = await _repository.FirstOrDefaultAsync(spec, ct);

            if (offer == null)
            {
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));
            }

            return offer.Adapt<OfferDetailsDto>();
        }
    }
}
