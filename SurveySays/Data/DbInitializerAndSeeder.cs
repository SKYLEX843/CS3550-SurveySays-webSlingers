// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SurveySays.Models.DbModels;

namespace SurveySays.Data
{
    /// <summary>
    /// Ensures the database exists and contains the roles, seed users, and
    /// initial questions this classroom application expects, without
    /// duplicating them if the app has already been started (and seeded)
    /// before. Safe to run on every startup.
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
            new("admin@surveysays.org", "xyzzy123", RoleNames.Admin),
            new("jim@surveysays.org", "xyzzy123", RoleNames.User),
            new("jess@surveysays.org", "xyzzy123", RoleNames.User),
            new("rando@rando.com", "xyzzy123", null),
        };

        private static readonly string[] RolesToSeed =
        {
            RoleNames.Admin,
            RoleNames.User
        };

        /// <summary>
        /// Creates the database if it doesn't exist, then ensures every
        /// required role, seed user, and starter question exists, assigning
        /// roles as needed. Existing users/roles/questions are left
        /// untouched — this only fills gaps.
        /// </summary>
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure the database and tables exist before seeding roles,
            // users, and starter questions.
            await context.Database.EnsureCreatedAsync();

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

            // ----- Initial Questions -----
            var admin = await userManager.FindByEmailAsync("admin@surveysays.org");
            var jim = await userManager.FindByEmailAsync("jim@surveysays.org");
            var jess = await userManager.FindByEmailAsync("jess@surveysays.org");

            if (jim is not null && !await context.Questions.AnyAsync(q => q.AuthorId == jim.Id))
            {
                DateTime now = DateTime.UtcNow;

                context.Questions.AddRange(
                    new Question
                    {
                        Prompt = "What is your favorite season of the year?",
                        AuthorId = jim.Id,
                        Status = QuestionStatus.Approved,
                        ReviewerId = admin?.Id,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                        ReviewedAtUtc = now,
                    },
                    new Question
                    {
                        Prompt = "How many hours do you typically sleep on a weeknight?",
                        AuthorId = jim.Id,
                        Status = QuestionStatus.PendingApproval,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                    },
                    new Question
                    {
                        Prompt = "Do you prefer working from home or in an office?",
                        AuthorId = jim.Id,
                        Status = QuestionStatus.Draft,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                    });
            }

            if (jess is not null && !await context.Questions.AnyAsync(q => q.AuthorId == jess.Id))
            {
                DateTime now = DateTime.UtcNow;

                context.Questions.AddRange(
                    new Question
                    {
                        Prompt = "How many languages do you speak fluently?",
                        AuthorId = jess.Id,
                        Status = QuestionStatus.Approved,
                        ReviewerId = admin?.Id,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                        ReviewedAtUtc = now,
                    },
                    new Question
                    {
                        Prompt = "What was the last book you read for fun?",
                        AuthorId = jess.Id,
                        Status = QuestionStatus.PendingApproval,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                    });
            }

            await context.SaveChangesAsync();
        }
    }
}