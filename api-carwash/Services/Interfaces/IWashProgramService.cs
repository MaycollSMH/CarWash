using CarWash.Api.Models.DTOs;

namespace CarWash.Api.Services.Interfaces;

public interface IWashProgramService
{
    Task<IEnumerable<WashProgramDto>> GetAllAsync();
    Task<WashProgramDto?> GetByIdAsync(int id);
    Task<WashProgramDto?> GetByProgramIdAsync(string programId);
    Task<WashProgramDto> CreateAsync(CreateWashProgramDto createDto);
    Task UpdateAsync(int id, CreateWashProgramDto updateDto);
    Task DeleteAsync(int id);
}
