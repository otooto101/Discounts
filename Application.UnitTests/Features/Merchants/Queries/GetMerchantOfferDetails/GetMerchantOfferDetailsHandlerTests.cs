using Application.Common.Mappings;
using Application.Features.Merchants.Queries.GetMerchantOfferDetails;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetMerchantOfferDetailsHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly GetMerchantOfferDetailsHandler _handler;

        public GetMerchantOfferDetailsHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();

            var hashIdMock = new Mock<IHashIdService>();

            hashIdMock.Setup(x => x.Encode(It.IsAny<int>()))
                      .Returns((int id) => id.ToString());

            MappingConfig.Configure(hashIdMock.Object);

            _handler = new GetMerchantOfferDetailsHandler(_offerRepositoryMock.Object);
        }

        #region Branch Coverage: Success & Mapping

        [Fact]
        public async Task Handle_OfferExists_ShouldReturnMappedDtoWithCalculatedProperties()
        {
            // Arrange
            var query = new GetMerchantOfferDetailsQuery(OfferId: 1, MerchantId: 100);
            var expectedEndDate = DateTime.UtcNow.AddDays(-1); // Intentionally set to past to test IsExpired

            var offer = CreateMockOffer(
                offerId: 1,
                title: "Test Offer",
                status: OfferStatus.Active,
                endDate: expectedEndDate,
                initialCoupons: 100,
                availableCoupons: 60);

            _offerRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();

            result.OfferId.Should().Be("1");
            result.Title.Should().Be("Test Offer");

            // Validate DTO Calculated Properties
            result.SoldCouponsCount.Should().Be(40); // 100 Initial - 60 Available
            result.IsExpired.Should().BeTrue();      // Because EndDate is in the past, even if Status is Active

            _offerRepositoryMock.Verify(x => x.FirstOrDefaultAsync(
                It.Is<ISpecification<Offer>>(s => s != null),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        #endregion

        #region Branch Coverage: Not Found Path

        [Fact]
        public async Task Handle_OfferDoesNotExist_ShouldThrowNotFoundException()
        {
            // Arrange
            var query = new GetMerchantOfferDetailsQuery(OfferId: 999, MerchantId: 100);

            _offerRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Offer?)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

            // Assert
            var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Offer));

            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage(expectedMessage);
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(
            int offerId,
            string title,
            OfferStatus status,
            DateTime endDate,
            int initialCoupons,
            int availableCoupons)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;
            offer.SetPrivateProperty(nameof(Offer.OfferId), offerId);
            offer.SetPrivateProperty(nameof(Offer.Title), title);
            offer.SetPrivateProperty(nameof(Offer.Status), status);
            offer.SetPrivateProperty(nameof(Offer.EndDate), endDate);

            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;

            // Set the counts on the inventory object
            inventory.SetPrivateProperty(nameof(OfferInventory.InitialCouponsCount), initialCoupons);
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), availableCoupons);

            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        #endregion
    }
}