using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Specifications.Settings;
using MediatR;

namespace Application.Features.Settings.Commands.UpdateSettings
{
    public class UpdateGlobalSettingsCommandHandler : IRequestHandler<UpdateGlobalSettingsCommand>
    {
        private readonly IGlobalSettingsRepository _repository;
        private readonly IGlobalSettingsCache _cache;
        private readonly IDiscountsUnitOfWork _uow;

        public UpdateGlobalSettingsCommandHandler(
            IGlobalSettingsRepository repository,
            IGlobalSettingsCache cache,
            IDiscountsUnitOfWork uow)
        {
            _repository = repository;
            _cache = cache;
            _uow = uow;
        }

        public async Task Handle(UpdateGlobalSettingsCommand request, CancellationToken ct)
        {
            var spec = new GetGlobalSettingsSpec();
            var dbSettings = await _repository.FirstOrDefaultAsync(spec, ct)
                ?? throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(GlobalSetting)));

            dbSettings.UpdateAllSettings(
                request.BookingDurationMinutes,
                request.MerchantEditPeriodHours,
                request.IsReservationCleanupActive,
                request.IsOfferExpirationActive);

            _repository.Update(dbSettings);
            await _uow.SaveChangesAsync(ct);

            await _cache.SetSettingsAsync(dbSettings);
        }
    }
}