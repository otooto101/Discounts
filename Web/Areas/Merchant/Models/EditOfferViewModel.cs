using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.Merchant.Models
{
    public class EditOfferViewModel
    {
        // Use string to hold the Hashed ID from the DTO/URL
        public string OfferId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int Stock { get; set; }
        public DateTime EndDate { get; set; }

        // Read-only info (for display in the UI only)
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public DateTime StartDate { get; set; }

        // Image Handling
        public IFormFile? NewImage { get; set; }
        public string? ExistingImageFile { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();
    }
}
