using Application.Common.Helpers;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Mapster;
using MediatR;

namespace Application.Features.Offers.Commands.CreateOffer
{
    public class CreateOfferCommandHandler : IRequestHandler<CreateOfferCommand, string>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IHashIdService _hashIdService;
        private readonly IFileStorageService _fileService;

        public CreateOfferCommandHandler(
            IOfferRepository offerRepository,
            IDiscountsUnitOfWork unitOfWork,
            IHashIdService hashIdService,
            IFileStorageService fileService)
        {
            _offerRepository = offerRepository;
            _unitOfWork = unitOfWork;
            _hashIdService = hashIdService;
            _fileService = fileService;
        }

        public async Task<string> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
        {
            string finalImageName = request.ImageFileName ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(request.NewImageBase64))
            {
                var savedPath = await _fileService.ProcessBase64UploadAsync(
                    request.NewImageBase64,
                    StorageFolders.Offers,
                    cancellationToken);

                finalImageName = savedPath ?? string.Empty;
            }

            request.ImageFileName = finalImageName;

            var newOffer = request.Adapt<Offer>();

            await _offerRepository.AddAsync(newOffer, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _hashIdService.Encode(newOffer.OfferId);
        }
    }
}