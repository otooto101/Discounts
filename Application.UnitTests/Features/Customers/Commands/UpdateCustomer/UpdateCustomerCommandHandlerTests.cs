using Application.Features.Customers.Commands.UpdateCustomer;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Customers.Commands
{
    public class UpdateCustomerCommandHandlerTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ITransactionCoordinator> _transactionCoordinatorMock;

        private readonly UpdateCustomerCommandHandler _handler;

        public UpdateCustomerCommandHandlerTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _authServiceMock = new Mock<IAuthService>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _transactionCoordinatorMock = new Mock<ITransactionCoordinator>();

            _transactionCoordinatorMock
                .Setup(x => x.ExecuteInTransactionAsync(It.IsAny<Func<Task<bool>>>(), It.IsAny<CancellationToken>()))
                .Returns<Func<Task<bool>>, CancellationToken>((operation, ct) => operation());

            _handler = new UpdateCustomerCommandHandler(
                _customerRepositoryMock.Object,
                _authServiceMock.Object,
                _unitOfWorkMock.Object,
                _transactionCoordinatorMock.Object);
        }

        #region Success Paths (Branch Coverage for Password)

        [Fact]
        public async Task Handle_ValidCommand_WithPassword_ShouldUpdateAllAndSave()
        {
            var command = new UpdateCustomerCommand(1, "NewFirst", "NewLast", "new@example.com", "NewSecurePass");
            var customer = CreateMockCustomer(1, "auth0|123", "OldFirst", "OldLast");

            _customerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            await _handler.Handle(command, CancellationToken.None);

            customer.FirstName.Should().Be(command.FirstName);
            customer.LastName.Should().Be(command.LastName);

            _customerRepositoryMock.Verify(x => x.Update(customer), Times.Once);
            _authServiceMock.Verify(x => x.UpdateEmailAsync(customer.IdentityId, command.Email), Times.Once);
            _authServiceMock.Verify(x => x.UpdatePasswordAsync(customer.IdentityId, command.Password), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task Handle_ValidCommand_WithoutPassword_ShouldUpdateEverythingExceptPassword(string? emptyPassword)
        {
            var command = new UpdateCustomerCommand(1, "NewFirst", "NewLast", "new@example.com", emptyPassword);
            var customer = CreateMockCustomer(1, "auth0|123", "OldFirst", "OldLast");

            _customerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            await _handler.Handle(command, CancellationToken.None);

            _customerRepositoryMock.Verify(x => x.Update(customer), Times.Once);
            _authServiceMock.Verify(x => x.UpdateEmailAsync(customer.IdentityId, command.Email), Times.Once);
            _authServiceMock.Verify(x => x.UpdatePasswordAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Failure Paths

        [Fact]
        public async Task Handle_CustomerNotFound_ShouldThrowNotFoundException()
        {
            var command = new UpdateCustomerCommand(99, "NewFirst", "NewLast", "new@example.com", null);

            _customerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Customer?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Customer));
            await act.Should().ThrowAsync<NotFoundException>().WithMessage(expectedMessage);

            _customerRepositoryMock.Verify(x => x.Update(It.IsAny<Customer>()), Times.Never);
            _authServiceMock.Verify(x => x.UpdateEmailAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DomainValidationFails_ShouldThrowDomainValidationExceptionAndNotSave()
        {
            var command = new UpdateCustomerCommand(1, "", "NewLast", "new@example.com", null);
            var customer = CreateMockCustomer(1, "auth0|123", "OldFirst", "OldLast");

            _customerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Customer.FirstNameRequired);

            _customerRepositoryMock.Verify(x => x.Update(It.IsAny<Customer>()), Times.Never);
            _authServiceMock.Verify(x => x.UpdateEmailAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        #endregion

        #region Helpers

        private static Customer CreateMockCustomer(int customerId, string identityId, string firstName, string lastName)
        {
            var customer = new Customer(identityId, firstName, lastName);

            customer.SetPrivateProperty(nameof(Customer.CustomerId), customerId);

            return customer;
        }

        #endregion
    }
}