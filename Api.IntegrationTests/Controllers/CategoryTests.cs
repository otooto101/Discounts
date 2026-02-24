using Api.IntegrationTests.Abstractions;
using Application.Common.Dtos;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Controllers
{
    public class CategoryTests(WebApplicationFactory<Program> factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnOk_AndIncludeAllSeededCategories()
        {
            var categories = new List<Category>
            {
                new Category("Food & Drinks"),
                new Category("Wellness"),
                new Category("Entertainment")
            };

            DbContext.Categories.AddRange(categories);
            await DbContext.SaveChangesAsync();

            // Act
            var response = await Client.GetAsync("/api/v1/categories");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();

            Assert.NotNull(result);
            Assert.Equal(3, result.Count);

            Assert.Contains(result, c => c.Name == "Wellness");
        }

        [Fact]
        public async Task GetAll_ShouldReturnEmptyList_WhenNoCategoriesExist()
        {
            // Arrange

            // Act
            var response = await Client.GetAsync("/api/v1/categories");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
            Assert.Empty(result!);
        }
    }
}