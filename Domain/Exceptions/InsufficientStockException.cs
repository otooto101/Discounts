using Domain.Constants;

namespace Domain.Exceptions
{
    public class InsufficientStockException : DomainException
    {
        public InsufficientStockException(string offerTitle)
            : base(string.Format(DomainErrors.Inventory.SoldOutTemplate, offerTitle))
        {
        }
    }
}