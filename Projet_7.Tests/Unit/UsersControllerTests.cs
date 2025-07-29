using Microsoft.AspNetCore.Mvc;
using Moq;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;
using Projet_7.Web.Controllers;


namespace Projet_7.Tests.Unit
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _serviceMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _serviceMock = new Mock<IUserService>();
            _controller = new UsersController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAllUsers_ReturnsOk_WhenSuccess()
        {
            var users = new List<UserDto> { new UserDto { Id = 1, UserName = "A" } };
            _serviceMock.Setup(s => s.GetAllAsync())
                .ReturnsAsync(Result<IEnumerable<UserDto>>.Success(users));

            var result = await _controller.GetAllUsers();

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<UserDto>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetAllUsers_ReturnsBadRequest_WhenFailure()
        {
            _serviceMock.Setup(s => s.GetAllAsync())
                .ReturnsAsync(Result<IEnumerable<UserDto>>.Failure("error"));

            var result = await _controller.GetAllUsers();

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("error", bad.Value);
        }

        [Fact]
        public async Task GetUserById_ReturnsOk_WhenSuccess()
        {
            var user = new UserDto { Id = 1, UserName = "A" };
            _serviceMock.Setup(s => s.GetByIdAsync(1))
                .ReturnsAsync(Result<UserDto>.Success(user));

            var result = await _controller.GetUserById(1);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<UserDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task GetUserById_ReturnsNotFound_WhenFailure()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(1))
                .ReturnsAsync(Result<UserDto>.Failure("not found"));

            var result = await _controller.GetUserById(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("not found", notFound.Value);
        }

        [Fact]
        public async Task CreateUser_ReturnsCreated_WhenSuccess()
        {
            var dto = new CreateUserDto { UserName = "A", Password = "pass" };
            var user = new UserDto { Id = 1, UserName = "A" };
            _serviceMock.Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(Result<UserDto>.Success(user));

            var result = await _controller.CreateUser(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var value = Assert.IsType<UserDto>(created.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task CreateUser_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("UserName", "Required");
            var dto = new CreateUserDto();

            var result = await _controller.CreateUser(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateUser_ReturnsBadRequest_WhenFailure()
        {
            var dto = new CreateUserDto { UserName = "A", Password = "pass" };
            _serviceMock.Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(Result<UserDto>.Failure("fail"));

            var result = await _controller.CreateUser(dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("fail", bad.Value);
        }

        [Fact]
        public async Task UpdateUser_ReturnsOk_WhenSuccess()
        {
            var dto = new UserDto { Id = 1, UserName = "A" };
            _serviceMock.Setup(s => s.UpdateAsync(1, dto))
                .ReturnsAsync(Result<UserDto>.Success(dto));

            var result = await _controller.UpdateUser(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<UserDto>(ok.Value);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        public async Task UpdateUser_ReturnsBadRequest_WhenModelInvalid()
        {
            _controller.ModelState.AddModelError("UserName", "Required");
            var dto = new UserDto();

            var result = await _controller.UpdateUser(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUser_ReturnsNotFound_WhenFailure()
        {
            var dto = new UserDto { Id = 1, UserName = "A" };
            _serviceMock.Setup(s => s.UpdateAsync(1, dto))
                .ReturnsAsync(Result<UserDto>.Failure("not found"));

            var result = await _controller.UpdateUser(1, dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("not found", notFound.Value);
        }

        [Fact]
        public async Task DeleteUser_ReturnsNoContent_WhenSuccess()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1))
                .ReturnsAsync(Result<bool>.Success(true));

            var result = await _controller.DeleteUser(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUser_ReturnsNotFound_WhenFailure()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1))
                .ReturnsAsync(Result<bool>.Failure("not found"));

            var result = await _controller.DeleteUser(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("not found", notFound.Value);
        }
    }
}
