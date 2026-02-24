using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Web.Models.Coupons
{
    public class MyCouponsFilterViewModel
    {
        [FromQuery(Name = "tab")]
        public CouponStatus Tab { get; set; } = CouponStatus.Active;

        [FromQuery(Name = "pageNumber")]
        public int PageNumber { get; set; } = 1;
    }
}
