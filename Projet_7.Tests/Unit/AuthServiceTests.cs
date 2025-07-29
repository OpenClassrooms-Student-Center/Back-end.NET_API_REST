using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Projet_7.Core.Domain;
using Projet_7.Web.Services;

namespace Projet_7.Tests.Unit
{
    public class AuthServiceTests
    {
        private readonly Mock<UserManager<User>> _userManagerMock;
        private readonly Mock<SignInManager<User>> _signInManagerMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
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
            _signInManagerMock = new Mock<SignInManager<User>>(_userManagerMock.Object,
                                 new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object,
                                 new Mock<IUserClaimsPrincipalFactory<User>>().Object, 
                                 new Mock<IOptions<IdentityOptions>>().Object, 
                                 new Mock<ILogger<SignInManager<User>>>().Object,
                                 new Mock<IAuthenticationSchemeProvider>().Object,
                                 new Mock<IUserConfirmation<User>>().Object);
            _configurationMock = new Mock<IConfiguration>();
            _authService = new AuthService(_userManagerMock.Object, _signInManagerMock.Object, _configurationMock.Object, NullLogger<AuthService>.Instance);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_Should_Return_False_If_User_Not_Found()
        {
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User)null!);
            var result = await _authService.ValidateCredentialsAsync("user", "pass");
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_Should_Return_True_If_Password_Valid()
        {
            var user = new User { UserName = "user" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, "pass", false))
                .ReturnsAsync(SignInResult.Success);
            var result = await _authService.ValidateCredentialsAsync("user", "pass");
            Assert.True(result);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_Should_Return_False_If_Password_Invalid()
        {
            var user = new User { UserName = "user" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, "badpass", false))
                .ReturnsAsync(SignInResult.Failed);
            var result = await _authService.ValidateCredentialsAsync("user", "badpass");
            Assert.False(result);
        }

        [Fact]
        public async Task GetUserByUsernameAsync_Should_Return_User_If_Found()
        {
            var user = new User { UserName = "user" };
            _userManagerMock.Setup(x => x.FindByNameAsync("user")).ReturnsAsync(user);
            var result = await _authService.GetUserByUsernameAsync("user");
            Assert.Equal(user, result);
        }

        [Fact]
        public async Task GetUserByUsernameAsync_Should_Return_Null_If_Not_Found()
        {
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User)null!);
            var result = await _authService.GetUserByUsernameAsync("notfound");
            Assert.Null(result);
        }

        [Fact]
        public async Task GenerateJwtTokenAsync_Should_Return_Token_String()
        {
            var user = new User { Id = 1, UserName = "user"};
            _userManagerMock.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Admin" });

            _configurationMock.Setup(x => x["Jwt:Key"]).Returns("testkeytestkeytestkeytestkeytestkey");
            _configurationMock.Setup(x => x["Jwt:Issuer"]).Returns("TestIssuer");
            _configurationMock.Setup(x => x["Jwt:Audience"]).Returns("TestAudience");
            var token = await _authService.GenerateJwtTokenAsync(user);
            Assert.False(string.IsNullOrEmpty(token));
        }
    }
}
