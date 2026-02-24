using Application.Features.Admin.Commands.RejectOffer;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Features.Admin.Commands.RejectOffer
{
    public class RejectOfferCommandValidatorTests
    {
        private readonly RejectOfferCommandValidator _validator;

        public RejectOfferCommandValidatorTests()
        {
            _validator = new RejectOfferCommandValidator();
        }

        [Fact]
        public void Validator_ValidCommand_ShouldNotHaveErrors()
        {
            var command = new RejectOfferCommand(1, "The price provided is invalid for this category.");
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validator_InvalidOfferId_ShouldHaveError(int id)
        {
            var command = new RejectOfferCommand(id, "Valid Reason Length");
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.OfferId);
        }

        [Theory]
        [InlineData("")]
        [InlineData("          ")] // Whitespace
        public void Validator_EmptyReason_ShouldHaveError(string reason)
        {
            var command = new RejectOfferCommand(1, reason);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Reason)
                  .WithErrorMessage("A reason for rejection must be provided.");
        }

        [Fact]
        public void Validator_ReasonTooShort_ShouldHaveError()
        {
            // BVA: 9 characters (Min is 10)
            var command = new RejectOfferCommand(1, "Too short");
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Reason)
                  .WithErrorMessage("The rejection reason must be at least 10 characters long.");
        }

        [Fact]
        public void Validator_ReasonTooLong_ShouldHaveError()
        {
            // BVA: 501 characters (Max is 500)
            var longReason = new string('a', 501);
            var command = new RejectOfferCommand(1, longReason);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Reason)
                  .WithErrorMessage("The rejection reason cannot exceed 500 characters.");
        }
    }
}