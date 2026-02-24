using Application.Common.Models;
using Domain.Enums;

namespace Application.Common.Dtos
{
    public class MyCouponsDto
    {
        public int ActiveCount { get; set; }
        public int UsedCount { get; set; }
        public int ExpiredCount { get; set; }
        public CouponStatus CurrentTab { get; set; } = CouponStatus.Active;

        public PaginatedList<CouponListItemDto> Coupons { get; set; } = null!;
    }
}
