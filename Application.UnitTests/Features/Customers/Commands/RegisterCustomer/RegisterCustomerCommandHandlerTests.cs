using Application.Common.Dtos;
using Application.Features.Customers.Commands.RegisterCustomer;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Application.UnitTests.Features.Customers.Commands
{
    public class RegisterCustomerCommandHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ITransactionCoordinator> _transactionCoordinatorMock;

        private readonly RegisterCustomerCommandHandler _handler;

        public RegisterCustomerCommandHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _transactionCoordinatorMock = new Mock<ITransactionCoordinator>();

            // Setup the transaction coordinator to instantly execute the provided lambda function
            // If we don't do this, the inner logic of the handler is never executed in tests
            _transactionCoordinatorMock
                .Setup(x => x.ExecuteInTransactionAsync(It.IsAny<Func<Task<string>>>(), It.IsAny<CancellationToken>()))
                .Returns<Func<Task<string>>, CancellationToken>((operation, ct) => operation());

            _handler = new RegisterCustomerCommandHandler(
                _userRepositoryMock.Object,
                _customerRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _transactionCoordinatorMock.Object);
        }

        #region Success Path

        [Fact]
        public async Task Handle_ValidCommand_ShouldExecuteTransactionAndReturnIdentityId()
        {
            // Arrange
            var command = new RegisterCustomerCommand("John", "Doe", "john@example.com", "Password123");
            var expectedIdentityId = "auth0|123456789";

            CreateUserDetails? capturedDetails = null;

            _userRepositoryMock
                .Setup(x => x.CreateUserAsync(It.IsAny<CreateUserDetails>(), It.IsAny<CancellationToken>()))
                .Callback<CreateUserDetails, CancellationToken>((details, _) => capturedDetails = details)
                .ReturnsAsync(expectedIdentityId);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedIdentityId);

            // Verify Mapster adapted the command correctly and set the Role
            capturedDetails.Should().NotBeNull();
            capturedDetails!.Email.Should().Be(command.Email);
            capturedDetails.Password.Should().Be(command.Password);
            capturedDetails.FirstName.Should().Be(command.FirstName);
            capturedDetails.LastName.Should().Be(command.LastName);
            capturedDetails.Role.Should().Be(UserRole.Customer);

            // Verify Customer Entity was created correctly and added to repository
            _customerRepositoryMock.Verify(x => x.AddAsync(
                It.Is<Customer>(c =>
                    c.IdentityId == expectedIdentityId &&
                    c.FirstName == command.FirstName &&
                    c.LastName == command.LastName),
                It.IsAny<CancellationToken>()),
                Times.Once);

            // Verify Unit of Work committed the transaction
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Failure Paths

        [Fact]
        public async Task Handle_UserRepositoryFails_ShouldThrowExceptionAndAbortTransaction()
        {
            // Arrange
            var command = new RegisterCustomerCommand("John", "Doe", "john@example.com", "Password123");
            var expectedException = new InvalidOperationException("External Auth Provider Failed");

            _userRepositoryMock
                .Setup(x => x.CreateUserAsync(It.IsAny<CreateUserDetails>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(expectedException);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage(expectedException.Message);

            _customerRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_UserRepositoryReturnsEmptyIdentity_ShouldThrowDomainValidationException()
        {
            // Arrange
            var command = new RegisterCustomerCommand("John", "Doe", "john@example.com", "Password123");

            // Simulating a scenario where the auth provider fails silently and returns an empty ID string
            _userRepositoryMock
                .Setup(x => x.CreateUserAsync(It.IsAny<CreateUserDetails>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(string.Empty);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Customer.IdentityRequired);

            // Verify it stopped executing and didn't save
            _customerRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        #endregion
    }
}