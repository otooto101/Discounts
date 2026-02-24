using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Admin.Commands.ApproveOffer
{
    public class ApproveOfferCommandHandler : IRequestHandler<ApproveOfferCommand>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IDiscountsUnitOfWork _unitOfWork;

        public ApproveOfferCommandHandler(IOfferRepository offerRepository, IDiscountsUnitOfWork discountsUnitOfWork)
        {
            _offerRepository = offerRepository;
            _unitOfWork = discountsUnitOfWork;
        }

        public async Task Handle(ApproveOfferCommand request, CancellationToken ct)
        {
            var offer = await _offerRepository.GetByIdAsync(request.OfferId, ct);

            if (offer == null)
            {
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));
            }

            offer.Approve();

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
