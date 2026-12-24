using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tazkara.Models;

namespace Tazkara.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            string[] roles =
            {
                Roles.Admin,
                Roles.Organizer,
                Roles.Agent,
                Roles.Client
            };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole<Guid>(role)
                    );

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ",
                                result.Errors.Select(e => e.Description)));
                    }
                }
            }
        }

        public static async Task SeedAdminAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            string? email = configuration["BootstrapAdmin:Email"];
            string? password = configuration["BootstrapAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            using var scope = serviceProvider.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                if (await userManager.IsInRoleAsync(
                    existingUser, Roles.Admin))
                {
                    return;
                }

                throw new InvalidOperationException(
                    "A non-admin account already uses this email.");
            }

            var db = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            await using var transaction =
                await db.Database.BeginTransactionAsync();

            var admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = "Tazkara",
                LastName = "Administrator",
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(e => e.Description)));
            }

            var roleResult = await userManager.AddToRoleAsync(
                admin, Roles.Admin);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description)));
            }

            await transaction.CommitAsync();

            Console.WriteLine("Administrator created successfully.");
        }
    }
}