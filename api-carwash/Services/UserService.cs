using CarWash.Api.Common.Dtos.Users;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CarWash.Api.Services;

public class UserService(IUserRepository repository) : IUserService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await repository.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await repository.GetByIdAsync(id);
        return user != null ? MapToDto(user) : null;
    }

    public async Task<UserDto> CreateAsync(CreateUserDto createDto)
    {
        var user = new User
        {
            Username = createDto.Username,
            Email = createDto.Email,
            RoleId = createDto.RoleId
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, createDto.Password);

        await repository.AddAsync(user);

        // Volver a obtener para incluir el RoleName
        var savedUser = await repository.GetByIdAsync(user.Id);
        return MapToDto(savedUser!);
    }

    public async Task UpdateAsync(int id, UpdateUserDto updateDto)
    {
        var user = await repository.GetByIdAsync(id);
        if (user == null) throw new KeyNotFoundException("User not found");

        if (updateDto.RoleId.HasValue) user.RoleId = updateDto.RoleId.Value;
        if (updateDto.IsActive.HasValue) user.IsActive = updateDto.IsActive.Value;
        if (!string.IsNullOrEmpty(updateDto.Email)) user.Email = updateDto.Email;
        
        if (!string.IsNullOrEmpty(updateDto.Password))
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, updateDto.Password);
        }

        await repository.UpdateAsync(user);
    }

    public async Task DeleteAsync(int id)
    {
        await repository.DeleteAsync(id);
    }

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        RoleId = user.RoleId,
        RoleName = user.Role?.Name ?? "N/A",
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}
