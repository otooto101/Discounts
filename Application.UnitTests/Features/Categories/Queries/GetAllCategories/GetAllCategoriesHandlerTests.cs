using Application.Features.Categories.Queries.GetAllCategories;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Specifications.Categories;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Categories.Queries.GetAllCategories;

public class GetAllCategoriesHandlerTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock;
    private readonly GetAllCategoriesHandler _handler;

    public GetAllCategoriesHandlerTests()
    {
        _repositoryMock = new Mock<ICategoryRepository>();
        _handler = new GetAllCategoriesHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCategoriesExist_ShouldReturnListOfCategoryDtos()
    {
        // Arrange
        var cat1 = new Category("Electronics");
        cat1.SetPrivateProperty(nameof(Category.CategoryId), 1);

        var cat2 = new Category("Home & Garden");
        cat2.SetPrivateProperty(nameof(Category.CategoryId), 2);

        var categories = new List<Category> { cat1, cat2 };

        _repositoryMock
            .Setup(x => x.ListAsync(It.IsAny<GetAllCategoriesSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(categories);

        var query = new GetAllCategoriesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);

        // Verify Mapping (Mapster)
        result[0].Name.Should().Be("Electronics");
        result[0].CategoryId.Should().Be(1);
        result[1].Name.Should().Be("Home & Garden");
        result[1].CategoryId.Should().Be(2);

        // Verify Specification was used
        _repositoryMock.Verify(x => x.ListAsync(
            It.IsAny<GetAllCategoriesSpec>(),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoCategoriesExist_ShouldReturnEmptyList()
    {
        // Arrange
        _repositoryMock
            .Setup(x => x.ListAsync(It.IsAny<GetAllCategoriesSpec>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Category>());

        var query = new GetAllCategoriesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}