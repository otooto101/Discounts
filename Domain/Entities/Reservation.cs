using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Reservation
    {
        public int Id { get; private set; }

        public DateTime ReservedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public int CustomerId { get; private set; }
        public int OfferId { get; private set; }

        public virtual Customer Customer { get; private set; }
        public virtual Offer Offer { get; private set; }

        private Reservation() { }

        public Reservation(int customerId, int offerId, int durationMinutes)
        {
            // Separated specific error messages
            if (customerId <= 0)
                throw new DomainValidationException(DomainErrors.Reservation.InvalidCustomerId);

            if (offerId <= 0)
                throw new DomainValidationException(DomainErrors.Reservation.InvalidOfferId);

            if (durationMinutes <= 0)
                throw new DomainValidationException(DomainErrors.Shared.DurationPositive);

            CustomerId = customerId;
            OfferId = offerId;
            ReservedAt = DateTime.UtcNow;

            ExpiresAt = ReservedAt.AddMinutes(durationMinutes);
        }

        public bool IsExpired() => DateTime.UtcNow > ExpiresAt;
    }
}