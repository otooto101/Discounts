using Application.Features.Offers.Commands.ReserveOffer;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Features.Offers.Commands.ReserveOffer
{
    public class ReserveOfferCommandValidatorTests
    {
        private readonly ReserveOfferCommandValidator _validator;

        public ReserveOfferCommandValidatorTests()
        {
            _validator = new ReserveOfferCommandValidator();
        }

        #region OfferId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_OfferId_Is_Invalid(int invalidId)
        {
            // Arrange
            var command = CreateValidCommand() with { OfferId = invalidId };

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.OfferId);
        }

        [Fact]
        public void Should_Not_Have_Error_When_OfferId_Is_Valid()
        {
            // Arrange
            var command = CreateValidCommand();

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldNotHaveValidationErrorFor(x => x.OfferId);
        }

        #endregion

        #region CustomerId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_CustomerId_Is_Invalid(int invalidId)
        {
            // Arrange
            var command = CreateValidCommand() with { CustomerId = invalidId };

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.CustomerId);
        }

        [Fact]
        public void Should_Not_Have_Error_When_CustomerId_Is_Valid()
        {
            // Arrange
            var command = CreateValidCommand();

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldNotHaveValidationErrorFor(x => x.CustomerId);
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

        private ReserveOfferCommand CreateValidCommand() =>
            new ReserveOfferCommand(OfferId: 1, CustomerId: 1);

        #endregion
    }
}