using Application.Features.Merchants.Queries.GetMerchantOfferDetails;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetMerchantOfferDetailsQueryValidatorTests
    {
        private readonly GetMerchantOfferDetailsQueryValidator _validator;

        public GetMerchantOfferDetailsQueryValidatorTests()
        {
            _validator = new GetMerchantOfferDetailsQueryValidator();
        }

        #region OfferId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_OfferId_Is_Invalid(int invalidOfferId)
        {
            // Arrange
            var query = new GetMerchantOfferDetailsQuery(invalidOfferId, 1);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.OfferId);
        }

        #endregion

        #region MerchantId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_MerchantId_Is_Invalid(int invalidMerchantId)
        {
            // Arrange
            var query = new GetMerchantOfferDetailsQuery(1, invalidMerchantId);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.MerchantId);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Query_Is_Valid()
        {
            // Arrange
            var query = new GetMerchantOfferDetailsQuery(1, 1);

            // Act & Assert
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}