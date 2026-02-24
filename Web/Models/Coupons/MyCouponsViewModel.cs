using Application.Common.Dtos;
using Application.Common.Models;

namespace Web.Models.Coupons
{
    public class MyCouponsViewModel
    {
        public int ActiveCount { get; set; }
        public int UsedCount { get; set; }
        public int ExpiredCount { get; set; }
        public string CurrentTab { get; set; } = "active";

        public PaginatedList<CouponListItemDto> Coupons { get; set; } = null!;
    }
}