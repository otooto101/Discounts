using Application.Features.Customers.Commands.UpdateCustomer;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Customers.Commands
{
    public class UpdateCustomerCommandValidatorTests
    {
        private readonly UpdateCustomerCommandValidator _validator;

        public UpdateCustomerCommandValidatorTests()
        {
            _validator = new UpdateCustomerCommandValidator();
        }

        #region CustomerId & Basic Info Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_Have_Error_When_CustomerId_Is_Invalid(int customerId)
        {
            var command = CreateValidCommand() with { CustomerId = customerId };
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.CustomerId);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Should_Have_Error_When_Name_Fields_Are_Empty(string name)
        {
            var command = CreateValidCommand() with { FirstName = name, LastName = name };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.FirstName);
            result.ShouldHaveValidationErrorFor(x => x.LastName);
        }

        #endregion

        #region Email Validation

        [Theory]
        [InlineData("not-an-email")]
        [InlineData("user@")]
        public void Should_Have_Error_When_Email_Is_Invalid(string email)
        {
            var command = CreateValidCommand() with { Email = email };
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
        }

        #endregion

        #region Password Conditional Validation (Branch Testing)

        [Fact]
        public void Should_Not_Have_Error_When_Password_Is_Null_Or_Empty()
        {
            var command = CreateValidCommand() with { Password = "" };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Should_Have_Error_When_Password_Is_Provided_But_Too_Short()
        {
            var command = CreateValidCommand() with { Password = "12345" };
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Password);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Command_Is_Valid()
        {
            var command = CreateValidCommand();
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion

        private UpdateCustomerCommand CreateValidCommand() =>
            new UpdateCustomerCommand(1, "John", "Doe", "john@example.com", "NewSecurePass123");
    }
}