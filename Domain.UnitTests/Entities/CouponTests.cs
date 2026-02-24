using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using TestUtilities.Extensions;

namespace Domain.UnitTests.Entities
{
    public class CouponTests
    {
        private const int ValidCustomerId = 1;
        private const int ValidOfferId = 100;

        #region Constructor & Boundary Tests

        [Fact]
        public void Constructor_GivenValidData_ShouldInitializeCorrectly()
        {
            // Act
            var coupon = new Coupon(ValidCustomerId, ValidOfferId);

            // Assert
            coupon.CustomerId.Should().Be(ValidCustomerId);
            coupon.OfferId.Should().Be(ValidOfferId);
            coupon.Status.Should().Be(CouponStatus.Active);
            coupon.PurchasedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
            coupon.Code.Should().MatchRegex(@"^[A-Z2-9]{3}-[A-Z2-9]{3}$");
        }

        [Theory]
        [InlineData(0, ValidOfferId, DomainErrors.Coupon.InvalidCustomerId)]
        [InlineData(-1, ValidOfferId, DomainErrors.Coupon.InvalidCustomerId)]
        [InlineData(ValidCustomerId, 0, DomainErrors.Coupon.InvalidOfferId)]
        public void Constructor_GivenInvalidIds_ShouldThrowDomainValidationException(int customerId, int offerId, string expectedMessage)
        {
            // Act
            Action act = () => new Coupon(customerId, offerId);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);
        }

        [Fact]
        public void Constructor_GivenMinimumValidId_ShouldPass()
        {
            var coupon = new Coupon(1, 1);
            coupon.CustomerId.Should().Be(1);
        }

        #endregion

        #region State Machine (Redeem) Tests

        [Fact]
        public void Redeem_WhenActiveAndOfferValid_ShouldTransitionToRedeemed()
        {
            // Arrange
            var coupon = new Coupon(ValidCustomerId, ValidOfferId);

            // Act
            coupon.Redeem();

            // Assert
            coupon.Status.Should().Be(CouponStatus.Redeemed);
            coupon.RedeemedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
        }

        [Fact]
        public void Redeem_WhenAlreadyRedeemed_ShouldThrowAndIdentifyUsageDate()
        {
            // Arrange
            var coupon = new Coupon(ValidCustomerId, ValidOfferId);
            coupon.Redeem();

            // Act
            Action act = () => coupon.Redeem();

            // Assert
            var expectedMessage = string.Format(DomainErrors.Coupon.AlreadyRedeemedTemplate, coupon.Code, coupon.RedeemedAt);
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);
        }

        [Fact]
        public void Redeem_WhenOfferIsExpired_ShouldSetStatusToExpiredAndThrow()
        {
            // Arrange
            var coupon = new Coupon(ValidCustomerId, ValidOfferId);
            var expiredOffer = CreateExpiredOffer(secondsAgo: 1);

            coupon.SetPrivateProperty(nameof(Coupon.Offer), expiredOffer);

            // Act
            Action act = () => coupon.Redeem();

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Coupon.OfferExpired);
            coupon.Status.Should().Be(CouponStatus.Expired);
        }

        [Fact]
        public void Redeem_WhenCouponIsAlreadyExpired_ShouldThrowDirectly()
        {
            // Arrange
            var coupon = new Coupon(ValidCustomerId, ValidOfferId);
            coupon.SetPrivateProperty(nameof(Coupon.Status), CouponStatus.Expired);

            // Act
            Action act = () => coupon.Redeem();

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Coupon.CouponExpired);
        }

        [Fact]
        public void Redeem_WhenOfferExpiresInOneSecond_ShouldSucceed()
        {
            // Arrange
            var coupon = new Coupon(ValidCustomerId, ValidOfferId);
            var validOffer = CreateValidOffer(secondsRemaining: 1);

            coupon.SetPrivateProperty(nameof(Coupon.Offer), validOffer);

            // Act
            coupon.Redeem();

            // Assert
            coupon.Status.Should().Be(CouponStatus.Redeemed);
        }

        #endregion

        #region Helpers

        private Offer CreateExpiredOffer(int secondsAgo)
        {
            return new Offer("Title", "Desc", 100, 50, 10,
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow.AddSeconds(-secondsAgo), 1, 1);
        }

        private Offer CreateValidOffer(int secondsRemaining)
        {
            return new Offer("Title", "Desc", 100, 50, 10,
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow.AddSeconds(secondsRemaining), 1, 1);
        }

        #endregion
    }
}