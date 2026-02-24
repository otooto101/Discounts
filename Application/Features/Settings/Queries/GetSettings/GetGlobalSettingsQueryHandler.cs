using Application.Common.Dtos;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Exceptions;
using Domain.Specifications.Settings;
using Mapster;
using MediatR;

namespace Application.Features.Settings.Queries.GetSettings
{
    public class GetGlobalSettingsQueryHandler : IRequestHandler<GetGlobalSettingsQuery, GlobalSettingsDto>
    {
        private readonly IGlobalSettingsCache _cache;
        private readonly IGlobalSettingsRepository _repository;
        private readonly IDiscountsUnitOfWork _uow;

        public GetGlobalSettingsQueryHandler(
            IGlobalSettingsCache cache,
            IGlobalSettingsRepository repository,
            IDiscountsUnitOfWork uow)
        {
            _cache = cache;
            _repository = repository;
            _uow = uow;
        }

        public async Task<GlobalSettingsDto> Handle(GetGlobalSettingsQuery request, CancellationToken ct)
        {
            var cachedSettings = await _cache.GetSettingsAsync();
            if (cachedSettings != null)
            {
                return cachedSettings.Adapt<GlobalSettingsDto>();
            }

            var spec = new GetGlobalSettingsSpec();
            var dbSettings = await _repository.FirstOrDefaultAsync(spec, ct)
                ?? throw new InfrastructureException(DomainErrors.System.SettingsNotInitialized);

            await _cache.SetSettingsAsync(dbSettings);

            return dbSettings.Adapt<GlobalSettingsDto>();
        }
    }
}