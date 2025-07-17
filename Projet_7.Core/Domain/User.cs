using Microsoft.AspNetCore.Identity;

namespace Projet_7.Core.Domain
{
    public class User : IdentityUser<int>
    {
        public string? FullName { get; set; }
        public string? Role { get; set; }
    }
}