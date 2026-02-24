using Application.Features.Coupons.Queries.GetMyCoupons;
using Domain.Enums;

namespace Api.Models.Requests
{
    public record GetMyCouponsApiRequest(
            CouponStatus Tab = CouponStatus.Active,
            int PageNumber = 1,
            int PageSize = 10)
    {
        public GetMyCouponsQuery ToQuery(int customerId)
        {
            return new GetMyCouponsQuery(
                customerId,
                Tab,
                PageNumber,
                PageSize
            );
        }
    }
}
