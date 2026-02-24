using Application.Common.Dtos;
using Application.Common.Mappings;
using Application.Features.Offers.Queries.GetActiveOffersDashboard;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Offers.Queries.GetActiveOffersDashboard
{
    public class GetActiveOffersDashboardQueryHandlerTests
    {
        private readonly Mock<IParallelTaskRunner> _parallelRunnerMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly GetActiveOffersDashboardQueryHandler _handler;

        public GetActiveOffersDashboardQueryHandlerTests()
        {
            _parallelRunnerMock = new Mock<IParallelTaskRunner>();
            _hashIdMock = new Mock<IHashIdService>();

            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>())).Returns((int id) => $"hashed_{id}");
            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new GetActiveOffersDashboardQueryHandler(_parallelRunnerMock.Object);
        }

        [Fact]
        public async Task Handle_ValidRequest_ShouldReturnMappedDashboardDto()
        {
            // Arrange
            var query = new GetActiveOffersDashboardQuery(CategoryName: "Electronics");

            // Setup common category for all mock data
            var mockCategory = new Category("Electronics");
            mockCategory.SetPrivateProperty(nameof(Category.CategoryId), 1);

            var mockCategories = new List<Category> { mockCategory };
            var mockOffers = new List<Offer>
            {
                CreateMockOffer(101, "Sale 1", 100m, 80m, stock: 10, category: mockCategory),
                CreateMockOffer(102, "Sale 2", 200m, 150m, stock: 5, category: mockCategory)
            };

            // Setup Parallel Runner for Categories
            _parallelRunnerMock
                .Setup(x => x.RunAsync<ICategoryRepository, IReadOnlyList<Category>>(
                    It.IsAny<Func<ICategoryRepository, Task<IReadOnlyList<Category>>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockCategories);

            // Setup Parallel Runner for Offers
            _parallelRunnerMock
                .Setup(x => x.RunAsync<IOfferRepository, IReadOnlyList<Offer>>(
                    It.IsAny<Func<IOfferRepository, Task<IReadOnlyList<Offer>>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockOffers);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Categories.Should().HaveCount(1);
            result.Categories.First().Name.Should().Be("Electronics");

            result.Offers.Should().HaveCount(2);
            result.Offers.First().Title.Should().Be("Sale 1");
            result.Offers.First().DiscountPercentage.Should().Be(20); // (100-80)/100
            result.Offers.First().OfferId.Should().Be("hashed_101");

            // Verify Orchestration
            _parallelRunnerMock.Verify(x => x.RunAsync<ICategoryRepository, IReadOnlyList<Category>>(
                It.IsAny<Func<ICategoryRepository, Task<IReadOnlyList<Category>>>>(),
                It.IsAny<CancellationToken>()), Times.Once);

            _parallelRunnerMock.Verify(x => x.RunAsync<IOfferRepository, IReadOnlyList<Offer>>(
                It.IsAny<Func<IOfferRepository, Task<IReadOnlyList<Offer>>>>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        #region Helpers

        private static Offer CreateMockOffer(int id, string title, decimal original, decimal discounted, int stock, Category category)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;

            offer.SetPrivateProperty(nameof(Offer.OfferId), id);
            offer.SetPrivateProperty(nameof(Offer.Title), title);
            offer.SetPrivateProperty(nameof(Offer.OriginalPrice), original);
            offer.SetPrivateProperty(nameof(Offer.DiscountedPrice), discounted);

            offer.SetPrivateProperty(nameof(Offer.Category), category);

            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), stock);
            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        #endregion
    }
}