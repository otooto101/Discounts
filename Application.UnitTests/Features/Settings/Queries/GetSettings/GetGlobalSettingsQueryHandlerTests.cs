using Application.Features.Settings.Queries.GetSettings;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Settings.Queries.GetSettings
{
    public class GetGlobalSettingsQueryHandlerTests
    {
        private readonly Mock<IGlobalSettingsCache> _cacheMock;
        private readonly Mock<IGlobalSettingsRepository> _repositoryMock;
        private readonly GetGlobalSettingsQueryHandler _handler;

        public GetGlobalSettingsQueryHandlerTests()
        {
            _cacheMock = new Mock<IGlobalSettingsCache>();
            _repositoryMock = new Mock<IGlobalSettingsRepository>();
            // UOW not used in this query logic, but injected in constructor
            var uowMock = new Mock<IDiscountsUnitOfWork>();

            _handler = new GetGlobalSettingsQueryHandler(_cacheMock.Object, _repositoryMock.Object, uowMock.Object);
        }

        [Fact]
        public async Task Handle_CacheHit_ShouldReturnFromCacheAndNotTouchDb()
        {
            // Arrange
            var cachedSettings = CreateMockSettings(30, 24);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync(cachedSettings);

            // Act
            var result = await _handler.Handle(new GetGlobalSettingsQuery(), CancellationToken.None);

            // Assert
            result.BookingDurationMinutes.Should().Be(30);
            _repositoryMock.Verify(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<GlobalSetting>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_CacheMiss_ShouldFetchFromDbAndSyncCache()
        {
            // Arrange
            var dbSettings = CreateMockSettings(15, 12);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync((GlobalSetting?)null);
            _repositoryMock.Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<GlobalSetting>>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(dbSettings);

            // Act
            var result = await _handler.Handle(new GetGlobalSettingsQuery(), CancellationToken.None);

            // Assert
            result.BookingDurationMinutes.Should().Be(15);
            _cacheMock.Verify(x => x.SetSettingsAsync(dbSettings), Times.Once);
        }

        [Fact]
        public async Task Handle_SettingsMissingEverywhere_ShouldThrowInfrastructureException()
        {
            // Arrange
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync((GlobalSetting?)null);
            _repositoryMock.Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<GlobalSetting>>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync((GlobalSetting?)null);

            // Act
            var act = async () => await _handler.Handle(new GetGlobalSettingsQuery(), CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<InfrastructureException>()
                     .WithMessage(DomainErrors.System.SettingsNotInitialized);
        }

        private static GlobalSetting CreateMockSettings(int mins, int hours)
        {
            var settings = (GlobalSetting)Activator.CreateInstance(typeof(GlobalSetting), nonPublic: true)!;
            settings.SetPrivateProperty(nameof(GlobalSetting.BookingDurationMinutes), mins);
            settings.SetPrivateProperty(nameof(GlobalSetting.MerchantEditPeriodHours), hours);
            return settings;
        }
    }
}