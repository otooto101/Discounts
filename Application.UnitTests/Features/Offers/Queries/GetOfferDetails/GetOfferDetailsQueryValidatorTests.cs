using Application.Features.Offers.Queries.GetOfferDetails;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Offers.Queries.GetOfferDetails
{
    public class GetOfferDetailsQueryValidatorTests
    {
        private readonly GetOfferDetailsQueryValidator _validator;

        public GetOfferDetailsQueryValidatorTests()
        {
            _validator = new GetOfferDetailsQueryValidator();
        }

        #region Id Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_Id_Is_Not_Positive(int invalidId)
        {
            // Arrange
            var query = new GetOfferDetailsQuery(Id: invalidId);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.Id);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Id_Is_Valid()
        {
            // Arrange
            var query = new GetOfferDetailsQuery(Id: 1);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.Id);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Any_Errors_When_Query_Is_Valid()
        {
            // Arrange
            var query = new GetOfferDetailsQuery(Id: 1);

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}