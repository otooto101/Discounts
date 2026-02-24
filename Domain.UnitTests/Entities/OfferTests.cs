using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Models;
using FluentAssertions;
using TestUtilities.Extensions;

namespace Domain.UnitTests.Entities
{
    public class OfferTests
    {
        private const int ValidMerchantId = 1;
        private const int ValidCategoryId = 1;

        #region Constructor & Validation Tests

        [Fact]
        public void Constructor_GivenValidData_ShouldInitializeInPendingState()
        {
            var start = DateTime.UtcNow.AddDays(1);
            var end = DateTime.UtcNow.AddDays(10);

            var offer = new Offer("Title", "Desc", 100m, 50m, 10, start, end, ValidMerchantId, ValidCategoryId, "image.png");

            offer.Status.Should().Be(OfferStatus.Pending);
            offer.ImageFile.Should().Be("image.png");
            offer.Inventory.Should().NotBeNull();
            offer.Inventory.InitialCouponsCount.Should().Be(10);
        }

        [Theory]
        [MemberData(nameof(GetInvalidOfferData))]
        public void Constructor_GivenInvalidData_ShouldThrowDomainValidationException(
            string title, decimal original, decimal discount, string expectedError)
        {
            var start = DateTime.UtcNow.AddDays(1);
            var end = DateTime.UtcNow.AddDays(2);

            Action act = () => new Offer(title, "Desc", original, discount, 10, start, end, ValidMerchantId, ValidCategoryId);

            act.Should().Throw<DomainValidationException>().WithMessage(expectedError);
        }

        public static IEnumerable<object[]> GetInvalidOfferData()
        {
            yield return new object[] { "", 100m, 80m, DomainErrors.Offer.TitleRequired };
            yield return new object[] { "Title", 0m, 80m, DomainErrors.Offer.PricePositive };
            yield return new object[] { "Title", 100m, 120m, DomainErrors.Offer.DiscountTooHigh };
        }

        // --- MISSING BRANCH FIX 1: Date Range Validation ---
        [Fact]
        public void Constructor_WhenStartDateIsAfterEndDate_ShouldThrowDomainValidationException()
        {
            var start = DateTime.UtcNow.AddDays(5);
            var end = DateTime.UtcNow.AddDays(1); // Invalid: End is before Start

            Action act = () => new Offer("Title", "Desc", 100m, 50m, 10, start, end, ValidMerchantId, ValidCategoryId);

            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Offer.InvalidDateRange);
        }

        #endregion

        #region State Transition Tests (Approve / Reject / Expire)

        [Fact]
        public void Approve_WhenPending_ShouldBecomeActive()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();
            offer.Status.Should().Be(OfferStatus.Active);
        }

        [Fact]
        public void Approve_WhenNotPending_ShouldThrowInvalidOfferStatusException()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();

            Action act = () => offer.Approve();

            var expectedMsg = string.Format(DomainErrors.Offer.InvalidStatusTemplate, "Approve", OfferStatus.Active);
            act.Should().Throw<InvalidOfferStatusException>().WithMessage(expectedMsg);
        }

        [Fact]
        public void Reject_WhenPending_ShouldSetStatusAndReason()
        {
            var offer = CreateValidPendingOffer();
            var reason = "Price is too high";

            offer.Reject(reason);

            offer.Status.Should().Be(OfferStatus.Rejected);
            offer.RejectionReason.Should().Be(reason);
        }

        [Fact]
        public void Reject_WhenNotPending_ShouldThrowInvalidOfferStatusException()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve(); // State is now Active

            Action act = () => offer.Reject("Reason");

            var expectedMsg = string.Format(DomainErrors.Offer.InvalidStatusTemplate, "Reject", OfferStatus.Active);
            act.Should().Throw<InvalidOfferStatusException>().WithMessage(expectedMsg);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Reject_WhenReasonIsEmpty_ShouldThrowDomainValidationException(string emptyReason)
        {
            var offer = CreateValidPendingOffer();

            Action act = () => offer.Reject(emptyReason);

            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Offer.RejectionReasonRequired);
        }

        [Fact]
        public void Expire_WhenValid_ShouldSetStatusToExpired()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();
            offer.SetPrivateProperty(nameof(Offer.EndDate), DateTime.UtcNow.AddDays(-1)); // Move end date to past

            offer.Expire();

            offer.Status.Should().Be(OfferStatus.Expired);
        }

        [Fact]
        public void Expire_WhenNotActive_ShouldThrowInvalidOfferStatusException()
        {
            var offer = CreateValidPendingOffer(); // State is Pending

            Action act = () => offer.Expire();

            var expectedMsg = string.Format(DomainErrors.Offer.InvalidStatusTemplate, "Expire", OfferStatus.Pending);
            act.Should().Throw<InvalidOfferStatusException>().WithMessage(expectedMsg);
        }

        [Fact]
        public void Expire_WhenDateHasNotReached_ShouldThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();

            Action act = () => offer.Expire();

            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Offer.CannotExpireYet);
        }

        #endregion

        #region Temporal & Edit Window Tests

        [Fact]
        public void UpdateDetails_InsideEditWindow_WithImage_ShouldUpdateAll()
        {
            var offer = CreateValidPendingOffer();
            var updateModel = new OfferUpdateModel
            {
                Title = "Updated Title",
                OriginalPrice = 100m,
                DiscountedPrice = 50m,
                Stock = 20,
                StartDate = DateTime.UtcNow.AddDays(2),
                EndDate = DateTime.UtcNow.AddDays(15),
                ImageFileName = "new_image.png"
            };

            offer.UpdateDetails(updateModel, allowedEditHours: 24);

            offer.Title.Should().Be("Updated Title");
            offer.ImageFile.Should().Be("new_image.png");
            offer.Inventory.InitialCouponsCount.Should().Be(20);
        }

        [Fact]
        public void UpdateDetails_InsideEditWindow_WithoutImage_ShouldNotOverwriteImage()
        {
            var offer = new Offer("Title", "Desc", 100m, 50m, 10, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(10), 1, 1, "original.png");
            var updateModel = new OfferUpdateModel
            {
                Title = "Updated Title",
                OriginalPrice = 100m,
                DiscountedPrice = 50m,
                Stock = 20,
                StartDate = DateTime.UtcNow.AddDays(2),
                EndDate = DateTime.UtcNow.AddDays(15),
                ImageFileName = ""
            };

            offer.UpdateDetails(updateModel, allowedEditHours: 24);

            offer.ImageFile.Should().Be("original.png");
        }

        [Fact]
        public void UpdateDetails_WhenInventoryIsNull_ShouldNotThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.SetPrivateProperty(nameof(Offer.Inventory), null); // Wipe inventory

            var updateModel = new OfferUpdateModel { Title = "Title", OriginalPrice = 100m, DiscountedPrice = 50m, Stock = 20, StartDate = DateTime.UtcNow.AddDays(2), EndDate = DateTime.UtcNow.AddDays(15) };

            var exception = Record.Exception(() => offer.UpdateDetails(updateModel, 24));
            exception.Should().BeNull();
        }

        [Fact]
        public void UpdateDetails_OutsideEditWindow_ShouldThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.SetPrivateProperty(nameof(Offer.CreatedAt), DateTime.UtcNow.AddHours(-48));
            var updateModel = new OfferUpdateModel { Title = "Late Update" };

            Action act = () => offer.UpdateDetails(updateModel, allowedEditHours: 24);

            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Offer.EditWindowExpired);
        }

        #endregion

        #region Reservation & Deletion Logic

        [Fact]
        public void EnsureCanReserve_WhenNotActive_ShouldThrow()
        {
            var offer = CreateValidPendingOffer(); // Status is Pending

            Action act = () => offer.EnsureCanReserve();

            var expectedMsg = string.Format(DomainErrors.Offer.InvalidStatusTemplate, "Reserve", OfferStatus.Pending);
            act.Should().Throw<InvalidOfferStatusException>().WithMessage(expectedMsg);
        }

        [Fact]
        public void EnsureCanReserve_WhenExpiredDate_ShouldThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();
            offer.SetPrivateProperty(nameof(Offer.EndDate), DateTime.UtcNow.AddDays(-1));

            Action act = () => offer.EnsureCanReserve();

            var expectedMsg = string.Format(DomainErrors.Offer.ExpiredTemplate, offer.OfferId, offer.EndDate);
            act.Should().Throw<OfferExpiredException>().WithMessage(expectedMsg);
        }

        [Fact]
        public void EnsureCanReserve_WhenSoldOut_ShouldThrow()
        {
            var offer = new Offer("Title", "Desc", 100m, 50m, 1, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(10), 1, 1);
            offer.Approve();
            offer.Inventory.Reserve(); // Stock is now 0

            Action act = () => offer.EnsureCanReserve();

            var expectedMsg = string.Format(DomainErrors.Inventory.SoldOutTemplate, offer.Title);
            act.Should().Throw<InsufficientStockException>().WithMessage(expectedMsg);
        }

        // --- MISSING BRANCH FIX 2: Inventory is explicitly null ---
        [Fact]
        public void EnsureCanReserve_WhenInventoryIsNull_ShouldThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();
            offer.SetPrivateProperty(nameof(Offer.Inventory), null); // Wipe inventory reference

            Action act = () => offer.EnsureCanReserve();

            // Should hit the left side of the `Inventory == null || ...` condition
            var expectedMsg = string.Format(DomainErrors.Inventory.SoldOutTemplate, offer.Title);
            act.Should().Throw<InsufficientStockException>().WithMessage(expectedMsg);
        }

        [Fact]
        public void ReserveCoupon_WhenValid_ShouldReserveInventory()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();

            offer.ReserveCoupon();

            offer.Inventory.AvailableCouponsCount.Should().Be(9); // Started with 10
        }

        [Fact]
        public void ReleaseCoupon_WhenValid_ShouldReleaseInventory()
        {
            var offer = CreateValidPendingOffer();
            offer.Approve();
            offer.ReserveCoupon(); // Drops to 9

            offer.ReleaseCoupon();

            offer.Inventory.AvailableCouponsCount.Should().Be(10);
        }

        [Fact]
        public void ReleaseCoupon_WhenInventoryIsNull_ShouldNotThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.SetPrivateProperty(nameof(Offer.Inventory), null);

            var exception = Record.Exception(() => offer.ReleaseCoupon());
            exception.Should().BeNull();
        }

        [Fact]
        public void EnsureCanDelete_WhenItemsSold_ShouldThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.Inventory.Reserve();

            Action act = () => offer.EnsureCanDelete();

            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Offer.DeleteSoldOffer);
        }

        [Fact]
        public void EnsureCanDelete_WhenNoItemsSold_ShouldNotThrow()
        {
            var offer = CreateValidPendingOffer();

            var exception = Record.Exception(() => offer.EnsureCanDelete());
            exception.Should().BeNull();
        }

        [Fact]
        public void EnsureCanDelete_WhenInventoryIsNull_ShouldNotThrow()
        {
            var offer = CreateValidPendingOffer();
            offer.SetPrivateProperty(nameof(Offer.Inventory), null);

            var exception = Record.Exception(() => offer.EnsureCanDelete());
            exception.Should().BeNull();
        }

        [Theory]
        [InlineData(OfferStatus.Active)]
        [InlineData(OfferStatus.Pending)]
        public void EnsureCanEndEarly_WhenValidStatus_ShouldNotThrow(OfferStatus status)
        {
            var offer = CreateValidPendingOffer();
            offer.SetPrivateProperty(nameof(Offer.Status), status);

            var exception = Record.Exception(() => offer.EnsureCanEndEarly());
            exception.Should().BeNull();
        }

        [Theory]
        [InlineData(OfferStatus.Rejected)]
        [InlineData(OfferStatus.Expired)]
        public void EnsureCanEndEarly_WhenInvalidStatus_ShouldThrow(OfferStatus status)
        {
            var offer = CreateValidPendingOffer();
            offer.SetPrivateProperty(nameof(Offer.Status), status);

            Action act = () => offer.EnsureCanEndEarly();

            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Offer.EndEarlyInvalidStatus);
        }

        #endregion

        #region Helpers

        private Offer CreateValidPendingOffer()
        {
            return new Offer("Valid", "Desc", 100m, 50m, 10,
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow.AddDays(10), ValidMerchantId, ValidCategoryId);
        }

        #endregion
    }
}