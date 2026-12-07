using Core;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Seed;

/// <summary>
/// Upisuje administratorski nalog pri pokretanju, ukoliko jos ne postoji.
/// Pristupni podaci se preuzimaju iz konfiguracije (promenljive okruzenja),
/// cime se izbegava njihovo upisivanje u izvorni kod.
/// Ako podaci nisu podeseni, upisivanje se preskace.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var configuration = services.GetRequiredService<IConfiguration>();

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var userManager = services.GetRequiredService<UserManager<User>>();

        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var admin = new User
        {
            FirstName = configuration["SeedAdmin:FirstName"] ?? "System",
            LastName = configuration["SeedAdmin:LastName"] ?? "Administrator",
            UserName = configuration["SeedAdmin:UserName"] ?? email,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(admin, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Neuspesno upisivanje administratorskog naloga: {errors}");
        }

        var roleResult = await userManager.AddToRoleAsync(admin, Roles.Admin);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Neuspesno dodeljivanje uloge Admin: {errors}");
        }
    }
}
