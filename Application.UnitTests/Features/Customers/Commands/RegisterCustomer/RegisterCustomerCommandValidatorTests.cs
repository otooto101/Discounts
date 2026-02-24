using Application.Features.Customers.Commands.RegisterCustomer;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Features.Customers.Commands
{
    public class RegisterCustomerCommandValidatorTests
    {
        private readonly RegisterCustomerCommandValidator _validator;

        public RegisterCustomerCommandValidatorTests()
        {
            _validator = new RegisterCustomerCommandValidator();
        }

        #region FirstName & LastName Validation

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData(" ")]
        public void Should_Have_Error_When_FirstName_Is_Empty(string firstName)
        {
            var command = new RegisterCustomerCommand(firstName, "Doe", "test@test.com", "Password123");
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.FirstName);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Should_Have_Error_When_LastName_Is_Empty(string lastName)
        {
            var command = new RegisterCustomerCommand("John", lastName, "test@test.com", "Password123");
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.LastName);
        }

        #endregion

        #region Email Validation

        [Fact]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var command = new RegisterCustomerCommand("John", "Doe", "", "Password123");
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Theory]
        [InlineData("invalid-email")]
        [InlineData("john@")]
        [InlineData("@doe.com")]
        public void Should_Have_Error_When_Email_Format_Is_Invalid(string invalidEmail)
        {
            var command = new RegisterCustomerCommand("John", "Doe", invalidEmail, "Password123");
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
        }

        #endregion

        #region Password Validation

        [Fact]
        public void Should_Have_Error_When_Password_Is_Empty()
        {
            var command = new RegisterCustomerCommand("John", "Doe", "test@test.com", "");
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Should_Have_Error_When_Password_Is_Too_Short()
        {
            var command = new RegisterCustomerCommand("John", "Doe", "test@test.com", "12345");
            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Password);
        }

        #endregion

        #region Success Path

        [Fact]
        public void Should_Not_Have_Errors_When_Command_Is_Valid()
        {
            var command = new RegisterCustomerCommand("John", "Doe", "john.doe@example.com", "SecurePass123");
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        #endregion
    }
}