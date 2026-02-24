using Application.Features.Coupons.Queries.GetMyCoupons;
using Domain.Enums;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Features.Coupons.Queries
{
    public class GetMyCouponsQueryValidatorTests
    {
        private readonly GetMyCouponsQueryValidator _validator;

        public GetMyCouponsQueryValidatorTests()
        {
            _validator = new GetMyCouponsQueryValidator();
        }

        #region CustomerId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_CustomerId_Is_Invalid(int invalidId)
        {
            // Arrange
            var query = new GetMyCouponsQuery(invalidId);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.CustomerId);
        }

        #endregion

        #region Pagination Validation (PageNumber)

        [Fact]
        public void Should_Have_Error_When_PageNumber_Is_Less_Than_One()
        {
            // Arrange
            var query = new GetMyCouponsQuery(1, PageNumber: 0);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Fact]
        public void Should_Not_Have_Error_When_PageNumber_Is_Exactly_One()
        {
            // Arrange
            var query = new GetMyCouponsQuery(1, PageNumber: 1);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.PageNumber);
        }

        #endregion

        #region Pagination Validation (PageSize)

        [Theory]
        [InlineData(0)]  // Below range
        [InlineData(51)] // Above range
        public void Should_Have_Error_When_PageSize_Is_Out_Of_Range(int invalidSize)
        {
            // Arrange
            var query = new GetMyCouponsQuery(1, PageSize: invalidSize);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Theory]
        [InlineData(1)]  // Lower boundary
        [InlineData(25)] // Middle
        [InlineData(50)] // Upper boundary
        public void Should_Not_Have_Error_When_PageSize_Is_Within_Range(int validSize)
        {
            // Arrange
            var query = new GetMyCouponsQuery(1, PageSize: validSize);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.PageSize);
        }

        #endregion

        #region Tab (Enum) Validation

        [Fact]
        public void Should_Have_Error_When_Tab_Is_Not_In_Enum()
        {
            // Arrange
            var query = new GetMyCouponsQuery(1, Tab: (CouponStatus)99);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.Tab);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Query_Is_Valid()
        {
            // Arrange
            var query = new GetMyCouponsQuery(1, CouponStatus.Active, 1, 10);

            // Act & Assert
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}