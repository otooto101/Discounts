using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Offers.Queries.GetPaginatedOffers;

namespace Web.Models.Offers
{
    public class BrowseOffersViewModel
    {
        public PaginatedList<OfferDto> Offers { get; init; } = null!;

        public GetOffersQuery Query { get; init; } = null!;

        public IEnumerable<CategoryDto> Categories { get; init; } = new List<CategoryDto>();
    }
}
