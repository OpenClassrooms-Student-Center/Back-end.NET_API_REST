using Microsoft.AspNetCore.Mvc;
using Moq;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Projet_7.Core.DTO;
using Projet_7.Core.Domain;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Mappings;
using Projet_7.Web.Controllers;
using Projet_7.Web.Services;

namespace Projet_7.Tests.Unit
{
    public class RatingsControllerTests
    {
        private readonly Mock<IRatingRepository> _repoMock;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<RatingService>> _loggerMock;
        private readonly RatingService _service;
        private readonly RatingsController _controller;

        public RatingsControllerTests()
        {
            _repoMock = new Mock<IRatingRepository>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<RatingProfile>());
            _mapper = config.CreateMapper();
            _loggerMock = new Mock<ILogger<RatingService>>();
            _service = new RatingService(_repoMock.Object, _mapper, _loggerMock.Object);
            _controller = new RatingsController(_service);
        }

        [Fact]
        public async Task GetAllRatings_ReturnsOk_WhenSuccess()
        {
            var entities = new List<Rating> { new Rating { Id = 1, MoodysRating = "A" } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            var result = await _controller.GetAllRatings();

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<RatingDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetRatingById_ReturnsOk_WhenSuccess()
        {
            var entity = new Rating { Id = 1, MoodysRating = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

            var result = await _controller.GetRatingById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<RatingDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task GetRatingById_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Rating?)null);

            var result = await _controller.GetRatingById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CreateRating_ReturnsCreated_WhenSuccess()
        {
            var dto = new RatingDto { MoodysRating = "A" };
            var entity = new Rating { Id = 1, MoodysRating = "A" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Rating>())).ReturnsAsync(entity);

            var result = await _controller.CreateRating(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var value = Assert.IsType<RatingDto>(created.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task CreateRating_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("MoodysRating", "Required");
            var dto = new RatingDto();

            var result = await _controller.CreateRating(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateRating_ReturnsBadRequest_WhenFailure()
        {
            var dto = new RatingDto { MoodysRating = "A" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Rating>())).ReturnsAsync((Rating?)null);

            var result = await _controller.CreateRating(dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateRating_ReturnsOk_WhenSuccess()
        {
            var dto = new RatingDto { Id = 1, MoodysRating = "A" };
            var entity = new Rating { Id = 1, MoodysRating = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

            var result = await _controller.UpdateRating(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<RatingDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task UpdateRating_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("MoodysRating", "Required");
            var dto = new RatingDto();

            var result = await _controller.UpdateRating(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateRating_ReturnsNotFound_WhenFailure()
        {
            var dto = new RatingDto { Id = 1, MoodysRating = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Rating?)null);

            var result = await _controller.UpdateRating(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteRating_ReturnsNoContent_WhenSuccess()
        {
            var entity = new Rating { Id = 1, MoodysRating = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.DeleteAsync(entity)).ReturnsAsync(true);

            var result = await _controller.DeleteRating(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteRating_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Rating?)null);

            var result = await _controller.DeleteRating(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
