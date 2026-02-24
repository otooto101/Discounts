using Application.Common.Dtos;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Offers.Queries.GetPaginatedOffers
{
    public record GetOffersQuery : IRequest<PaginatedList<OfferDto>>
    {
        public string? SearchTerm { get; init; }
        public int? CategoryId { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public OfferSortOption SortBy { get; init; } = OfferSortOption.Newest;
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 12;
        public int? MerchantId { get; init; }
    }
}