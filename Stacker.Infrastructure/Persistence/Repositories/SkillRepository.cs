using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Stacker.Infrastructure.Persistence.Repositories;

public class SkillRepository : ISkillRepository
{
    private readonly StackerDbContext _context;

    public SkillRepository(StackerDbContext context)
    {
        _context = context;
    }

    public async Task<List<Skill>> GetAllAsync()
    {
        return await _context.Skills
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Skill?> GetByIdAsync(int id)
    {
        return await _context.Skills
            .SingleOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> CreateAsync(Skill skill)
    {
        await _context.Skills.AddAsync(skill);
        await _context.SaveChangesAsync();
        return skill.Id;
    }

    public async Task UpdateAsync(Skill skill)
    {
        _context.Skills.Update(skill);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var skill = await _context.Skills.SingleOrDefaultAsync(s => s.Id == id);

        if (skill is null) return;

        _context.Skills.Remove(skill);
        await _context.SaveChangesAsync();
    }
}
