using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;

namespace Domain.UnitTests.Entities
{
    public class GlobalSettingTests
    {
        private const int ValidBookingMinutes = 15;
        private const int ValidMerchantHours = 24;

        #region Constructor Tests

        [Fact]
        public void Constructor_GivenValidData_ShouldInitializeWithDefaults()
        {
            // Act
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);

            // Assert
            setting.BookingDurationMinutes.Should().Be(ValidBookingMinutes);
            setting.MerchantEditPeriodHours.Should().Be(ValidMerchantHours);

            // Defaults verify
            setting.IsReservationCleanupActive.Should().BeTrue();
            setting.IsOfferExpirationActive.Should().BeTrue();
        }

        [Theory]
        [InlineData(0)]  // BVA: Zero (Invalid)
        [InlineData(-1)]
        public void Constructor_GivenInvalidBookingMinutes_ShouldThrowDomainValidationException(int invalidMinutes)
        {
            // Act
            Action act = () => new GlobalSetting(invalidMinutes, ValidMerchantHours);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.GlobalSetting.BookingDurationPositive);
        }

        [Fact]
        public void Constructor_GivenInvalidMerchantHours_ShouldThrowDomainValidationException()
        {
            // Arrange
            int invalidHours = -1; // BVA: Negative (0 is valid for hours)

            // Act
            Action act = () => new GlobalSetting(ValidBookingMinutes, invalidHours);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.GlobalSetting.MerchantPeriodNotNegative);
        }

        [Fact]
        public void Constructor_GivenZeroMerchantHours_ShouldSucceed()
        {
            // Arrange: 0 is a valid boundary for merchant hours (meaning no edit window)
            int zeroHours = 0;

            // Act
            var setting = new GlobalSetting(ValidBookingMinutes, zeroHours);

            // Assert
            setting.MerchantEditPeriodHours.Should().Be(0);
        }

        #endregion

        #region Update Settings Tests

        [Fact]
        public void UpdateBookingSettings_GivenValidData_ShouldUpdate()
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);
            int newMinutes = 30;

            // Act
            setting.UpdateBookingSettings(newMinutes);

            // Assert
            setting.BookingDurationMinutes.Should().Be(newMinutes);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void UpdateBookingSettings_GivenInvalidData_ShouldThrow(int invalidMinutes)
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);

            // Act
            Action act = () => setting.UpdateBookingSettings(invalidMinutes);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.GlobalSetting.BookingDurationPositive);
        }

        [Fact]
        public void UpdateMerchantSettings_GivenValidData_ShouldUpdate()
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);
            int newHours = 48;

            // Act
            setting.UpdateMerchantSettings(newHours);

            // Assert
            setting.MerchantEditPeriodHours.Should().Be(newHours);
        }

        [Fact]
        public void UpdateMerchantSettings_GivenInvalidData_ShouldThrow()
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);

            // Act
            Action act = () => setting.UpdateMerchantSettings(-1);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.GlobalSetting.MerchantPeriodNotNegative);
        }

        [Fact]
        public void UpdateAllSettings_GivenValidData_ShouldUpdateEverything()
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);

            // Act
            setting.UpdateAllSettings(60, 12, false, false);

            // Assert
            setting.BookingDurationMinutes.Should().Be(60);
            setting.MerchantEditPeriodHours.Should().Be(12);
            setting.IsReservationCleanupActive.Should().BeFalse();
            setting.IsOfferExpirationActive.Should().BeFalse();
        }

        #endregion

        #region Status Toggle Tests

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetReservationCleanupStatus_ShouldUpdateStatus(bool targetStatus)
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);

            // Act
            setting.SetReservationCleanupStatus(targetStatus);

            // Assert
            setting.IsReservationCleanupActive.Should().Be(targetStatus);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SetOfferExpirationStatus_ShouldUpdateStatus(bool targetStatus)
        {
            // Arrange
            var setting = new GlobalSetting(ValidBookingMinutes, ValidMerchantHours);

            // Act
            setting.SetOfferExpirationStatus(targetStatus);

            // Assert
            setting.IsOfferExpirationActive.Should().Be(targetStatus);
        }

        #endregion
    }
}