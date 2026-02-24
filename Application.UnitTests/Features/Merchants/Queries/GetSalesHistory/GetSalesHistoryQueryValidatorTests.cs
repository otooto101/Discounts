using Application.Features.Merchants.Queries.GetSalesHistory;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetSalesHistoryQueryValidatorTests
    {
        private readonly GetSalesHistoryQueryValidator _validator;

        public GetSalesHistoryQueryValidatorTests()
        {
            _validator = new GetSalesHistoryQueryValidator();
        }

        #region Basic Parameter Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void MerchantId_Should_Have_Error_When_Invalid(int id)
        {
            var query = CreateValidQuery() with { MerchantId = id };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.MerchantId);
        }

        [Fact]
        public void PageSize_Should_Have_Error_When_Out_Of_Range()
        {
            var query = CreateValidQuery() with { PageSize = 101 };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        #endregion

        #region Date Range Logic (Branch Coverage)

        [Fact]
        public void StartDate_Should_Fail_When_In_Future()
        {
            // Arrange
            var query = CreateValidQuery() with { StartDate = DateTime.UtcNow.AddDays(1) };

            // Act & Assert
            var result = _validator.TestValidate(query);
            result.ShouldHaveValidationErrorFor(x => x.StartDate)
                  .WithErrorMessage(DomainErrors.Shared.StartDateInFuture);
        }

        [Fact]
        public void EndDate_Should_Fail_When_Earlier_Than_StartDate()
        {
            // Arrange
            var start = DateTime.UtcNow.AddDays(-2);
            var end = DateTime.UtcNow.AddDays(-5); // End before start
            var query = CreateValidQuery() with { StartDate = start, EndDate = end };

            // Act & Assert
            var result = _validator.TestValidate(query);
            result.ShouldHaveValidationErrorFor(x => x.EndDate)
                  .WithErrorMessage(DomainErrors.Offer.InvalidDateRange);
        }

        [Fact]
        public void DateValidation_Should_Be_Skipped_When_Dates_Are_Null()
        {
            // Testing 'When' branches
            var query = CreateValidQuery() with { StartDate = null, EndDate = null };
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveValidationErrorFor(x => x.StartDate);
            result.ShouldNotHaveValidationErrorFor(x => x.EndDate);
        }

        #endregion

        #region Coupon Code Branch

        [Fact]
        public void CouponCode_Should_Fail_When_Too_Long()
        {
            var query = CreateValidQuery() with { CouponCode = new string('A', 21) };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.CouponCode);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Query_Is_Valid()
        {
            var query = CreateValidQuery();
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        private GetSalesHistoryQuery CreateValidQuery() =>
            new GetSalesHistoryQuery(
                MerchantId: 1,
                PageNumber: 1,
                PageSize: 10,
                CouponCode: "SAVE10",
                StartDate: DateTime.UtcNow.AddDays(-10),
                EndDate: DateTime.UtcNow.AddDays(-1)
            );
    }
}