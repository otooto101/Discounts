using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;

namespace Domain.UnitTests.Entities
{
    public class MerchantTests
    {
        private const string ValidIdentityId = "auth0|merchant123";
        private const string ValidCompanyName = "Tech Discounts Corp";
        private const string ValidEmail = "admin@techdiscounts.com";

        #region Constructor & Boundary Tests

        [Fact]
        public void Constructor_WithValidData_ShouldInitializeCorrectly()
        {
            // Act
            var merchant = new Merchant(ValidIdentityId, ValidCompanyName, ValidEmail);

            // Assert
            merchant.IdentityId.Should().Be(ValidIdentityId);
            merchant.CompanyName.Should().Be(ValidCompanyName);
            merchant.ContactEmail.Should().Be(ValidEmail);
            merchant.IsActive.Should().BeTrue();
            merchant.Offers.Should().NotBeNull().And.BeEmpty();
        }

        [Theory]
        [InlineData("", ValidCompanyName, ValidEmail, DomainErrors.Merchant.IdentityRequired)]
        [InlineData(" ", ValidCompanyName, ValidEmail, DomainErrors.Merchant.IdentityRequired)]
        [InlineData(null, ValidCompanyName, ValidEmail, DomainErrors.Merchant.IdentityRequired)]
        [InlineData(ValidIdentityId, "", ValidEmail, DomainErrors.Merchant.CompanyNameRequired)]
        [InlineData(ValidIdentityId, null, ValidEmail, DomainErrors.Merchant.CompanyNameRequired)]
        [InlineData(ValidIdentityId, ValidCompanyName, "", DomainErrors.Merchant.EmailRequired)]
        [InlineData(ValidIdentityId, ValidCompanyName, "  ", DomainErrors.Merchant.EmailRequired)]
        public void Constructor_WithInvalidData_ShouldThrowDomainValidationException(
            string identityId, string companyName, string email, string expectedMessage)
        {
            // Act
            Action act = () => new Merchant(identityId, companyName, email);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(expectedMessage);
        }

        #endregion

        #region Update Logic Tests

        [Fact]
        public void UpdateInfo_WithValidData_ShouldUpdateProperties()
        {
            // Arrange
            var merchant = new Merchant(ValidIdentityId, ValidCompanyName, ValidEmail);
            var newName = "New Company Name";
            var newEmail = "new@email.com";

            // Act
            merchant.UpdateInfo(newName, newEmail);

            // Assert
            merchant.CompanyName.Should().Be(newName);
            merchant.ContactEmail.Should().Be(newEmail);
        }

        [Theory]
        [InlineData("", ValidEmail)]
        [InlineData("   ", ValidEmail)]
        [InlineData(null, ValidEmail)]
        public void UpdateInfo_WithInvalidCompanyName_ShouldThrowAndMaintainOriginalState(
            string invalidName, string email)
        {
            // Arrange
            var merchant = new Merchant(ValidIdentityId, ValidCompanyName, ValidEmail);

            // Act
            Action act = () => merchant.UpdateInfo(invalidName, email);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Merchant.CompanyNameRequired);

            merchant.CompanyName.Should().Be(ValidCompanyName);
            merchant.ContactEmail.Should().Be(ValidEmail);
        }

        #endregion
    }
}