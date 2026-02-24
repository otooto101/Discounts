using Application.Common.Dtos;
using Application.Common.Models;

namespace Web.Areas.Admin.Models
{
    public class CustomersIndexViewModel
    {
        public PaginatedList<CustomerLookupDto> Customers { get; set; } = default!;
        public string? SearchTerm { get; set; }
        public CreateCustomerViewModel Input { get; set; } = new();
        public UpdateCustomerInputModel UpdateInput { get; set; } = new();
    }
}
