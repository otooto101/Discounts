using Application.Features.Merchants.Queries.GetPagedMerchants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetPagedMerchantsQueryValidatorTests
    {
        private readonly GetPagedMerchantsQueryValidator _validator;

        public GetPagedMerchantsQueryValidatorTests()
        {
            _validator = new GetPagedMerchantsQueryValidator();
        }

        #region PageNumber Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_PageNumber_Is_Less_Than_One(int invalidPage)
        {
            var query = CreateValidQuery() with { PageNumber = invalidPage };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Fact]
        public void Should_Not_Have_Error_When_PageNumber_Is_Valid()
        {
            var query = CreateValidQuery() with { PageNumber = 1 };
            _validator.TestValidate(query).ShouldNotHaveValidationErrorFor(x => x.PageNumber);
        }

        #endregion

        #region PageSize Validation (Boundary Testing)

        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void Should_Have_Error_When_PageSize_Is_Out_Of_Range(int invalidSize)
        {
            var query = CreateValidQuery() with { PageSize = invalidSize };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public void Should_Not_Have_Error_When_PageSize_Is_At_Boundaries(int validSize)
        {
            var query = CreateValidQuery() with { PageSize = validSize };
            _validator.TestValidate(query).ShouldNotHaveValidationErrorFor(x => x.PageSize);
        }

        #endregion

        #region SearchTerm Validation (Conditional Branching)

        [Fact]
        public void Should_Have_Error_When_SearchTerm_Exceeds_MaxLength()
        {
            // Boundary Value: 51 characters
            var query = CreateValidQuery() with { SearchTerm = new string('a', 51) };
            _validator.TestValidate(query).ShouldHaveValidationErrorFor(x => x.SearchTerm);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Should_Not_Have_Error_When_SearchTerm_Is_Empty(string? emptySearch)
        {
            // Testing the 'When' branch: empty search should bypass MaxLength check
            var query = CreateValidQuery() with { SearchTerm = emptySearch! };
            var result = _validator.TestValidate(query);
            result.ShouldNotHaveValidationErrorFor(x => x.SearchTerm);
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

        private GetPagedMerchantsQuery CreateValidQuery() =>
            new GetPagedMerchantsQuery(PageNumber: 1, PageSize: 10, SearchTerm: "Acme");
    }
}