using CarWash.Api.Common.Dtos.Roles;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;

    public RoleService(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
    {
        var roles = await _repository.GetAllAsync();
        return roles.Select(MapToDto);
    }

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        var role = await _repository.GetByIdAsync(id);
        return role != null ? MapToDto(role) : null;
    }

    public async Task<RoleDto> CreateAsync(RoleCreateDto createDto)
    {
        if (await _repository.ExistsAsync(createDto.Id))
        {
            throw new InvalidOperationException($"A role with ID '{createDto.Id}' already exists.");
        }

        if (await _repository.GetByNameAsync(createDto.Name) != null)
        {
            throw new InvalidOperationException($"A role with the name '{createDto.Name}' already exists.");
        }

        var role = new Role
        {
            Id = createDto.Id,
            Name = createDto.Name
        };

        await _repository.AddAsync(role);
        return MapToDto(role);
    }

    public async Task UpdateAsync(int id, RoleUpdateDto updateDto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException($"Role with ID {id} not found.");

        var roleWithSameName = await _repository.GetByNameAsync(updateDto.Name);
        if (roleWithSameName != null && roleWithSameName.Id != id)
        {
            throw new InvalidOperationException($"A role with the name '{updateDto.Name}' already exists.");
        }

        existing.Name = updateDto.Name;

        await _repository.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null) throw new KeyNotFoundException($"Role with ID {id} not found.");

        // Additional validation could be added here to check if the role is currently in use by any Users.

        await _repository.DeleteAsync(role);
    }

    private static RoleDto MapToDto(Role role) => new()
    {
        Id = role.Id,
        Name = role.Name
    };
}
