using Application.Common.Models;
using Application.Features.Customers.Queries.GetPagedCustomers;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Customers.Queries
{
    public class GetPagedCustomersQueryValidatorTests
    {
        private readonly GetPagedCustomersQueryValidator _validator;

        public GetPagedCustomersQueryValidatorTests()
        {
            _validator = new GetPagedCustomersQueryValidator();
        }

        #region PageNumber Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_PageNumber_Is_Less_Than_One(int invalidPage)
        {
            // Arrange
            var query = CreateQuery(pageNumber: invalidPage);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.Parameters.PageNumber);
        }

        [Fact]
        public void Should_Not_Have_Error_When_PageNumber_Is_Valid()
        {
            // Arrange
            var query = CreateQuery(pageNumber: 1);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.Parameters.PageNumber);
        }

        #endregion

        #region PageSize Validation

        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void Should_Have_Error_When_PageSize_Is_Out_Of_Range(int invalidSize)
        {
            // Arrange
            var query = CreateQuery(pageSize: invalidSize);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.Parameters.PageSize);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public void Should_Not_Have_Error_When_PageSize_Is_At_Boundaries(int validSize)
        {
            // Arrange
            var query = CreateQuery(pageSize: validSize);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.Parameters.PageSize);
        }

        #endregion

        #region SearchTerm Validation

        [Fact]
        public void Should_Have_Error_When_SearchTerm_Exceeds_MaxLength()
        {
            // Arrange
            var longSearch = new string('a', 51);
            var query = CreateQuery(searchTerm: longSearch);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldHaveValidationErrorFor(x => x.Parameters.SearchTerm);
        }

        [Fact]
        public void Should_Not_Have_Error_When_SearchTerm_Is_Null_Or_Empty()
        {
            // Arrange
            var query = CreateQuery(searchTerm: null);

            // Act & Assert
            _validator.TestValidate(query)
                .ShouldNotHaveValidationErrorFor(x => x.Parameters.SearchTerm);
        }

        #endregion

        #region Helpers

        private GetPagedCustomersQuery CreateQuery(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null)
        {
            return new GetPagedCustomersQuery(new CustomerSearchParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            });
        }

        #endregion
    }
}