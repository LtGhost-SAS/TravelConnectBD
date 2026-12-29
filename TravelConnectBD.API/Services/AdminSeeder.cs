using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TravelConnectBD.DAL.Data;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Services;

/// <summary>
/// Creates the first Admin account on startup when the database has none.
/// The details come from the "SeedAdmin" section of appsettings.Local.json, so no
/// password is ever stored in the repository. Nothing happens once an admin exists.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedFirstAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var email = config["SeedAdmin:Email"]?.Trim().ToLowerInvariant();
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.StartsWith("CHOOSE_", StringComparison.Ordinal))
        {
            return;
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TravelConnectDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        try
        {
            if (await db.Users.IgnoreQueryFilters().AnyAsync(u => u.Role == UserRole.Admin && !u.IsDeleted))
            {
                return;
            }

            var existing = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email.ToLower() == email);
            if (existing is not null)
            {
                // Promote the existing account rather than creating a duplicate email.
                existing.Role = UserRole.Admin;
                existing.IsActive = true;
                existing.IsDeleted = false;
                logger.LogInformation("Promoted {Email} to Admin because no admin existed.", email);
            }
            else
            {
                var admin = new User
                {
                    FullName = string.IsNullOrWhiteSpace(config["SeedAdmin:FullName"]) ? "Site Admin" : config["SeedAdmin:FullName"]!.Trim(),
                    Email = email,
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                admin.PasswordHash = hasher.HashPassword(admin, password);
                db.Users.Add(admin);
                logger.LogInformation("Created the first Admin account ({Email}).", email);
            }

            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // A missing database or pending migration should not stop the API from starting.
            logger.LogWarning(ex, "Could not seed the first Admin account. Run the database migrations, then restart the API.");
        }
    }
}
