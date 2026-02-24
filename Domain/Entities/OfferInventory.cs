using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class OfferInventory
    {
        public int OfferId { get; private set; }
        public int InitialCouponsCount { get; private set; }
        public int AvailableCouponsCount { get; private set; }

        public virtual Offer Offer { get; private set; }

        // EF Core requirement
        private OfferInventory() { }

        public OfferInventory(int initialCount)
        {
            if (initialCount <= 0)
                throw new DomainValidationException(DomainErrors.Inventory.StockPositive);

            InitialCouponsCount = initialCount;
            AvailableCouponsCount = initialCount;
        }

        public void Reserve()
        {
            if (AvailableCouponsCount <= 0)
            {
                var title = Offer?.Title ?? "Unknown Offer";
                throw new InsufficientStockException(title);
            }

            AvailableCouponsCount--;
        }

        public void Release()
        {
            if (AvailableCouponsCount >= InitialCouponsCount) return;

            AvailableCouponsCount++;
        }

        public void UpdateStock(int newTotalStock)
        {
            if (newTotalStock <= 0)
                throw new DomainValidationException(DomainErrors.Inventory.StockPositive);

            int soldCount = InitialCouponsCount - AvailableCouponsCount;

            if (newTotalStock < soldCount)
            {
                throw new DomainValidationException(
                    string.Format(DomainErrors.Inventory.ReduceStockErrorTemplate, newTotalStock, soldCount));
            }

            InitialCouponsCount = newTotalStock;
            AvailableCouponsCount = newTotalStock - soldCount;
        }
    }
}