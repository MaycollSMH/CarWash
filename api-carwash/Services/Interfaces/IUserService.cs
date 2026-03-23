using CarWash.Api.Common.Dtos.Users;

namespace CarWash.Api.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto> CreateAsync(CreateUserDto createDto);
    Task UpdateAsync(int id, UpdateUserDto updateDto);
    Task DeleteAsync(int id);
}
