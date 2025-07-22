using Projet_7.Core.DTO;
using Projet_7.Core.Utilities;

namespace Projet_7.Core.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<Result<UserDto>> CreateAsync(CreateUserDto dto);
        Task<Result<UserDto>> UpdateAsync(int id, UserDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
