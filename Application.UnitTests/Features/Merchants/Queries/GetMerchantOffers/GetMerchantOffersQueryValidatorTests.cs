using Application.Features.Merchants.Queries.GetMerchantOffers;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetMerchantOffersQueryValidatorTests
    {
        private readonly GetMerchantOffersQueryValidator _validator;

        public GetMerchantOffersQueryValidatorTests()
        {
            _validator = new GetMerchantOffersQueryValidator();
        }

        #region ID and Pagination Branches

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void MerchantId_Should_Fail_When_Invalid(int id)
        {
            var query = CreateValidQuery() with { MerchantId = id };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.MerchantId);
        }

        [Fact]
        public void PageNumber_Should_Fail_When_Below_One()
        {
            var query = CreateValidQuery() with { PageNumber = 0 };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void PageSize_Should_Fail_When_Out_Of_Range(int size)
        {
            var query = CreateValidQuery() with { PageSize = size };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        #endregion

        #region SearchTerm and Status Branches (Conditional Testing)

        [Fact]
        public void SearchTerm_Should_Fail_When_Too_Long()
        {
            var query = CreateValidQuery() with { SearchTerm = new string('a', 51) };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.SearchTerm);
        }

        [Theory]
        [InlineData("NotAStatus")]
        [InlineData("123")]
        public void Status_Should_Fail_When_Not_In_Enum(string invalidStatus)
        {
            var query = CreateValidQuery() with { Status = invalidStatus };

            var result = _validator.TestValidate(query);

            result.ShouldHaveValidationErrorFor(x => x.Status)
                  .WithErrorMessage(DomainErrors.Offer.InvalidStatus);
        }

        [Theory]
        [InlineData("Active")]
        [InlineData("active")] // Testing case insensitivity branch
        [InlineData(null)]     // Testing the 'When' branch
        public void Status_Should_Pass_When_Valid_Or_Null(string? status)
        {
            var query = CreateValidQuery() with { Status = status };
            _validator.TestValidate(query).ShouldNotHaveValidationErrorFor(x => x.Status);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Validator_Should_Not_Have_Errors_When_Query_Is_Valid()
        {
            var query = CreateValidQuery();
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        private GetMerchantOffersQuery CreateValidQuery() =>
            new GetMerchantOffersQuery(
                MerchantId: 1,
                PageNumber: 1,
                PageSize: 10,
                SearchTerm: "Summer Sale",
                Status: "Active"
            );
    }
}