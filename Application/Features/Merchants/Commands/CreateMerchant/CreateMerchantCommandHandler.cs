using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Merchants.Commands.CreateMerchant
{
    public class CreateMerchantCommandHandler : IRequestHandler<CreateMerchantCommand, int>
    {
        private readonly IAuthService _authService;
        private readonly IMerchantRepository _merchantRepo;
        private readonly IDiscountsUnitOfWork _uow;
        private readonly ITransactionCoordinator _transactionCoordinator;

        public CreateMerchantCommandHandler(
            IAuthService authService,
            IMerchantRepository merchantRepo,
            IDiscountsUnitOfWork uow,
            ITransactionCoordinator transactionCoordinator)
        {
            _authService = authService;
            _merchantRepo = merchantRepo;
            _uow = uow;
            _transactionCoordinator = transactionCoordinator;
        }

        public async Task<int> Handle(CreateMerchantCommand request, CancellationToken ct)
        {
            return await _transactionCoordinator.ExecuteInTransactionAsync(async () =>
            {
                string identityId = await _authService.RegisterUserAsync(
                    request.Email, request.Password, UserRole.Merchant);

                var merchant = new Merchant(identityId, request.CompanyName, request.ContactEmail);
                await _merchantRepo.AddAsync(merchant, ct);

                await _uow.SaveChangesAsync(ct);

                return merchant.MerchantId;
            }, ct);
        }
    }
}
