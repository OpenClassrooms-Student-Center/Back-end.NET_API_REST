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
    public class RuleNamesControllerTests
    {
        private readonly Mock<IRuleNameRepository> _repoMock;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<RuleNameService>> _loggerMock;
        private readonly RuleNameService _service;
        private readonly RuleNamesController _controller;

        public RuleNamesControllerTests()
        {
            _repoMock = new Mock<IRuleNameRepository>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<RuleNameProfile>());
            _mapper = config.CreateMapper();
            _loggerMock = new Mock<ILogger<RuleNameService>>();
            _service = new RuleNameService(_repoMock.Object, _mapper, _loggerMock.Object);
            _controller = new RuleNamesController(_service);
        }

        [Fact]
        public async Task GetAllRuleNames_ReturnsOk_WhenSuccess()
        {
            var entities = new List<RuleName> { new RuleName { Id = 1, Name = "A" } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            var result = await _controller.GetAllRuleNames();

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<RuleNameDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetRuleNameById_ReturnsOk_WhenSuccess()
        {
            var entity = new RuleName { Id = 1, Name = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

            var result = await _controller.GetRuleNameById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<RuleNameDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task GetRuleNameById_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((RuleName?)null);

            var result = await _controller.GetRuleNameById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task CreateRuleName_ReturnsCreated_WhenSuccess()
        {
            var dto = new RuleNameDto { Name = "A" };
            var entity = new RuleName { Id = 1, Name = "A" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<RuleName>())).ReturnsAsync(entity);

            var result = await _controller.CreateRuleName(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var value = Assert.IsType<RuleNameDto>(created.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task CreateRuleName_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("Name", "Required");
            var dto = new RuleNameDto();

            var result = await _controller.CreateRuleName(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateRuleName_ReturnsBadRequest_WhenFailure()
        {
            var dto = new RuleNameDto { Name = "A" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<RuleName>())).ReturnsAsync((RuleName?)null);

            var result = await _controller.CreateRuleName(dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateRuleName_ReturnsOk_WhenSuccess()
        {
            var dto = new RuleNameDto { Id = 1, Name = "A" };
            var entity = new RuleName { Id = 1, Name = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

            var result = await _controller.UpdateRuleName(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<RuleNameDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task UpdateRuleName_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("Name", "Required");
            var dto = new RuleNameDto();

            var result = await _controller.UpdateRuleName(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateRuleName_ReturnsNotFound_WhenFailure()
        {
            var dto = new RuleNameDto { Id = 1, Name = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((RuleName?)null);

            var result = await _controller.UpdateRuleName(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteRuleName_ReturnsNoContent_WhenSuccess()
        {
            var entity = new RuleName { Id = 1, Name = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);
            _repoMock.Setup(r => r.DeleteAsync(entity)).ReturnsAsync(true);

            var result = await _controller.DeleteRuleName(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteRuleName_ReturnsNotFound_WhenFailure()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((RuleName?)null);

            var result = await _controller.DeleteRuleName(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
