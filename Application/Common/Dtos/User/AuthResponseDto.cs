namespace Application.Common.Dtos.User
{
    public record AuthResponseDto(string Token, string Role, int ExpiresInSeconds);
}
