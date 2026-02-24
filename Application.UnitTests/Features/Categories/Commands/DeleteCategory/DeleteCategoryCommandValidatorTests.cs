using Application.Features.Categories.Commands.DeleteCategory;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryCommandValidatorTests
    {
        private readonly DeleteCategoryCommandValidator _validator;

        public DeleteCategoryCommandValidatorTests()
        {
            _validator = new DeleteCategoryCommandValidator();
        }

        [Fact]
        public void Validator_WhenCategoryIdIsValid_ShouldNotHaveErrors()
        {
            // Arrange
            var command = new DeleteCategoryCommand(CategoryId: 1);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validator_WhenCategoryIdIsZero_ShouldHaveNotEmptyError()
        {
            // Arrange
            var command = new DeleteCategoryCommand(CategoryId: 0);

            // Act
            var result = _validator.TestValidate(command);

            // Assert: 0 triggers the NotEmpty() rule for integers
            result.ShouldHaveValidationErrorFor(x => x.CategoryId)
                  .WithErrorMessage("Category ID is required.");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-99)]
        public void Validator_WhenCategoryIdIsNegative_ShouldHaveGreaterThanError(int invalidId)
        {
            // Arrange
            var command = new DeleteCategoryCommand(CategoryId: invalidId);

            // Act
            var result = _validator.TestValidate(command);

            // Assert: Negative numbers trigger the GreaterThan(0) rule
            result.ShouldHaveValidationErrorFor(x => x.CategoryId)
                  .WithErrorMessage("Invalid Category ID format.");
        }
    }
}