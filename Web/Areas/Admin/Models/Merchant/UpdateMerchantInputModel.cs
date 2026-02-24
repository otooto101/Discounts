using System.ComponentModel.DataAnnotations;

namespace Web.Areas.Admin.Models
{
    public class UpdateMerchantInputModel
    {
        [Required]
        public int MerchantId { get; set; }

        [Required(ErrorMessage = "Company Name is required.")]
        [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters.")]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Public Contact Email")]
        public string ContactEmail { get; set; } = string.Empty;

        [Display(Name = "New Password (Optional)")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "New password must be at least 6 characters.")]
        public string? NewPassword { get; set; }
    }
}
