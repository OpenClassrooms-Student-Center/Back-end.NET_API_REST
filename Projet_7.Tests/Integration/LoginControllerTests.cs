using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Net.Http.Json;
using Newtonsoft.Json.Linq;
using Projet_7.Core.Domain;

namespace Projet_7.Tests.Integration
{
    public class LoginControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public LoginControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsJwtToken()
        {
            // Arrange
            await SeedTestUserAsync();
            var loginModel = new { UserName = "testuser", Password = "Test123!" };

            // Act
            var response = await _client.PostAsJsonAsync("/Login/login", loginModel);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);
            Assert.NotNull(json["token"]);
            var tokenValue = json["token"]!.ToString();
            Assert.NotEmpty(tokenValue);
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
        {
            // Arrange
            await SeedTestUserAsync();
            var loginModel = new { UserName = "testuser", Password = "WrongPassword!" };

            // Act
            var response = await _client.PostAsJsonAsync("/Login/login", loginModel);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithNonExistentUser_ReturnsUnauthorized()
        {
            // Arrange
            var loginModel = new { UserName = "nonexistentuser", Password = "Test123!" };

            // Act
            var response = await _client.PostAsJsonAsync("/Login/login", loginModel);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithInvalidModel_ReturnsBadRequest()
        {
            // Arrange
            var loginModel = new { UserName = "", Password = "" };

            // Act
            var response = await _client.PostAsJsonAsync("/Login/login", loginModel);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithMissingUserName_ReturnsBadRequest()
        {
            // Arrange
            var loginModel = new { Password = "Test123!" };

            // Act
            var response = await _client.PostAsJsonAsync("/Login/login", loginModel);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithMissingPassword_ReturnsBadRequest()
        {
            // Arrange
            var loginModel = new { UserName = "testuser" };

            // Act
            var response = await _client.PostAsJsonAsync("/Login/login", loginModel);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        private async Task SeedTestUserAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var existingUser = await userManager.FindByNameAsync("testuser");
            if (existingUser != null)
            {
                await userManager.DeleteAsync(existingUser);
            }

            var testUser = new User
            {
                UserName = "testuser",
                FullName = "Test User"
            };

            await userManager.CreateAsync(testUser, "Test123!");
        }
    }
}
