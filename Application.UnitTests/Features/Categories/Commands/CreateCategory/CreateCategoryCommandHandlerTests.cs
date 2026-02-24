using Application.Features.Categories.Commands.CreateCategory;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandlerTests
    {
        private readonly Mock<ICategoryRepository> _repositoryMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly CreateCategoryCommandHandler _handler;

        public CreateCategoryCommandHandlerTests()
        {
            _repositoryMock = new Mock<ICategoryRepository>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _handler = new CreateCategoryCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldAddCategorySaveChangesAndReturnId()
        {
            var command = new CreateCategoryCommand("Electronics & Gadgets");
            var ct = CancellationToken.None;
            var expectedCategoryId = 42;

            _repositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Category>(), ct))
                .Callback<Category, CancellationToken>((category, _) =>
                {
                    var propertyInfo = typeof(Category).GetProperty(nameof(Category.CategoryId));
                    propertyInfo?.SetValue(category, expectedCategoryId);
                })
                .ReturnsAsync((Category c, CancellationToken _) => c);

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync(ct))
                .ReturnsAsync(1);

            var result = await _handler.Handle(command, ct);

            // Assert
            result.Should().Be(expectedCategoryId);

            _repositoryMock.Verify(x => x.AddAsync(
                It.Is<Category>(c => c.Name == "Electronics & Gadgets"), ct),
                Times.Once);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(ct), Times.Once);
        }
    }
}
