using Application.Features.Offers.Commands.DeleteOffer;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Offers.Commands.DeleteOffer
{
    public class DeleteOfferCommandHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly DeleteOfferCommandHandler _handler;

        public DeleteOfferCommandHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _handler = new DeleteOfferCommandHandler(_offerRepositoryMock.Object);
        }

        #region Branch Coverage: Success Path

        [Fact]
        public async Task Handle_ValidRequest_ShouldCallSoftDelete()
        {
            // Arrange
            var command = new DeleteOfferCommand(OfferId: 1, MerchantId: 10);
            var offer = CreateMockOffer(offerId: 1, merchantId: 10, soldCoupons: 0);

            _offerRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _offerRepositoryMock.Verify(x => x.SoftDeleteAsync(command.OfferId, It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Paths

        [Fact]
        public async Task Handle_OfferNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new DeleteOfferCommand(OfferId: 99, MerchantId: 10);

            _offerRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Offer?)null);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage($"*{nameof(Offer)}*");
        }

        [Fact]
        public async Task Handle_MerchantMismatch_ShouldThrowUnauthorizedAccessException()
        {
            // Arrange
            var command = new DeleteOfferCommand(OfferId: 1, MerchantId: 10);
            var offer = CreateMockOffer(offerId: 1, merchantId: 99, soldCoupons: 0); // Owned by Merchant 99

            _offerRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage(DomainErrors.Offer.DeleteOfferPermission);
        }

        [Fact]
        public async Task Handle_OfferWithSales_ShouldThrowDomainValidationException()
        {
            // Arrange
            var command = new DeleteOfferCommand(OfferId: 1, MerchantId: 10);
            var offer = CreateMockOffer(offerId: 1, merchantId: 10, soldCoupons: 5); // Has sales

            _offerRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Offer.DeleteSoldOffer);
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(int offerId, int merchantId, int soldCoupons)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;

            offer.SetPrivateProperty(nameof(Offer.OfferId), offerId);
            offer.SetPrivateProperty(nameof(Offer.MerchantId), merchantId);

            // Setup Inventory for EnsureCanDelete() check
            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;

            // Initial 10, Sold X -> Available = 10 - X
            inventory.SetPrivateProperty(nameof(OfferInventory.InitialCouponsCount), 10);
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), 10 - soldCoupons);

            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        #endregion
    }
}