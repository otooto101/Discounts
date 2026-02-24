using Application.Features.Merchants.Commands.UpdateMerchant;
using Domain.Constants;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Merchants.Commands
{
    public class UpdateMerchantCommandValidatorTests
    {
        private readonly UpdateMerchantCommandValidator _validator;

        public UpdateMerchantCommandValidatorTests()
        {
            _validator = new UpdateMerchantCommandValidator();
        }

        #region ID and Basic Info Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void MerchantId_Should_Fail_When_Invalid(int invalidId)
        {
            var command = CreateValidCommand() with { MerchantId = invalidId };
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.MerchantId);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void CompanyName_Should_Fail_When_Empty(string? emptyName)
        {
            var command = CreateValidCommand() with { CompanyName = emptyName! };
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.CompanyName);
        }

        #endregion

        #region Password Conditional Branch (100% Coverage)

        [Fact]
        public void NewPassword_Should_Be_Ignored_When_Null_Or_Empty()
        {
            var command = CreateValidCommand() with { NewPassword = null };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(x => x.NewPassword);
        }

        [Theory]
        [InlineData("short")]            // Length < 6
        [InlineData("nouppercase1")]     // Missing Uppercase
        [InlineData("NoNumberHere")]     // Missing Digit
        public void NewPassword_Should_Fail_When_Provided_But_Invalid(string invalidPassword)
        {
            var command = CreateValidCommand() with { NewPassword = invalidPassword };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.NewPassword)
                  .WithErrorMessage(DomainErrors.Shared.PasswordComplexity);
        }

        #endregion

        #region CompanyName Boundary Testing

        [Fact]
        public void CompanyName_Should_Fail_When_Exceeds_100_Characters()
        {
            var longName = new string('A', 101);
            var command = CreateValidCommand() with { CompanyName = longName };
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.CompanyName);
        }

        [Fact]
        public void CompanyName_Should_Pass_When_Exactly_100_Characters()
        {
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

        private UpdateMerchantCommand CreateValidCommand() =>
            new UpdateMerchantCommand(
                MerchantId: 1,
                CompanyName: "Acme Corp Update",
                ContactEmail: "contact@acme.com",
                NewPassword: "NewSecurePass1"
            );
    }
}