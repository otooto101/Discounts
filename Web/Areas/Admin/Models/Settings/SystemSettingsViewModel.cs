using System.ComponentModel.DataAnnotations;

namespace Web.Areas.Admin.Models
{
    public class SystemSettingsViewModel
    {
        [Required(ErrorMessage = "Booking duration is required.")]
        [Range(1, 1440, ErrorMessage = "Duration must be between 1 minute and 1440 minutes (24 hours).")]
        [Display(Name = "Booking Duration (Minutes)")]
        public int BookingDurationMinutes { get; set; }

        [Required(ErrorMessage = "Merchant edit period is required.")]
        [Range(0, 720, ErrorMessage = "Edit period must be between 0 and 720 hours.")]
        [Display(Name = "Merchant Edit Window (Hours)")]
        public int MerchantEditPeriodHours { get; set; }

        [Display(Name = "Reservation Cleanup Service")]
        public bool IsReservationCleanupActive { get; set; }

        [Display(Name = "Offer Expiration Service")]
        public bool IsOfferExpirationActive { get; set; }
    }
}
