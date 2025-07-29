using Microsoft.AspNetCore.Identity;
using Projet_7.Core.Domain;

namespace Projet_7.Data.Data
{
    public static class RoleInitializer
    {
        public static async Task InitializeAsync(RoleManager<IdentityRole<int>> roleManager, UserManager<User> userManager)
        {
            // Création des rôles s'ils n'existent pas
            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(roleName));
                }
            }

            // Création de l'utilisateur Admin s'il n'existe pas
            var adminUser = await userManager.FindByNameAsync("Admin");
            if (adminUser == null)
            {
                var newAdminUser = new User
                {
                    UserName = "Admin",
                    FullName = "AdminTest"
                };

                var createResult = await userManager.CreateAsync(newAdminUser, "Admin123!");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdminUser, "Admin");
                }
            }
        }
    }
}