using Application.Features.Offers.Commands.EndOfferEarly;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;
using Xunit;

namespace Application.UnitTests.Features.Offers.Commands.EndOfferEarly
{
    public class EndOfferEarlyCommandHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly EndOfferEarlyCommandHandler _handler;

        public EndOfferEarlyCommandHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _handler = new EndOfferEarlyCommandHandler(_offerRepositoryMock.Object);
        }

        #region Branch Coverage: Success Path

        [Fact]
        public async Task Handle_ValidRequest_ShouldCallRepositoryEndEarly()
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: 10);
            var offer = CreateMockOffer(offerId: 1, merchantId: 10, status: OfferStatus.Active);

            _offerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _offerRepositoryMock.Verify(x => x.EndEarlyAsync(command.OfferId, It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Paths

        [Fact]
        public async Task Handle_OfferNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 99, MerchantId: 10);

            _offerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>()))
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
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: 10);
            var offer = CreateMockOffer(offerId: 1, merchantId: 99, status: OfferStatus.Active); // Owned by Merchant 99

            _offerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage(DomainErrors.Offer.DeleteOfferPermission);
        }

        [Fact]
        public async Task Handle_InvalidStatusForEndEarly_ShouldThrowDomainValidationException()
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: 10);

            // Only Active or Pending can be ended early. Expired is invalid.
            var offer = CreateMockOffer(offerId: 1, merchantId: 10, status: OfferStatus.Expired);

            _offerRepositoryMock
                .Setup(x => x.GetByIdAsync(command.OfferId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage(DomainErrors.Offer.EndEarlyInvalidStatus);
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(int offerId, int merchantId, OfferStatus status)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;

            offer.SetPrivateProperty(nameof(Offer.OfferId), offerId);
            offer.SetPrivateProperty(nameof(Offer.MerchantId), merchantId);
            offer.SetPrivateProperty(nameof(Offer.Status), status);

            return offer;
        }

        #endregion
    }
}