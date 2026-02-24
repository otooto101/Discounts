using Application.Features.Offers.Commands.PurchaseOffer;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Offers.Commands.PurchaseOffer
{
    public class PurchaseOfferCommandHandlerTests
    {
        private readonly Mock<IReservationCache> _cacheMock;
        private readonly Mock<IReservationRepository> _reservationRepoMock;
        private readonly Mock<ICouponRepository> _couponRepoMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly PurchaseOfferCommandHandler _handler;

        public PurchaseOfferCommandHandlerTests()
        {
            _cacheMock = new Mock<IReservationCache>();
            _reservationRepoMock = new Mock<IReservationRepository>();
            _couponRepoMock = new Mock<ICouponRepository>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _hashIdMock = new Mock<IHashIdService>();

            _handler = new PurchaseOfferCommandHandler(
                _cacheMock.Object,
                _reservationRepoMock.Object,
                _couponRepoMock.Object,
                _unitOfWorkMock.Object,
                _hashIdMock.Object);
        }

        #region Branch Coverage: Success Path

        [Fact]
        public async Task Handle_ValidReservation_ShouldCreateCouponAndCleanup()
        {
            // Arrange
            var command = CreateValidCommand();
            var reservation = (Reservation)Activator.CreateInstance(typeof(Reservation), nonPublic: true)!;

            _cacheMock
                .Setup(x => x.HasActiveReservationAsync(command.CustomerId, command.OfferId))
                .ReturnsAsync(true);

            _reservationRepoMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Reservation>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(reservation);

            _hashIdMock
                .Setup(x => x.Encode(It.IsAny<int>()))
                .Returns("hashed_coupon_id");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be("hashed_coupon_id");

            // Verify Orchestration
            _couponRepoMock.Verify(x => x.AddAsync(It.IsAny<Coupon>(), It.IsAny<CancellationToken>()), Times.Once);
            _reservationRepoMock.Verify(x => x.Delete(reservation), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _cacheMock.Verify(x => x.RemoveReservationAsync(command.CustomerId, command.OfferId), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Paths

        [Fact]
        public async Task Handle_NoActiveCacheReservation_ShouldThrowDomainValidationException()
        {
            // Arrange
            var command = CreateValidCommand();

            _cacheMock
                .Setup(x => x.HasActiveReservationAsync(command.CustomerId, command.OfferId))
                .ReturnsAsync(false);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Reservation.Expired);
        }

        [Fact]
        public async Task Handle_ReservationMissingInDb_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = CreateValidCommand();

            _cacheMock
                .Setup(x => x.HasActiveReservationAsync(command.CustomerId, command.OfferId))
                .ReturnsAsync(true);

            _reservationRepoMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Reservation>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Reservation?)null);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage($"*{nameof(Reservation)}*");
        }

        #endregion

        #region Helpers

        private PurchaseOfferCommand CreateValidCommand() =>
            new PurchaseOfferCommand(
                OfferId: 1,
                CustomerId: 1,
                CardName: "John Doe",
                CardNumber: "4242424242424242",
                ExpiryDate: "12/26",
                Cvc: "123"
            );

        #endregion
    }
}