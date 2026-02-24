using Application.Features.Offers.Commands.UpdateOffer;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Offers.Commands.UpdateOffer
{
    public class UpdateOfferHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepoMock;
        private readonly Mock<IGlobalSettingsRepository> _settingsRepoMock;
        private readonly Mock<IGlobalSettingsCache> _cacheMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IFileStorageService> _fileServiceMock;
        private readonly UpdateOfferHandler _handler;

        public UpdateOfferHandlerTests()
        {
            _offerRepoMock = new Mock<IOfferRepository>();
            _settingsRepoMock = new Mock<IGlobalSettingsRepository>();
            _cacheMock = new Mock<IGlobalSettingsCache>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _fileServiceMock = new Mock<IFileStorageService>();

            _handler = new UpdateOfferHandler(
                _offerRepoMock.Object,
                _settingsRepoMock.Object,
                _cacheMock.Object,
                _unitOfWorkMock.Object,
                _fileServiceMock.Object);
        }

        #region Branch Coverage: Security & Existence

        [Fact]
        public async Task Handle_OfferNotFound_ShouldThrowNotFoundException()
        {
            var command = new UpdateOfferCommand { OfferId = 1, MerchantId = 10 };
            _offerRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Offer?)null);

            var act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(DomainErrors.Offer.NotFoundOrAccessDenied);
        }

        [Fact]
        public async Task Handle_MerchantMismatch_ShouldThrowNotFoundException()
        {
            var command = new UpdateOfferCommand { OfferId = 1, MerchantId = 10 };
            var offer = CreateMockOffer(merchantId: 99); // Wrong owner
            _offerRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

            var act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>().WithMessage(DomainErrors.Offer.NotFoundOrAccessDenied);
        }

        #endregion

        #region Branch Coverage: Global Settings (Cache-Aside)

        [Fact]
        public async Task Handle_SettingsInCache_ShouldUseCachedValues()
        {
            var command = CreateValidCommand();
            var offer = CreateMockOffer(merchantId: command.MerchantId);
            var settings = CreateMockSettings(48);

            _offerRepoMock.Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync(settings);

            await _handler.Handle(command, CancellationToken.None);

            _settingsRepoMock.Verify(x => x.ListAsync(It.IsAny<Expression<Func<GlobalSetting, bool>>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_SettingsMissingInCache_ShouldFetchFromDbAndSetCache()
        {
            var command = CreateValidCommand();
            var offer = CreateMockOffer(merchantId: command.MerchantId);
            var settings = CreateMockSettings(48);

            _offerRepoMock.Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync((GlobalSetting?)null);
            _settingsRepoMock.Setup(x => x.ListAsync(It.IsAny<Expression<Func<GlobalSetting, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<GlobalSetting> { settings });

            await _handler.Handle(command, CancellationToken.None);

            _cacheMock.Verify(x => x.SetSettingsAsync(settings), Times.Once);
        }

        #endregion

        #region Branch Coverage: Image Processing Logic

        [Fact]
        public async Task Handle_WithNewImageBase64_ShouldCallReplacementService()
        {
            var command = CreateValidCommand() with { NewImageBase64 = "dGVzdA==", ImageFileName = null };
            var offer = CreateMockOffer(merchantId: command.MerchantId, currentImage: "old.png");

            _offerRepoMock.Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync(CreateMockSettings(24));

            _fileServiceMock.Setup(x => x.SaveFileAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync("newly_uploaded.png");

            await _handler.Handle(command, CancellationToken.None);

            offer.ImageFile.Should().Be("newly_uploaded.png");
        }

        [Fact]
        public async Task Handle_WithExistingImageFileName_ShouldUpdateDirectly()
        {
            var command = CreateValidCommand() with { NewImageBase64 = null, ImageFileName = "already_uploaded.png" };
            var offer = CreateMockOffer(merchantId: command.MerchantId);

            _offerRepoMock.Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync(CreateMockSettings(24));

            await _handler.Handle(command, CancellationToken.None);

            offer.ImageFile.Should().Be("already_uploaded.png");
        }

        #endregion

        #region Branch Coverage: Domain Rules

        [Fact]
        public async Task Handle_EditWindowExpired_ShouldThrowDomainValidationException()
        {
            var command = CreateValidCommand();
            // Created 10 hours ago, but edit window is only 5 hours
            var offer = CreateMockOffer(merchantId: command.MerchantId, createdHoursAgo: 10);
            var settings = CreateMockSettings(5);

            _offerRepoMock.Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
            _cacheMock.Setup(x => x.GetSettingsAsync()).ReturnsAsync(settings);

            var act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<DomainValidationException>().WithMessage(DomainErrors.Offer.EditWindowExpired);
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(int merchantId, string currentImage = "test.png", int createdHoursAgo = 0)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;
            offer.SetPrivateProperty(nameof(Offer.MerchantId), merchantId);
            offer.SetPrivateProperty(nameof(Offer.ImageFile), currentImage);
            offer.SetPrivateProperty(nameof(Offer.CreatedAt), DateTime.UtcNow.AddHours(-createdHoursAgo));
            offer.SetPrivateProperty(nameof(Offer.OriginalPrice), 100m);
            offer.SetPrivateProperty(nameof(Offer.DiscountedPrice), 80m);
            offer.SetPrivateProperty(nameof(Offer.StartDate), DateTime.UtcNow.AddDays(1));

            // Mock Inventory to prevent null refs during UpdateStock
            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;
            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        private static GlobalSetting CreateMockSettings(int hours)
        {
            var settings = (GlobalSetting)Activator.CreateInstance(typeof(GlobalSetting), nonPublic: true)!;
            settings.SetPrivateProperty(nameof(GlobalSetting.MerchantEditPeriodHours), hours);
            return settings;
        }

        private static UpdateOfferCommand CreateValidCommand() => new()
        {
            OfferId = 1,
            MerchantId = 1,
            Title = "New Title",
            Description = "New Desc",
            CategoryId = 1,
            Stock = 10,
            EndDate = DateTime.UtcNow.AddDays(10)
        };

        #endregion
    }
}