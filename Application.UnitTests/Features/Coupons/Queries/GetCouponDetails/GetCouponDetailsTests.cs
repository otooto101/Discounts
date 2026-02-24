using Application.Common.Mappings;
using Application.Features.Coupons.Queries.GetCouponDetails;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Coupons.Queries
{
    public class GetCouponDetailsTests
    {
        private readonly Mock<ICouponRepository> _couponRepositoryMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly GetCouponDetailsHandler _handler;
        private readonly GetCouponDetailsQueryValidator _validator;

        public GetCouponDetailsTests()
        {
            _couponRepositoryMock = new Mock<ICouponRepository>();
            _hashIdMock = new Mock<IHashIdService>();

            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>()))
                       .Returns((int id) => id.ToString());

            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new GetCouponDetailsHandler(_couponRepositoryMock.Object);
            _validator = new GetCouponDetailsQueryValidator();
        }

        #region Handler Tests

        [Fact]
        public async Task Handle_CouponExists_ShouldReturnMappedDto()
        {
            // Arrange
            var query = new GetCouponDetailsQuery(123, 456);

            var coupon = CreateMockCoupon(123);

            _couponRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Coupon>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(coupon);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.CouponId.Should().Be("123");
            result.OfferTitle.Should().Be("Test Offer");
            result.MerchantName.Should().Be("Test Merchant");

            _couponRepositoryMock.Verify(x => x.FirstOrDefaultAsync(
                It.IsAny<ISpecification<Coupon>>(),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        #endregion

        #region Helpers

        private static Coupon CreateMockCoupon(int couponId)
        {
            var coupon = (Coupon)Activator.CreateInstance(typeof(Coupon), nonPublic: true)!;
            coupon.SetPrivateProperty(nameof(Coupon.CouponId), couponId);
            coupon.SetPrivateProperty(nameof(Coupon.Code), "ABC-123");
            coupon.SetPrivateProperty(nameof(Coupon.Status), CouponStatus.Active);

            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;
            offer.SetPrivateProperty(nameof(Offer.Title), "Test Offer");
            offer.SetPrivateProperty(nameof(Offer.EndDate), DateTime.UtcNow.AddDays(7));
            offer.SetPrivateProperty(nameof(Offer.DiscountedPrice), 50.00m);

            var merchant = (Merchant)Activator.CreateInstance(typeof(Merchant), nonPublic: true)!;
            merchant.SetPrivateProperty(nameof(Merchant.CompanyName), "Test Merchant");

            offer.SetPrivateProperty(nameof(Offer.Merchant), merchant);
            coupon.SetPrivateProperty(nameof(Coupon.Offer), offer);

            return coupon;
        }

        #endregion
    }
}