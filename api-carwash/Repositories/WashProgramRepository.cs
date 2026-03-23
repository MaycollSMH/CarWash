using CarWash.Api.Data;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Repositories;

public class WashProgramRepository(ApplicationDbContext context) : IWashProgramRepository
{
    public async Task<IEnumerable<WashProgram>> GetAllAsync()
    {
        return await context.WashPrograms
            .OrderBy(w => w.Name)
            .ToListAsync();
    }

    public async Task<WashProgram?> GetByIdAsync(int id)
    {
        return await context.WashPrograms.FindAsync(id);
    }

    public async Task<WashProgram?> GetByProgramIdAsync(string programId)
    {
        return await context.WashPrograms
            .FirstOrDefaultAsync(w => w.ProgramId == programId);
    }

    public async Task<WashProgram> AddAsync(WashProgram program)
    {
        await context.WashPrograms.AddAsync(program);
        await context.SaveChangesAsync();
        return program;
    }

    public async Task UpdateAsync(WashProgram program)
    {
        program.UpdatedAt = DateTime.UtcNow;
        context.Entry(program).State = EntityState.Modified;
        // Don't update CreatedAt
        context.Entry(program).Property(x => x.CreatedAt).IsModified = false;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var program = await context.WashPrograms.FindAsync(id);
        if (program != null)
        {
            context.WashPrograms.Remove(program);
            await context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await context.WashPrograms.AnyAsync(w => w.Id == id);
    }

    public async Task<bool> ExistsByProgramIdAsync(string programId)
    {
        return await context.WashPrograms.AnyAsync(w => w.ProgramId == programId);
    }
}
