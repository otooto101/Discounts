using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Customers.Commands.UpdateCustomer
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAuthService _authService;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly ITransactionCoordinator _transactionCoordinator;

        public UpdateCustomerCommandHandler(
            ICustomerRepository customerRepository,
            IAuthService authService,
            IDiscountsUnitOfWork unitOfWork,
            ITransactionCoordinator transactionCoordinator)
        {
            _customerRepository = customerRepository;
            _authService = authService;
            _unitOfWork = unitOfWork;
            _transactionCoordinator = transactionCoordinator;
        }

        public async Task Handle(UpdateCustomerCommand request, CancellationToken ct)
        {
            await _transactionCoordinator.ExecuteInTransactionAsync(async () =>
            {
                var customer = await _customerRepository.GetByIdAsync(request.CustomerId, ct)
                    ?? throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Customer)));

                customer.UpdateProfile(request.FirstName, request.LastName);
                _customerRepository.Update(customer);

                await _authService.UpdateEmailAsync(customer.IdentityId, request.Email);

                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    await _authService.UpdatePasswordAsync(customer.IdentityId, request.Password);
                }

                await _unitOfWork.SaveChangesAsync(ct);

                return true;
            }, ct);
        }
    }
}