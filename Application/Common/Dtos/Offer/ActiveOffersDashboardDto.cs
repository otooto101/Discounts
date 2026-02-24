namespace Application.Common.Dtos
{
    public record ActiveOffersDashboardDto(
        List<CategoryDto> Categories,
        List<CustomerOfferCardDto> Offers
    );
}
