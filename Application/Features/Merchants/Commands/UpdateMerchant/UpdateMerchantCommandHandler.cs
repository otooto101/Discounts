using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Merchants.Commands.UpdateMerchant
{
    public class UpdateMerchantCommandHandler : IRequestHandler<UpdateMerchantCommand>
    {
        private readonly IMerchantRepository _merchantRepository;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly ITransactionCoordinator _transactionCoordinator;

        public UpdateMerchantCommandHandler(
            IMerchantRepository merchantRepository,
            IDiscountsUnitOfWork unitOfWork,
            IAuthService authService,
            ITransactionCoordinator transactionCoordinator)
        {
            _merchantRepository = merchantRepository;
            _unitOfWork = unitOfWork;
            _authService = authService;
            _transactionCoordinator = transactionCoordinator;
        }

        public async Task Handle(UpdateMerchantCommand request, CancellationToken ct)
        {
            await _transactionCoordinator.ExecuteInTransactionAsync(async () =>
            {
                var merchant = await _merchantRepository.GetByIdAsync(request.MerchantId, ct)
                    ?? throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Merchant)));

                merchant.UpdateInfo(request.CompanyName, request.ContactEmail);
                await _unitOfWork.SaveChangesAsync(ct);

                if (!string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    await _authService.UpdatePasswordAsync(merchant.IdentityId, request.NewPassword);
                }

            }, ct);
        }
    }
}
