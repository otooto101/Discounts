using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;

namespace Domain.UnitTests.Entities
{
    public class CustomerTests
    {
        private const string ValidIdentityId = "auth0|123456";
        private const string ValidFirstName = "John";
        private const string ValidLastName = "Doe";

        #region Constructor & Boundary Tests

        [Fact]
        public void Constructor_GivenValidData_ShouldInitializeCorrectly()
        {
            // Act
            var customer = new Customer(ValidIdentityId, ValidFirstName, ValidLastName);

            // Assert
            customer.IdentityId.Should().Be(ValidIdentityId);
            customer.FirstName.Should().Be(ValidFirstName);
            customer.LastName.Should().Be(ValidLastName);
            customer.CustomerId.Should().Be(0);
        }

        [Theory]
        [InlineData("", ValidFirstName, ValidLastName, DomainErrors.Customer.IdentityRequired)]
        [InlineData(" ", ValidFirstName, ValidLastName, DomainErrors.Customer.IdentityRequired)]
        [InlineData(null, ValidFirstName, ValidLastName, DomainErrors.Customer.IdentityRequired)]
        [InlineData(ValidIdentityId, "", ValidLastName, DomainErrors.Customer.FirstNameRequired)]
        [InlineData(ValidIdentityId, "  ", ValidLastName, DomainErrors.Customer.FirstNameRequired)]
        [InlineData(ValidIdentityId, null, ValidLastName, DomainErrors.Customer.FirstNameRequired)]
        [InlineData(ValidIdentityId, ValidFirstName, "", DomainErrors.Customer.LastNameRequired)]
        [InlineData(ValidIdentityId, ValidFirstName, "    ", DomainErrors.Customer.LastNameRequired)]
        [InlineData(ValidIdentityId, ValidFirstName, null, DomainErrors.Customer.LastNameRequired)]
        public void Constructor_GivenInvalidData_ShouldThrowDomainValidationException(
            string identityId, string firstName, string lastName, string expectedMessage)
        {
            // Act
            Action act = () => new Customer(identityId, firstName, lastName);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);
        }

        #endregion

        #region Profile Update Tests

        [Fact]
        public void UpdateProfile_GivenValidData_ShouldUpdateProperties()
        {
            // Arrange
            var customer = new Customer(ValidIdentityId, ValidFirstName, ValidLastName);
            var newFirstName = "Jane";
            var newLastName = "Smith";

            // Act
            customer.UpdateProfile(newFirstName, newLastName);

            // Assert
            customer.FirstName.Should().Be(newFirstName);
            customer.LastName.Should().Be(newLastName);
        }

        [Theory]
        [InlineData("", ValidLastName, DomainErrors.Customer.FirstNameRequired)]
        [InlineData(null, ValidLastName, DomainErrors.Customer.FirstNameRequired)]
        [InlineData(ValidFirstName, "", DomainErrors.Customer.LastNameRequired)]
        [InlineData(ValidFirstName, " ", DomainErrors.Customer.LastNameRequired)]
        public void UpdateProfile_GivenInvalidData_ShouldThrowAndMaintainState(
            string newFirstName, string newLastName, string expectedMessage)
        {
            // Arrange
            var customer = new Customer(ValidIdentityId, ValidFirstName, ValidLastName);

            // Act
            Action act = () => customer.UpdateProfile(newFirstName, newLastName);

            // Assert: Branch - ensuring both 'if' blocks in UpdateProfile are hit
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);

            customer.FirstName.Should().Be(ValidFirstName);
            customer.LastName.Should().Be(ValidLastName);
        }

        #endregion
    }
}