using Microsoft.AspNetCore.Identity;
using Projet_7.Core.Domain;

namespace Projet_7.Web.Services
{
    public class RoleInitializerService
    {
        private readonly RoleManager<IdentityRole<int>> _roleManager;

        public RoleInitializerService(RoleManager<IdentityRole<int>> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task InitializeAsync()
        {
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole<int>(role));
                }
            }
        }
    }
}
