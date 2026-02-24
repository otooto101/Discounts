using Application.Features.Settings.Commands.UpdateSettings;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Settings.Commands.UpdateSettings
{
    public class UpdateGlobalSettingsCommandValidatorTests
    {
        private readonly UpdateGlobalSettingsCommandValidator _validator;

        public UpdateGlobalSettingsCommandValidatorTests()
        {
            _validator = new UpdateGlobalSettingsCommandValidator();
        }

        [Theory]
        [InlineData(4)]    // Below min
        [InlineData(1441)] // Above max
        public void Should_Have_Error_When_BookingDuration_Is_Out_Of_Range(int duration)
        {
            var command = new UpdateGlobalSettingsCommand(
                BookingDurationMinutes: duration,
                MerchantEditPeriodHours: 24,
                IsReservationCleanupActive: true,
                IsOfferExpirationActive: true);

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.BookingDurationMinutes)
                  .WithErrorMessage(DomainErrors.GlobalSetting.BookingDurationRange);
        }

        [Theory]
        [InlineData(-1)]  // Below min
        [InlineData(169)] // Above max
        public void Should_Have_Error_When_MerchantPeriod_Is_Out_Of_Range(int hours)
        {
            var command = new UpdateGlobalSettingsCommand(
                BookingDurationMinutes: 30,
                MerchantEditPeriodHours: hours,
                IsReservationCleanupActive: true,
                IsOfferExpirationActive: true);

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.MerchantEditPeriodHours)
                  .WithErrorMessage(DomainErrors.GlobalSetting.MerchantPeriodRange);
        }

        [Fact]
        public void Should_Not_Have_Errors_When_Settings_Are_Within_Boundaries()
        {
            var command = new UpdateGlobalSettingsCommand(30, 24, true, true);

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}