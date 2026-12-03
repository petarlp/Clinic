
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Clinic.API.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var serviceProvider = scope.ServiceProvider;

        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = serviceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var configuration = serviceProvider
            .GetRequiredService<IConfiguration>();

        // Създаване на ролите
        string[] roles = { "Administrator", "User" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!roleResult.Succeeded)
                    throw new Exception(string.Join(", ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }

        // Данни за първоначалния администратор
        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];
        var firstName = configuration["AdminSeed:FirstName"];
        var lastName = configuration["AdminSeed:LastName"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception(
                "Липсват AdminSeed:Email или AdminSeed:Password настройки.");
        }

        var admin = await userManager.FindByEmailAsync(email);

        // Създаване на администратора, ако не съществува
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));
            }
        }

        // Гарантираме, че потребителят има Administrator роля
        if (!await userManager.IsInRoleAsync(admin, "Administrator"))
        {
            var result = await userManager.AddToRoleAsync(
                admin, "Administrator");

            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));
            }
        }
    }
}
