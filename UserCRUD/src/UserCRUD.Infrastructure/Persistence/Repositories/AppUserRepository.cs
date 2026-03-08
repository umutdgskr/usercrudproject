using Microsoft.EntityFrameworkCore;
using UserCRUD.Application.Interfaces;
using UserCRUD.Domain.Entities;
using UserCRUD.Infrastructure.Persistence.Context;

namespace UserCRUD.Infrastructure.Persistence.Repositories;

public class AppUserRepository : IAppUserRepository
{
    private readonly AppDbContext _context;

    public AppUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser> GetByIdAsync(Guid id)
    {
        return await _context.AppUsers.FindAsync(id);
    }

    public async Task<List<AppUser>> GetAllAsync()
    {
        return await _context.AppUsers.ToListAsync();
    }

    public async Task AddAsync(AppUser user)
    {
        await _context.AppUsers.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(AppUser user)
    {
        _context.AppUsers.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(AppUser user)
    {
        _context.AppUsers.Remove(user);
        await _context.SaveChangesAsync();
    }
}