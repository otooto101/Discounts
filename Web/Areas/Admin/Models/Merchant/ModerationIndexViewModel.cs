using Application.Common.Models;
using Application.Features.Admin.Queries.GetOffers;

namespace Web.Areas.Admin.Models
{
    public class ModerationIndexViewModel
    {
        public PaginatedList<AdminOfferListItemViewModel> Offers { get; set; } = null!;
        public GetAdminOffersQuery Filters { get; set; } = null!;
    }
}
