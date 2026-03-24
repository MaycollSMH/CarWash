using CarWash.Api.Common.Dtos.Roles;

namespace CarWash.Api.Services.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetAllAsync();
    Task<RoleDto?> GetByIdAsync(int id);
    Task<RoleDto> CreateAsync(RoleCreateDto createDto);
    Task UpdateAsync(int id, RoleUpdateDto updateDto);
    Task DeleteAsync(int id);
}
