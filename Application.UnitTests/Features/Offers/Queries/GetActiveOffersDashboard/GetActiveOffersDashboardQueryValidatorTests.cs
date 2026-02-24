using Application.Features.Offers.Queries.GetActiveOffersDashboard;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Offers.Queries.GetActiveOffersDashboard
{
    public class GetActiveOffersDashboardQueryValidatorTests
    {
        private readonly GetActiveOffersDashboardQueryValidator _validator;

        public GetActiveOffersDashboardQueryValidatorTests()
        {
            _validator = new GetActiveOffersDashboardQueryValidator();
        }

        #region CategoryName Validation

        [Fact]
        public void Should_Have_Error_When_CategoryName_Exceeds_MaximumLength()
        {
            // Arrange
            var longCategoryName = new string('A', 51);
            var query = new GetActiveOffersDashboardQuery(CategoryName: longCategoryName);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.CategoryName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Electronics")]
        public void Should_Not_Have_Error_When_CategoryName_Is_Valid_Or_Empty(string? categoryName)
        {
            // Arrange
            var query = new GetActiveOffersDashboardQuery(CategoryName: categoryName);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.CategoryName);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Any_Errors_When_Query_Is_Valid()
        {
            // Arrange
            var query = new GetActiveOffersDashboardQuery(CategoryName: null);

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}