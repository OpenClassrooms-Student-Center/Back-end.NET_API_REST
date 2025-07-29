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
        private readonly ILogger<UserService> _logger;

        public UserService(UserManager<User> userManager, IMapper mapper, ILogger<UserService> logger)
        {
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<UserDto>>> GetAllAsync()
        {
            _logger.LogInformation("Attempting to retrieve all Users");

            var users = await _userManager.Users.ToListAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var userDto = _mapper.Map<UserDto>(user);
                var roles = await _userManager.GetRolesAsync(user);
                userDto.Roles = roles.ToList();
                userDtos.Add(userDto);
            }

            _logger.LogInformation("Successfully retrieved {UserCount} Users", userDtos.Count());
            return Result<IEnumerable<UserDto>>.Success(userDtos);
        }

        public async Task<Result<UserDto>> GetByIdAsync(int id)
        {
            _logger.LogInformation("Attempting to retrieve User with ID {UserId}", id);
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            { 
                _logger.LogWarning("User with ID {UserId} not found", id);
                return Result<UserDto>.Failure($"The User with ID {id} does not exist.");
            }
            var userDto = _mapper.Map<UserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            userDto.Roles = roles.ToList();
            _logger.LogInformation("Successfully retrieved User with ID {UserId}", id);
            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<UserDto>> CreateAsync(CreateUserDto dto)
        {
            _logger.LogInformation("Attempting to create new User with UserName: {UserName}", dto.UserName);

            var entity = _mapper.Map<User>(dto);
            var result = await _userManager.CreateAsync(entity, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Failed to create User {UserName}: {Errors}", dto.UserName, errors);
                return Result<UserDto>.Failure($"Failed to create user: {errors}");
            }

            if (dto.Roles != null && dto.Roles.Any())
            {
                await _userManager.AddToRolesAsync(entity, dto.Roles);
            }

            var userDto = _mapper.Map<UserDto>(entity);
            var roles = await _userManager.GetRolesAsync(entity);
            userDto.Roles = roles.ToList();

            _logger.LogInformation("Successfully created User with ID {UserId} and UserName {UserName}",
                entity.Id, dto.UserName);
            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<UserDto>> UpdateAsync(int id, UserDto dto)
        {
            _logger.LogInformation("Attempting to update User with ID {UserId}", id);

            var existing = await _userManager.FindByIdAsync(id.ToString());
            if (existing == null)
            {
                _logger.LogWarning("Cannot update - User with ID {UserId} not found", id);
                return Result<UserDto>.Failure($"The User with ID {id} does not exist.");
            }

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
                _logger.LogWarning("Failed to update User with ID {UserId}: {Errors}", id, errors);
                return Result<UserDto>.Failure($"Failed to update user: {errors}");
            }

            var userDto = _mapper.Map<UserDto>(existing);
            userDto.Roles = (await _userManager.GetRolesAsync(existing)).ToList();

            _logger.LogInformation("Successfully updated User with ID {UserId}", id);
            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete User with ID {UserId}", id);

            var existing = await _userManager.FindByIdAsync(id.ToString());
            if (existing == null)
            {
                _logger.LogWarning("Cannot delete - User with ID {UserId} not found", id);
                return Result<bool>.Failure($"The User with ID {id} does not exist.");
            }

            var result = await _userManager.DeleteAsync(existing);
            if (result.Succeeded)
            {
                _logger.LogInformation("Successfully deleted User with ID {UserId}", id);
                return Result<bool>.Success(true);
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Failed to delete User with ID {UserId}: {Errors}", id, errors);
                return Result<bool>.Failure("Failed to delete user.");
            }
        }
    }
}
