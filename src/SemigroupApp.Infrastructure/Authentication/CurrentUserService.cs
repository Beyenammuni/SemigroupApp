using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Infrastructure.Authentication;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
{
    public int UserId
    {
        get
        {
            var userId = httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out var id))
            {
                throw new UnauthorizedAccessException(
                    "Kullanıcı kimliği alınamadı.");
            }

            return id;
        }
    }
}