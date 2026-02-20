using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS.Infrastructure.Data;

public static class DataSeeder
{
    // Call this from Program.cs on app startup
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Apply any pending migrations automatically
        await context.Database.MigrateAsync();

        // ── Seed Roles ────────────────────────────────────────────────
        string[] roles = { "Admin", "HR", "Manager", "Employee" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // ── Seed Default Admin User ───────────────────────────────────
        const string adminEmail = "admin@hrms.com";
        const string adminPassword = "Admin@123"; // Change in production!

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Admin",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);

            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // ── Seed Default Departments ──────────────────────────────────
        if (!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange(
                new Domain.Entities.Department { Name = "Human Resources", CreatedAt = DateTime.UtcNow },
                new Domain.Entities.Department { Name = "Engineering", CreatedAt = DateTime.UtcNow },
                new Domain.Entities.Department { Name = "Finance", CreatedAt = DateTime.UtcNow },
                new Domain.Entities.Department { Name = "Sales", CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }
    }
}