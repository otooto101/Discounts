using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Merchants.Queries.GetMerchantOffers;

namespace Web.Areas.Merchant.Models
{
    public class MerchantOffersViewModel
    {
        public PaginatedList<MerchantOfferDto> Offers { get; set; }
        public GetMerchantOffersQuery Filters { get; set; }
    }
}
