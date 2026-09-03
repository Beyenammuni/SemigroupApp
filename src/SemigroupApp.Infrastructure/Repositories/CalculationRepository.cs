using Microsoft.EntityFrameworkCore;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;
using SemigroupApp.Infrastructure.Data;

namespace SemigroupApp.Infrastructure.Repositories;

public sealed class CalculationRepository(
    ApplicationDbContext context)
    : ICalculationRepository
{
    public async Task AddAsync(
        Calculation calculation,
        CancellationToken cancellationToken)
    {
        await context.Calculations.AddAsync(
            calculation,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<Calculation>> GetByUserIdAsync(
    int userId,
    CancellationToken cancellationToken)
    {
        return await context.Calculations
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }
    public async Task<Calculation?> GetByIdAndUserIdAsync(
    int calculationId,
    int userId,
    CancellationToken cancellationToken)
    {
        return await context.Calculations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == calculationId &&
                     c.UserId == userId,
                cancellationToken);
    }

    public async Task<bool> DeleteAsync(
    int calculationId,
    int userId,
    CancellationToken cancellationToken)
    {
        var calculation = await context.Calculations
            .FirstOrDefaultAsync(
                c => c.Id == calculationId &&
                     c.UserId == userId,
                cancellationToken);

        if (calculation is null)
        {
            return false;
        }

        context.Calculations.Remove(calculation);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
public async Task<bool> UpdateAsync(
    Calculation calculation,
    CancellationToken cancellationToken)
    {
        context.Calculations.Update(calculation);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
    public async Task<IReadOnlyList<Calculation>> 
        GetAllAsync(CancellationToken cancellationToken = default) { return await context.Calculations.AsNoTracking().Include(x => x.User).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken); }
    public async Task<int> GetCountAsync(
    CancellationToken cancellationToken = default)
    {
        return await context.Calculations
            .CountAsync(cancellationToken);
    }
    public async Task<int> GetCountCreatedTodayAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        return await context.Calculations
            .CountAsync(
                x => x.CreatedAt >= today &&
                     x.CreatedAt < tomorrow,
                cancellationToken);
    }
}