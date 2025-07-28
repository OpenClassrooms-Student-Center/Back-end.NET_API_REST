using Projet_7.Core.DTO;
using Projet_7.Core.Utilities;

namespace Projet_7.Core.Interfaces
{
    public interface IUserService
    {
        Task<Result<IEnumerable<UserDto>>> GetAllAsync();
        Task<Result<UserDto>> GetByIdAsync(int id);
        Task<Result<UserDto>> CreateAsync(CreateUserDto dto);
        Task<Result<UserDto>> UpdateAsync(int id, UserDto dto);
        Task<Result<bool>> DeleteAsync(int id);
    }
}
