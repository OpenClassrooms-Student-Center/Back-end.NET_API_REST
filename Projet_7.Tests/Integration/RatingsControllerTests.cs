using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Newtonsoft.Json;
using Projet_7.Core.DTO;

namespace Projet_7.Tests.Integration
{
    public class RatingsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public RatingsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllRatings_Should_Return_Ok_With_List()
        {
            // Act
            var response = await _client.GetAsync("/Ratings");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var ratings = JsonConvert.DeserializeObject<List<RatingDto>>(content);
            Assert.NotNull(ratings);
        }

        [Fact]
        public async Task GetRatingById_Should_Return_Ok_When_Found()
        {
            // Arrange
            var ratingId = await CreateTestRatingAsync();

            // Act
            var response = await _client.GetAsync($"/Ratings/{ratingId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var rating = JsonConvert.DeserializeObject<RatingDto>(content);
            Assert.NotNull(rating);
            Assert.Equal("A", rating.MoodysRating);
        }

        [Fact]
        public async Task GetRatingById_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.GetAsync("/Ratings/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateRating_Should_Return_Created_And_Save()
        {
            // Arrange
            var newRating = new RatingDto
            {
                MoodysRating = "AAA",
                SandPRating = "AAA",
                FitchRating = "AAA"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/Ratings", newRating);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var createdRating = JsonConvert.DeserializeObject<RatingDto>(content);
            Assert.NotNull(createdRating);
            Assert.Equal("AAA", createdRating.MoodysRating);
            Assert.True(createdRating.Id > 0);
        }

        [Fact]
        public async Task UpdateRating_Should_Return_Ok_With_Updated_Values()
        {
            // Arrange
            var ratingId = await CreateTestRatingAsync();
            var updateDto = new RatingDto
            {
                Id = ratingId,
                MoodysRating = "B",
                SandPRating = "B",
                FitchRating = "B"
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/Ratings/{ratingId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var updatedRating = JsonConvert.DeserializeObject<RatingDto>(content);
            Assert.NotNull(updatedRating);
            Assert.Equal("B", updatedRating.MoodysRating);
        }

        [Fact]
        public async Task UpdateRating_Should_Return_NotFound_When_NotExists()
        {
            // Arrange
            var updateDto = new RatingDto
            {
                MoodysRating = "X",
                SandPRating = "X",
                FitchRating = "X"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/Ratings/999999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteRating_Should_Return_NoContent_And_Remove()
        {
            // Arrange
            var ratingId = await CreateTestRatingAsync();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/Ratings/{ratingId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Verify it's deleted
            var getResponse = await _client.GetAsync($"/Ratings/{ratingId}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteRating_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.DeleteAsync("/Ratings/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<int> CreateTestRatingAsync()
        {
            var testRating = new RatingDto
            {
                MoodysRating = "A",
                SandPRating = "A",
                FitchRating = "A"
            };

            var response = await _client.PostAsJsonAsync("/Ratings", testRating);
            var content = await response.Content.ReadAsStringAsync();
            var createdRating = JsonConvert.DeserializeObject<RatingDto>(content);

            Assert.NotNull(createdRating);
            return createdRating.Id;
        }
    }
}
