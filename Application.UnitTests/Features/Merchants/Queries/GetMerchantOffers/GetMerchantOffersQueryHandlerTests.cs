using Application.Common.Mappings;
using Application.Common.Models;
using Application.Features.Merchants.Queries.GetMerchantOffers;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Domain.Models;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetMerchantOffersQueryHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly GetMerchantOffersQueryHandler _handler;

        public GetMerchantOffersQueryHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _hashIdMock = new Mock<IHashIdService>();

            // Setup HashIdService to return ID as string for the mapping logic
            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>()))
                       .Returns((int id) => id.ToString());

            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new GetMerchantOffersQueryHandler(_offerRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ValidQuery_ShouldMapParametersFetchDataAndReturnPaginatedDtos()
        {
            // Arrange
            var query = new GetMerchantOffersQuery(
                MerchantId: 1,
                SearchTerm: "Summer",
                Status: nameof(OfferStatus.Active),
                PageNumber: 2,
                PageSize: 5);

            var expectedStatus = OfferStatus.Active;

            var mockOffers = new List<Offer>
            {
                CreateMockOffer(1, "Summer Sale 1", 10.00m),
                CreateMockOffer(2, "Summer Sale 2", 15.00m)
            };

            var pagedResult = new PaginatedList<Offer>(mockOffers, count: 12, pageNumber: 2, pageSize: 5);

            _offerRepositoryMock
                .Setup(x => x.SearchOffersAsync(It.IsAny<OfferSearchParameters>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(12);
            result.PageNumber.Should().Be(2);

            result.Items.Should().HaveCount(2);
            result.Items[0].OfferId.Should().Be("1"); // Verified via the HashId mock
            result.Items[0].Title.Should().Be("Summer Sale 1");

            _offerRepositoryMock.Verify(x => x.SearchOffersAsync(
                It.Is<OfferSearchParameters>(p =>
                    p.MerchantId == query.MerchantId &&
                    p.SearchTerm == query.SearchTerm &&
                    p.Status == expectedStatus),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        #region Helpers

        private static Offer CreateMockOffer(int offerId, string title, decimal originalPrice)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;

            offer.SetPrivateProperty(nameof(Offer.OfferId), offerId);
            offer.SetPrivateProperty(nameof(Offer.Title), title);
            offer.SetPrivateProperty(nameof(Offer.OriginalPrice), originalPrice);
            offer.SetPrivateProperty(nameof(Offer.Status), OfferStatus.Active); // Passing Enum directly

            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), 10);
            inventory.SetPrivateProperty(nameof(OfferInventory.InitialCouponsCount), 20);

            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        #endregion
    }
}