using SemigroupApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SemigroupApp.Application.Common.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken,
        CancellationToken cancellationToken = default);

        Task<RefreshToken?> GetByTokenAsync(string token,
            CancellationToken cancellationToken = default);
    }
}
