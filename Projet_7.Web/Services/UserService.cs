using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;

        public UserService(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<UserDto>>> GetAllAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var userDto = _mapper.Map<UserDto>(user);
                var roles = await _userManager.GetRolesAsync(user);
                userDto.Roles = roles.ToList();
                userDtos.Add(userDto);
            }

            return Result<IEnumerable<UserDto>>.Success(userDtos);
        }

        public async Task<Result<UserDto>> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return Result<UserDto>.Failure($"The User with ID {id} does not exist.");
            var userDto = _mapper.Map<UserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            userDto.Roles = roles.ToList();
            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<UserDto>> CreateAsync(CreateUserDto dto)
        {
            var entity = _mapper.Map<User>(dto);
            var result = await _userManager.CreateAsync(entity, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDto>.Failure($"Failed to create user: {errors}");
            }

            if (dto.Roles != null && dto.Roles.Any())
            {
                await _userManager.AddToRolesAsync(entity, dto.Roles);
            }

            var userDto = _mapper.Map<UserDto>(entity);
            var roles = await _userManager.GetRolesAsync(entity);
            userDto.Roles = roles.ToList();

            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<UserDto>> UpdateAsync(int id, UserDto dto)
        {
            var existing = await _userManager.FindByIdAsync(id.ToString());
            if (existing == null)
                return Result<UserDto>.Failure($"The User with ID {id} does not exist.");

            existing.UserName = dto.UserName;
            existing.FullName = dto.FullName;

            var currentRoles = await _userManager.GetRolesAsync(existing);
            await _userManager.RemoveFromRolesAsync(existing, currentRoles);
            if (dto.Roles != null && dto.Roles.Any())
            {
                await _userManager.AddToRolesAsync(existing, dto.Roles);
            }

            var result = await _userManager.UpdateAsync(existing);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDto>.Failure($"Failed to update user: {errors}");
            }

            var userDto = _mapper.Map<UserDto>(existing);
            userDto.Roles = (await _userManager.GetRolesAsync(existing)).ToList();
            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var existing = await _userManager.FindByIdAsync(id.ToString());
            if (existing == null)
                return Result<bool>.Failure($"The User with ID {id} does not exist.");

            var result = await _userManager.DeleteAsync(existing);
            return result.Succeeded ? Result<bool>.Success(true) : Result<bool>.Failure("Failed to delete user.");
        }
    }
}
