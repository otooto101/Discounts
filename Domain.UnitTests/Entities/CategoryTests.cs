using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;

namespace Domain.UnitTests.Entities
{
    public class CategoryTests
    {
        private const string ValidCategoryName = "Electronics";
        private const string UpdatedCategoryName = "Home Appliances";

        #region Constructor Tests

        [Fact]
        [Trait("Category", "Domain")]
        public void Constructor_GivenValidName_ShouldInitializeCorrectly()
        {
            // Arrange & Act
            var category = new Category(ValidCategoryName);

            // Assert
            category.Name.Should().Be(ValidCategoryName);
            category.CategoryId.Should().Be(0);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Constructor_GivenInvalidName_ShouldThrowDomainValidationExceptionWithCorrectMessage(string invalidName)
        {
            // Act
            Action act = () => new Category(invalidName);

            // Assert
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Category.NameEmpty);
        }

        #endregion

        #region Business Logic Tests

        [Fact]
        public void UpdateName_GivenValidNewName_ShouldUpdateProperty()
        {
            // Arrange
            var category = new Category(ValidCategoryName);

            // Act
            category.UpdateName(UpdatedCategoryName);

            // Assert
            category.Name.Should().Be(UpdatedCategoryName);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void UpdateName_GivenInvalidName_ShouldThrowAndMaintainState(string invalidName)
        {
            // Arrange
            var category = new Category(ValidCategoryName);

            // Act
            Action act = () => category.UpdateName(invalidName);

            // Assert 
            act.Should().Throw<DomainValidationException>()
               .WithMessage(DomainErrors.Category.NameEmpty);

            // State Integrity: Proves the object wasn't left in an invalid state
            category.Name.Should().Be(ValidCategoryName);
        }

        #endregion
    }
}