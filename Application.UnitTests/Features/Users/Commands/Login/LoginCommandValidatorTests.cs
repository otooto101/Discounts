using Application.Features.Users.Commands.Login;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Users.Commands.Login
{
    public class LoginCommandValidatorTests
    {
        private readonly LoginCommandValidator _validator;

        public LoginCommandValidatorTests()
        {
            _validator = new LoginCommandValidator();
        }

        #region Email Validation

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Should_Have_Error_When_Email_Is_Empty(string? email)
        {
            var command = new LoginCommand(email!, "Password123!", false);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Email_Is_Invalid_Format()
        {
            // Arrange
            var command = new LoginCommand("invalid-email", "Password123!", false);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.Email);
        }

        #endregion

        #region Password Validation

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Should_Have_Error_When_Password_Is_Empty(string? password)
        {
            // Arrange
            var command = new LoginCommand("test@example.com", password!, false);

            // Act & Assert
            _validator.TestValidate(command)
                .ShouldHaveValidationErrorFor(x => x.Password);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Command_Is_Valid()
        {
            // Arrange
            var command = new LoginCommand("oto@example.com", "SecurePassword123!", true);

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}