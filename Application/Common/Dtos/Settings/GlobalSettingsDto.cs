
namespace Application.Common.Dtos
{
    public record GlobalSettingsDto(
            int BookingDurationMinutes,
            int MerchantEditPeriodHours,
            bool IsReservationCleanupActive,
            bool IsOfferExpirationActive);
}
