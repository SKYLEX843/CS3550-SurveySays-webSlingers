using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SurveySays.Data
{
    /// <summary>
    /// Ensures the database exists and contains the roles and seed users this
    /// classroom application expects, without duplicating them if the app has
    /// already been started (and seeded) before. Safe to run on every startup.
    /// </summary>
    public static class DbInitializerAndSeeder
    {
        /// <summary>
        /// A single seed user's email, plain-text password (only ever used at
        /// seed time — Identity hashes it before storage), and the role name
        /// to assign, or null if the account should have no role.
        /// </summary>
        private record SeedUser(string Email, string Password, string? Role);

        private static readonly SeedUser[] UsersToSeed =
        {
            new("admin@surveysays.org", "xyzzy123", "admin"),
            new("student@surveysays.org", "xyzzy123", "student"),
            new("rando@rando.com", "xyzzy123", null),
        };

        private static readonly string[] RolesToSeed = { "admin", "student" };

        /// <summary>
        /// Creates the database if it doesn't exist, then ensures every
        /// required role and seed user exists, assigning roles as needed.
        /// Existing users/roles are left untouched — this only fills gaps.
        /// </summary>
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Creates the database (and its schema) if it does not already exist.
            // We use EnsureCreatedAsync rather than migrations for this assignment.
            await context.Database.MigrateAsync();
            // ----- Roles -----
            foreach (string roleName in RolesToSeed)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(
                            $"Could not create role {roleName}: " +
                            string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            // ----- Users -----
            foreach (var seedUser in UsersToSeed)
            {
                var existingUser = await userManager.FindByEmailAsync(seedUser.Email);

                if (existingUser is null)
                {
                    var user = new ApplicationUser
                    {
                        UserName = seedUser.Email,
                        Email = seedUser.Email,
                        EmailConfirmed = true,
                    };

                    // CreateAsync checks the password against the policy configured
                    // in Program.cs, securely hashes it, and stores the user + hash.
                    var userResult = await userManager.CreateAsync(user, seedUser.Password);

                    if (!userResult.Succeeded)
                    {
                        throw new Exception(
                            $"Could not create user {seedUser.Email}: " +
                            string.Join("; ", userResult.Errors.Select(e => e.Description)));
                    }

                    existingUser = user;
                }

                // Assign the role if one is specified and the user doesn't already have it.
                if (seedUser.Role is not null &&
                    !await userManager.IsInRoleAsync(existingUser, seedUser.Role))
                {
                    var addToRoleResult = await userManager.AddToRoleAsync(existingUser, seedUser.Role);
                    if (!addToRoleResult.Succeeded)
                    {
                        throw new Exception(
                            $"Could not add user {seedUser.Email} to role {seedUser.Role}: " +
                            string.Join("; ", addToRoleResult.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
    }
}