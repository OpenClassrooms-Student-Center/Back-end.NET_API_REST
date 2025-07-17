using Projet_7.Core.Domain;

namespace Projet_7.Web.Services
{
    public interface IAuthService
    {
        Task<string> GenerateJwtTokenAsync(User user);
        Task<bool> ValidateCredentialsAsync(string username, string password);
        Task<User?> GetUserByUsernameAsync(string username);
    }
}