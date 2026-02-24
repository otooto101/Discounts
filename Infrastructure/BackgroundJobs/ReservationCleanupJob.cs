using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Specifications.Offers;
using Domain.Specifications.Settings;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs
{
    [DisallowConcurrentExecution]
    public class ReservationCleanupJob : IJob
    {
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IReservationRepository _reservationRepo;
        private readonly IOfferRepository _offerRepo;
        private readonly IGlobalSettingsRepository _settingsRepo;
        private readonly IGlobalSettingsCache _settingsCache;
        private readonly ILogger<ReservationCleanupJob> _logger;

        public ReservationCleanupJob(
            IDiscountsUnitOfWork unitOfWork,
            IReservationRepository reservationRepo,
            IOfferRepository offerRepo,
            IGlobalSettingsRepository settingsRepo,
            IGlobalSettingsCache settingsCache,
            ILogger<ReservationCleanupJob> logger)
        {
            _unitOfWork = unitOfWork;
            _reservationRepo = reservationRepo;
            _offerRepo = offerRepo;
            _settingsRepo = settingsRepo;
            _settingsCache = settingsCache;
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var settings = await _settingsCache.GetSettingsAsync();

            if (settings == null)
            {
                _logger.LogWarning("Settings cache miss in Cleanup Job. Falling back to Database.");
                var spec = new GetGlobalSettingsSpec();
                settings = await _settingsRepo.FirstOrDefaultAsync(spec, context.CancellationToken);

                if (settings != null)
                {
                    await _settingsCache.SetSettingsAsync(settings);
                }
            }


            if (settings != null && !settings.IsReservationCleanupActive)
            {
                _logger.LogInformation("Reservation Cleanup Job skipped: Disabled via Admin Settings.");
                return;
            }

            _logger.LogInformation("Starting Reservation Cleanup Job at {Time}", DateTime.UtcNow);

            try
            {
                var expiredReservations = await _reservationRepo.ListAsync(
                    r => r.ExpiresAt < DateTime.UtcNow,
                    context.CancellationToken);

                if (!expiredReservations.Any())
                {
                    _logger.LogInformation("Reservation Cleanup Job completed: No expired reservations found.");
                    return;
                }

                var offerIds = expiredReservations.Select(r => r.OfferId).Distinct().ToList();
                var spec = new OffersWithInventoriesByIdsSpec(offerIds);
                var offers = await _offerRepo.ListAsync(spec, context.CancellationToken);
                var offersDict = offers.ToDictionary(o => o.OfferId);

                int restoredCount = 0;
                foreach (var reservation in expiredReservations)
                {
                    if (offersDict.TryGetValue(reservation.OfferId, out var offer))
                    {
                        offer.ReleaseCoupon();
                    }
                    _reservationRepo.Delete(reservation);
                    restoredCount++;
                }

                await _unitOfWork.SaveChangesAsync(context.CancellationToken);
                _logger.LogInformation("Successfully released {Count} expired reservations.", restoredCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while cleaning up reservations.");
                throw;
            }
        }
    }
}