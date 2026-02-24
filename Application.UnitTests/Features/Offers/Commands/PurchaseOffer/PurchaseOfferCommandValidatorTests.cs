using Application.Features.Offers.Commands.PurchaseOffer;
using Domain.Constants;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Features.Offers.Commands.PurchaseOffer
{
    public class PurchaseOfferCommandValidatorTests
    {
        private readonly PurchaseOfferCommandValidator _validator;

        public PurchaseOfferCommandValidatorTests()
        {
            _validator = new PurchaseOfferCommandValidator();
        }

        #region Expiry Date Logic & Format Coverage

        [Theory]
        [InlineData("13/25")] // Invalid Month (Now handled safely)
        [InlineData("05-26")] // Invalid Separator
        [InlineData("5/26")]  // Missing leading zero
        [InlineData("aa/bb")] // Non-numeric
        public void Should_Have_Error_When_ExpiryDate_Format_Is_Invalid(string expiry)
        {
            // Arrange
            var command = CreateValidCommand(expiry: expiry);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ExpiryDate);
        }

        [Fact]
        public void Should_Have_Specific_Expired_Error_When_Date_Is_In_Past()
        {
            // Arrange
            var pastDate = DateTime.Today.AddMonths(-1).ToString("MM/yy");
            var command = CreateValidCommand(expiry: pastDate);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ExpiryDate)
                  .WithErrorMessage(DomainErrors.Payment.CardExpired);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Command_Is_Valid()
        {
            var command = CreateValidCommand();
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        #region Helpers

        private PurchaseOfferCommand CreateValidCommand(string? expiry = null)
        {
            return new PurchaseOfferCommand(
                OfferId: 1,
                CustomerId: 1,
                CardName: "Oto",
                CardNumber: "4242424242424242",
                ExpiryDate: expiry ?? DateTime.Today.AddYears(1).ToString("MM/yy"),
                Cvc: "123"
            );
        }

        #endregion
    }
}