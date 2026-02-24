using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class PaymentViewModel
    {
        [Required(ErrorMessage = "Name on card is required.")]
        [MaxLength(50, ErrorMessage = "Name is too long.")]
        public string CardName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Card number is required.")]
        [RegularExpression(@"^(\d{4}[ \-]?){3}\d{4}$", ErrorMessage = "Card number must be exactly 16 digits.")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry date is required.")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$", ErrorMessage = "Expiry must be in MM/YY format.")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "CVC is required.")]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "CVC must be exactly 3 digits.")]
        public string Cvc { get; set; } = string.Empty;
    }
}