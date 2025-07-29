using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Newtonsoft.Json;
using Projet_7.Core.DTO;

namespace Projet_7.Tests.Integration
{
    public class CurvePointsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public CurvePointsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllCurvePoints_Should_Return_Ok_With_List()
        {
            // Act
            var response = await _client.GetAsync("/CurvePoints");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var curvePoints = JsonConvert.DeserializeObject<List<CurvePointDto>>(content);
            Assert.NotNull(curvePoints);
        }

        [Fact]
        public async Task GetCurvePointById_Should_Return_Ok_When_Found()
        {
            // Arrange
            var curvePointId = await CreateTestCurvePointAsync();

            // Act
            var response = await _client.GetAsync($"/CurvePoints/{curvePointId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var curvePoint = JsonConvert.DeserializeObject<CurvePointDto>(content);
            Assert.NotNull(curvePoint);
            Assert.Equal((byte)1, curvePoint.CurveId);
        }

        [Fact]
        public async Task GetCurvePointById_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.GetAsync("/CurvePoints/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateCurvePoint_Should_Return_Created_And_Save()
        {
            // Arrange
            var newCurvePoint = new CurvePointDto
            {
                CurveId = 1,
                Term = 5,
                CurvePointValue = 3.5
            };

            // Act
            var response = await _client.PostAsJsonAsync("/CurvePoints", newCurvePoint);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var createdCurvePoint = JsonConvert.DeserializeObject<CurvePointDto>(content);
            Assert.NotNull(createdCurvePoint);
            Assert.Equal((byte)1, createdCurvePoint.CurveId);
            Assert.True(createdCurvePoint.Id > 0);
        }

        [Fact]
        public async Task CreateCurvePoint_Should_Return_BadRequest_When_InvalidModel()
        {
            // Arrange
            var invalidCurvePoint = new CurvePointDto
            {
                CurveId = 0, // Invalid
                Term = -1,
                CurvePointValue = -1
            };

            // Act
            var response = await _client.PostAsJsonAsync("/CurvePoints", invalidCurvePoint);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateCurvePoint_Should_Return_Ok_With_Updated_Values()
        {
            // Arrange
            var curvePointId = await CreateTestCurvePointAsync();
            var updateDto = new CurvePointDto
            {
                Id = curvePointId,
                CurveId = 2,
                Term = 2,
                CurvePointValue = 5
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/CurvePoints/{curvePointId}", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            var updatedCurvePoint = JsonConvert.DeserializeObject<CurvePointDto>(content);
            Assert.NotNull(updatedCurvePoint);
            Assert.Equal((byte)2, updatedCurvePoint.CurveId);
        }

        [Fact]
        public async Task UpdateCurvePoint_Should_Return_NotFound_When_NotExists()
        {
            // Arrange
            var updateDto = new CurvePointDto
            {
                CurveId = 9,
                Term = 9,
                CurvePointValue = 9
            };

            // Act
            var response = await _client.PutAsJsonAsync("/CurvePoints/999999", updateDto);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteCurvePoint_Should_Return_NoContent_And_Remove()
        {
            // Arrange
            var curvePointId = await CreateTestCurvePointAsync();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/CurvePoints/{curvePointId}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Verify it's deleted
            var getResponse = await _client.GetAsync($"/CurvePoints/{curvePointId}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteCurvePoint_Should_Return_NotFound_When_NotExists()
        {
            // Act
            var response = await _client.DeleteAsync("/CurvePoints/999999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<int> CreateTestCurvePointAsync()
        {
            var testCurvePoint = new CurvePointDto
            {
                CurveId = 1,
                Term = 2.5,
                CurvePointValue = 1.2
            };

            var response = await _client.PostAsJsonAsync("/CurvePoints", testCurvePoint);
            var content = await response.Content.ReadAsStringAsync();
            var createdCurvePoint = JsonConvert.DeserializeObject<CurvePointDto>(content);

            Assert.NotNull(createdCurvePoint);
            return createdCurvePoint.Id;
        }
    }
}

