using Application.Features.Categories.Commands.CreateCategory;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.UnitTests.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandValidatorTests
    {
        private readonly CreateCategoryCommandValidator _validator;

        public CreateCategoryCommandValidatorTests()
        {
            _validator = new CreateCategoryCommandValidator();
        }

        #region Happy Path

        [Theory]
        [InlineData("Electronics")]
        [InlineData("Home & Garden")]
        [InlineData("PC-Gaming")]
        [InlineData("Shoes/Boots")]
        [InlineData("A1")]
        public void Validator_WhenNameIsValid_ShouldNotHaveErrors(string validName)
        {
            var command = new CreateCategoryCommand(validName);
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        #region Branch Coverage: Error Scenarios

        [Fact]
        public void Validator_WhenNameIsEmpty_ShouldHaveError()
        {
            var command = new CreateCategoryCommand(string.Empty);
            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Category name is required.");
        }

        [Fact]
        public void Validator_WhenNameIsTooShort_ShouldHaveError()
        {
            var command = new CreateCategoryCommand("A"); // 1 character (Min is 2)
            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Category name must be at least 2 characters long.");
        }

        [Fact]
        public void Validator_WhenNameIsTooLong_ShouldHaveError()
        {
            var longName = new string('A', 51); // 51 characters (Max is 50)
            var command = new CreateCategoryCommand(longName);

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Category name cannot exceed 50 characters.");
        }

        [Theory]
        [InlineData("Electronics!")]
        [InlineData("Phones@Home")]
        [InlineData("Categories_1")]
        public void Validator_WhenNameContainsInvalidCharacters_ShouldHaveError(string invalidName)
        {
            var command = new CreateCategoryCommand(invalidName);
            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Category name contains invalid characters.");
        }

        #endregion
    }
}