namespace Application.Common.Dtos
{
    public record CustomerLookupDto(
            int CustomerId,
            string IdentityId,
            string FirstName,
            string LastName,
            string Email,
            bool IsActive
        );
}
