using Application.Features.Offers.Commands.CreateOffer;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Offers.Commands
{
    public class CreateOfferCommandValidatorTests
    {
        private readonly CreateOfferCommandValidator _validator;

        public CreateOfferCommandValidatorTests()
        {
            _validator = new CreateOfferCommandValidator();
        }

        #region Logic & Branch Coverage: Prices

        [Fact]
        public void DiscountedPrice_Should_Fail_When_Not_Lower_Than_Original()
        {
            // Arrange
            var command = CreateValidCommand();
            command.OriginalPrice = 100;
            command.DiscountedPrice = 100;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.DiscountedPrice)
                  .WithErrorMessage(DomainErrors.Offer.DiscountTooHigh);
        }

        #endregion

        #region Logic & Branch Coverage: Dates

        [Fact]
        public void EndDate_Should_Fail_When_Not_After_StartDate()
        {
            // Arrange
            var start = DateTime.UtcNow.AddDays(5);
            var command = CreateValidCommand();
            command.StartDate = start;
            command.EndDate = start;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.EndDate)
                  .WithErrorMessage(DomainErrors.Offer.InvalidDateRange);
        }

        #endregion

        #region Logic & Branch Coverage: Image Requirement

        [Fact]
        public void Validator_Should_Fail_When_Both_ImageFields_Are_Empty()
        {
            // Arrange
            var command = CreateValidCommand();
            command.ImageFileName = null;
            command.NewImageBase64 = null;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor("Image")
                  .WithErrorMessage("An offer image is required.");
        }

        [Theory]
        [InlineData("existing.jpg", null)]
        [InlineData(null, "base64data...")]
        public void Validator_Should_Pass_When_One_ImageField_Is_Populated(string? fileName, string? base64)
        {
            // Arrange
            var command = CreateValidCommand();
            command.ImageFileName = fileName;
            command.NewImageBase64 = base64;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        #region Success Path

        [Fact]
        public void Validator_Should_Pass_When_Command_Is_Valid()
        {
            // Arrange
            var command = CreateValidCommand();

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        #region Helpers

        private CreateOfferCommand CreateValidCommand()
        {
            return new CreateOfferCommand(
                Title: "Mega Sale",
                Description: "Valid Description",
                CategoryId: 1,
                Stock: 100,
                OriginalPrice: 50.0m,
                DiscountedPrice: 40.0m,
                StartDate: DateTime.UtcNow.AddDays(1),
                EndDate: DateTime.UtcNow.AddDays(10),
                MerchantId: 1,
                ImageFileName: "image.png",
                NewImageBase64: null!
            );
        }

        #endregion
    }
}