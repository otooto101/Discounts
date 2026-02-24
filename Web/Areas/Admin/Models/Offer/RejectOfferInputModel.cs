using System.ComponentModel.DataAnnotations;

namespace Web.Areas.Admin.Models
{
    public class RejectOfferInputModel
    {
        [Required(ErrorMessage = "A rejection reason is strictly required.")]
        [MinLength(10, ErrorMessage = "Please provide a more detailed explanation (min 10 characters).")]
        [MaxLength(500, ErrorMessage = "Keep the reason under 500 characters.")]
        public string Reason { get; set; } = string.Empty;
    }
}
