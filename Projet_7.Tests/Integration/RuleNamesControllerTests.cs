using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Newtonsoft.Json;
using Projet_7.Core.DTO;

namespace Projet_7.Tests.Integration
{
    public class RuleNamesControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public RuleNamesControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllRuleNames_Should_Return_Ok_With_List()
        {
            // Act
            var response = await _client.GetAsync("/RuleNames");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var ruleNames = JsonConvert.DeserializeObject<List<RuleNameDto>>(content);
            Assert.NotNull(ruleNames);
        }

        [Fact]
        public async Task GetRuleNameById_Should_Return_Ok_When_Found()
        {
            // Arrange
            var ruleNameId = await CreateTestRuleNameAsync();

            // Act
            var response = await _client.GetAsync($"/RuleNames/{ruleNameId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var ruleName = JsonConvert.DeserializeObject<RuleNameDto>(content);
            Assert.NotNull(ruleName);
            Assert.Equal("Test", ruleName.Name);
        }

        [Fact]
        public async Task GetRuleNameById_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.GetAsync("/RuleNames/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateRuleName_Should_Return_Created_And_Save()
        {
            // Arrange
            var newRuleName = new RuleNameDto
            {
                Name = "Created Rule"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/RuleNames", newRuleName);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var createdRuleName = JsonConvert.DeserializeObject<RuleNameDto>(content);
            Assert.NotNull(createdRuleName);
            Assert.Equal("Created Rule", createdRuleName.Name);
            Assert.True(createdRuleName.Id > 0);
        }

        [Fact]
        public async Task UpdateRuleName_Should_Return_Ok_With_Updated_Values()
        {
            // Arrange
            var ruleNameId = await CreateTestRuleNameAsync();
            var updateDto = new RuleNameDto
            {
                Id = ruleNameId,
                Name = "Updated Rule"
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/RuleNames/{ruleNameId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var updatedRuleName = JsonConvert.DeserializeObject<RuleNameDto>(content);
            Assert.NotNull(updatedRuleName);
            Assert.Equal("Updated Rule", updatedRuleName.Name);
        }

        [Fact]
        public async Task UpdateRuleName_Should_Return_NotFound_When_NotExists()
        {
            // Arrange
            var updateDto = new RuleNameDto
            {
                Name = "X"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/RuleNames/999999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteRuleName_Should_Return_NoContent_And_Remove()
        {
            // Arrange
            var ruleNameId = await CreateTestRuleNameAsync();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/RuleNames/{ruleNameId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Verify it's deleted
            var getResponse = await _client.GetAsync($"/RuleNames/{ruleNameId}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteRuleName_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.DeleteAsync("/RuleNames/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<int> CreateTestRuleNameAsync()
        {
            var testRuleName = new RuleNameDto
            {
                Name = "Test"
            };

            var response = await _client.PostAsJsonAsync("/RuleNames", testRuleName);
            var content = await response.Content.ReadAsStringAsync();
            var createdRuleName = JsonConvert.DeserializeObject<RuleNameDto>(content);

            Assert.NotNull(createdRuleName);
            return createdRuleName.Id;
        }
    }
}
