using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class CouponRepository : BaseRepository<Coupon, DiscountsDbContext>, ICouponRepository
    {
        public CouponRepository(DiscountsDbContext context) : base(context)
        {
        }

        public async Task<bool> RedeemCouponAtomicallyAsync(int couponId, CancellationToken ct = default)
        {
            int rowsAffected = await _context.Set<Coupon>()
                .Where(c => c.CouponId == couponId && c.Status == CouponStatus.Active)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.Status, CouponStatus.Redeemed)
                    .SetProperty(c => c.RedeemedAt, DateTime.UtcNow), ct);

            return rowsAffected == 1;
        }

        public async Task<Dictionary<CouponStatus, int>> GetCouponCountsByStatusAsync(int customerId, CancellationToken ct = default)
        {
            return await _context.Set<Coupon>()
                .Where(c => c.CustomerId == customerId)
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
        }

        public async Task<int> ExpireCouponsAtomicallyAsync(CancellationToken ct = default)
        {
            var currentTime = DateTime.UtcNow;

            int rowsAffected = await _context.Set<Coupon>()
                .Where(c => c.Status == CouponStatus.Active && c.Offer.EndDate < currentTime)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.Status, CouponStatus.Expired), ct);

            return rowsAffected;
        }
    }
}
