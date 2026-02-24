using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Admin.Commands.RejectOffer
{
    public class RejectOfferCommandHandler : IRequestHandler<RejectOfferCommand>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IDiscountsUnitOfWork _unitOfWork;

        public RejectOfferCommandHandler(IOfferRepository offerRepository, IDiscountsUnitOfWork unitOfWork)
        {
            _offerRepository = offerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(RejectOfferCommand request, CancellationToken ct)
        {
            var offer = await _offerRepository.GetByIdAsync(request.OfferId, ct);

            if (offer == null)
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Offer)));

            offer.Reject(request.Reason);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
