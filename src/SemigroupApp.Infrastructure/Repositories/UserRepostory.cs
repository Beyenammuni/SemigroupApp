using Microsoft.EntityFrameworkCore;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;
using SemigroupApp.Infrastructure.Data;

namespace SemigroupApp.Infrastructure.Repositories;

public sealed class UserRepository(
    ApplicationDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .FirstOrDefaultAsync(
                x => x.Email == email,
                cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AnyAsync(
                x => x.Email == email,
                cancellationToken);
    }

    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Users.AddAsync(
            user,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
    public async Task<bool> ExistsByUsernameAsync(
    string username,
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AnyAsync(
                x => x.Username == username,
                cancellationToken);
    }
public async Task<User?> GetByIdAsync(
    int userId,
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userId,
                cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        dbContext.Users.Update(user);

        await dbContext.SaveChangesAsync(
            cancellationToken);

        return true;
    }
    public async Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken = default) { 
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken); 
        if (user is null) { return false; } 
        dbContext.Users.Remove(user);
        await dbContext.SaveChangesAsync(cancellationToken); 
        return true;
    }
    public async Task<IReadOnlyList<User>> GetAllAsync(
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }
    public async Task<int> GetCountAsync(
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .CountAsync(cancellationToken);
    }
    public async Task<int> GetAdminCountAsync(
    CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .CountAsync(
                x => x.Role == "Admin",
                cancellationToken);
    }
}