using Application.Features.Offers.Queries.GetPaginatedOffers;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Offers.Queries.GetPaginatedOffers
{
    public class GetOffersQueryValidatorTests
    {
        private readonly GetOffersQueryValidator _validator;

        public GetOffersQueryValidatorTests()
        {
            _validator = new GetOffersQueryValidator();
        }

        #region Paging Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_PageNumber_Is_Invalid(int pageNumber)
        {
            var query = new GetOffersQuery { PageNumber = pageNumber };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void Should_Have_Error_When_PageSize_Is_Out_Of_Range(int pageSize)
        {
            var query = new GetOffersQuery { PageSize = pageSize };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        #endregion

        #region Price Range Validation

        [Fact]
        public void Should_Have_Error_When_MinPrice_Is_Negative()
        {
            var query = new GetOffersQuery { MinPrice = -1m };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.MinPrice);
        }

        [Fact]
        public void Should_Have_Error_When_MaxPrice_Is_Less_Than_MinPrice()
        {
            var query = new GetOffersQuery { MinPrice = 50m, MaxPrice = 40m };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.MaxPrice);
        }

        #endregion

        #region ID and Search Validation

        [Fact]
        public void Should_Have_Error_When_CategoryId_Is_Invalid()
        {
            var query = new GetOffersQuery { CategoryId = 0 };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.CategoryId);
        }

        [Fact]
        public void Should_Have_Error_When_SearchTerm_Is_Too_Long()
        {
            var query = new GetOffersQuery { SearchTerm = new string('a', 51) };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.SearchTerm);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Query_Is_Valid()
        {
            var query = new GetOffersQuery
            {
                PageNumber = 1,
                PageSize = 12,
                MinPrice = 10,
                MaxPrice = 100,
                CategoryId = 1,
                SearchTerm = "Pizza"
            };

            var result = _validator.TestValidate(query);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}