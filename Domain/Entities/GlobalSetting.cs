using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class GlobalSetting
    {
        public int Id { get; private set; }

        // --- Booking Settings ---
        public int BookingDurationMinutes { get; private set; }

        // --- Merchant Settings ---
        public int MerchantEditPeriodHours { get; private set; }

        // --- Worker Service Status ---
        public bool IsReservationCleanupActive { get; private set; }
        public bool IsOfferExpirationActive { get; private set; }

        private GlobalSetting() { }

        public GlobalSetting(int bookingDurationMinutes, int merchantEditPeriodHours)
        {
            ValidateAndSetBooking(bookingDurationMinutes);
            ValidateAndSetMerchantPeriod(merchantEditPeriodHours);

            // Defaults
            IsReservationCleanupActive = true;
            IsOfferExpirationActive = true;
        }

        public void UpdateAllSettings(int bookingMinutes, int merchantHours, bool cleanupActive, bool expirationActive)
        {
            UpdateBookingSettings(bookingMinutes);
            UpdateMerchantSettings(merchantHours);
            SetReservationCleanupStatus(cleanupActive);
            SetOfferExpirationStatus(expirationActive);
        }

        public void UpdateBookingSettings(int durationMinutes)
        {
            ValidateAndSetBooking(durationMinutes);
        }

        public void UpdateMerchantSettings(int editPeriodHours)
        {
            ValidateAndSetMerchantPeriod(editPeriodHours);
        }

        public void SetReservationCleanupStatus(bool isActive)
        {
            IsReservationCleanupActive = isActive;
        }

        public void SetOfferExpirationStatus(bool isActive)
        {
            IsOfferExpirationActive = isActive;
        }

        private void ValidateAndSetBooking(int minutes)
        {
            if (minutes <= 0)
                throw new DomainValidationException(DomainErrors.GlobalSetting.BookingDurationPositive);

            BookingDurationMinutes = minutes;
        }

        private void ValidateAndSetMerchantPeriod(int hours)
        {
            if (hours < 0)
                throw new DomainValidationException(DomainErrors.GlobalSetting.MerchantPeriodNotNegative);

            MerchantEditPeriodHours = hours;
        }
    }
}