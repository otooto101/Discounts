namespace Api.Models.Requests
{
    public record GetMerchantsRequest(
        string? SearchTerm,
        int PageNumber = 1)
    {
    }
}
