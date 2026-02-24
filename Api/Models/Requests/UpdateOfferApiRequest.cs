using Application.Features.Offers.Commands.UpdateOffer;

namespace Api.Models.Requests
{
    public record UpdateOfferApiRequest(
            string Title,
            string Description,
            int CategoryId,
            int Stock,
            DateTime EndDate,
            string? NewImageBase64
        );
}