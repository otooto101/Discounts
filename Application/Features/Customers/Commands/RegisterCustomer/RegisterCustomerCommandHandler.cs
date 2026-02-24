using Application.Common.Dtos;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Mapster;
using MediatR;

namespace Application.Features.Customers.Commands.RegisterCustomer
{
    public class RegisterCustomerCommandHandler : IRequestHandler<RegisterCustomerCommand, string>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IDiscountsUnitOfWork _unitOfWork;
        private readonly ITransactionCoordinator _transactionCoordinator;

        public RegisterCustomerCommandHandler(
            IUserRepository userRepository,
            ICustomerRepository customerRepository,
            IDiscountsUnitOfWork unitOfWork,
            ITransactionCoordinator transactionCoordinator)
        {
            _userRepository = userRepository;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _transactionCoordinator = transactionCoordinator;
        }

        public async Task<string> Handle(RegisterCustomerCommand request, CancellationToken ct)
        {
            return await _transactionCoordinator.ExecuteInTransactionAsync(async () =>
            {
                var details = request.Adapt<CreateUserDetails>();
                details.Role = UserRole.Customer;

                var identityId = await _userRepository.CreateUserAsync(details, ct);

                var customer = new Customer(identityId, request.FirstName, request.LastName);
                await _customerRepository.AddAsync(customer, ct);

                await _unitOfWork.SaveChangesAsync(ct);

                return identityId;
            }, ct);
        }
    }
}