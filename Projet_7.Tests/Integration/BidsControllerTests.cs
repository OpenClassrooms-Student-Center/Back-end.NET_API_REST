using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Newtonsoft.Json;
using Projet_7.Core.DTO;


namespace Projet_7.Tests.Integration
{
    public class BidsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public BidsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllBids_Should_Return_Ok_With_List()
        {
            // Act
            var response = await _client.GetAsync("/Bids");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var bids = JsonConvert.DeserializeObject<List<BidDto>>(content);
            Assert.NotNull(bids);
        }

        [Fact]
        public async Task GetBidById_Should_Return_Ok_When_Found()
        {
            // Arrange
            var bidId = await CreateTestBidAsync();

            // Act
            var response = await _client.GetAsync($"/Bids/{bidId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var bid = JsonConvert.DeserializeObject<BidDto>(content);
            Assert.NotNull(bid);
            Assert.Equal("Test", bid.Account);
        }

        [Fact]
        public async Task GetBidById_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.GetAsync("/Bids/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateBid_Should_Return_Created_And_Save()
        {
            // Arrange
            var newBid = new BidDto
            {
                Account = "Created",
                BidType = "Limit",
                BidQuantity = 20
            };

            // Act
            var response = await _client.PostAsJsonAsync("/Bids", newBid);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var createdBid = JsonConvert.DeserializeObject<BidDto>(content);
            Assert.NotNull(createdBid);
            Assert.Equal("Created", createdBid.Account);
            Assert.True(createdBid.Id > 0);
        }

        [Fact]
        public async Task CreateBid_Should_Return_BadRequest_When_InvalidModel()
        {
            // Arrange
            var invalidBid = new BidDto
            {
                Account = "", // Invalid
                BidType = "",
                BidQuantity = -1
            };

            // Act
            var response = await _client.PostAsJsonAsync("/Bids", invalidBid);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateBid_Should_Return_Ok_With_Updated_Values()
        {
            // Arrange
            var bidId = await CreateTestBidAsync();
            var updateDto = new BidDto
            {
                Id = bidId,
                Account = "Updated",
                BidType = "New",
                BidQuantity = 15
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/Bids/{bidId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var updatedBid = JsonConvert.DeserializeObject<BidDto>(content);
            Assert.NotNull(updatedBid);
            Assert.Equal("Updated", updatedBid.Account);
        }

        [Fact]
        public async Task UpdateBid_Should_Return_NotFound_When_Bid_NotExists()
        {
            // Arrange
            var updateDto = new BidDto
            {
                Account = "X",
                BidType = "Y",
                BidQuantity = 10
            };

            // Act
            var response = await _client.PutAsJsonAsync("/Bids/999999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteBid_Should_Return_NoContent_And_Remove()
        {
            // Arrange
            var bidId = await CreateTestBidAsync();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/Bids/{bidId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Verify it's deleted
            var getResponse = await _client.GetAsync($"/Bids/{bidId}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteBid_Should_Return_NotFound_When_Bid_NotExists()
        {
            // Act
            var response = await _client.DeleteAsync("/Bids/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<int> CreateTestBidAsync()
        {
            var testBid = new BidDto
            {
                Account = "Test",
                BidType = "Spot",
                BidQuantity = 10
            };

            var response = await _client.PostAsJsonAsync("/Bids", testBid);
            var content = await response.Content.ReadAsStringAsync();
            var createdBid = JsonConvert.DeserializeObject<BidDto>(content);

            Assert.NotNull(createdBid);
            return createdBid.Id;
        }
    }
}
