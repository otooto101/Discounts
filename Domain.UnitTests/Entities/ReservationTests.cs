using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using TestUtilities.Extensions;

namespace Domain.UnitTests.Entities
{
    public class ReservationTests
    {
        private const int ValidCustomerId = 1;
        private const int ValidOfferId = 100;
        private const int ValidDurationMinutes = 15;

        #region Constructor Tests

        [Fact]
        public void Constructor_GivenValidData_ShouldInitializeCorrectly()
        {
            // Act
            var reservation = new Reservation(ValidCustomerId, ValidOfferId, ValidDurationMinutes);

            // Assert
            reservation.CustomerId.Should().Be(ValidCustomerId);
            reservation.OfferId.Should().Be(ValidOfferId);

            reservation.ReservedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

            reservation.ExpiresAt.Should().Be(reservation.ReservedAt.AddMinutes(ValidDurationMinutes));
        }

        [Theory]
        [InlineData(0, ValidOfferId, ValidDurationMinutes, DomainErrors.Reservation.InvalidCustomerId)]
        [InlineData(-1, ValidOfferId, ValidDurationMinutes, DomainErrors.Reservation.InvalidCustomerId)]
        [InlineData(ValidCustomerId, 0, ValidDurationMinutes, DomainErrors.Reservation.InvalidOfferId)]
        [InlineData(ValidCustomerId, -1, ValidDurationMinutes, DomainErrors.Reservation.InvalidOfferId)]
        [InlineData(ValidCustomerId, ValidOfferId, 0, DomainErrors.Shared.DurationPositive)]
        [InlineData(ValidCustomerId, ValidOfferId, -1, DomainErrors.Shared.DurationPositive)]
        public void Constructor_GivenInvalidData_ShouldThrowDomainValidationException(
            int customerId, int offerId, int durationMinutes, string expectedMessage)
        {
            // Act
            Action act = () => new Reservation(customerId, offerId, durationMinutes);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);
        }

        #endregion

        #region IsExpired Tests

        [Fact]
        public void IsExpired_WhenCurrentTimeIsAfterExpiresAt_ShouldReturnTrue()
        {
            // Arrange
            var reservation = new Reservation(ValidCustomerId, ValidOfferId, ValidDurationMinutes);

            // Move ExpiresAt to the past to simulate an expired reservation
            reservation.SetPrivateProperty(nameof(Reservation.ExpiresAt), DateTime.UtcNow.AddMinutes(-1));

            // Act
            var isExpired = reservation.IsExpired();

            // Assert
            isExpired.Should().BeTrue();
        }

        [Fact]
        public void IsExpired_WhenCurrentTimeIsBeforeExpiresAt_ShouldReturnFalse()
        {
            // Arrange
            var reservation = new Reservation(ValidCustomerId, ValidOfferId, ValidDurationMinutes);

            // Move ExpiresAt strictly to the future
            reservation.SetPrivateProperty(nameof(Reservation.ExpiresAt), DateTime.UtcNow.AddMinutes(1));

            // Act
            var isExpired = reservation.IsExpired();

            // Assert
            isExpired.Should().BeFalse();
        }

        #endregion
    }
}