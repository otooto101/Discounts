using Application.Features.Categories.Commands.UpdateCategory;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace Application.UnitTests.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandHandlerTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock;
    private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
    private readonly UpdateCategoryCommandHandler _handler;

    public UpdateCategoryCommandHandlerTests()
    {
        _repositoryMock = new Mock<ICategoryRepository>();
        _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
        _handler = new UpdateCategoryCommandHandler(_repositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCategoryExists_ShouldUpdateNameAndSaveChanges()
    {
        // Arrange
        var command = new UpdateCategoryCommand(1, "Updated Electronics");
        var existingCategory = new Category("Original Name"); // Assuming internal/public constructor

        _repositoryMock.Setup(x => x.GetByIdAsync(command.CategoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCategory);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        existingCategory.Name.Should().Be(command.Name); // Verifies the domain method was called
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCategoryDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new UpdateCategoryCommand(99, "New Name");
        _repositoryMock.Setup(x => x.GetByIdAsync(command.CategoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Category));
        await act.Should().ThrowAsync<NotFoundException>().WithMessage(expectedMessage);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}