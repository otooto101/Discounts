using Application.Common.Mappings;
using Application.Features.Offers.Queries.GetOfferDetails;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Offers.Queries.GetOfferDetails
{
    public class GetOfferDetailsQueryHandlerTests
    {
        private readonly Mock<IOfferRepository> _repositoryMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly GetOfferDetailsQueryHandler _handler;

        public GetOfferDetailsQueryHandlerTests()
        {
            _repositoryMock = new Mock<IOfferRepository>();
            _hashIdMock = new Mock<IHashIdService>();

            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>())).Returns((int id) => $"hashed_{id}");
            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new GetOfferDetailsQueryHandler(_repositoryMock.Object);
        }

        #region Branch Coverage: Success Path

        [Fact]
        public async Task Handle_ExistingOffer_ShouldReturnMappedOfferDetailsDto()
        {
            // Arrange
            var offerId = 42;
            var query = new GetOfferDetailsQuery(offerId);
            var offer = CreateMockOffer(offerId, "Tech Deal");

            _repositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(offer);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.OfferId.Should().Be("hashed_42");
            result.Title.Should().Be("Tech Deal");
            result.CategoryName.Should().Be("Electronics");
            result.MerchantName.Should().Be("Oto Corp");
            result.AvailableCoupons.Should().Be(15);
            result.DiscountPercentage.Should().Be(20); // (100-80)/100

            _repositoryMock.Verify(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Paths

        [Fact]
        public async Task Handle_NonExistentOffer_ShouldThrowNotFoundException()
        {
            // Arrange
            var query = new GetOfferDetailsQuery(999);

            _repositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Offer?)null);

            // Act
            var act = async () => await _handler.Handle(query, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage($"*{nameof(Offer)}*");
        }

        #endregion

        #region Helpers

        private static Offer CreateMockOffer(int id, string title)
        {
            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;

            offer.SetPrivateProperty(nameof(Offer.OfferId), id);
            offer.SetPrivateProperty(nameof(Offer.Title), title);
            offer.SetPrivateProperty(nameof(Offer.Description), "High-quality tech discount.");
            offer.SetPrivateProperty(nameof(Offer.OriginalPrice), 100m);
            offer.SetPrivateProperty(nameof(Offer.DiscountedPrice), 80m);
            offer.SetPrivateProperty(nameof(Offer.EndDate), DateTime.UtcNow.AddDays(7));

            // Mocking Navigation Properties for Mapping Verification
            var category = (Category)Activator.CreateInstance(typeof(Category), nonPublic: true)!;
            category.SetPrivateProperty(nameof(Category.Name), "Electronics");
            offer.SetPrivateProperty(nameof(Offer.Category), category);

            var merchant = (Merchant)Activator.CreateInstance(typeof(Merchant), nonPublic: true)!;
            merchant.SetPrivateProperty(nameof(Merchant.CompanyName), "Oto Corp");
            offer.SetPrivateProperty(nameof(Offer.Merchant), merchant);

            var inventory = (OfferInventory)Activator.CreateInstance(typeof(OfferInventory), nonPublic: true)!;
            inventory.SetPrivateProperty(nameof(OfferInventory.AvailableCouponsCount), 15);
            offer.SetPrivateProperty(nameof(Offer.Inventory), inventory);

            return offer;
        }

        #endregion
    }
}