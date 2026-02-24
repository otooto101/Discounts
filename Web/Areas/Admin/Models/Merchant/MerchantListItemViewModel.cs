namespace Web.Areas.Admin.Models
{
    public class MerchantListItemViewModel
    {
        public int MerchantId { get; set; }
        public string IdentityId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string LoginEmail { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
