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
    public class TradesControllerTests
    {
        private readonly Mock<ITradeRepository> _repoMock;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<TradeService>> _loggerMock;
        private readonly TradeService _service;
        private readonly TradesController _controller;

        public TradesControllerTests()
        {
            _repoMock = new Mock<ITradeRepository>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<TradeProfile>());
            _mapper = config.CreateMapper();
            _loggerMock = new Mock<ILogger<TradeService>>();
            _service = new TradeService(_repoMock.Object, _mapper, _loggerMock.Object);
            _controller = new TradesController(_service);
        }

        [Fact]
        public async Task GetAllTrades_ReturnsOk_WhenSuccess()
        {
            var entities = new List<Trade> { new Trade { Id = 1, Account = "A" } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            var result = await _controller.GetAllTrades();

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<TradeDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetTradeById_ReturnsOk_WhenSuccess()
        {
            var entity = new Trade { Id = 1, Account = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

            var result = await _controller.GetTradeById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<TradeDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task GetTradeById_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Trade?)null);

            var result = await _controller.GetTradeById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CreateTrade_ReturnsCreated_WhenSuccess()
        {
            var dto = new TradeDto { Account = "A", DealType = "Type1" };
            var entity = new Trade { Id = 1, Account = "A" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Trade>())).ReturnsAsync(entity);

            var result = await _controller.CreateTrade(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var value = Assert.IsType<TradeDto>(created.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task CreateTrade_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("Account", "Required");
            var dto = new TradeDto();

            var result = await _controller.CreateTrade(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateTrade_ReturnsBadRequest_WhenFailure()
        {
            var dto = new TradeDto { Account = "A", DealType = "Type1" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Trade>())).ReturnsAsync((Trade?)null);

            var result = await _controller.CreateTrade(dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateTrade_ReturnsOk_WhenSuccess()
        {
            var dto = new TradeDto { Id = 1, Account = "A", DealType = "Type1" };
            var entity = new Trade { Id = 1, Account = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

            var result = await _controller.UpdateTrade(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<TradeDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task UpdateTrade_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("Account", "Required");
            var dto = new TradeDto();

            var result = await _controller.UpdateTrade(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateTrade_ReturnsNotFound_WhenFailure()
        {
            var dto = new TradeDto { Id = 1, Account = "A", DealType = "Type1" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Trade?)null);

            var result = await _controller.UpdateTrade(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteTrade_ReturnsNoContent_WhenSuccess()
        {
            var entity = new Trade { Id = 1, Account = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.DeleteAsync(entity)).ReturnsAsync(true);

            var result = await _controller.DeleteTrade(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteTrade_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Trade?)null);

            var result = await _controller.DeleteTrade(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
