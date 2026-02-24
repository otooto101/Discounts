using Application.Features.Admin.Commands.ApproveOffer;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Admin.Commands.ApproveOffer
{
    public class ApproveOfferCommandValidatorTests
    {
        private readonly ApproveOfferCommandValidator _validator;

        public ApproveOfferCommandValidatorTests()
        {
            _validator = new ApproveOfferCommandValidator();
        }

        [Fact]
        public void Validator_ValidOfferId_ShouldNotHaveErrors()
        {
            var command = new ApproveOfferCommand(1);
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validator_InvalidOfferId_ShouldHaveErrors(int invalidId)
        {
            var command = new ApproveOfferCommand(invalidId);
            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.OfferId);
        }
    }
}