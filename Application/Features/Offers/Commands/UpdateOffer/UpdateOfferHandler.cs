using Application.Common.Helpers;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Exceptions;
using Domain.Models;
using Mapster;
using MediatR;

namespace Application.Features.Offers.Commands.UpdateOffer
{
    public class UpdateOfferHandler : IRequestHandler<UpdateOfferCommand>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IGlobalSettingsRepository _settingsRepository;
        private readonly IGlobalSettingsCache _cache;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileService;

        public UpdateOfferHandler(
            IOfferRepository offerRepository,
            IGlobalSettingsRepository settingsRepository,
            IGlobalSettingsCache cache,
            IDiscountsUnitOfWork unitOfWork,
            IFileStorageService fileService)
        {
            _offerRepository = offerRepository;
            _settingsRepository = settingsRepository;
            _cache = cache;
            _unitOfWork = unitOfWork;
            _fileService = fileService;
        }

        public async Task Handle(UpdateOfferCommand request, CancellationToken ct)
        {
            var offer = await _offerRepository.GetByIdAsync(request.OfferId, ct);
            if (offer == null || offer.MerchantId != request.MerchantId)
                throw new NotFoundException(DomainErrors.Offer.NotFoundOrAccessDenied);

            var settings = await _cache.GetSettingsAsync();

            if (settings == null)
            {
                var settingsList = await _settingsRepository.ListAsync(s => true, ct);
                settings = settingsList.FirstOrDefault();

                if (settings != null)
                {
                    await _cache.SetSettingsAsync(settings);
                }
            }

            int editPeriod = settings?.MerchantEditPeriodHours ?? 24;

            string? finalImageName = offer.ImageFile;

            if (!string.IsNullOrWhiteSpace(request.NewImageBase64))
            {
                var newPath = await _fileService.ProcessBase64ReplacementAsync(
                    request.NewImageBase64,
                    offer.ImageFile, 
                    StorageFolders.Offers,
                    ct);
                    
                finalImageName = newPath ?? offer.ImageFile;
            }
            else if (!string.IsNullOrWhiteSpace(request.ImageFileName))
            {
                finalImageName = request.ImageFileName;
            }

            var updateModel = request.Adapt<OfferUpdateModel>();

            var finalUpdateModel = updateModel with
            {
                OriginalPrice = offer.OriginalPrice,
                DiscountedPrice = offer.DiscountedPrice,
                StartDate = offer.StartDate,
                ImageFileName = finalImageName
            };

            offer.UpdateDetails(finalUpdateModel, editPeriod);

            _offerRepository.Update(offer);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}