using Application.Common.Dtos;
using Application.Common.Models;

namespace Web.Areas.Admin.Models
{
    public class MerchantsIndexViewModel
    {
        public PaginatedList<MerchantLookupDto> Merchants { get; set; } = null!;
        public string? SearchTerm { get; set; }
        public CreateMerchantInputModel Input { get; set; } = new();
        public UpdateMerchantInputModel UpdateInput { get; set; } = new();
    }
}
