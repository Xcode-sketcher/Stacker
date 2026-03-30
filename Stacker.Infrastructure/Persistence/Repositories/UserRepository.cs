using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Stacker.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly StackerDbContext _context;

    public UserRepository(StackerDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Active)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.Skills)
            .SingleOrDefaultAsync(u => u.Id == id);
    }

    public async Task<int> CreateAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user.Id;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .SingleOrDefaultAsync(u => u.Email == email);
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Id == id);

        if (user is null) return;

        user.Active = false;
        await _context.SaveChangesAsync();
    }
}
