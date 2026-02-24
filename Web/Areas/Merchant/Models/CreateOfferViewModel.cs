using System.ComponentModel.DataAnnotations;

namespace Web.Areas.Merchant.Models
{
    public class CreateOfferViewModel
    {
        [Required(ErrorMessage = "Please provide a title for your discount.")]
        [StringLength(100, ErrorMessage = "The title is a bit too long (max 100 chars).")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Don't forget to describe what customers are getting!")]
        [StringLength(1000, ErrorMessage = "Description must be under 1000 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Stock is required.")]
        [Range(1, 10000, ErrorMessage = "Stock must be between 1 and 10,000.")]
        public int? Stock { get; set; }

        [Required(ErrorMessage = "Original price is required.")]
        [Range(0.01, 999999, ErrorMessage = "Original price must be greater than 0.")]
        public decimal? OriginalPrice { get; set; }

        [Required(ErrorMessage = "Discounted price is required.")]
        [Range(0.01, 999999, ErrorMessage = "Discounted price must be greater than 0.")]
        public decimal? DiscountedPrice { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime? StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "End date is required.")]
        public DateTime? EndDate { get; set; } = DateTime.Today.AddDays(7);

        [Required(ErrorMessage = "An offer image is absolutely required.")]
        public IFormFile Image { get; set; }

    }
}
