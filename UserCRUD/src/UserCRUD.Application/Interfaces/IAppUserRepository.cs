using UserCRUD.Domain.Entities;

namespace UserCRUD.Application.Interfaces;

public interface IAppUserRepository
{
    Task<AppUser> GetByIdAsync(Guid id);

    Task<List<AppUser>> GetAllAsync();

    Task AddAsync(AppUser user);

    Task UpdateAsync(AppUser user);

    Task DeleteAsync(AppUser user);
}