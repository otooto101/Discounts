using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Specifications.Customers;
using MediatR;

namespace Application.Features.Customers.Queries.GetPagedCustomers
{
    public class GetPagedCustomersQueryHandler(
        ICustomerRepository customerRepo,
        IUserRepository userRepo) : IRequestHandler<GetPagedCustomersQuery, PaginatedList<CustomerLookupDto>>
    {
        public async Task<PaginatedList<CustomerLookupDto>> Handle(GetPagedCustomersQuery request, CancellationToken ct)
        {
            var p = request.Parameters;

            var spec = new CustomersWithFiltersSpec(p.SearchTerm);

            var pagedCustomers = await customerRepo.GetPaginatedAsync(p.PageNumber, p.PageSize, spec, ct);

            var identityIds = pagedCustomers.Items.Select(c => c.IdentityId).ToList();
            var users = await userRepo.GetUsersBriefAsync(identityIds, ct);
            var usersMap = users.ToDictionary(x => x.IdentityId);

            var dtos = pagedCustomers.Items.Select(c =>
            {
                var user = usersMap.GetValueOrDefault(c.IdentityId);

                return new CustomerLookupDto(
                    c.CustomerId,
                    c.IdentityId,
                    c.FirstName,
                    c.LastName,
                    user?.Email ?? "No Email Found",
                    user?.IsActive ?? false
                );
            }).ToList();

            return new PaginatedList<CustomerLookupDto>(
                dtos,
                pagedCustomers.TotalCount,
                pagedCustomers.PageNumber,
                p.PageSize);
        }
    }
}