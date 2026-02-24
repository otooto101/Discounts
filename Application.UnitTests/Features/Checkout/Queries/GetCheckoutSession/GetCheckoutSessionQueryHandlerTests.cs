using FluentAssertions;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Enums;

namespace Application.UnitTests.Entities
{
    public class OfferTests
    {
        private readonly DateTime _validStartDate = DateTime.UtcNow.AddDays(1);
        private readonly DateTime _validEndDate = DateTime.UtcNow.AddDays(10);

        private Offer CreateValidOffer()
        {
            return new Offer(
                title: "Test Offer",
                description: "Test Description",
                originalPrice: 100m,
                discountedPrice: 80m,
                stock: 50,
                start: _validStartDate,
                end: _validEndDate,
                merchantId: 1,
                categoryId: 1
            );
        }

        [Fact]
        public void Constructor_WithValidData_ShouldCreatePendingOffer()
        {
            // Act
            var offer = CreateValidOffer();

            // Assert
            offer.Should().NotBeNull();
            offer.Title.Should().Be("Test Offer");
            offer.Status.Should().Be(OfferStatus.Pending);
            offer.Inventory.Should().NotBeNull();
            offer.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Theory]
        [InlineData("", 100, 80)] // Empty Title
        [InlineData("Title", -10, 80)] // Negative Original Price
        [InlineData("Title", 100, 150)] // Discounted price higher than original
        public void Constructor_WithInvalidData_ShouldThrowDomainValidationException(
            string title, decimal originalPrice, decimal discountedPrice)
        {
            // Act
            Action act = () => new Offer(title, "Desc", originalPrice, discountedPrice, 10, _validStartDate, _validEndDate, 1, 1);

            // Assert
            act.Should().Throw<DomainValidationException>();
        }

        [Fact]
        public void Constructor_WithInvalidDateRange_ShouldThrowDomainValidationException()
        {
            // Act
            Action act = () => new Offer("Title", "Desc", 100, 80, 10, _validEndDate, _validStartDate, 1, 1);

            // Assert
            act.Should().Throw<DomainValidationException>();
        }

        [Fact]
        public void Approve_WhenStatusIsPending_ShouldChangeStatusToActive()
        {
            // Arrange
            var offer = CreateValidOffer();

            // Act
            offer.Approve();

            // Assert
            offer.Status.Should().Be(OfferStatus.Active);
            offer.RejectionReason.Should().BeNull();
        }

        [Fact]
        public void Approve_WhenStatusIsNotPending_ShouldThrowInvalidOfferStatusException()
        {
            // Arrange
            var offer = CreateValidOffer();
            offer.Approve();

            // Act
            Action act = () => offer.Approve();

            // Assert
            act.Should().Throw<InvalidOfferStatusException>();
        }

        [Fact]
        public void Reject_WhenStatusIsPendingAndReasonProvided_ShouldChangeStatusToRejected()
        {
            // Arrange
            var offer = CreateValidOffer();
            var reason = "Price is too high";

            // Act
            offer.Reject(reason);

            // Assert
            offer.Status.Should().Be(OfferStatus.Rejected);
            offer.RejectionReason.Should().Be(reason);
        }

        [Fact]
        public void Reject_WithEmptyReason_ShouldThrowDomainValidationException()
        {
            // Arrange
            var offer = CreateValidOffer();

            // Act
            Action act = () => offer.Reject("");

            // Assert
            act.Should().Throw<DomainValidationException>();
        }

        [Fact]
        public void Expire_WhenStatusIsActiveAndPastEndDate_ShouldChangeStatusToExpired()
        {
            // Arrange
            var pastStartDate = DateTime.UtcNow.AddDays(-10);
            var pastEndDate = DateTime.UtcNow.AddDays(-1);
            var offer = new Offer("Title", "Desc", 100, 80, 10, pastStartDate, pastEndDate, 1, 1);
            offer.Approve();

            // Act
            offer.Expire();

            // Assert
            offer.Status.Should().Be(OfferStatus.Expired);
        }

        [Fact]
        public void Expire_WhenBeforeEndDate_ShouldThrowDomainValidationException()
        {
            // Arrange
            var offer = CreateValidOffer();
            offer.Approve();

            // Act
            Action act = () => offer.Expire();

            // Assert
            act.Should().Throw<DomainValidationException>();
        }

        [Fact]
        public void ReserveCoupon_WhenActiveAndInStock_ShouldNotThrow()
        {
            // Arrange
            var pastStartDate = DateTime.UtcNow.AddDays(-1);
            var futureEndDate = DateTime.UtcNow.AddDays(10);
            var offer = new Offer("Title", "Desc", 100, 80, 10, pastStartDate, futureEndDate, 1, 1);
            offer.Approve();

            // Act
            Action act = () => offer.ReserveCoupon();

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void ReserveCoupon_WhenExpired_ShouldThrowOfferExpiredException()
        {
            // Arrange
            var pastStartDate = DateTime.UtcNow.AddDays(-10);
            var pastEndDate = DateTime.UtcNow.AddDays(-1);
            var offer = new Offer("Title", "Desc", 100, 80, 10, pastStartDate, pastEndDate, 1, 1);
            offer.Approve();

            // Act
            Action act = () => offer.ReserveCoupon();

            // Assert
            act.Should().Throw<OfferExpiredException>();
        }

        [Fact]
        public void EnsureCanDelete_WithSoldCoupons_ShouldThrowDomainValidationException()
        {
            // Arrange
            var pastStartDate = DateTime.UtcNow.AddDays(-1);
            var futureEndDate = DateTime.UtcNow.AddDays(10);
            var offer = new Offer("Title", "Desc", 100, 80, 10, pastStartDate, futureEndDate, 1, 1);
            offer.Approve();
            offer.ReserveCoupon();

            // Act
            Action act = () => offer.EnsureCanDelete();

            // Assert
            act.Should().Throw<DomainValidationException>();
        }
    }
}