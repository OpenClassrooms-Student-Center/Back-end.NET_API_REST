using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Projet_7.Core.Domain;
using Projet_7.Core.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Projet_7.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(UserManager<User> userManager, SignInManager<User> signInManager, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<string> GenerateJwtTokenAsync(User user)
        {
            _logger.LogInformation("Generating JWT token for user {Username}", user.UserName);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            _logger.LogInformation("JWT token successfully generated for user {Username}", user.UserName);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            _logger.LogInformation("Attempting to validate credentials for user {Username}", username);
            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                _logger.LogWarning("Login attempt failed - user {Username} not found", username);
                return false;
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);

            if (result.Succeeded)
            {
                _logger.LogInformation("Successful login for user {Username}", username);
            }
            else
            {
                _logger.LogWarning("Login attempt failed - invalid password for user {Username}", username);
            }

            return result.Succeeded;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            _logger.LogDebug("Retrieving user by username {Username}", username);
            return await _userManager.FindByNameAsync(username);
        }
    }
}
