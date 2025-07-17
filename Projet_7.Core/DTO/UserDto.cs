using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Projet_7.Core.DTO
{
    public class UserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
        public string UserName { get; set; } = string.Empty;

        [JsonIgnore]
        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string? FullName { get; set; }

        [Required(ErrorMessage = "Le rôle est obligatoire.")]
        public string Role { get; set; } = string.Empty;
    }
}
