using Application.Features.Merchants.Queries.GetMerchantDashboard;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetMerchantDashboardQueryValidatorTests
    {
        private readonly GetMerchantDashboardQueryValidator _validator;

        public GetMerchantDashboardQueryValidatorTests()
        {
            _validator = new GetMerchantDashboardQueryValidator();
        }

        #region MerchantId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_MerchantId_Is_Invalid(int invalidId)
        {
            // Arrange
            var query = new GetMerchantDashboardQuery(invalidId);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.MerchantId);
        }

        [Fact]
        public void Should_Not_Have_Error_When_MerchantId_Is_Valid()
        {
            // Arrange
            var query = new GetMerchantDashboardQuery(1);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.MerchantId);
        }

        #endregion
    }
}