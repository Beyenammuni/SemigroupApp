using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Common.Interfaces;

public interface ICalculationRepository
{
    Task AddAsync(
        Calculation calculation,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<Calculation>> GetByUserIdAsync(
    int userId,
    CancellationToken cancellationToken);

    Task<Calculation?> GetByIdAndUserIdAsync(
    int calculationId,
    int userId,
    CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int calculationId,
        int userId,
        CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Calculation calculation, CancellationToken cancellationToken);

    Task<IReadOnlyList<Calculation>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(
    CancellationToken cancellationToken = default);

    Task<int> GetCountCreatedTodayAsync(
        CancellationToken cancellationToken = default);
}