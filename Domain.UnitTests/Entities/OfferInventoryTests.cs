using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using TestUtilities.Extensions;

namespace Domain.UnitTests.Entities
{
    public class OfferInventoryTests
    {
        private const int InitialStock = 10;

        #region Constructor Tests

        [Fact]
        public void Constructor_GivenValidInitialStock_ShouldInitializeCorrectly()
        {
            // Act
            var inventory = new OfferInventory(InitialStock);

            // Assert
            inventory.InitialCouponsCount.Should().Be(InitialStock);
            inventory.AvailableCouponsCount.Should().Be(InitialStock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_GivenInvalidStock_ShouldThrowDomainValidationException(int invalidStock)
        {
            // Act
            Action act = () => new OfferInventory(invalidStock);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Inventory.StockPositive);
        }

        #endregion

        #region Reserve & Release Tests

        [Fact]
        public void Reserve_WhenStockIsAvailable_ShouldDecrementAvailableCount()
        {
            // Arrange
            var inventory = new OfferInventory(InitialStock);

            // Act
            inventory.Reserve();

            // Assert
            inventory.AvailableCouponsCount.Should().Be(InitialStock - 1);
            inventory.InitialCouponsCount.Should().Be(InitialStock);
        }

        [Fact]
        public void Reserve_WhenStockIsZeroAndOfferIsNull_ShouldThrowFallbackMessage()
        {
            // Arrange
            var inventory = new OfferInventory(1);
            inventory.Reserve();

            // Act
            Action act = () => inventory.Reserve();

            // Assert: Covers the right side of the '??' operator
            var expectedMessage = string.Format(DomainErrors.Inventory.SoldOutTemplate, "Unknown Offer");
            act.Should().Throw<InsufficientStockException>()
               .WithMessage(expectedMessage);
        }

        [Fact]
        public void Reserve_WhenStockIsZeroAndOfferExists_ShouldThrowWithOfferTitle()
        {
            // Arrange
            var inventory = new OfferInventory(1);
            inventory.Reserve(); // Available stock is now 0

            var dummyOffer = new Offer("Exclusive VIP Pass", "Desc", 100m, 50m, 1, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2), 1, 1);
            inventory.SetPrivateProperty(nameof(OfferInventory.Offer), dummyOffer);

            // Act
            Action act = () => inventory.Reserve();

            // Assert: Covers the left side of the '??' operator (Offer is NOT null)
            var expectedMessage = string.Format(DomainErrors.Inventory.SoldOutTemplate, dummyOffer.Title);
            act.Should().Throw<InsufficientStockException>()
               .WithMessage(expectedMessage);
        }

        [Fact]
        public void Release_WhenItemsWereReserved_ShouldIncrementAvailableCount()
        {
            // Arrange
            var inventory = new OfferInventory(InitialStock);
            inventory.Reserve();

            // Act
            inventory.Release();

            // Assert
            inventory.AvailableCouponsCount.Should().Be(InitialStock);
        }

        [Fact]
        public void Release_WhenNoItemsWereReserved_ShouldNotExceedInitialCount()
        {
            // Arrange
            var inventory = new OfferInventory(InitialStock);

            // Act
            inventory.Release();

            // Assert: Branch - if (AvailableCouponsCount >= InitialCouponsCount) return;
            inventory.AvailableCouponsCount.Should().Be(InitialStock);
        }

        #endregion

        #region UpdateStock Tests

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void UpdateStock_WhenNewStockIsInvalid_ShouldThrowDomainValidationException(int invalidStock)
        {
            // Arrange
            var inventory = new OfferInventory(InitialStock);

            // Act
            Action act = () => inventory.UpdateStock(invalidStock);

            // Assert: Branch - if (newTotalStock <= 0)
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Inventory.StockPositive);
        }

        [Fact]
        public void UpdateStock_WhenIncreasingStock_ShouldUpdateBothCountsCorrectly()
        {
            // Arrange
            var inventory = new OfferInventory(InitialStock);
            inventory.Reserve();
            int newTotal = 20;

            // Act
            inventory.UpdateStock(newTotal);

            // Assert
            inventory.InitialCouponsCount.Should().Be(newTotal);
            inventory.AvailableCouponsCount.Should().Be(19);
        }

        [Fact]
        public void UpdateStock_ToExactSoldCount_ShouldWorkAndSetAvailableToZero()
        {
            // Arrange
            var inventory = new OfferInventory(InitialStock);
            inventory.Reserve();
            inventory.Reserve();

            // Act
            inventory.UpdateStock(2);

            // Assert
            inventory.InitialCouponsCount.Should().Be(2);
            inventory.AvailableCouponsCount.Should().Be(0);
        }

        [Fact]
        public void UpdateStock_BelowSoldCount_ShouldThrowDomainValidationException()
        {
            // Arrange
            var inventory = new OfferInventory(10);
            inventory.Reserve();
            inventory.Reserve();
            inventory.Reserve();
            int invalidLowerStock = 2;

            // Act
            Action act = () => inventory.UpdateStock(invalidLowerStock);

            // Assert: Branch - if (newTotalStock < soldCount)
            var expectedMessage = string.Format(DomainErrors.Inventory.ReduceStockErrorTemplate, invalidLowerStock, 3);
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);
        }

        #endregion
    }
}