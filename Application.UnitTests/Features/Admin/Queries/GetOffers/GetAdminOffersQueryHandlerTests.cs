using Application.Common.Models;
using Application.Features.Admin.Queries.GetOffers;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Domain.Models;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Admin.Queries.GetOffers
{
    public class GetAdminOffersQueryHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepoMock;
        private readonly GetAdminOffersQueryHandler _handler;

        public GetAdminOffersQueryHandlerTests()
        {
            _offerRepoMock = new Mock<IOfferRepository>();
            _handler = new GetAdminOffersQueryHandler(_offerRepoMock.Object);
        }

        [Fact]
        public async Task Handle_ValidQuery_ShouldOverrideParamsAndReturnPaginatedList()
        {
            // Arrange
            var query = new GetAdminOffersQuery("laptop", OfferStatus.Pending, 2, 20);
            var ct = CancellationToken.None;

            var offer = new Offer("Laptop Sale", "Desc", 1000m, 800m, 10,
                DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 1, 1);

            var expectedItems = new List<Offer> { offer };

            // Constructor: (items, count, pageNumber, pageSize)
            // 50 total items, currently on page 2, 20 items per page
            var repoResult = new PaginatedList<Offer>(expectedItems, 50, 2, 20);

            _offerRepoMock
                .Setup(x => x.SearchOffersAsync(It.Is<OfferSearchParameters>(p =>
                    p.SearchTerm == "laptop" &&
                    p.Status == OfferStatus.Pending &&
                    p.PageNumber == 2 &&
                    p.PageSize == 20 &&
                    p.MerchantId == null &&
                    p.IncludeExpired == true),
                    ct))
                .ReturnsAsync(repoResult);

            // Act
            var result = await _handler.Handle(query, ct);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(50);
            result.PageNumber.Should().Be(2);

            // Verifying the internal math of PaginatedList
            result.TotalPages.Should().Be(3); // Math.Ceiling(50 / 20.0) = 3
            result.HasPreviousPage.Should().BeTrue(); // Page 2 > 1
            result.HasNextPage.Should().BeTrue(); // Page 2 < TotalPages (3)

            result.Items.Should().NotBeNull();
            result.Items.Should().HaveCount(1);

            _offerRepoMock.Verify(x => x.SearchOffersAsync(It.IsAny<OfferSearchParameters>(), ct), Times.Once);
        }

        [Fact]
        public async Task Handle_WhenNoOffersFound_ShouldReturnEmptyPaginatedList()
        {
            // Arrange
            var query = new GetAdminOffersQuery(); // Defaults: PageNumber 1, PageSize 10
            var ct = CancellationToken.None;

            var emptyRepoResult = new PaginatedList<Offer>(new List<Offer>(), 0, 1, 10);

            _offerRepoMock
                .Setup(x => x.SearchOffersAsync(It.IsAny<OfferSearchParameters>(), ct))
                .ReturnsAsync(emptyRepoResult);

            // Act
            var result = await _handler.Handle(query, ct);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(0);
            result.TotalPages.Should().Be(0);

            // Verifying boundary booleans
            result.HasPreviousPage.Should().BeFalse();
            result.HasNextPage.Should().BeFalse();

            result.Items.Should().BeEmpty();
        }
    }
}