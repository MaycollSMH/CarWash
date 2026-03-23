using CarWash.Api.Models;
using CarWash.Api.Models.DTOs;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Services;

public class WashProgramService(IWashProgramRepository repository) : IWashProgramService
{
    public async Task<IEnumerable<WashProgramDto>> GetAllAsync()
    {
        var programs = await repository.GetAllAsync();
        return programs.Select(MapToDto);
    }

    public async Task<WashProgramDto?> GetByIdAsync(int id)
    {
        var program = await repository.GetByIdAsync(id);
        return program != null ? MapToDto(program) : null;
    }

    public async Task<WashProgramDto?> GetByProgramIdAsync(string programId)
    {
        var program = await repository.GetByProgramIdAsync(programId);
        return program != null ? MapToDto(program) : null;
    }

    public async Task<WashProgramDto> CreateAsync(CreateWashProgramDto createDto)
    {
        if (await repository.ExistsByProgramIdAsync(createDto.ProgramId))
        {
            throw new InvalidOperationException($"A wash program with ID '{createDto.ProgramId}' already exists.");
        }

        var program = new WashProgram
        {
            ProgramId = createDto.ProgramId,
            Name = createDto.Name,
            Description = createDto.Description,
            Price = createDto.Price,
            Currency = createDto.Currency,
            IsActive = createDto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var created = await repository.AddAsync(program);
        return MapToDto(created);
    }

    public async Task UpdateAsync(int id, CreateWashProgramDto updateDto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException($"Wash program with ID {id} not found.");

        // Check if ProgramId is being changed and if new one exists
        if (existing.ProgramId != updateDto.ProgramId && await repository.ExistsByProgramIdAsync(updateDto.ProgramId))
        {
            throw new InvalidOperationException($"A wash program with ID '{updateDto.ProgramId}' already exists.");
        }

        existing.ProgramId = updateDto.ProgramId;
        existing.Name = updateDto.Name;
        existing.Description = updateDto.Description;
        existing.Price = updateDto.Price;
        existing.Currency = updateDto.Currency;
        existing.IsActive = updateDto.IsActive;

        await repository.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await repository.ExistsAsync(id))
            throw new KeyNotFoundException($"Wash program with ID {id} not found.");

        await repository.DeleteAsync(id);
    }

    private static WashProgramDto MapToDto(WashProgram program) => new()
    {
        Id = program.Id,
        ProgramId = program.ProgramId,
        Name = program.Name,
        Description = program.Description ?? string.Empty,
        Price = program.Price,
        Currency = program.Currency,
        IsActive = program.IsActive,
        CreatedAt = program.CreatedAt,
        UpdatedAt = program.UpdatedAt
    };
}
