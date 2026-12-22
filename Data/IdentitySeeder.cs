using Microsoft.AspNetCore.Identity;
using SalesAPI.Constants;
using SalesAPI.Models;

namespace SalesAPI.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Create application roles
            string[] roles =
            {
                AppRoles.Admin,
                AppRoles.SalesRep,
                AppRoles.Viewer
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    EnsureSuccess(result, $"Creating role {role}");
                }
            }

            // 2. Create demo administrator
            await CreateDemoUserAsync(
                userManager,
                configuration["DemoUsers:AdminEmail"],
                configuration["DemoUsers:AdminPassword"],
                AppRoles.Admin);

            // 3. Create demo sales representative
            await CreateDemoUserAsync(
                userManager,
                configuration["DemoUsers:SalesRepEmail"],
                configuration["DemoUsers:SalesRepPassword"],
                AppRoles.SalesRep);

            await CreateDemoUserAsync(
                userManager,
                configuration["DemonUsers:ViewerEmail"],
                configuration["DemoUsers:ViewerPassword"],
                AppRoles.SalesRep
            );
        }

        // Helper function to create a user if not created already
        // And add a role to it, if it doesnt have it already.
        private static async Task CreateDemoUserAsync(
            UserManager<ApplicationUser> userManager,
            string? email,
            string? password,
            string role)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Missing demo account configuration for {role}.");
            }

            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    user,
                    password);

                EnsureSuccess(result, $"Creating user {email}");
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                var result = await userManager.AddToRoleAsync(
                    user,
                    role);

                EnsureSuccess(result, $"Assigning role {role}");
            }
        }

        private static void EnsureSuccess(
            IdentityResult result,
            string operation)
        {
            if (result.Succeeded)
                return;

            var errors = string.Join(
                "; ",
                result.Errors.Select(e => e.Description));

            throw new InvalidOperationException(
                $"{operation} failed: {errors}");
        }
    }
}