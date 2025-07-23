using Microsoft.AspNetCore.Mvc;
using Moq;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;
using Projet_7.Web.Controllers;

namespace Tests.Controllers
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
        public async Task GetAllUsers_ReturnsOk_WithUsers()
        {
            // Arrange
            var users = new List<UserDto> { new UserDto { Id = 1, UserName = "test", Role = "Admin" } };
            _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(users);

            // Act
            var result = await _controller.GetAllUsers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(users, okResult.Value);
        }

        [Fact]
        public async Task GetUserById_UserExists_ReturnsOk()
        {
            // Arrange
            var user = new UserDto { Id = 1, UserName = "test", Role = "Admin" };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(user);

            // Act
            var result = await _controller.GetUserById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(user, okResult.Value);
        }

        [Fact]
        public async Task GetUserById_UserNotFound_ReturnsNotFound()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync((UserDto?)null);

            var result = await _controller.GetUserById(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateUser_InvalidModel_ReturnsBadRequest()
        {
            _controller.ModelState.AddModelError("UserName", "Required");

            var result = await _controller.CreateUser(new CreateUserDto());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateUser_Failure_ReturnsBadRequest()
        {
            var dto = new CreateUserDto { UserName = "test", Password = "pwd" };
            _serviceMock.Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(Result<UserDto>.Failure("Erreur"));

            var result = await _controller.CreateUser(dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Erreur", badRequest.Value);
        }

        [Fact]
        public async Task CreateUser_Success_ReturnsCreatedAtAction()
        {
            var dto = new CreateUserDto { UserName = "test", Password = "pwd" };
            var user = new UserDto { Id = 1, UserName = "test", Role = "Admin" };
            _serviceMock.Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(Result<UserDto>.Success(user));

            var result = await _controller.CreateUser(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(user, created.Value);
        }

        [Fact]
        public async Task UpdateUser_InvalidModel_ReturnsBadRequest()
        {
            _controller.ModelState.AddModelError("UserName", "Required");

            var result = await _controller.UpdateUser(1, new UserDto());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateUser_NotFound_ReturnsNotFound()
        {
            var dto = new UserDto { Id = 1, UserName = "test", Role = "Admin" };
            _serviceMock.Setup(s => s.UpdateAsync(1, dto))
                .ReturnsAsync(Result<UserDto>.Failure("Not found"));

            var result = await _controller.UpdateUser(1, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateUser_Success_ReturnsOk()
        {
            var dto = new UserDto { Id = 1, UserName = "test", Role = "Admin" };
            _serviceMock.Setup(s => s.UpdateAsync(1, dto))
                .ReturnsAsync(Result<UserDto>.Success(dto));

            var result = await _controller.UpdateUser(1, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(dto, ok.Value);
        }

        [Fact]
        public async Task DeleteUser_NotFound_ReturnsNotFound()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(false);

            var result = await _controller.DeleteUser(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteUser_Success_ReturnsNoContent()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteUser(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}
