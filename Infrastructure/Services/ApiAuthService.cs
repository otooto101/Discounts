using Application.Common.Dtos.User;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Persistence.Identity;

namespace Infrastructure.Services
{
    public class ApiAuthService : IApiAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserClaimsPrincipalFactory<ApplicationUser> _claimsFactory;
        private readonly ITokenService _tokenService;

        public ApiAuthService(
            UserManager<ApplicationUser> userManager,
            IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _claimsFactory = claimsFactory;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> LoginAsync(string email, string password)
        {
            // 1. Find User
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !user.IsActive)
            {
                throw new BusinessRuleException("Invalid credentials or account suspended.");
            }

            // 2. Verify Password (Without creating a Cookie)
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
            if (!isPasswordValid)
            {
                throw new BusinessRuleException("Invalid credentials or account suspended.");
            }

            // 3. Generate Claims using your existing MVC Factory
            var principal = await _claimsFactory.CreateAsync(user);

            // 4. Generate JWT
            var token = _tokenService.GenerateJwtToken(principal);

            // 5. Get primary role
            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.FirstOrDefault() ?? "Customer";

            // (Assuming token is valid for 7 days, 604800 seconds)
            return new AuthResponseDto(token, primaryRole, 604800);
        }
    }
}
