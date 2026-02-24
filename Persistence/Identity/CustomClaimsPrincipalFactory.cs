using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Enums;
using Domain.Specifications.Customers;
using Domain.Specifications.Merchants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace Persistence.Identity
{
    public class CustomClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMerchantRepository _merchantRepository;

        public CustomClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor,
            ICustomerRepository customerRepository,
            IMerchantRepository merchantRepository)
            : base(userManager, roleManager, optionsAccessor)
        {
            _customerRepository = customerRepository;
            _merchantRepository = merchantRepository;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            var roles = await UserManager.GetRolesAsync(user);

            if (roles.Contains(nameof(UserRole.Customer)))
            {
                var spec = new CustomerByIdentityIdSpec(user.Id);
                var customer = await _customerRepository.FirstOrDefaultAsync(spec, CancellationToken.None);

                if (customer != null)
                {
                    identity.AddClaim(new Claim(CustomClaimTypes.CustomerId, customer.CustomerId.ToString()));
                    identity.AddClaim(new Claim(CustomClaimTypes.FullName, $"{customer.FirstName} {customer.LastName}"));
                }
            }
            else if (roles.Contains(nameof(UserRole.Merchant)))
            {
                var spec = new MerchantByIdentityIdSpec(user.Id);
                var merchant = await _merchantRepository.FirstOrDefaultAsync(spec, CancellationToken.None);

                if (merchant != null)
                {
                    identity.AddClaim(new Claim(CustomClaimTypes.MerchantId, merchant.MerchantId.ToString()));
                    identity.AddClaim(new Claim(CustomClaimTypes.FullName, merchant.CompanyName));
                }
            }

            return identity;
        }
    }
}