using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Infrastructure.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        var adminExists = await dbContext.Users
            .AnyAsync(x => x.Role == "Admin");

        if (adminExists)
        {
            return;
        }

        var adminPassword = configuration["Admin:Password"]
            ?? throw new InvalidOperationException(
                "Admin password is missing.");

        var adminEmail = configuration["Admin:Email"]
            ?? throw new InvalidOperationException(
                "Admin email is missing.");

        var adminUsername = configuration["Admin:Username"]
            ?? throw new InvalidOperationException(
                "Admin username is missing.");

        var admin = new User
        {
            FullName = "System Administrator",
            Username = adminUsername,
            Email = adminEmail,
            PasswordHash = passwordHasher.Hash(adminPassword),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Users.AddAsync(admin);

        await dbContext.SaveChangesAsync();
    }
}