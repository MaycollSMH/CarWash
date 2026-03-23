using CarWash.Api.Models;

namespace CarWash.Api.Repositories.Interfaces;

public interface IWashProgramRepository
{
    Task<IEnumerable<WashProgram>> GetAllAsync();
    Task<WashProgram?> GetByIdAsync(int id);
    Task<WashProgram?> GetByProgramIdAsync(string programId);
    Task<WashProgram> AddAsync(WashProgram program);
    Task UpdateAsync(WashProgram program);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> ExistsByProgramIdAsync(string programId);
}
