using System.ComponentModel.DataAnnotations;

namespace Web.Areas.Admin.Models
{
    public class CreateMerchantInputModel
    {
        [Required(ErrorMessage = "Login email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid login email.")]
        [Display(Name = "Login Email", Prompt = "merchant@example.com")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        // Ensures the password meets basic security standards: 6+ chars, 1 digit, 1 uppercase
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$",
            ErrorMessage = "Password must be at least 6 characters and contain one uppercase letter and one number.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company Name is required.")]
        [StringLength(100, ErrorMessage = "Company Name cannot exceed 100 characters.")]
        [Display(Name = "Company Name", Prompt = "e.g. Acme Corporation")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Public Contact Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid public contact email.")]
        [Display(Name = "Public Contact Email", Prompt = "info@acme.com")]
        // Optional: Ensure they didn't accidentally use the same email if your business logic forbids it
        public string ContactEmail { get; set; } = string.Empty;
    }
}