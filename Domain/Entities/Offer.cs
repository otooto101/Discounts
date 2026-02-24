using Domain.Constants;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Offer
    {
        public int OfferId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string? ImageFile { get; private set; }
        public decimal OriginalPrice { get; private set; }
        public decimal DiscountedPrice { get; private set; }

        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public OfferStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }

        public int MerchantId { get; private set; }
        public int CategoryId { get; private set; }

        public virtual Merchant Merchant { get; private set; }
        public virtual Category Category { get; private set; }
        public virtual OfferInventory Inventory { get; private set; }

        [Timestamp]
        public byte[] RowVersion { get; private set; }

        private Offer() { }

        public Offer(string title, string description, decimal originalPrice, decimal discountedPrice,
                     int stock, DateTime start, DateTime end, int merchantId, int categoryId, string? imageFile = null)
        {
            ValidateOfferDetails(title, originalPrice, discountedPrice, start, end);

            Title = title;
            Description = description;
            ImageFile = imageFile;
            OriginalPrice = originalPrice;
            DiscountedPrice = discountedPrice;
            StartDate = start;
            EndDate = end;
            MerchantId = merchantId;
            CategoryId = categoryId;

            Status = OfferStatus.Pending;
            CreatedAt = DateTime.UtcNow;

            Inventory = new OfferInventory(stock);
        }

        public void UpdateDetails(OfferUpdateModel details, int allowedEditHours)
        {
            var timeSinceCreation = DateTime.UtcNow - CreatedAt;
            if (timeSinceCreation.TotalHours > allowedEditHours)
            {
                throw new DomainValidationException(DomainErrors.Offer.EditWindowExpired);
            }

            ValidateOfferDetails(details.Title, details.OriginalPrice, details.DiscountedPrice, details.StartDate, details.EndDate);

            Title = details.Title;
            Description = details.Description;
            EndDate = details.EndDate;
            CategoryId = details.CategoryId;

            if (!string.IsNullOrWhiteSpace(details.ImageFileName))
            {
                ImageFile = details.ImageFileName;
            }

            Inventory?.UpdateStock(details.Stock);
        }

        public void Approve()
        {
            if (Status != OfferStatus.Pending)
                throw new InvalidOfferStatusException(Status.ToString(), "Approve");

            Status = OfferStatus.Active;
            RejectionReason = null;
        }

        public void Reject(string reason)
        {
            if (Status != OfferStatus.Pending)
                throw new InvalidOfferStatusException(Status.ToString(), "Reject");

            if (string.IsNullOrWhiteSpace(reason))
                throw new DomainValidationException(DomainErrors.Offer.RejectionReasonRequired);

            Status = OfferStatus.Rejected;
            RejectionReason = reason;
        }

        public void ReserveCoupon()
        {
            EnsureCanReserve();
            Inventory.Reserve();
        }

        public void ReleaseCoupon()
        {
            Inventory?.Release();
        }

        public void Expire()
        {
            if (Status != OfferStatus.Active)
            {
                throw new InvalidOfferStatusException(Status.ToString(), "Expire");
            }

            if (DateTime.UtcNow < EndDate)
            {
                throw new DomainValidationException(DomainErrors.Offer.CannotExpireYet);
            }

            Status = OfferStatus.Expired;
        }

        public void EnsureCanDelete()
        {
            int soldCount = Inventory != null ? (Inventory.InitialCouponsCount - Inventory.AvailableCouponsCount) : 0;

            if (soldCount > 0)
            {
                throw new DomainValidationException(DomainErrors.Offer.DeleteSoldOffer);
            }
        }

        public void EnsureCanEndEarly()
        {
            if (Status != OfferStatus.Active && Status != OfferStatus.Pending)
            {
                throw new DomainValidationException(DomainErrors.Offer.EndEarlyInvalidStatus);
            }
        }

        public void EnsureCanReserve()
        {
            if (Status != OfferStatus.Active)
                throw new InvalidOfferStatusException(Status.ToString(), "Reserve");

            if (DateTime.UtcNow > EndDate)
                throw new OfferExpiredException(OfferId, EndDate);

            if (Inventory == null || Inventory.AvailableCouponsCount <= 0)
                throw new InsufficientStockException(Title);
        }

        private void ValidateOfferDetails(string title, decimal original, decimal discounted, DateTime start, DateTime end)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainValidationException(DomainErrors.Offer.TitleRequired);

            if (original <= 0)
                throw new DomainValidationException(DomainErrors.Offer.PricePositive);

            if (discounted >= original)
                throw new DomainValidationException(DomainErrors.Offer.DiscountTooHigh);

            if (start >= end)
                throw new DomainValidationException(DomainErrors.Offer.InvalidDateRange);
        }
    }
}