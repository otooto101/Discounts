using MediatR;

namespace Application.Features.Offers.Commands.CreateOffer
{
    public class CreateOfferCommand : IRequest<string>
    {
        private object newImageBase64;

        public CreateOfferCommand(string Title, string Description, int CategoryId, int Stock, decimal OriginalPrice, decimal DiscountedPrice, DateTime StartDate, DateTime EndDate, int MerchantId, string ImageFileName, object NewImageBase64)
        {
            this.Title = Title;
            this.Description = Description;
            this.CategoryId = CategoryId;
            this.Stock = Stock;
            this.OriginalPrice = OriginalPrice;
            this.DiscountedPrice = DiscountedPrice;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.MerchantId = MerchantId;
            this.ImageFileName = ImageFileName;
            newImageBase64 = NewImageBase64;
        }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int Stock { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MerchantId { get; set; }
        public int CategoryId { get; set; }
        public string? ImageFileName { get; set; }
        public string? NewImageBase64 { get; set; }
    }
}
