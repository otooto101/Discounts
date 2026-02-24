using Application.Features.Categories.Commands.UpdateCategory;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandValidatorTests
{
    private readonly UpdateCategoryCommandValidator _validator = new();

    [Theory]
    [InlineData(1, "Valid Name")]
    [InlineData(100, "Home & Garden")]
    [InlineData(5, "Shoes/Boots-2026")]
    public void Validator_WhenCommandIsValid_ShouldNotHaveErrors(int id, string name)
    {
        var command = new UpdateCategoryCommand(id, name);
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validator_WhenCategoryIdIsInvalid_ShouldHaveError(int invalidId)
    {
        var command = new UpdateCategoryCommand(invalidId, "Valid Name");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validator_WhenNameIsEmpty_ShouldHaveError(string? invalidName)
    {
        var command = new UpdateCategoryCommand(1, invalidName!);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData("A")] // Too short
    [InlineData("This category name is way too long and exceeds the fifty character limit")] // 69 chars
    public void Validator_WhenNameLengthIsInvalid_ShouldHaveError(string invalidName)
    {
        var command = new UpdateCategoryCommand(1, invalidName);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData("Invalid!Name")]
    [InlineData("Bad_Chars")]
    [InlineData("Price$")]
    public void Validator_WhenNameHasInvalidCharacters_ShouldHaveError(string invalidName)
    {
        var command = new UpdateCategoryCommand(1, invalidName);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}