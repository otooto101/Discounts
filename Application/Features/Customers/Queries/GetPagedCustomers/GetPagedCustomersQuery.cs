using Application.Common.Dtos;
using Application.Common.Models;
using MediatR;

namespace Application.Features.Customers.Queries.GetPagedCustomers
{
    public record GetPagedCustomersQuery(CustomerSearchParameters Parameters)
            : IRequest<PaginatedList<CustomerLookupDto>>;
}
