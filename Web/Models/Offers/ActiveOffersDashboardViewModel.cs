using Application.Common.Dtos;
using Application.Features.Offers.Queries.GetActiveOffersDashboard;

namespace Web.Models.Offers
{
    public class ActiveOffersDashboardViewModel
    {
        public List<CategoryDto> Categories { get; set; } = new();
        public List<CustomerOfferCardDto> Offers { get; set; } = new();
    }
}
