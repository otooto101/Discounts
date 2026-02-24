using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Specifications.Merchants;
using MediatR;

namespace Application.Features.Merchants.Queries.GetPagedMerchants
{
    public class GetPagedMerchantsQueryHandler
            : IRequestHandler<GetPagedMerchantsQuery, PaginatedList<MerchantLookupDto>>
    {
        private readonly IMerchantRepository _merchantRepo;
        private readonly IUserRepository _userRepo;

        public GetPagedMerchantsQueryHandler(
            IMerchantRepository merchantRepo,
            IUserRepository userRepo)
        {
            _merchantRepo = merchantRepo;
            _userRepo = userRepo;
        }

        public async Task<PaginatedList<MerchantLookupDto>> Handle(
            GetPagedMerchantsQuery request,
            CancellationToken ct)
        {
            var spec = new MerchantsWithFiltersSpec(request.SearchTerm);
      
            var pagedMerchants = await _merchantRepo.GetPaginatedAsync(
                request.PageNumber,
                request.PageSize,
                spec,
                ct);

            var identityIds = pagedMerchants.Items
                .Select(m => m.IdentityId)
                .Distinct()
                .ToList();

            var users = await _userRepo.GetUsersBriefAsync(identityIds, ct);

            // Create a lookup dictionary to avoid nested loops (O(n) vs O(n^2))
            var usersMap = users.ToDictionary(x => x.IdentityId);

            // Project Domain + Identity data into the final DTO
            var dtos = pagedMerchants.Items.Select(m =>
            {
                var user = usersMap.GetValueOrDefault(m.IdentityId);

                return new MerchantLookupDto(
                    m.MerchantId,
                    m.IdentityId,
                    m.CompanyName,
                    m.ContactEmail,
                    user?.Email ?? "N/A",
                    user?.IsActive ?? false
                );
            }).ToList();

            return new PaginatedList<MerchantLookupDto>(
                dtos,
                pagedMerchants.TotalCount,
                pagedMerchants.PageNumber,
                request.PageSize);
        }
    }
}
