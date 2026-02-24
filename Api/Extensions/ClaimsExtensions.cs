using System.Security.Claims;

namespace Api.Extensions
{
    public static class ClaimsExtensions
    {
        public static int GetMerchantId(this ClaimsPrincipal user)
        {
            var claimValue = user.FindFirstValue("MerchantId");

            if (string.IsNullOrEmpty(claimValue))
                throw new UnauthorizedAccessException("Merchant ID claim not found in token.");

            return int.Parse(claimValue);
        }

        public static int GetCustomerId(this ClaimsPrincipal user)
        {
            var claimValue = user.FindFirstValue("CustomerId");

            if (string.IsNullOrEmpty(claimValue))
                throw new UnauthorizedAccessException("Customer ID claim not found in token.");

            return int.Parse(claimValue);
        }
    }
}