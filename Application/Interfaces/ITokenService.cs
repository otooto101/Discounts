using System.Security.Claims;

namespace Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateJwtToken(ClaimsPrincipal userPrincipal);
    }
}
