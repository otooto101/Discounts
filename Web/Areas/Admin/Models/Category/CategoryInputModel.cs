using System.ComponentModel.DataAnnotations;

namespace Web.Areas.Admin.Models
{
    public class CategoryInputModel
    {
        public int? CategoryId { get; set; } // Null for Create, has value for Update

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}
