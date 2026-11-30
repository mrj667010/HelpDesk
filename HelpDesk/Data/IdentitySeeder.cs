using HelpDesk.Models;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["Solicitante", "Agente", "Administrador"];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"No se pudo crear el rol '{role}': {errors}");
                }
            }
        }

        var adminEmail = configuration["Admin:Email"];
        var adminPassword = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException(
                "Configure Admin:Email y Admin:Password mediante User Secrets o variables de entorno antes de iniciar la aplicación.");
        }

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var userResult = await userManager.CreateAsync(admin, adminPassword);
            if (!userResult.Succeeded)
            {
                var errors = string.Join(", ", userResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"No se pudo crear el administrador: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Administrador"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Administrador");
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"No se pudo asignar el rol de administrador: {errors}");
            }
        }
    }
}
