using Domain.Constants;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Web.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetCustomerId(this ClaimsPrincipal user)
            => GetRequiredIntClaim(user, CustomClaimTypes.CustomerId);

        public static int GetMerchantId(this ClaimsPrincipal user)
            => GetRequiredIntClaim(user, CustomClaimTypes.MerchantId);

        public static string GetFullName(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst(CustomClaimTypes.FullName);

            return claim != null && !string.IsNullOrWhiteSpace(claim.Value)
                ? claim.Value
                : user.Identity?.Name ?? "User";
        }

        private static int GetRequiredIntClaim(ClaimsPrincipal user, string claimType)
        {
            var claim = user.FindFirst(claimType);

            if (claim == null || string.IsNullOrWhiteSpace(claim.Value))
                throw new UnauthorizedAccessException($"CRITICAL: {claimType} claim is missing.");

            if (!int.TryParse(claim.Value, out int id))
                throw new InvalidOperationException($"CRITICAL: {claimType} claim is not a valid integer.");

            return id;
        }

        public static string? GetRedirectUrlByRole(this ClaimsPrincipal user, IUrlHelper urlHelper)
        {
            if (user.Identity == null || !user.Identity.IsAuthenticated)
                return null;

            var roleClaim = user.FindFirstValue(ClaimTypes.Role);

            if (Enum.TryParse<UserRole>(roleClaim, out var role))
            {
                if (role == UserRole.Admin || role == UserRole.Merchant)
                {
                    return role.GetRedirectUrl(urlHelper);
                }
            }

            return null;
        }
    }
}