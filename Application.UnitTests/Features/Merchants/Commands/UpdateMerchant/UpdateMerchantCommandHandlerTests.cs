using Application.Features.Merchants.Commands.UpdateMerchant;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Commands
{
    public class UpdateMerchantCommandHandlerTests
    {
        private readonly Mock<IMerchantRepository> _merchantRepoMock;
        private readonly Mock<IDiscountsUnitOfWork> _uowMock;
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<ITransactionCoordinator> _transactionCoordinatorMock;

        private readonly UpdateMerchantCommandHandler _handler;

        public UpdateMerchantCommandHandlerTests()
        {
            _merchantRepoMock = new Mock<IMerchantRepository>();
            _uowMock = new Mock<IDiscountsUnitOfWork>();
            _authServiceMock = new Mock<IAuthService>();
            _transactionCoordinatorMock = new Mock<ITransactionCoordinator>();

            // Crucial: Set up the Transaction Coordinator to instantly execute the provided lambda function
            _transactionCoordinatorMock
                .Setup(x => x.ExecuteInTransactionAsync(It.IsAny<Func<Task>>(), It.IsAny<CancellationToken>()))
                .Returns<Func<Task>, CancellationToken>((operation, ct) => operation());

            _handler = new UpdateMerchantCommandHandler(
                _merchantRepoMock.Object,
                _uowMock.Object,
                _authServiceMock.Object,
                _transactionCoordinatorMock.Object);
        }

        #region Branch Coverage: Success Paths

        [Fact]
        public async Task Handle_ValidCommand_WithPassword_ShouldUpdateInfoSaveAndCallAuthService()
        {
            // Arrange
            var command = new UpdateMerchantCommand(1, "New Corp Name", "new@corp.com", "NewSecurePass1!");
            var merchant = CreateMockMerchant(1, "auth0|merch-123", "Old Corp", "old@corp.com");

            _merchantRepoMock
                .Setup(x => x.GetByIdAsync(command.MerchantId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(merchant);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            merchant.CompanyName.Should().Be(command.CompanyName);
            merchant.ContactEmail.Should().Be(command.ContactEmail);

            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            // Verify the password branch WAS executed
            _authServiceMock.Verify(x => x.UpdatePasswordAsync(merchant.IdentityId, command.NewPassword), Times.Once);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Handle_ValidCommand_WithoutPassword_ShouldUpdateInfoSaveAndSkipAuthService(string? emptyPassword)
        {
            // Arrange
            var command = new UpdateMerchantCommand(1, "New Corp Name", "new@corp.com", emptyPassword);
            var merchant = CreateMockMerchant(1, "auth0|merch-123", "Old Corp", "old@corp.com");

            _merchantRepoMock
                .Setup(x => x.GetByIdAsync(command.MerchantId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(merchant);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            merchant.CompanyName.Should().Be(command.CompanyName);
            merchant.ContactEmail.Should().Be(command.ContactEmail);

            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

            // Verify the password branch WAS NOT executed
            _authServiceMock.Verify(x => x.UpdatePasswordAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region Branch Coverage: Failure Paths

        [Fact]
        public async Task Handle_MerchantNotFound_ShouldThrowNotFoundExceptionAndAbort()
        {
            // Arrange
            var command = new UpdateMerchantCommand(99, "New Corp Name", "new@corp.com", null);

            _merchantRepoMock
                .Setup(x => x.GetByIdAsync(command.MerchantId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Merchant?)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Merchant));
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage(expectedMessage);

            // Verify the transaction aborted before hitting the database or external services
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            _authServiceMock.Verify(x => x.UpdatePasswordAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DomainValidationFails_ShouldThrowDomainValidationExceptionAndAbort()
        {
            // Arrange
            // Passing an empty company name to trigger the domain entity's internal validation
            var command = new UpdateMerchantCommand(1, "", "new@corp.com", "NewSecurePass1!");
            var merchant = CreateMockMerchant(1, "auth0|merch-123", "Old Corp", "old@corp.com");

            _merchantRepoMock
                .Setup(x => x.GetByIdAsync(command.MerchantId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(merchant);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Merchant.CompanyNameRequired);

            // Verify it caught the error BEFORE interacting with the DB or Auth provider
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            _authServiceMock.Verify(x => x.UpdatePasswordAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region Helpers

        private static Merchant CreateMockMerchant(int merchantId, string identityId, string companyName, string contactEmail)
        {
            var merchant = new Merchant(identityId, companyName, contactEmail);

            merchant.SetPrivateProperty(nameof(Merchant.MerchantId), merchantId);

            return merchant;
        }

        #endregion
    }
}