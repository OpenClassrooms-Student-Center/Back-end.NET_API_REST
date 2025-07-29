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
    public class BidsControllerTests
    {
        private readonly Mock<IBidRepository> _repoMock;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<BidService>> _loggerMock;
        private readonly BidService _service;
        private readonly BidsController _controller;

        public BidsControllerTests()
        {
            _repoMock = new Mock<IBidRepository>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<BidProfile>());
            _mapper = config.CreateMapper();
            _loggerMock = new Mock<ILogger<BidService>>();
            _service = new BidService(_repoMock.Object, _mapper, _loggerMock.Object);
            _controller = new BidsController(_service);
        }

        [Fact]
        public async Task GetAllBids_ReturnsOk_WhenSuccess()
        {
            var entities = new List<Bid> { new Bid { Id = 1, Account = "A", BidType = "Type1" } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            var result = await _controller.GetAllBids();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<BidDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetBidById_ReturnsOk_WhenSuccess()
        {
            var entity = new Bid { Id = 1, Account = "A", BidType = "Type1" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

            var result = await _controller.GetBidById(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<BidDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task GetBidById_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Bid?)null);

            var result = await _controller.GetBidById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateBid_ReturnsCreated_WhenSuccess()
        {
            var dto = new BidDto { Account = "A", BidType = "Type1" };
            var entity = new Bid { Id = 1, Account = "A", BidType = "Type1" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Bid>())).ReturnsAsync(entity);

            var result = await _controller.CreateBid(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<BidDto>(created.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task CreateBid_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("Account", "Required");
            var dto = new BidDto();

            var result = await _controller.CreateBid(dto);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateBid_ReturnsBadRequest_WhenFailure()
        {
            var dto = new BidDto { Account = "A", BidType = "Type1" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Bid>())).ReturnsAsync((Bid?)null);

            var result = await _controller.CreateBid(dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateBid_ReturnsOk_WhenSuccess()
        {
            var dto = new BidDto { Id = 1, Account = "A", BidType = "Type1" };
            var entity = new Bid { Id = 1, Account = "A", BidType = "Type1" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

            var result = await _controller.UpdateBid(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<BidDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task UpdateBid_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("Account", "Required");
            var dto = new BidDto();

            var result = await _controller.UpdateBid(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateBid_ReturnsNotFound_WhenFailure()
        {
            var dto = new BidDto { Id = 1, Account = "A", BidType = "Type1" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Bid?)null);

            var result = await _controller.UpdateBid(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteBid_ReturnsNoContent_WhenSuccess()
        {
            var entity = new Bid { Id = 1, Account = "A", BidType = "Type1" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.DeleteAsync(entity)).ReturnsAsync(true);

            var result = await _controller.DeleteBid(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteBid_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Bid?)null);

            var result = await _controller.DeleteBid(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
