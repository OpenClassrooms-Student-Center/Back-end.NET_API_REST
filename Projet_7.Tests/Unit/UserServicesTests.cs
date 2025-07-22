using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Mappings;
using Projet_7.Web.Services;
using MockQueryable;

namespace Projet_7.Tests.Unit
{
    public class UserServicesTests
    {
        private readonly Mock<UserManager<User>> _userManagerMock;
        private readonly IMapper _mapper;
        private readonly UserService _service;

        public UserServicesTests()
        {
            // Setup UserManager mock
            var userStoreMock = new Mock<IUserStore<User>>();
            _userManagerMock = new Mock<UserManager<User>>(
                userStoreMock.Object, 
        It.IsAny<IOptions<IdentityOptions>>(),
        It.IsAny<IPasswordHasher<User>>(),
        It.IsAny<IEnumerable<IUserValidator<User>>>(),
        It.IsAny<IEnumerable<IPasswordValidator<User>>>(),
        It.IsAny<ILookupNormalizer>(),
        It.IsAny<IdentityErrorDescriber>(),
        It.IsAny<IServiceProvider>(),
        It.IsAny<ILogger<UserManager<User>>>());

            // Setup AutoMapper
            var config = new MapperConfiguration(cfg => cfg.AddProfile<UserProfile>());
            _mapper = config.CreateMapper();

            // Create service
            _service = new UserService(_userManagerMock.Object, _mapper);
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_Mapped_UserDtos()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Id = 1, UserName = "A", FullName = "A A"},
                new User { Id = 2, UserName = "B", FullName = "B B"}
            };

            var queryableUsers = users.AsQueryable().BuildMock();
            _userManagerMock.Setup(um => um.Users).Returns(queryableUsers);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Contains(result, u => u.UserName == "A");
            Assert.Contains(result, u => u.UserName == "B");
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_When_User_Not_Found()
        {
            // Arrange
            _userManagerMock.Setup(um => um.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_UserDto_When_User_Found()
        {
            // Arrange
            var user = new User { Id = 1, UserName = "Test", FullName = "Test User"};
            _userManagerMock.Setup(um => um.FindByIdAsync("1")).ReturnsAsync(user);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test", result.UserName);
            Assert.Equal("Test User", result.FullName);
        }

        [Fact]
        public async Task CreateAsync_Should_Return_Failure_When_Creation_Fails()
        {
            // Arrange
            var dto = new CreateUserDto { UserName = "Test", Password = "pass", FullName = "Test User"};
            var identityResult = IdentityResult.Failed(new IdentityError { Description = "Creation failed" });

            _userManagerMock.Setup(um => um.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync(identityResult);

            // Act
            var result = await _service.CreateAsync(dto);

            // Assert
            Assert.True(result.IsFailure);
            Assert.Contains("Creation failed", result.Error);
        }

        [Fact]
        public async Task CreateAsync_Should_Return_Success_When_Valid()
        {
            // Arrange
            var dto = new CreateUserDto { UserName = "Test", Password = "pass", FullName = "Test User"};
            var identityResult = IdentityResult.Success;

            _userManagerMock.Setup(um => um.CreateAsync(It.Is<User>(u => u.UserName == "Test"), "pass"))
                .ReturnsAsync(identityResult)
                .Callback<User, string>((user, password) => user.Id = 1);

            // Act
            var result = await _service.CreateAsync(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.Value!.Id);
            Assert.Equal("Test", result.Value.UserName);
        }

        [Fact]
        public async Task UpdateAsync_Should_Return_Failure_When_User_Not_Found()
        {
            // Arrange
            _userManagerMock.Setup(um => um.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _service.UpdateAsync(1, new UserDto());

            // Assert
            Assert.True(result.IsFailure);
            Assert.Equal("L'utilisateur spécifié n'existe pas.", result.Error);
        }

        [Fact]
        public async Task UpdateAsync_Should_Return_Success_When_Valid()
        {
            // Arrange
            var userId = 1;
            var dto = new UserDto { Id = userId, UserName = "Updated", Password = "pass", FullName = "Updated User"};
            var existing = new User { Id = userId, UserName = "Old", FullName = "Old User"};
            var identityResult = IdentityResult.Success;

            _userManagerMock.Setup(um => um.FindByIdAsync(userId.ToString())).ReturnsAsync(existing);
            _userManagerMock.Setup(um => um.UpdateAsync(existing)).ReturnsAsync(identityResult);

            // Act
            var result = await _service.UpdateAsync(userId, dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(userId, result.Value!.Id);
            Assert.Equal("Updated", result.Value.UserName);
        }

        [Fact]
        public async Task DeleteAsync_Should_Return_True_When_User_Deleted()
        {
            // Arrange
            var user = new User { Id = 1 };
            var identityResult = IdentityResult.Success;

            _userManagerMock.Setup(um => um.FindByIdAsync("1")).ReturnsAsync(user);
            _userManagerMock.Setup(um => um.DeleteAsync(user)).ReturnsAsync(identityResult);

            // Act
            var result = await _service.DeleteAsync(1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteAsync_Should_Return_False_When_User_NotFound()
        {
            // Arrange
            _userManagerMock.Setup(um => um.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _service.DeleteAsync(999);

            // Assert
            Assert.False(result);
        }
    }
}
