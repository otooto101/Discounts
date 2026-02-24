using Application.Features.Merchants.Commands.CreateMerchant;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Commands
{
    public class CreateMerchantCommandValidatorTests
    {
        private readonly CreateMerchantCommandValidator _validator;

        public CreateMerchantCommandValidatorTests()
        {
            _validator = new CreateMerchantCommandValidator();
        }

        #region Email Validation

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("not-an-email")]
        [InlineData("@domain.com")]
        public void Email_Should_Have_Validation_Errors(string email)
        {
            // Arrange
            var command = CreateValidCommand() with { Email = email };

            // Act & Assert
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
        }

        #endregion

        #region Password Complexity (Branch Testing)

        [Theory]
        [InlineData("short")]
        [InlineData("nouppercase1")]
        [InlineData("NoNumberHere")]
        [InlineData("ALLUPPER123")]
        public void Password_Should_Fail_When_Complexity_Not_Met(string password)
        {
            var command = CreateValidCommand() with { Password = password };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Password)
                  .WithErrorMessage(DomainErrors.Shared.PasswordComplexity);
        }

        [Fact]
        public void Password_Should_Pass_With_Valid_Complexity()
        {
            var command = CreateValidCommand() with { Password = "Secure123" };
            _validator.TestValidate(command).ShouldNotHaveValidationErrorFor(x => x.Password);
        }

        #endregion

        #region CompanyName Boundary Testing

        [Fact]
        public async Task CompanyName_Should_Fail_When_Exceeds_100_Characters()
        {
            // Boundary Value: 101 characters
            var longName = new string('A', 101);
            var command = CreateValidCommand() with { CompanyName = longName };

            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.CompanyName);
        }

        [Fact]
        public void CompanyName_Should_Pass_When_Exactly_100_Characters()
        {
            // Boundary Value: 100 characters
            var validName = new string('A', 100);
            var command = CreateValidCommand() with { CompanyName = validName };

            _validator.TestValidate(command).ShouldNotHaveValidationErrorFor(x => x.CompanyName);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Validator_Should_Not_Have_Errors_When_Command_Is_Valid()
        {
            var command = CreateValidCommand();
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        private CreateMerchantCommand CreateValidCommand() =>
            new CreateMerchantCommand(
                Email: "admin@merchant.com",
                Password: "Password123",
                CompanyName: "Test Corp",
                ContactEmail: "support@testcorp.com"
            );
    }
}