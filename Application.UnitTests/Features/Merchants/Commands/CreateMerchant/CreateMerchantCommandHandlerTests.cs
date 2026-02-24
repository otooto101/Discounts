using Application.Features.Merchants.Commands.CreateMerchant;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Commands
{
    public class CreateMerchantCommandHandlerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<IMerchantRepository> _merchantRepoMock;
        private readonly Mock<IDiscountsUnitOfWork> _uowMock;
        private readonly Mock<ITransactionCoordinator> _transactionCoordinatorMock;

        private readonly CreateMerchantCommandHandler _handler;

        public CreateMerchantCommandHandlerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _merchantRepoMock = new Mock<IMerchantRepository>();
            _uowMock = new Mock<IDiscountsUnitOfWork>();
            _transactionCoordinatorMock = new Mock<ITransactionCoordinator>();

            _transactionCoordinatorMock
                .Setup(x => x.ExecuteInTransactionAsync(It.IsAny<Func<Task<int>>>(), It.IsAny<CancellationToken>()))
                .Returns<Func<Task<int>>, CancellationToken>((operation, ct) => operation());

            _handler = new CreateMerchantCommandHandler(
                _authServiceMock.Object,
                _merchantRepoMock.Object,
                _uowMock.Object,
                _transactionCoordinatorMock.Object);
        }

        #region Branch Coverage: Success Path

        [Fact]
        public async Task Handle_ValidCommand_ShouldRegisterAuthCreateMerchantAndSave()
        {
            // Arrange
            var command = new CreateMerchantCommand("admin@company.com", "Password123!", "Acme Corp", "hello@acme.com");
            var expectedIdentityId = "auth0|new-merchant-123";
            var expectedMerchantId = 99;

            _authServiceMock
                .Setup(x => x.RegisterUserAsync(command.Email, command.Password, UserRole.Merchant))
                .ReturnsAsync(expectedIdentityId);

            _merchantRepoMock
                .Setup(x => x.AddAsync(It.IsAny<Merchant>(), It.IsAny<CancellationToken>()))
                .Callback<Merchant, CancellationToken>((merchant, _) =>
                {
                    merchant.SetPrivateProperty(nameof(Merchant.MerchantId), expectedMerchantId);
                })
                .ReturnsAsync((Merchant merchant, CancellationToken _) => merchant);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedMerchantId);

            // Verify the entity was created with the correct properties mapped
            _merchantRepoMock.Verify(x => x.AddAsync(It.Is<Merchant>(m =>
                m.IdentityId == expectedIdentityId &&
                m.CompanyName == command.CompanyName &&
                m.ContactEmail == command.ContactEmail &&
                m.IsActive == true),
                It.IsAny<CancellationToken>()),
                Times.Once);

            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Branch Coverage: Failure Paths

        [Fact]
        public async Task Handle_AuthServiceThrowsException_ShouldBubbleUpAndAbortTransaction()
        {
            // Arrange
            var command = new CreateMerchantCommand("admin@company.com", "Password123!", "Acme Corp", "hello@acme.com");
            var expectedException = new InvalidOperationException("Identity provider unavailable");

            _authServiceMock
                .Setup(x => x.RegisterUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UserRole>()))
                .ThrowsAsync(expectedException);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage(expectedException.Message);

            // Verify downstream dependencies were NEVER called
            _merchantRepoMock.Verify(x => x.AddAsync(It.IsAny<Merchant>(), It.IsAny<CancellationToken>()), Times.Never);
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_AuthServiceReturnsEmptyIdentity_ShouldThrowDomainExceptionAndAbort()
        {
            // Arrange
            var command = new CreateMerchantCommand("admin@company.com", "Password123!", "Acme Corp", "hello@acme.com");

            // Simulating an external service failure where it quietly returns an empty string
            _authServiceMock
                .Setup(x => x.RegisterUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UserRole>()))
                .ReturnsAsync(string.Empty);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Merchant.IdentityRequired);

            // Verify the transaction gracefully aborts
            _merchantRepoMock.Verify(x => x.AddAsync(It.IsAny<Merchant>(), It.IsAny<CancellationToken>()), Times.Never);
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_CommandHasEmptyCompanyName_ShouldThrowDomainExceptionAndAbort()
        {
            // Arrange
            var command = new CreateMerchantCommand("admin@company.com", "Password123!", "", "hello@acme.com");

            _authServiceMock
                .Setup(x => x.RegisterUserAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UserRole>()))
                .ReturnsAsync("auth0|123");

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Merchant.CompanyNameRequired);

            // Verify it caught the error before interacting with the database
            _merchantRepoMock.Verify(x => x.AddAsync(It.IsAny<Merchant>(), It.IsAny<CancellationToken>()), Times.Never);
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        #endregion
    }
}