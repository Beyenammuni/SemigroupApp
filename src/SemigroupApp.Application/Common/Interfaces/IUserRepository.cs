using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Common.Interfaces
{

    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            User user,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByUsernameAsync(
    string username,
    CancellationToken cancellationToken = default);

        Task<User?> GetByIdAsync(
            int userId,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            User user,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<User>> GetAllAsync(
    CancellationToken cancellationToken = default);
        Task<int> GetCountAsync(
    CancellationToken cancellationToken = default);
        Task<int> GetAdminCountAsync(
    CancellationToken cancellationToken = default);
    }
}
