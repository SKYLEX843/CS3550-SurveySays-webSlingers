// Daniel Endara Guarderas
// Prameswara Wardhana

using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SurveySays.Models.DbModels;

namespace SurveySays.Data
{
    /// <summary>
    /// Applies migrations and ensures the database contains the roles, seed users,
    /// initial questions, and sample survey responses this classroom
    /// application expects, without duplicating them if the app has already
    /// been started (and seeded) before. Safe to run on every startup.
    /// </summary>
    public static class DbInitializerAndSeeder
    {
        /// <summary>
        /// A single seed user's email, plain-text password (only ever used at
        /// seed time — Identity hashes it before storage), and the role name
        /// to assign, or null if the account should have no role.
        /// </summary>
        private record SeedUser(string Email, string Password, string? Role);

        // Shapes of SeedData/seed-responses.json. Property names in the JSON
        // are camelCase; matching is case-insensitive (see JsonOptions).
        internal sealed record SeedFile(
            List<SeedSampleUser>? Users,
            List<SeedQuestion>? Questions);

        internal sealed record SeedSampleUser(string Email, string? Role);

        internal sealed record SeedQuestion(
            string Prompt,
            string AuthorEmail,
            List<string>? Categories,
            List<SeedResponse>? Responses);

        internal sealed record SeedResponse(
            string UserEmail,
            string AnswerText,
            string? Category);

        private const string SampleUserPassword = "xyzzy123";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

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
        /// required role, seed user, starter question, and sample response
        /// exists, assigning roles as needed. Existing users, roles,
        /// questions, and responses are left untouched — this only fills
        /// gaps.
        /// </summary>
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Apply any pending EF Core migrations. On a brand-new database this
            // creates every table; on an existing one it applies only the
            // migrations that have not been applied yet, so data is kept.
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
                await EnsureUserAsync(
                    userManager, seedUser.Email, seedUser.Password, seedUser.Role);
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

            // ----- Sample responses, categories, and assignments -----
            await SeedSampleResponsesAsync(serviceProvider, context, userManager);
        }

        /// <summary>
        /// Creates the user if needed and assigns the role if one is given
        /// and the user doesn't already have it. Returns the user.
        /// </summary>
        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string? role)
        {
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser is null)
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                };

                // CreateAsync checks the password against the policy configured
                // in Program.cs, securely hashes it, and stores the user + hash.
                var userResult = await userManager.CreateAsync(user, password);

                if (!userResult.Succeeded)
                {
                    throw new Exception(
                        $"Could not create user {email}: " +
                        string.Join("; ", userResult.Errors.Select(e => e.Description)));
                }

                existingUser = user;
            }

            // Assign the role if one is specified and the user doesn't already have it.
            if (role is not null &&
                !await userManager.IsInRoleAsync(existingUser, role))
            {
                var addToRoleResult = await userManager.AddToRoleAsync(existingUser, role);
                if (!addToRoleResult.Succeeded)
                {
                    throw new Exception(
                        $"Could not add user {email} to role {role}: " +
                        string.Join("; ", addToRoleResult.Errors.Select(e => e.Description)));
                }
            }

            return existingUser;
        }

        /// <summary>
        /// Loads SeedData/seed-responses.json and fills in extra sample
        /// users, canonical categories, user responses, and the category
        /// assignments that already exist. Each question is seeded only if it
        /// has no responses yet, so restarting the app never duplicates data.
        /// </summary>
        private static async Task SeedSampleResponsesAsync(
            IServiceProvider serviceProvider,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            var env = serviceProvider.GetRequiredService<IWebHostEnvironment>();
            var logger = serviceProvider
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(DbInitializerAndSeeder));

            string path = Path.Combine(
                env.ContentRootPath, "SeedData", "seed-responses.json");

            if (!File.Exists(path))
            {
                logger.LogWarning(
                    "Sample data file not found at {Path}; skipping sample responses.",
                    path);
                return;
            }

            SeedFile seed = JsonSerializer.Deserialize<SeedFile>(
                await File.ReadAllTextAsync(path), JsonOptions)
                ?? throw new InvalidOperationException(
                    "seed-responses.json could not be read.");

            // Extra sample users, so each question can have many responses
            // (a user may answer a question only once).
            foreach (var sampleUser in seed.Users ?? new List<SeedSampleUser>())
            {
                await EnsureUserAsync(
                    userManager, sampleUser.Email, SampleUserPassword, sampleUser.Role);
            }

            var admin = await userManager.FindByEmailAsync("admin@surveysays.org");

            foreach (var seedQuestion in seed.Questions ?? new List<SeedQuestion>())
            {
                DateTime now = DateTime.UtcNow;

                Question? question = await context.Questions
                    .FirstOrDefaultAsync(q => q.Prompt == seedQuestion.Prompt);

                if (question is null)
                {
                    var author = await userManager.FindByEmailAsync(seedQuestion.AuthorEmail)
                        ?? throw new InvalidOperationException(
                            $"Seed author {seedQuestion.AuthorEmail} does not exist.");

                    question = new Question
                    {
                        Prompt = seedQuestion.Prompt,
                        AuthorId = author.Id,
                        Status = QuestionStatus.Approved,
                        ReviewerId = admin?.Id,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                        ReviewedAtUtc = now,
                    };

                    context.Questions.Add(question);
                    await context.SaveChangesAsync();
                }

                if (question.Status != QuestionStatus.Approved)
                {
                    logger.LogWarning(
                        "Skipping sample responses for unapproved question {Prompt}.",
                        seedQuestion.Prompt);
                    continue;
                }

                // Seed each question's responses only once: if the question already
                // has any responses (seeded earlier or answered by real users),
                // leave it alone. New seed questions are still added to an
                // existing database.
                if (await context.Responses.AnyAsync(r => r.QuestionId == question.Id))
                {
                    continue;
                }

                // Categories for this question, keyed by name.
                var categories = await context.CanonicalCategories
                    .Where(c => c.QuestionId == question.Id)
                    .ToDictionaryAsync(c => c.Name, StringComparer.OrdinalIgnoreCase);

                foreach (string name in seedQuestion.Categories ?? new List<string>())
                {
                    if (!categories.ContainsKey(name))
                    {
                        var category = new CanonicalCategory
                        {
                            QuestionId = question.Id,
                            Name = name,
                            CreatedAtUtc = now,
                        };

                        context.CanonicalCategories.Add(category);
                        categories[name] = category;
                    }
                }

                foreach (var seedResponse in seedQuestion.Responses ?? new List<SeedResponse>())
                {
                    var user = await userManager.FindByEmailAsync(seedResponse.UserEmail)
                        ?? throw new InvalidOperationException(
                            $"Seed user {seedResponse.UserEmail} does not exist.");

                    var response = new Response
                    {
                        QuestionId = question.Id,
                        UserId = user.Id,
                        AnswerText = seedResponse.AnswerText,
                        CreatedAtUtc = now,
                    };

                    context.Responses.Add(response);

                    // Some sample responses are already categorized; the
                    // rest are left for the AI categorization workflow.
                    if (seedResponse.Category is not null)
                    {
                        if (!categories.TryGetValue(seedResponse.Category, out var category))
                        {
                            throw new InvalidOperationException(
                                $"Seed category '{seedResponse.Category}' is not defined " +
                                $"for question '{seedQuestion.Prompt}'.");
                        }

                        context.ResponseCategoryAssignments.Add(
                            new ResponseCategoryAssignment
                            {
                                Response = response,
                                CanonicalCategory = category,
                                AssignedAtUtc = now,
                            });
                    }
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
