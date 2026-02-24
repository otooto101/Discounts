using Application.Features.Users.Commands.ToggleUserStatus;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Users.Commands.ToggleUserStatus
{
    public class ToggleUserStatusCommandValidatorTests
    {
        private readonly ToggleUserStatusCommandValidator _validator;

        public ToggleUserStatusCommandValidatorTests()
        {
            _validator = new ToggleUserStatusCommandValidator();
        }

        #region IdentityId Validation

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Should_Have_Error_When_IdentityId_Is_Empty(string? identityId)
        {
            // Arrange
            var command = new ToggleUserStatusCommand(identityId!);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.IdentityId)
                .WithErrorMessage(DomainErrors.Merchant.IdentityRequired);
        }

        [Fact]
        public void Should_Have_Error_When_IdentityId_Is_Too_Short()
        {
            // Arrange - Identity IDs are usually GUIDs or longer strings
            var command = new ToggleUserStatusCommand("123");

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.IdentityId);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Command_Is_Valid()
        {
            // Arrange
            var command = new ToggleUserStatusCommand("auth0|65e9f...");

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}