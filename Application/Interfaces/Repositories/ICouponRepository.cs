using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface ICouponRepository : IRepository<Coupon>
    {
        Task<bool> RedeemCouponAtomicallyAsync(int couponId, CancellationToken ct = default);
        Task<Dictionary<CouponStatus, int>> GetCouponCountsByStatusAsync(int customerId, CancellationToken ct = default);
        Task<int> ExpireCouponsAtomicallyAsync(CancellationToken ct = default);
    }
}
