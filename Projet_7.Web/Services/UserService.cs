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

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var userDto = _mapper.Map<UserDto>(user);
                var roles = await _userManager.GetRolesAsync(user);
                userDto.Role = roles.FirstOrDefault() ?? string.Empty;

                userDtos.Add(userDto);
            }

            return userDtos;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return null;
            var userDto = _mapper.Map<UserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            userDto.Role = roles.FirstOrDefault() ?? string.Empty;

            return userDto;
        }

        public async Task<Result<UserDto>> CreateAsync(CreateUserDto dto)
        {
            var entity = _mapper.Map<User>(dto);
            var result = await _userManager.CreateAsync(entity, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDto>.Failure($"La création de l'utilisateur n'a pas abouti: {errors}");
            }

            if (!string.IsNullOrEmpty(dto.Role))
            {
                await _userManager.AddToRoleAsync(entity, dto.Role);
            }

            var userDto = _mapper.Map<UserDto>(entity);
            var roles = await _userManager.GetRolesAsync(entity);
            userDto.Role = roles.FirstOrDefault() ?? string.Empty;

            return Result<UserDto>.Success(userDto);
        }

        public async Task<Result<UserDto>> UpdateAsync(int id, UserDto dto)
        {
            var existing = await _userManager.FindByIdAsync(id.ToString());
            if (existing == null)
                return Result<UserDto>.Failure("L'utilisateur spécifié n'existe pas.");

            existing.UserName = dto.UserName;
            existing.FullName = dto.FullName;

            var currentRoles = await _userManager.GetRolesAsync(existing);
            await _userManager.RemoveFromRolesAsync(existing, currentRoles);
            await _userManager.AddToRoleAsync(existing, dto.Role);


            var result = await _userManager.UpdateAsync(existing);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<UserDto>.Failure($"La mise à jour n'a pas abouti: {errors}");
            }

            return Result<UserDto>.Success(_mapper.Map<UserDto>(existing));
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _userManager.FindByIdAsync(id.ToString());
            if (existing == null)
                return false;

            var result = await _userManager.DeleteAsync(existing);
            return result.Succeeded;
        }
    }
}
