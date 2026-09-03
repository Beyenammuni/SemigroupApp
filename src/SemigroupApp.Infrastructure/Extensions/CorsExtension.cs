using Microsoft.Extensions.DependencyInjection;

namespace SemigroupApp.Infrastructure.Extensions;

public static class CorsExtension
{
    public static void AddCorsPolicy(
        this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("SemigroupAppPolicy", policy =>
            {
                policy
                    .AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
    }
}