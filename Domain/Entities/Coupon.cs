using Domain.Constants;
using Domain.Enums;
using Domain.Exceptions;
using System;

namespace Domain.Entities
{
    public class Coupon
    {
        public int CouponId { get; private set; }

        public string Code { get; private set; }
        public CouponStatus Status { get; private set; }
        public DateTime PurchasedAt { get; private set; }
        public DateTime? RedeemedAt { get; private set; }
        // Relationships
        public int CustomerId { get; private set; }
        public int OfferId { get; private set; }

        // Navigation Properties
        public virtual Customer Customer { get; private set; }
        public virtual Offer Offer { get; private set; }

        private Coupon() { }

        public Coupon(int customerId, int offerId)
        {
            if (customerId <= 0)
                throw new DomainValidationException(DomainErrors.Coupon.InvalidCustomerId);

            if (offerId <= 0)
                throw new DomainValidationException(DomainErrors.Coupon.InvalidOfferId);

            CustomerId = customerId;
            OfferId = offerId;

            PurchasedAt = DateTime.UtcNow;
            Status = CouponStatus.Active;

            Code = GenerateReadableCode();
        }

        public void Redeem()
        {
            if (Status == CouponStatus.Redeemed)
            {
                throw new DomainValidationException(
                    string.Format(DomainErrors.Coupon.AlreadyRedeemedTemplate, Code, RedeemedAt));
            }

            if (Offer != null && Offer.EndDate < DateTime.UtcNow)
            {
                Status = CouponStatus.Expired;
                throw new DomainValidationException(DomainErrors.Coupon.OfferExpired);
            }

            if (Status == CouponStatus.Expired)
            {
                throw new DomainValidationException(DomainErrors.Coupon.CouponExpired);
            }

            Status = CouponStatus.Redeemed;
            RedeemedAt = DateTime.UtcNow;
        }

        private string GenerateReadableCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var part1 = new char[3];
            var part2 = new char[3];

            for (int i = 0; i < 3; i++)
            {
                part1[i] = chars[Random.Shared.Next(chars.Length)];
                part2[i] = chars[Random.Shared.Next(chars.Length)];
            }

            return $"{new string(part1)}-{new string(part2)}";
        }
    }
}