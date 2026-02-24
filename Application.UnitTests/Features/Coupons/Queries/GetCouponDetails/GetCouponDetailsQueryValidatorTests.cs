using Application.Features.Coupons.Queries.GetCouponDetails;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Coupons.Queries
{
    public class GetCouponDetailsQueryValidatorTests
    {
        private readonly GetCouponDetailsQueryValidator _validator;

        public GetCouponDetailsQueryValidatorTests()
        {
            _validator = new GetCouponDetailsQueryValidator();
        }

        #region CouponId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_CouponId_Is_Invalid(int invalidCouponId)
        {
            // Arrange
            var query = new GetCouponDetailsQuery(invalidCouponId, 1);

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.CouponId);
        }

        #endregion

        #region CustomerId Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_CustomerId_Is_Invalid(int invalidCustomerId)
        {
            // Arrange
            var query = new GetCouponDetailsQuery(1, invalidCustomerId);

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.CustomerId);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Error_When_Query_Is_Valid()
        {
            // Arrange
            var query = new GetCouponDetailsQuery(1, 1);

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}