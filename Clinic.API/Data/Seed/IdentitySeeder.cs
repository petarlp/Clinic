
using Clinic.API.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Clinic.API.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var provider = scope.ServiceProvider;

        var userManager =
            provider.GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager =
            provider.GetRequiredService<RoleManager<IdentityRole>>();

        var configuration =
            provider.GetRequiredService<IConfiguration>();

        // Създаване на ролите
        string[] roles =
        {
            "Administrator",
            "User"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        $"Неуспешно създаване на роля {role}: " +
                        string.Join("; ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }
        }

        // Данни за администратора от конфигурацията
        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];
        var firstName = configuration["AdminSeed:FirstName"];
        var lastName = configuration["AdminSeed:LastName"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception(
                "Липсват AdminSeed:Email или AdminSeed:Password в конфигурацията.");
        }

        var admin = await userManager.FindByEmailAsync(email);

        if (admin == null)
        {
            // Създаване на администратор
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName ?? "Администратор",
                LastName = lastName ?? "Системен"
            };

            var createResult = await userManager.CreateAsync(
                admin,
                password);

            if (!createResult.Succeeded)
            {
                throw new Exception(
                    "Грешка при създаване на администратора: " +
                    string.Join("; ",
                        createResult.Errors.Select(e => e.Description)));
            }

            Console.WriteLine("ADMIN USER CREATED");
        }
        else
        {
            // ВРЕМЕННО: еднократно нулиране на паролата
            var resetToken =
                await userManager.GeneratePasswordResetTokenAsync(admin);

            var resetResult = await userManager.ResetPasswordAsync(
                admin,
                resetToken,
                password);


            

            Console.WriteLine($"ADMIN EMAIL: {email}");
            Console.WriteLine($"ADMIN PASSWORD FROM CONFIG: {password}");

            if (!resetResult.Succeeded)
            {
                throw new Exception(
                    "Грешка при промяна на администраторската парола: " +
                    string.Join("; ",
                        resetResult.Errors.Select(e => e.Description)));
            }

            var passwordIsValid =
                await userManager.CheckPasswordAsync(admin, password);

            Console.WriteLine(
                $"ADMIN PASSWORD RESET SUCCESS: {passwordIsValid}");
        }

        // Гарантиране на ролята Administrator
        if (!await userManager.IsInRoleAsync(admin, "Administrator"))
        {
            var roleResult = await userManager.AddToRoleAsync(
                admin,
                "Administrator");

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "Грешка при присвояване на Administrator: " +
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
