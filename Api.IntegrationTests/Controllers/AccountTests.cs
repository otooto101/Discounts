using Api.IntegrationTests.Abstractions;
using Application.Common.Dtos.User;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Controllers
{
    public class AccountTests(WebApplicationFactory<Program> factory) : BaseIntegrationTest(factory)
    {
        #region Registration
        [Fact]
        public async Task Register_ShouldCreateUser_WhenDataIsValid()
        {
            // Arrange
            var email = "oto.integration@discounts.ge";
            var command = new
            {
                FirstName = "Oto",
                LastName = "Tester",
                Email = email,
                Password = "Password123!"
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/v1/account/register", command);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var identityUserExists = await IdentityContext.Users.AnyAsync(u => u.Email == email);
            Assert.True(identityUserExists, "Identity user should be created in AspNetUsers table.");

            var customerExists = await DbContext.Customers.AnyAsync(c =>
                c.FirstName == command.FirstName &&
                c.LastName == command.LastName);

            Assert.True(customerExists, "Customer record should be created in the Domain database.");
        }
        #endregion

        #region Login
        [Fact]
        public async Task Login_ShouldReturnJwt_WhenCredentialsAreCorrect()
        {
            var email = "login.test@discounts.ge";
            var password = "Password123!";

            await Client.PostAsJsonAsync("/api/v1/account/register", new
            {
                FirstName = "Login",
                LastName = "User",
                Email = email,
                Password = password
            });

            var loginRequest = new { Email = email, Password = password };

            // Act
            var response = await Client.PostAsJsonAsync("/api/v1/account/login", loginRequest);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(authResult?.Token);
            Assert.Equal("Customer", authResult.Role);
        }
        #endregion
    }
}