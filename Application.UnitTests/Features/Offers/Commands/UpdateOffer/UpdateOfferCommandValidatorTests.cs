using Application.Features.Offers.Commands.UpdateOffer;
using Domain.Constants;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Features.Offers.Commands.UpdateOffer
{
    public class UpdateOfferCommandValidatorTests
    {
        private readonly UpdateOfferCommandValidator _validator;

        public UpdateOfferCommandValidatorTests()
        {
            _validator = new UpdateOfferCommandValidator();
        }

        #region Identity & Business Logic Validation

        [Fact]
        public void Should_Have_Error_When_MerchantId_Is_Invalid()
        {
            // Arrange - Using 'with' on the record to modify only the MerchantId
            var command = CreateValidCommand() with { MerchantId = 0 };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.MerchantId)
                  .WithErrorMessage(DomainErrors.Merchant.IdentityRequired);
        }

        [Fact]
        public void Should_Have_Error_When_Title_Is_Empty()
        {
            // Arrange
            var command = CreateValidCommand() with { Title = string.Empty };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Title)
                  .WithErrorMessage(DomainErrors.Offer.TitleRequired);
        }

        #endregion

        #region Technical Boundary & File Validation

        [Fact]
        public void Should_Have_Error_When_EndDate_Is_In_Past()
        {
            // Arrange
            var command = CreateValidCommand() with { EndDate = DateTime.UtcNow.AddHours(-1) };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.EndDate);
        }

        [Fact]
        public void Should_Have_Error_When_ImageFileName_Exceeds_MaximumLength()
        {
            // Arrange - Testing the .When() branch for ImageFileName length
            var longFileName = new string('a', 256);
            var command = CreateValidCommand() with { ImageFileName = longFileName };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.ImageFileName);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_OfferId_Is_Invalid(int invalidId)
        {
            // Arrange
            var command = CreateValidCommand() with { OfferId = invalidId };

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.OfferId);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Any_Errors_When_Command_Is_Valid()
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

        private UpdateOfferCommand CreateValidCommand()
        {
            return new UpdateOfferCommand
            {
                OfferId = 1,
                MerchantId = 1,
                Title = "Updated Sale",
                Description = "Updated description for the sale.",
                CategoryId = 1,
                Stock = 500,
                EndDate = DateTime.UtcNow.AddDays(30),
                ImageFileName = "updated_image.png",
                NewImageBase64 = null
            };
        }

        #endregion
    }
}