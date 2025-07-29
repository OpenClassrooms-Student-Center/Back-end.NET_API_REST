using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Newtonsoft.Json;
using Projet_7.Core.DTO;

namespace Projet_7.Tests.Integration
{
    public class TradesControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public TradesControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllTrades_Should_Return_Ok_With_List()
        {
            // Act
            var response = await _client.GetAsync("/Trades");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var trades = JsonConvert.DeserializeObject<List<TradeDto>>(content);
            Assert.NotNull(trades);
        }

        [Fact]
        public async Task GetTradeById_Should_Return_Ok_When_Found()
        {
            // Arrange
            var tradeId = await CreateTestTradeAsync();

            // Act
            var response = await _client.GetAsync($"/Trades/{tradeId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var trade = JsonConvert.DeserializeObject<TradeDto>(content);
            Assert.NotNull(trade);
            Assert.Equal("Test", trade.Account);
        }

        [Fact]
        public async Task GetTradeById_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.GetAsync("/Trades/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateTrade_Should_Return_Created_And_Save()
        {
            // Arrange
            var newTrade = new TradeDto
            {
                Account = "Created Trade",
                DealType= "Done"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/Trades", newTrade);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var createdTrade = JsonConvert.DeserializeObject<TradeDto>(content);
            Assert.NotNull(createdTrade);
            Assert.Equal("Created Trade", createdTrade.Account);
            Assert.True(createdTrade.Id > 0);
        }

        [Fact]
        public async Task CreateTrade_Should_Return_BadRequest_When_InvalidModel()
        {
            // Arrange
            var invalidTrade = new TradeDto
            {
                Account = "" // Invalid
            };

            // Act
            var response = await _client.PostAsJsonAsync("/Trades", invalidTrade);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateTrade_Should_Return_Ok_With_Updated_Values()
        {
            // Arrange
            var tradeId = await CreateTestTradeAsync();
            var updateDto = new TradeDto
            {
                Id = tradeId,
                Account = "Updated Trade",
                DealType = "Updated Type"
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/Trades/{tradeId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var updatedTrade = JsonConvert.DeserializeObject<TradeDto>(content);
            Assert.NotNull(updatedTrade);
            Assert.Equal("Updated Trade", updatedTrade.Account);
        }

        [Fact]
        public async Task UpdateTrade_Should_Return_NotFound_When_NotExists()
        {
            // Arrange
            var updateDto = new TradeDto
            {
                Account = "X",
                DealType = "Done"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/Trades/999999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteTrade_Should_Return_NoContent_And_Remove()
        {
            // Arrange
            var tradeId = await CreateTestTradeAsync();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/Trades/{tradeId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Verify it's deleted
            var getResponse = await _client.GetAsync($"/Trades/{tradeId}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteTrade_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.DeleteAsync("/Trades/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<int> CreateTestTradeAsync()
        {
            var testTrade = new TradeDto
            {
                Account = "Test",
                DealType = "Done"
            };

            var response = await _client.PostAsJsonAsync("/Trades", testTrade);
            var content = await response.Content.ReadAsStringAsync();
            var createdTrade = JsonConvert.DeserializeObject<TradeDto>(content);

            Assert.NotNull(createdTrade);
            return createdTrade.Id;
        }
    }
}
