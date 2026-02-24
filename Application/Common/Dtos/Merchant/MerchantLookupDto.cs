namespace Application.Common.Dtos
{
    public record MerchantLookupDto(
        int MerchantId,
        string IdentityId,
        string CompanyName,
        string ContactEmail,
        string LoginEmail,
        bool IsActive
    );
}
