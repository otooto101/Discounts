using Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs
{
    [DisallowConcurrentExecution]
    public class CouponExpirationJob : IJob
    {
        private readonly ICouponRepository _couponRepo;
        private readonly ILogger<CouponExpirationJob> _logger;

        public CouponExpirationJob(
            ICouponRepository couponRepo,
            ILogger<CouponExpirationJob> logger)
        {
            _couponRepo = couponRepo;
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Starting Coupon Expiration sweep at {Time}", DateTime.UtcNow);

            try
            {
                var expiredCount = await _couponRepo.ExpireCouponsAtomicallyAsync(context.CancellationToken);

                if (expiredCount == 0)
                {
                    _logger.LogInformation("No coupons needed expiration. Sweep complete.");
                    return;
                }

                _logger.LogInformation("Sweep complete: Successfully expired {Count} coupons.", expiredCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FATAL: An error occurred during the Coupon Expiration sweep.");
                throw;
            }
        }
    }
}