using Application.Features.Settings.Commands.UpdateSettings;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Settings.Commands.UpdateSettings
{
    public class UpdateGlobalSettingsCommandHandlerTests
    {
        private readonly Mock<IGlobalSettingsRepository> _repositoryMock;
        private readonly Mock<IGlobalSettingsCache> _cacheMock;
        private readonly Mock<IDiscountsUnitOfWork> _uowMock;
        private readonly UpdateGlobalSettingsCommandHandler _handler;

        public UpdateGlobalSettingsCommandHandlerTests()
        {
            _repositoryMock = new Mock<IGlobalSettingsRepository>();
            _cacheMock = new Mock<IGlobalSettingsCache>();
            _uowMock = new Mock<IDiscountsUnitOfWork>();

            _handler = new UpdateGlobalSettingsCommandHandler(
                _repositoryMock.Object,
                _cacheMock.Object,
                _uowMock.Object);
        }

        #region Branch Coverage: Success Path

        [Fact]
        public async Task Handle_ExistingSettings_ShouldUpdateDbAndSyncCache()
        {
            // Arrange
            var command = new UpdateGlobalSettingsCommand(
                BookingDurationMinutes: 45,
                MerchantEditPeriodHours: 48,
                IsReservationCleanupActive: false,
                IsOfferExpirationActive: false
            );

            var existingSettings = CreateMockSettings(30, 24);

            _repositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<GlobalSetting>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingSettings);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingSettings.BookingDurationMinutes.Should().Be(45);
            existingSettings.MerchantEditPeriodHours.Should().Be(48);
            existingSettings.IsReservationCleanupActive.Should().BeFalse();
            existingSettings.IsOfferExpirationActive.Should().BeFalse();

            // Verify Orchestration
            _repositoryMock.Verify(x => x.Update(existingSettings), Times.Once);
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _cacheMock.Verify(x => x.SetSettingsAsync(existingSettings), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Paths

        [Fact]
        public async Task Handle_SettingsNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new UpdateGlobalSettingsCommand(30, 24, true, true);

            _repositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<GlobalSetting>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((GlobalSetting?)null);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage($"*{nameof(GlobalSetting)}*");

            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
            _cacheMock.Verify(x => x.SetSettingsAsync(It.IsAny<GlobalSetting>()), Times.Never);
        }

        #endregion

        #region Helpers

        private static GlobalSetting CreateMockSettings(int bookingMins, int merchantHours)
        {
            var settings = (GlobalSetting)Activator.CreateInstance(typeof(GlobalSetting), nonPublic: true)!;

            settings.SetPrivateProperty(nameof(GlobalSetting.BookingDurationMinutes), bookingMins);
            settings.SetPrivateProperty(nameof(GlobalSetting.MerchantEditPeriodHours), merchantHours);
            settings.SetPrivateProperty(nameof(GlobalSetting.IsReservationCleanupActive), true);
            settings.SetPrivateProperty(nameof(GlobalSetting.IsOfferExpirationActive), true);

            return settings;
        }

        #endregion
    }
}