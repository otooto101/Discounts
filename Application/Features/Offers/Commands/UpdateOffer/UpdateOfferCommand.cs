using MediatR;

namespace Application.Features.Offers.Commands.UpdateOffer
{
    public record UpdateOfferCommand : IRequest
    {
        public int OfferId { get; init; }
        public int MerchantId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int CategoryId { get; init; }
        public int Stock { get; init; }
        public DateTime EndDate { get; init; }

        // Used by MVC: The already uploaded and processed file path
        public string? ImageFileName { get; init; }

        // Used by API: The raw Base64 string that the Handler will process securely
        public string? NewImageBase64 { get; init; }
    }
}