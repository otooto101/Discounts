using Application.Common.Dtos;
using MediatR;

namespace Application.Features.Merchants.Queries.GetMerchantOfferDetails
{
    public record GetMerchantOfferDetailsQuery(int OfferId, int MerchantId) : IRequest<MerchantOfferDetailsDto>;
}
