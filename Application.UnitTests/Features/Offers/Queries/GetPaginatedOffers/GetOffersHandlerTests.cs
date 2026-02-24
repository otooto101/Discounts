using Application.Common.Mappings;
using Application.Common.Models;
using Application.Features.Offers.Queries.GetPaginatedOffers;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Models;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Offers.Queries.GetPaginatedOffers
{
    public class GetOffersHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly GetOffersHandler _handler;

        public GetOffersHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _hashIdMock = new Mock<IHashIdService>();

            // Setup Mapping with Mocked Hash Service
            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>())).Returns((int id) => $"hashed_{id}");
            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new GetOffersHandler(_offerRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ValidQuery_ShouldReturnMappedPaginatedList()
        {
            // Arrange
            var query = new GetOffersQuery
            {
                SearchTerm = "Pizza",
                PageNumber = 1,
                PageSize = 5,
                SortBy = OfferSortOption.PriceAsc
            };

            var mockOffer = CreateMockOffer(1, "Pizza Discount");
            var mockItems = new List<Offer> { mockOffer };

            var repositoryResult = new PaginatedList<Offer>(mockItems, count: 1, pageNumber: 1, pageSize: 5);

            _offerRepositoryMock
                .Setup(x => x.SearchOffersAsync(It.IsAny<OfferSearchParameters>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(repositoryResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(1);
            result.TotalCount.Should().Be(1);
            result.PageNumber.Should().Be(1);

            var mappedItem = result.Items.First();
            mappedItem.Title.Should().Be("Pizza Discount");
            mappedItem.OfferId.Should().Be("hashed_1");

            _offerRepositoryMock.Verify(x => x.SearchOffersAsync(It.IsAny<OfferSearchParameters>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        #region Helpers

        private static Offer CreateMockOffer(int id, string title)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), true)!;

            offer.SetPrivateProperty(nameof(Offer.OfferId), id);
            offer.SetPrivateProperty(nameof(Offer.Title), title);
            offer.SetPrivateProperty(nameof(Offer.OriginalPrice), 100m);
            offer.SetPrivateProperty(nameof(Offer.DiscountedPrice), 80m);

            var category = (Category)Activator.CreateInstance(typeof(Category), true)!;
            category.SetPrivateProperty(nameof(Category.Name), "Food");
            offer.SetPrivateProperty(nameof(Offer.Category), category);

            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), true)!;
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), 10);
            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        #endregion
    }
}