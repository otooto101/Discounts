
namespace Application.Common.Dtos
{
    public class GlobalSettingsCacheDto
    {
        public int Id { get; set; }
        public int BookingDurationMinutes { get; set; }
        public int MerchantEditPeriodHours { get; set; }
        public bool IsReservationCleanupActive { get; set; }
        public bool IsOfferExpirationActive { get; set; }
    }
}
