using Application.Features.Offers.Commands.ReserveOffer;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Offers.Commands.ReserveOffer
{
    public class ReserveOfferCommandHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly Mock<IReservationCache> _cacheMock;
        private readonly Mock<IReservationRepository> _reservationRepositoryMock;
        private readonly Mock<IGlobalSettingsRepository> _settingsRepositoryMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly ReserveOfferCommandHandler _handler;

        public ReserveOfferCommandHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _cacheMock = new Mock<IReservationCache>();
            _reservationRepositoryMock = new Mock<IReservationRepository>();
            _settingsRepositoryMock = new Mock<IGlobalSettingsRepository>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _hashIdMock = new Mock<IHashIdService>();

            _handler = new ReserveOfferCommandHandler(
                _offerRepositoryMock.Object,
                _cacheMock.Object,
                _reservationRepositoryMock.Object,
                _settingsRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _hashIdMock.Object);
        }

        #region Branch Coverage: Success Paths

        [Fact]
        public async Task Handle_ValidRequest_ShouldReserveOfferAndReturnHashedId()
        {
            // Arrange
            var command = new ReserveOfferCommand(OfferId: 1, CustomerId: 100);
            var offer = CreateMockOffer(1, OfferStatus.Active, availableStock: 10);
            var settings = CreateMockSettings(duration: 45);

            _cacheMock.Setup(x => x.HasActiveReservationAsync(command.CustomerId, command.OfferId))
                .ReturnsAsync(false);

            _offerRepositoryMock.Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            _settingsRepositoryMock.Setup(x => x.ListAsync(It.IsAny<Expression<Func<GlobalSetting, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<GlobalSetting> { settings });

            _hashIdMock.Setup(x => x.Encode(offer.OfferId)).Returns("hashed_1");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be("hashed_1");

            // Verify Logic Chain
            _reservationRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _cacheMock.Verify(x => x.SetReservationAsync(command.CustomerId, command.OfferId, 45), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Paths

        [Fact]
        public async Task Handle_AlreadyReservedInCache_ShouldThrowDomainValidationException()
        {
            // Arrange
            var command = new ReserveOfferCommand(1, 100);
            _cacheMock.Setup(x => x.HasActiveReservationAsync(100, 1))
                .ReturnsAsync(true);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Reservation.AlreadyReserved);
        }

        [Fact]
        public async Task Handle_OfferNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new ReserveOfferCommand(1, 100);
            _cacheMock.Setup(x => x.HasActiveReservationAsync(100, 1)).ReturnsAsync(false);
            _offerRepositoryMock.Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Offer?)null);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage($"*{nameof(Offer)}*");
        }

        [Fact]
        public async Task Handle_NoSettingsInDb_ShouldFallbackToDefaultDuration()
        {
            // Arrange
            var command = new ReserveOfferCommand(1, 100);
            var offer = CreateMockOffer(1, OfferStatus.Active, availableStock: 5);

            _cacheMock.Setup(x => x.HasActiveReservationAsync(100, 1)).ReturnsAsync(false);
            _offerRepositoryMock.Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Empty settings list to trigger fallback to 30 minutes
            _settingsRepositoryMock.Setup(x => x.ListAsync(It.IsAny<Expression<Func<GlobalSetting, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<GlobalSetting>());

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert: Verify Cache was called with default 30 minutes
            _cacheMock.Verify(x => x.SetReservationAsync(100, 1, 30), Times.Once);
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(int id, OfferStatus status, int availableStock)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;
            offer.SetPrivateProperty(nameof(Offer.OfferId), id);
            offer.SetPrivateProperty(nameof(Offer.Status), status);
            offer.SetPrivateProperty(nameof(Offer.EndDate), DateTime.UtcNow.AddDays(1));

            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), availableStock);
            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        private static GlobalSetting CreateMockSettings(int duration)
        {
            var settings = (GlobalSetting)Activator.CreateInstance(typeof(GlobalSetting), nonPublic: true)!;
            settings.SetPrivateProperty(nameof(GlobalSetting.BookingDurationMinutes), duration);
            return settings;
        }

        #endregion
    }
}