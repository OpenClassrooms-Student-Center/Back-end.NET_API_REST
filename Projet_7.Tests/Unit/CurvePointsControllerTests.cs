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
    public class CurvePointsControllerTests
    {
        private readonly Mock<ICurvePointRepository> _repoMock;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<CurvePointService>> _loggerMock;
        private readonly CurvePointService _service;
        private readonly CurvePointsController _controller;

        public CurvePointsControllerTests()
        {
            _repoMock = new Mock<ICurvePointRepository>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<CurvePointProfile>());
            _mapper = config.CreateMapper();
            _loggerMock = new Mock<ILogger<CurvePointService>>();
            _service = new CurvePointService(_repoMock.Object, _mapper, _loggerMock.Object);
            _controller = new CurvePointsController(_service);
        }

        [Fact]
        public async Task GetAllCurvePoints_ReturnsOk_WhenSuccess()
        {
            var entities = new List<CurvePoint> { new CurvePoint { Id = 1, CurveId = 1 } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            var result = await _controller.GetAllCurvePoints();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<CurvePointDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetCurvePointById_ReturnsOk_WhenSuccess()
        {
            var entity = new CurvePoint { Id = 1, CurveId = 1 };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

            var result = await _controller.GetCurvePointById(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<CurvePointDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task GetCurvePointById_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((CurvePoint?)null);

            var result = await _controller.GetCurvePointById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateCurvePoint_ReturnsCreated_WhenSuccess()
        {
            var dto = new CurvePointDto { CurveId = 1 };
            var entity = new CurvePoint { Id = 1, CurveId = 1 };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<CurvePoint>())).ReturnsAsync(entity);

            var result = await _controller.CreateCurvePoint(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<CurvePointDto>(created.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task CreateCurvePoint_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("CurveId", "Required");
            var dto = new CurvePointDto();

            var result = await _controller.CreateCurvePoint(dto);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateCurvePoint_ReturnsBadRequest_WhenFailure()
        {
            var dto = new CurvePointDto { CurveId = 1 };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<CurvePoint>())).ReturnsAsync((CurvePoint?)null);

            var result = await _controller.CreateCurvePoint(dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateCurvePoint_ReturnsOk_WhenSuccess()
        {
            var dto = new CurvePointDto { Id = 1, CurveId = 1 };
            var entity = new CurvePoint { Id = 1, CurveId = 1 };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

            var result = await _controller.UpdateCurvePoint(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<CurvePointDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task UpdateCurvePoint_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("CurveId", "Required");
            var dto = new CurvePointDto();

            var result = await _controller.UpdateCurvePoint(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateCurvePoint_ReturnsNotFound_WhenFailure()
        {
            var dto = new CurvePointDto { Id = 1, CurveId = 1 };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((CurvePoint?)null);

            var result = await _controller.UpdateCurvePoint(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteCurvePoint_ReturnsNoContent_WhenSuccess()
        {
            var entity = new CurvePoint { Id = 1, CurveId = 1 };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.DeleteAsync(entity)).ReturnsAsync(true);

            var result = await _controller.DeleteCurvePoint(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteCurvePoint_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((CurvePoint?)null);

            var result = await _controller.DeleteCurvePoint(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
