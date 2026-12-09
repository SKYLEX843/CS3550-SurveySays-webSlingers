// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SurveySays.Models.DbModels;

namespace SurveySays.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<GroceryItem> GroceryItems => Set<GroceryItem>();
    public DbSet<Demographic> Demographics => Set<Demographic>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Response> Responses => Set<Response>();
    public DbSet<CanonicalCategory> CanonicalCategories => Set<CanonicalCategory>();
    public DbSet<ResponseCategoryAssignment> ResponseCategoryAssignments
        => Set<ResponseCategoryAssignment>();
    public DbSet<GameAttempt> GameAttempts => Set<GameAttempt>();

    // NEW (A10): Survey Feud
    public DbSet<FeudAttempt> FeudAttempts => Set<FeudAttempt>();
    public DbSet<FeudGuess> FeudGuesses => Set<FeudGuess>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Demographic>()
            .HasIndex(d => d.UserId)
            .IsUnique();

        // Data Annotations on the entity classes configure the keys,
        // lengths, and unique indexes. Delete behavior has no annotation,
        // so it is configured here: a category that still has assigned
        // responses cannot be deleted.
        modelBuilder.Entity<ResponseCategoryAssignment>()
            .HasOne(a => a.CanonicalCategory)
            .WithMany(c => c.Assignments)
            .HasForeignKey(a => a.CanonicalCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // At most one question can be the active Ordering Game round. This
        // partial unique index applies only to rows where the flag is true.
        modelBuilder.Entity<Question>()
            .HasIndex(q => q.IsOrderingGameActive)
            .IsUnique()
            .HasFilter("\"IsOrderingGameActive\" = TRUE");

        // NEW (A10): at most one question can be the active Feud round,
        // using the same partial unique index pattern as the Ordering Game.
        modelBuilder.Entity<Question>()
            .HasIndex(q => q.IsFeudActive)
            .IsUnique()
            .HasFilter("\"IsFeudActive\" = TRUE");

        // NEW (A10): a guess remembers which category it revealed. If that
        // category is ever deleted, keep the guess and clear the link
        // instead of blocking the delete or deleting game history.
        modelBuilder.Entity<FeudGuess>()
            .HasOne(g => g.MatchedCategory)
            .WithMany()
            .HasForeignKey(g => g.MatchedCategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // NEW (A10): the same answer cannot be revealed twice in one game.
        // Only rows that revealed something take part (strikes and repeats
        // have a null MatchedCategoryId and are not limited).
        modelBuilder.Entity<FeudGuess>()
            .HasIndex(g => new { g.FeudAttemptId, g.MatchedCategoryId })
            .IsUnique()
            .HasFilter("\"MatchedCategoryId\" IS NOT NULL");
    }
}
