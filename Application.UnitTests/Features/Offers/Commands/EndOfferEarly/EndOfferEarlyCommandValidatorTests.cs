using Application.Features.Offers.Commands.EndOfferEarly;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Offers.Commands.EndOfferEarly
{
    public class EndOfferEarlyCommandValidatorTests
    {
        private readonly EndOfferEarlyCommandValidator _validator;

        public EndOfferEarlyCommandValidatorTests()
        {
            _validator = new EndOfferEarlyCommandValidator();
        }

        #region OfferId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_OfferId_Is_Not_Positive(int invalidId)
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: invalidId, MerchantId: 1);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.OfferId);
        }

        [Fact]
        public void Should_Not_Have_Error_When_OfferId_Is_Valid()
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: 1);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldNotHaveValidationErrorFor(x => x.OfferId);
        }

        #endregion

        #region MerchantId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_MerchantId_Is_Not_Positive(int invalidId)
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: invalidId);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.MerchantId);
        }

        [Fact]
        public void Should_Not_Have_Error_When_MerchantId_Is_Valid()
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: 1);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldNotHaveValidationErrorFor(x => x.MerchantId);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Any_Errors_When_Command_Is_Valid()
        {
            // Arrange
            var command = new EndOfferEarlyCommand(OfferId: 1, MerchantId: 1);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}