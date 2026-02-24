using Application.Features.Admin.Queries.GetOfferDetails;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Admin.Queries.GetOfferDetails
{
    public class GetAdminOfferDetailsQueryValidatorTests
    {
        private readonly GetAdminOfferDetailsQueryValidator _validator;

        public GetAdminOfferDetailsQueryValidatorTests()
        {
            _validator = new GetAdminOfferDetailsQueryValidator();
        }

        [Fact]
        public void Validator_WhenOfferIdIsValid_ShouldNotHaveErrors()
        {
            // Arrange
            var query = new GetAdminOfferDetailsQuery(OfferId: 1);

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validator_WhenOfferIdIsInvalid_ShouldHaveError(int invalidId)
        {
            // Arrange
            var query = new GetAdminOfferDetailsQuery(OfferId: invalidId);

            // Act
            var result = _validator.TestValidate(query);

            // Assert: Hits the .GreaterThan(0) branch
            result.ShouldHaveValidationErrorFor(x => x.OfferId)
                  .WithErrorMessage("Invalid Offer ID format.");
        }
    }
}