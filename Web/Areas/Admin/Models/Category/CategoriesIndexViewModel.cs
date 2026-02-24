namespace Web.Areas.Admin.Models
{
    public class CategoriesIndexViewModel
    {
        public List<CategoryViewModel> Categories { get; set; } = new();
        public CategoryInputModel Input { get; set; } = new();
    }
}
