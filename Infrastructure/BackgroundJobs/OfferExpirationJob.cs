using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Enums;
using Domain.Specifications.Settings;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs
{
    [DisallowConcurrentExecution]
    public class OfferExpirationJob : IJob
    {
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IOfferRepository _offerRepo;
        private readonly IGlobalSettingsRepository _settingsRepo;
        private readonly IGlobalSettingsCache _settingsCache;
        private readonly ILogger<OfferExpirationJob> _logger;

        public OfferExpirationJob(
            IDiscountsUnitOfWork unitOfWork,
            IOfferRepository offerRepo,
            IGlobalSettingsRepository settingsRepo,
            IGlobalSettingsCache settingsCache,
            ILogger<OfferExpirationJob> logger)
        {
            _unitOfWork = unitOfWork;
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
                _logger.LogWarning("Settings cache miss in Expiration Job. Falling back to DB.");
                var spec = new GetGlobalSettingsSpec();
                settings = await _settingsRepo.FirstOrDefaultAsync(spec, context.CancellationToken);

                if (settings != null)
                {
                    await _settingsCache.SetSettingsAsync(settings);
                }
            }

            if (settings != null && !settings.IsOfferExpirationActive)
            {
                _logger.LogInformation("Offer Expiration Job skipped: Disabled via Admin Settings.");
                return;
            }

            _logger.LogInformation("Starting Offer Expiration Job at {Time}", DateTime.UtcNow);

            try
            {
                var expiredOffers = await _offerRepo.ListAsync(
                    o => o.Status == OfferStatus.Active && o.EndDate < DateTime.UtcNow,
                    context.CancellationToken);

                if (!expiredOffers.Any())
                {
                    _logger.LogInformation("No offers found that require expiration.");
                    return;
                }

                foreach (var offer in expiredOffers)
                {
                    offer.Expire();
                    _offerRepo.Update(offer);
                }

                await _unitOfWork.SaveChangesAsync(context.CancellationToken);
                _logger.LogInformation("Successfully expired {Count} offers.", expiredOffers.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while expiring offers.");
                throw;
            }
        }
    }
}
