using Application.Features.Merchants.Queries.GetMerchantDashboard;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetMerchantDashboardHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly GetMerchantDashboardHandler _handler;

        public GetMerchantDashboardHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _handler = new GetMerchantDashboardHandler(_offerRepositoryMock.Object);
        }

        #region Branch Coverage: In-Memory Status Categorization

        [Fact]
        public async Task Handle_WithMixedOffers_ShouldCalculateCountsCorrectly()
        {
            // Arrange
            var query = new GetMerchantDashboardQuery(1);
            var tomorrow = DateTime.UtcNow.AddDays(1);
            var yesterday = DateTime.UtcNow.AddDays(-1);

            var mockOffers = new List<Offer>
            {
                // 1. Explicitly Active (Future EndDate) -> Active Count: 1
                CreateMockOffer(1, OfferStatus.Active, tomorrow),
                
                // 2. Explicitly Expired (Future EndDate, but manually expired) -> Expired Count: 1
                CreateMockOffer(2, OfferStatus.Expired, tomorrow),
                
                // 3. Implicitly Expired (Active Status, but past EndDate) -> Expired Count: 2
                CreateMockOffer(3, OfferStatus.Active, yesterday),
                
                // 4. Pending (Future EndDate) -> Pending Count: 1
                CreateMockOffer(4, OfferStatus.Pending, tomorrow),
                
                // 5. Rejected (Future EndDate) -> Rejected Count: 1
                CreateMockOffer(5, OfferStatus.Rejected, tomorrow)
            };

            _offerRepositoryMock
                .Setup(x => x.ListAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockOffers);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalOffers.Should().Be(5);

            // Verifying the precise LINQ branches executed in the handler
            result.ActiveOffers.Should().Be(1);
            result.ExpiredOffers.Should().Be(2); // One explicit, one implicit due to EndDate
            result.PendingOffers.Should().Be(1);
            result.RejectedOffers.Should().Be(1);

            // Verifying Mapping worked on the RecentOffers
            result.RecentOffers.Should().HaveCount(5);
            result.RecentOffers.Should().Contain(x => x.OfferId == "1"); // Mapster converts int ID to string DTO
        }

        #endregion

        #region Branch Coverage: Limitation and Empty States

        [Fact]
        public async Task Handle_WithMoreThanFiveOffers_ShouldTakeOnlyTopFiveRecent()
        {
            // Arrange
            var query = new GetMerchantDashboardQuery(1);
            var futureDate = DateTime.UtcNow.AddDays(1);

            var mockOffers = new List<Offer>();
            for (int i = 1; i <= 7; i++)
            {
                mockOffers.Add(CreateMockOffer(i, OfferStatus.Active, futureDate));
            }

            _offerRepositoryMock
                .Setup(x => x.ListAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockOffers);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.TotalOffers.Should().Be(7);
            result.ActiveOffers.Should().Be(7);

            // Verifying the `.Take(5)` limitation logic
            result.RecentOffers.Should().HaveCount(5);
        }

        [Fact]
        public async Task Handle_NoOffersFound_ShouldReturnZeroesAndEmptyList()
        {
            // Arrange
            var query = new GetMerchantDashboardQuery(1);

            _offerRepositoryMock
                .Setup(x => x.ListAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Offer>());

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.TotalOffers.Should().Be(0);
            result.ActiveOffers.Should().Be(0);
            result.ExpiredOffers.Should().Be(0);
            result.PendingOffers.Should().Be(0);
            result.RejectedOffers.Should().Be(0);
            result.RecentOffers.Should().BeEmpty();
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(int id, OfferStatus status, DateTime endDate)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;

            offer.SetPrivateProperty("OfferId", id);
            offer.SetPrivateProperty("Status", status);
            offer.SetPrivateProperty("EndDate", endDate);

            // Supplying dummy values for Mapster so it doesn't throw null references on mapping
            offer.SetPrivateProperty("Title", $"Test Offer {id}");
            offer.SetPrivateProperty("ImageFile", "test.png");

            return offer;
        }

        #endregion
    }
}